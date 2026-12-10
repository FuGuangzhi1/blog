global using System.Xml.Linq;

namespace Blog.Fu.API.SystemControllers;
[NonController]
// 修改人：fgz
// 修改时间：2026-12-08 11:15
// 修改内容：移除本类上不会执行的 MVC 过滤器特性（Role/Anonymity/Throttle/FileSize/FileFormat）：
//           这些特性只对控制器 Action 生效，标在 [NonController] 服务/SystemController 上无效，
//           实际鉴权与限流由对应 *ApiController 上的特性承担。

/// <summary>
/// 
/// </summary>
public sealed class LinqToXMLController : IAutoApi
{
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public IActionResult GetSet()
    {
        string filename = "/wwwroot/xml/XMLFile.xml";
        string currentDirectory = Directory.GetCurrentDirectory();
        string purchaseOrderFilepath = currentDirectory + filename;
        XElement xml = XElement.Load(purchaseOrderFilepath);
        var set = xml.Descendants("row").Select(item => new
        {
            name = item.Descendants("name").Select(x => x.Value).FirstOrDefault(),
            sex = item.Descendants("sex").Select(x => x.Value).FirstOrDefault()
        });
        return Success(set);
    }
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public IActionResult GetXml()
    {
        string filename = "/wwwroot/xml/XMLFile.xml";
        string currentDirectory = Directory.GetCurrentDirectory();
        string purchaseOrderFilepath = currentDirectory + filename;
        XElement xml = XElement.Load(purchaseOrderFilepath);
        return Success(xml.ToString());
    }
}
