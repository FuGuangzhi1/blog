using Blog.Fu.Common.Helper.Excel.Extensions;

using Microsoft.AspNetCore.Mvc.ActionConstraints;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Blog.Fu.API.Utilities.AutoApi;

internal class ApiConvention() : IApplicationModelConvention
{
    public void Apply(ApplicationModel application)
    {
        application.Controllers.MyForEach(controller =>
            {
                TypeInfo type = controller.ControllerType;
                if (typeof(IAutoApi).IsAssignableFrom(type))
                {
                    AutoDL(controller);
                    ConfigureApiExplorer(controller);
                    ConfigureSelector(controller);
                    ConfigureParameters(controller);
                }
            });
    }

    private unsafe void AutoDL(ControllerModel controller)
    {

        if (controller.ControllerProperties.Any())
        {
            controller.ControllerProperties.For(&PropertiesDL);
            controller.Properties.Add("Name", "帅哥");
        }
    }
    private static void PropertiesDL(PropertyModel propertyModel, int _)
    {


    }

    private static void ConfigureParameters(ControllerModel controller)
    {
        controller.Actions
                    .SelectMany(action => action.Parameters.Select(parameter => (action, parameter)))
                    .Where((parameter) => parameter.parameter.BindingInfo == null)
                    .Where((parameter) =>
                    {
                        IEnumerable<string> httpMethods = parameter.action.Selectors
                            .SelectMany(temp => temp.ActionConstraints).OfType<HttpMethodActionConstraint>()
                            .SelectMany(temp => temp.HttpMethods);
                        return !(httpMethods.Contains("GET") ||
                                 httpMethods.Contains("DELETE") ||
                                 httpMethods.Contains("TRACE") ||
                                 httpMethods.Contains("HEAD"));
                    })
                    .MyForEach(x =>
                    {
                        (ActionModel action, ParameterModel parameter) = x;
                        if ((parameter.ParameterType.IsClass &&
                            parameter.ParameterType != typeof(string) &&
                            parameter.ParameterType != typeof(IFormFile))
                            || parameter.ParameterType.Name == "IEnumerable`1"
                            )
                        {
                            parameter.BindingInfo = BindingInfo.GetBindingInfo([new FromBodyAttribute()]);
                        }
                    });
    }

    private static void ConfigureApiExplorer(ControllerModel controller)
    {
        controller.ApiExplorer.IsVisible ??= true;
        controller.Actions.Where(action => !action.ApiExplorer.IsVisible.HasValue)
            .MyForEach(action => action.ApiExplorer.IsVisible = true);
    }

    private static void ConfigureSelector(ControllerModel controller)
    {
        RemoveEmptySelectors(controller.Selectors);
        if (controller.Selectors.Any(selector => selector.AttributeRouteModel != null))
        {
            return;
        }

        controller.Actions.MyForEach(ConfigureSelector);
    }

    private static void RemoveEmptySelectors(IList<SelectorModel> selectors)
    {
        for (int i = selectors.Count - 1; i >= 0; i--)
        {
            SelectorModel selector = selectors[i];
            if (selector.AttributeRouteModel == null &&
                (selector.ActionConstraints == null || selector.ActionConstraints.Count <= 0) &&
                (selector.EndpointMetadata == null || selector.EndpointMetadata.Count <= 0))
            {
                _ = selectors.Remove(selector);
            }
        }
    }

    private static void ConfigureSelector(ActionModel action)
    {
        RemoveEmptySelectors(action.Selectors);

        if (action.Selectors.Count <= 0)
        {
            AddServiceSelector(action);
        }
        else
        {
            NormalizeSelectorRoutes(action);
        }
    }

    private static void AddServiceSelector(ActionModel action)
    {
        RouteAttribute template = new(GetRouteTemplate(action));
        SelectorModel selector = new()
        {
            AttributeRouteModel = new AttributeRouteModel(template)
        };
        selector.ActionConstraints.Add(new HttpMethodActionConstraint([GetHttpMethod(action)]));
        action.Selectors.Add(selector);
    }

    private static void NormalizeSelectorRoutes(ActionModel action)
    {
        foreach (SelectorModel selector in action.Selectors)
        {
            if (selector.AttributeRouteModel == null)
            {
                RouteAttribute template = new(GetRouteTemplate(action));
                selector.AttributeRouteModel = new AttributeRouteModel(template);
            }

            if (selector.ActionConstraints.OfType<HttpMethodActionConstraint>().FirstOrDefault()?.HttpMethods
                    ?.FirstOrDefault() == null)
            {
                selector.ActionConstraints.Add(new HttpMethodActionConstraint([GetHttpMethod(action)]));
            }
        }
    }

    private static string GetRouteTemplate(ActionModel action)
    {
        if (action.Attributes is { Count: > 0 })
        {
            foreach (object item in action.Attributes)
            {
                if (item is RouteAttribute attribute)
                {
                    return attribute.Template;
                }
            }
        }

        StringBuilder routeTemplate = new();
        _ = routeTemplate.Append("api");
        // Controller
        string controllerName = action.Controller.ControllerName;
        if (controllerName.EndsWith("Service"))
        {
            controllerName = controllerName[0..^7];
        }

        _ = routeTemplate.Append($"/{controllerName.ToFirstCharLower()}");
        // Action
        string actionName = action.ActionName;
        if (actionName.EndsWith("Async"))
        {
            actionName = actionName[..^"Async".Length];
        }

        string[] arryActionType = ["Get", "Put", "Delete", "Post"];
        return arryActionType.All(x => x != actionName)
            ? routeTemplate.Append($"/{actionName.ToFirstCharLower()}").ToString()
            : routeTemplate.Append("").ToString();
    }

    private static string GetHttpMethod(ActionModel action)
    {
        string actionName = action.ActionName;
        return actionName.StartsWith("Get")
               || actionName.StartsWith("Select")
               || actionName.StartsWith("Find")
               || actionName.StartsWith("Query")
            ? "GET"
            : actionName.StartsWith("Post")
              || actionName.StartsWith("Add")
              || actionName.StartsWith("Push")
                ? "Post"
                : actionName.StartsWith("Put")
                  || actionName.StartsWith("Update")
                  || actionName.StartsWith("Edit")
                    ? "Put"
                    : actionName.StartsWith("Delete")
                      || actionName.StartsWith("Remove")
                        ? "Delete"
                        : "POST";
    }
}