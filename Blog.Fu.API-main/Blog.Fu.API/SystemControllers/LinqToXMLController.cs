global using System.Xml.Linq;

namespace Blog.Fu.API.SystemControllers;
[NonController]

/// <summary>
/// 
/// </summary>
[Anonymity]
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
        return Succee(set);
    }
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public IActionResult GetXml()
    {
        string filename = "/wwwroot/XML/XMLFile.xml";
        string currentDirectory = Directory.GetCurrentDirectory();
        string purchaseOrderFilepath = currentDirectory + filename;
        XElement xml = XElement.Load(purchaseOrderFilepath);
        return Succee(xml.ToString());
    }
}
