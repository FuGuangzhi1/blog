WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
//WebApplicationBuilder builder = WebApplication.CreateSlimBuilder(args); //< PublishAot > true </ PublishAot >

ConfigurationManager configuration = builder.Configuration;
IWebHostEnvironment environment = builder.Environment;
IServiceCollection services = builder.Services;


// 修改人：fgz
// 修改时间：2026-12-03 22:20
// 修改内容：原来的路径拼接在非开发环境会得到 appsettings..json（永远不存在），导致 Production/Test
//           的配置文件从未被加载；CreateBuilder 已默认加载 appsettings.{Environment}.json，这里直接删除重复逻辑。

#region ILoggingBuilder
builder.Logging.AddLog4Net(Path.Combine(Directory.GetCurrentDirectory(), "Config/log4net.config"));
#endregion

#region IServiceCollection
services.AddServices(configuration);
#endregion

#region IMvcCoreBuilder
services
    .AddMvcCore()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new DateTimeConverterUsingDateTimeParse());
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.Encoder = JavaScriptEncoder.Create(UnicodeRanges.All);
        options.JsonSerializerOptions.AllowTrailingCommas = true;
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = false;
        // 设置循环引用处理
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    })
    .AddDynamicApi();
#endregion

#region surpris
var iKUN =
    @"""        鸡你太美
               鸡你实在太美
                鸡你是太美
                 鸡你太美
              实在是太美鸡你
         鸡你 实在是太美鸡你 美
       鸡你  实在是太美鸡美  太美
      鸡你  实在是太美鸡美     太美
    鸡你    实在是太美鸡美      太美
   鸡你    鸡你实在是美太美    美蓝球球
鸡 鸡     鸡你实在是太美      篮球篮球球
 鸡      鸡你太美裆鸡太啊       蓝篮球
         鸡你太美裆裆鸡美
          鸡你美裆  裆鸡美
           鸡太美    鸡太美
            鸡美      鸡美
            鸡美       鸡美
             鸡美       鸡美
             鸡太       鸡太
           金 猴       金猴
           皮 鞋       皮鞋金猴
            金光       金光 大道
           大道

""";
var kfc =
    @"""   ____                       _____ _                        _              
  / ___|_ __ __ _ _____   _  |_   _| |__  _   _ _ __ ___  __| | __ _ _   _  
 | |   | '__/ _` |_  / | | |   | | | '_ \| | | | '__/ __|/ _` |/ _` | | | | 
 | |___| | | (_| |/ /| |_| |   | | | | | | |_| | |  \__ \ (_| | (_| | |_| | 
  \____|_|  \__,_/___|\__, |___|_|_|_| |_|\__,_|_|  |___/\__,_|\__,_|\__, | 
 __   __  _ __ ___   _|___/ ___| / _ \                               |___/  
 \ \ / / | '_ ` _ \ / _ \ |___ \| | | |                                     
  \ V /  | | | | | |  __/  ___) | |_| |                                     
   \_/   |_| |_| |_|\___| |____/ \___/                                      
                                                                            """;
var weekN = DateTime.Now.CaculateWeekDayNumber();
if (weekN != 4)
{
    Console.WriteLine(iKUN);
}
else
{
    Console.WriteLine(kfc);
}
#endregion

#region App
WebApplication app = builder.Build();
await app.AddWebApplication(configuration).RunAsync();
#endregion
