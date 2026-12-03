using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

using System.Diagnostics;
using System.Reflection;
using System.Text;

namespace Blog.Fu.Common.Helper.Dynamic;


#region 生成自定义动态类
public static class DynamicClassHelper
{
    /// <summary>
    /// 创建属性
    /// </summary>
    /// <param name="propertyType">属性基础类型(byte/int/string/float/double/bool等)和List基础类型</param>
    /// <param name="propertyName">属性名称</param>
    /// <param name="propertyDefaultValue">属性初始值</param>
    /// <returns></returns>
    private static string PropertyString(string propertyType, string propertyName, string propertyDefaultValue)
    {
        string value = propertyDefaultValue is null or "" ? "" : $"={propertyDefaultValue}";
        return $" public {propertyType} {propertyName} {{ get; set; }} {value}";
    }
    /// <summary>
    /// 创建动态类
    /// </summary>
    /// <param name="className">动态类名字</param>
    /// <param name="propertyList">属性列表</param>
    /// <returns></returns>
    public static Assembly? Newassembly(string className, List<string[]> propertyList)
    {

        //创建动态代码。   
        StringBuilder classsource = new();
        //float、bool等类型需要引用System
        _ = classsource.Append("using System;\n");
        //List需要引用System.Collections.Generic
        _ = classsource.Append("using System.Collections.Generic;\n");
        _ = classsource.Append("public class " + className + " \n");
        _ = classsource.Append("{\n");

        try
        {
            //创建属性。   
            for (int i = 0; i < propertyList.Count; i++)
            {
                _ = classsource.Append(PropertyString(propertyList[i][0], propertyList[i][1], propertyList[i][2]));
            }
            _ = classsource.Append('}');
            CSharpParseOptions option = new(LanguageVersion.CSharp11, preprocessorSymbols: new List<string>() { "Debug" }); //确定使用C# 的版本和传入的预编译量
            SyntaxTree tree = CSharpSyntaxTree.ParseText(classsource.ToString(), option);
            Debug.Assert(tree.GetDiagnostics().ToList().Count == 0);
            CSharpCompilationOptions compileOption = new(OutputKind.DynamicallyLinkedLibrary);
            CSharpCompilation compilation = CSharpCompilation.Create(
            className,
            new List<SyntaxTree> { tree }, //这是前面生成的语法树
            new List<MetadataReference>() { MetadataReference.CreateFromFile(typeof(int).Assembly.Location) }, //这是一个得到msconlib的好办法
            compileOption);
            Debug.Assert(tree.GetDiagnostics().ToList().Count == 0); //如果之前有引用缺失、调用方法错误，这里就会体现出来
            string assemblyPath = @"F:\Roslyn\class1.dll";
            string pdbPath = @"F:\Roslyn\class1.pdb";
            Microsoft.CodeAnalysis.Emit.EmitResult result = compilation.Emit(assemblyPath, pdbPath);

            return Assembly.LoadFrom(assemblyPath);
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex.Message);
            return null;
        }

    }
    /// <summary>
    /// 给属性赋值
    /// </summary>
    /// <param name="objclass">先进行dynamic objclass = assembly.CreateInstance(className)，得到的objclass</param>
    /// <param name="propertyname">属性名称</param>
    /// <param name="value">属性值</param>
    public static void ReflectionSetValue(object objclass, string propertyname, object value)
    {
        PropertyInfo[] infos = objclass.GetType().GetProperties();

        try
        {
            foreach (PropertyInfo info in infos)
            {
                if (info.Name == propertyname && info.CanWrite)
                {
                    info.SetValue(objclass, value, null);
                }
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex.Message);
        }

    }
    /// <summary>
    /// 得到属性值
    /// </summary>
    /// <param name="objclass">先进行dynamic objclass = assembly.CreateInstance(className)，得到的objclass</param>
    /// <param name="propertyname">属性名称</param>
    /// <returns>属性值，是object类型，使用时记得转换</returns>
    public static object? ReflectionGetValue(object objclass, string propertyname)
    {
        object? result = null;
        PropertyInfo[] infos = objclass.GetType().GetProperties();
        try
        {
            foreach (PropertyInfo info in infos)
            {
                if (info.Name == propertyname && info.CanRead)
                {
                    Console.WriteLine(info.GetValue(objclass, null));
                    result = info.GetValue(objclass, null);
                }
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex.Message);
            result = null;
        }

        return result;
    }



}
#endregion
