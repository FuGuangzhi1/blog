
global using Blog.Fu.API.Interfaces;
global using Blog.Fu.API.Services.Tool;
global using Blog.Fu.API.Utilities.AutoApi;
global using Blog.Fu.API.Utilities.Extensions;
global using Blog.Fu.API.Utilities.Internal;
global using Blog.Fu.Common.Extensions;
global using Blog.Fu.Common.Helper.GuidTool;
global using Blog.Fu.Common.Helper.Linq;
global using Blog.Fu.EFCore;
global using Blog.Fu.EFCore.Extension;
global using Blog.Fu.EFCore.Extension.Entities;
global using Blog.Fu.EFCore.Factory;
global using Blog.Fu.Entities.ViewModels;
global using Blog.Fu.Entities.ViewModels.Select;

global using Microsoft.AspNetCore.Mvc;
global using Microsoft.AspNetCore.Mvc.Controllers;
global using Microsoft.AspNetCore.Mvc.Filters;
global using Microsoft.EntityFrameworkCore;
global using Microsoft.Extensions.Caching.Memory;
global using Microsoft.OpenApi.Models;

global using System.ComponentModel;
global using System.Reactive.Linq;
global using System.Reflection;
global using System.Text;
global using System.Text.Encodings.Web;
global using System.Text.Json;
global using System.Text.Unicode;

global using static Blog.Fu.Entities.ViewModels.AJAXResult;

global using Extensions = Blog.Fu.API.Utilities.Extensions.Extensions;