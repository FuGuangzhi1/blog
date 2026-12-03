using Blog.Fu.API.Utilities.ExceptionClass;
using Blog.Fu.API.Utilities.Validations;
using Blog.Fu.Common.DataStructure;
using Blog.Fu.Common.Helper.Net;

using Flurl.Http;

using IP2Region.Net.Abstractions;

using Microsoft.AspNetCore.Http;

using RestSharp;

using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Net;
using System.Runtime.Versioning;
using System.Security.Cryptography;

namespace Blog.Fu.API.SystemControllers;

/// <summary>
///  API test
/// </summary>
/// <remarks>
///
/// </remarks>
/// <param name="httpClientFactory"></param>
/// <param name="searcher"></param>
// <param name="httpContextAccessor"></param>
// 修改人：fgz
// 修改时间：2026-12-03 17:58
// 修改内容：原来是 [Anonymity]，任何人都能通过该控制器请求任意 URL 并回显内容（SSRF）；
//           改为要求“主角”角色，并在 GetSafeUrl 中拦截回环/内网/云元数据地址。
[Role("主角")]
[TypeFilter(typeof(CurrentLimitingAttribute))]
[Throttle(5, 20)]
public sealed class ShowTimeController(IHttpClientFactory httpClientFactory,
    ISearcher searcher
    //, IHttpContextAccessor httpContextAccessor
    )
    : IAutoApi
{
    private readonly string _URL_STRING = "http://123.207.251.112:1000/swagger/swagger-ui-bundle.js";
    private static int _count = 0;

    private string GetSafeUrl(string? url)
    {
        string target = url ?? this._URL_STRING;
        if (!OutboundUrlGuard.IsAllowed(target, out string reason))
        {
            throw new MyFormatException($"不允许的请求地址:{reason}");
        }
        return target;
    }

    //private HttpContext HttpContext { get; } = httpContextAccessor?.HttpContext ??
    //                   throw new ArgumentNullException(nameof(httpContextAccessor));
    /// <summary>
    ///
    /// </summary>
    /// <returns></returns>
    public async Task<IActionResult> HttpClientTestAsync(string? url)
    {
        Stopwatch stopwatch = new();
        stopwatch.Start();
        using HttpClient http = httpClientFactory.CreateClient("地址1");
        http.DefaultRequestHeaders.AcceptEncoding.Add(new System.Net.Http.Headers.StringWithQualityHeaderValue("gzip"));
        HttpResponseMessage result = await http.SendAsync(
            new HttpRequestMessage()
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri(this.GetSafeUrl(url)),
            }
        );
        if (result.Content.Headers.ContentEncoding.Contains("gzip"))
        {
            // 获取压缩后的响应流
            System.IO.Compression.GZipStream gzipStream = new(await result.Content.ReadAsStreamAsync().ConfigureAwait(false),
            System.IO.Compression.CompressionMode.Decompress);

            // 读取解压后的响应内容
            string responseData;
            using StreamReader reader = new(gzipStream);

            responseData = await reader.ReadToEndAsync();

            stopwatch.Stop();
            return Succee(
                data: responseData,
                message: new
                {
                    ElapsedMilliseconds = stopwatch.ElapsedMilliseconds.ToString()
                }.ToJSONNoHtml()
            );
        }
        else
        {
            string data = await result.Content.ReadAsStringAsync().ConfigureAwait(false);
            stopwatch.Stop();
            return Succee(
                data: data,
                message: new
                {
                    ElapsedMilliseconds = stopwatch.ElapsedMilliseconds.ToString()
                }.ToJSONNoHtml()
            );
        }

    }

    /// <summary>
    ///
    /// </summary>
    /// <returns></returns>
    public async Task<IActionResult> HttpClientUploadAsync(string? url)
    {
        using HttpClient http = httpClientFactory.CreateClient();
        HttpResponseMessage result = await http.SendAsync(
            new HttpRequestMessage()
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri(this.GetSafeUrl(url)),
            }
        );
        byte[] contentGet = await result.Content.ReadAsByteArrayAsync();
        return contentGet.FileSuccee("png", "测试.png");
    }

    /// <summary>
    ///
    /// </summary>
    /// <returns></returns>
    public async Task<IActionResult> FlurlTestAsync(string? url)
    {
        Stopwatch stopwatch = new();
        stopwatch.Start();
        IFlurlResponse j = await this.GetSafeUrl(url).GetAsync();
        string contentGet = await j.GetStringAsync();
        stopwatch.Stop();
        return Succee(
            data: contentGet,
            message: new
            {
                ElapsedMilliseconds = stopwatch.ElapsedMilliseconds.ToString()
            }.ToJSONNoHtml()
        );
    }

    /// <summary>
    ///
    /// </summary>
    /// <returns></returns>
    [Obsolete("已弃用，测试使用")]
    public IActionResult HttpWebRequestTest(string? url)
    {
        Stopwatch stopwatch = new();
        stopwatch.Start();
        HttpWebRequest request = (
            WebRequest.Create(new Uri(this.GetSafeUrl(url))) as HttpWebRequest
        )!;
        request.Method = "Get";
        HttpWebResponse? result = request.GetResponse() as HttpWebResponse;
        Stream stream = result!.GetResponseStream();
        string contentGet = new StreamReader(stream).ReadToEnd();
        stopwatch.Stop();
        return Succee(
            data: contentGet,
            message: new
            {
                ElapsedMilliseconds = stopwatch.ElapsedMilliseconds.ToString()
            }.ToJSONNoHtml()
        );
    }

    /// <summary>
    ///
    /// </summary>
    /// <returns></returns>
    [Obsolete("已弃用，测试使用")]
    public IActionResult WebClientTest(string? url)
    {
        Stopwatch stopwatch = new();
        stopwatch.Start();
        WebClient client = new();
        Stream data = client.OpenRead(this.GetSafeUrl(url));
        StreamReader reader = new(data);
        string contentGet = reader.ReadToEnd();
        stopwatch.Stop();
        return Succee(
            data: contentGet,
            message: new
            {
                ElapsedMilliseconds = stopwatch.ElapsedMilliseconds.ToString()
            }.ToJSONNoHtml()
        );
    }

    /// <summary>
    ///
    /// </summary>
    /// <returns></returns>
    public async Task<IActionResult> RestClientTestAsync(string? url)
    {
        Stopwatch stopwatch = new();
        stopwatch.Start();
        RestClient client = new();
        RestRequest request = new(this.GetSafeUrl(url));
        RestResponse response = await client.ExecuteAsync(request);
        string? contentGet = response.Content;
        stopwatch.Stop();
        return Succee(
            data: contentGet,
            message: new
            {
                ElapsedMilliseconds = stopwatch.ElapsedMilliseconds.ToString()
            }.ToJSONNoHtml()
        );
    }

    /// <summary>
    /// Coroutine test 协程测试
    /// </summary>
    /// <returns></returns>
    public IActionResult CoroutineTest()
    {
        CoroutineContainerBase coroutine = new(
            (task, e) =>
            {
                //错误处理
                Console.WriteLine(e.Message);
            }
        );
        IEnumerator<Task> f1()
        {
            Console.WriteLine("执行任务一");
            //线程ID
            Console.WriteLine("线程ID：" + Environment.CurrentManagedThreadId);
            //故意耗时任务一让任务二先完成证明协程
            yield return RestClientTestAsync(_URL_STRING);
            Console.WriteLine("任务一完成");
        }
        ;
        IEnumerator<Task> f2()
        {
            Console.WriteLine("执行任务二");
            //线程ID
            Console.WriteLine("线程ID：" + Environment.CurrentManagedThreadId);

            yield return Task.CompletedTask;
            Console.WriteLine("任务二完成");
        }
        ;
        IEnumerator<Task> f3()
        {
            Console.WriteLine("执行任务三");
            //线程ID
            Console.WriteLine("线程ID：" + Environment.CurrentManagedThreadId);

            yield return Task.CompletedTask;
            Console.WriteLine("任务三完成");
        }
        ;
        coroutine.Register(f1, f2, f3);

        coroutine.Run();
        return Succee();
    }

    /// <summary>
    /// 限流测试
    /// </summary>
    /// <returns></returns>
    public IActionResult GetLimitTest()
    {
        Console.WriteLine(_count++);
        return Succee(data: _count);
    }
    /// <summary>
    /// 计算器
    /// </summary>
    /// <returns></returns>
    public IActionResult StringCalculator(string @string)
    {

        return Succee(data: @string.Calculator());
    }
    /// <summary>
    /// kfc
    /// </summary>
    /// <returns></returns>
    public void GetKFC()
    {
        return;
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="name"></param>
    /// <returns></returns>
    [HttpPost]
    public IActionResult GetData([FromBody] string name)
    {
        return Succee(name);
    }
    /// <summary>
    /// IP analysis 查寻IP位置
    /// </summary>
    /// <param name="ip"></param>
    /// <returns></returns>
    public IActionResult IP(string ip)
    {
        return Succee(searcher.Search(ip));
    }

    /// <summary>
    ///
    /// </summary>
    /// <returns></returns>
    [Obsolete("已弃用，测试使用")]
    public IActionResult GetRandomNumber()
    {
        RNGCryptoServiceProvider rng = new();
        byte[] randomNumber = new byte[4];
        rng.GetBytes(randomNumber);
        int result = BitConverter.ToInt32(randomNumber, 0);
        return Succee(result);
    }

    /// <summary>
    /// Chinese characters  convert PinYin 汉字转拼音
    /// </summary>
    /// <returns></returns>
    public IActionResult ChineseCharactersToPinYin(string name)
    {
        return Succee(name.ToPinYin());
    }

    /// <summary>
    ///
    /// </summary>
    /// <returns></returns>
    public IActionResult 排列组合(List<string> strings, string @string = "123456")
    {
        for (int i = 0; i < @string.Length;)
        {
            string value = @string[..++i];
            strings.Add(value);
            if (@string.Length == i && @string.Length > 1)
            {
                _ = 排列组合(strings, @string[(@string.Length - i + 1)..]);
            }
        }
        return Succee(new { result = strings.ToStringByArray(), count = strings.Count });
    }

    /// <summary>
    ///
    /// </summary>
    /// <returns></returns>
    [HttpGetAndPost]
    public string TestHttpMethod()
    {
        return "GETOrPOST";
    }

    /// <summary>
    /// 拉普拉斯算子
    /// </summary>
    /// <returns></returns>
    [Anonymity]
    [SupportedOSPlatform("windows")]
    public IActionResult ImgToLaplace(IFormFile formFile, bool isDownload = false)
    {
        // 读取图片
        Bitmap bmp = new(formFile.OpenReadStream());

        // 获取图片的宽度和高度
        int width = bmp.Width;
        int height = bmp.Height;

        // 创建一个用于存储结果的Bitmap
        Bitmap bmpLaplacian = new(width, height);

        // 定义拉普拉斯算子模板
        int[,] laplacian =
        {
            { 1, 1, 1 },
            { 1, -8, 1 },
            { 1, 1, 1 }
        };
        // 进行卷积运算
        for (int x = 1; x < width - 1; x++)
        {
            for (int y = 1; y < height - 1; y++)
            {
                // 获取周围9个元素的灰度值
                int[] X =
                [
                    bmp.GetPixel(x - 1, y - 1).R,
                    bmp.GetPixel(x - 1, y).R,
                    bmp.GetPixel(x - 1, y + 1).R,
                    bmp.GetPixel(x, y - 1).R,
                    bmp.GetPixel(x, y).R,
                    bmp.GetPixel(x, y + 1).R,
                    bmp.GetPixel(x + 1, y - 1).R,
                    bmp.GetPixel(x + 1, y).R,
                    bmp.GetPixel(x + 1, y + 1).R
                ];

                // 进行拉普拉斯运算
                int value = 0;
                for (int i = 0; i <= 8; i++)
                {
                    value += X[i] * laplacian[i / 3, i % 3];
                }

                value = Math.Abs(value); // 取绝对值

                // 将像素值限定在0--255之间
                if (value > 255)
                {
                    value = 255;
                }

                if (value < 0)
                {
                    value = 0;
                }

                // 给新图像设置像素
                bmpLaplacian.SetPixel(x, y, Color.FromArgb(value, value, value));
            }
        }
        using MemoryStream stream = new();
        // 保存新图像
        bmpLaplacian.Save(stream, ImageFormat.Png);
        return isDownload
            ? FileSuccee(stream.GetBuffer(), "png", "图片.png")
            : FileSuccee(stream.GetBuffer(), "png");
    }

    /// <summary>
    ///
    /// </summary>
    /// <param name="key"></param>
    /// <returns></returns>
    public string ToMD5(string key)
    {
        return key.ToMD5();
    }

    /// <summary>
    /// 暂时只支持解密数字
    /// </summary>
    /// <param name="key"></param>
    /// <returns></returns>
    public string MD5ToString(string key)
    {
        return key.Md5ToString() ?? "解析失败";
    }
    ///// <summary>
    ///// 
    ///// </summary>
    ///// <param name="file"></param>
    ///// <returns></returns>
    //public string TestFile([MyRequired]FileObject? file)
    //{
    //    return "操作成功";
    //}

}
/// <summary>
/// 
/// </summary>
/// <param name="FileName"></param>
/// <param name="Files"></param>
public record FileObject(string[] FileName, IFormFileCollection Files);