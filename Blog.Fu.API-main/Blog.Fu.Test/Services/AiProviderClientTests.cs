using System.Net;
using System.Text;

using Blog.Fu.API.Services.AI;
using Blog.Fu.Entities.DomainModels.Ai;
using Blog.Fu.Entities.DtoModels.Ai;

using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Blog.Fu.Test.Services;

// 新增人：fgz
// 新增时间：2026-12-10 19:10
// 新增内容：AI Provider 客户端测试，覆盖 SSE 流、非流式回退、HTTP 错误、连接测试与私网地址拦截。
[TestClass]
public sealed class AiProviderClientTests
{
    private sealed class FakeHandler(Func<HttpRequestMessage, HttpResponseMessage> responder) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            _ = cancellationToken;
            return Task.FromResult(responder(request));
        }
    }

    private sealed class FakeFactory(HttpMessageHandler handler) : IHttpClientFactory
    {
        public HttpClient CreateClient(string name)
        {
            _ = name;
            return new HttpClient(handler, disposeHandler: false);
        }
    }

    private sealed class FakeEnvironment(string environmentName) : IWebHostEnvironment
    {
        public string EnvironmentName { get; set; } = environmentName;
        public string ApplicationName { get; set; } = "Blog.Fu.Test";
        public string WebRootPath { get; set; } = Path.GetTempPath();
        public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
        public string ContentRootPath { get; set; } = Path.GetTempPath();
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }

    private static AiProviderClient CreateClient(Func<HttpRequestMessage, HttpResponseMessage> responder, string environment = "Test")
    {
        return new AiProviderClient(
            new FakeFactory(new FakeHandler(responder)),
            NullLogger<AiProviderClient>.Instance,
            new FakeEnvironment(environment));
    }

    private static AiSetting CreateSetting(string baseUrl = "http://127.0.0.1:11434/v1")
    {
        return new AiSetting
        {
            BaseUrl = baseUrl,
            Model = "test-model",
            Temperature = 0.5,
            MaxTokens = 100
        };
    }

    private static List<AiChatMessageDto> Messages()
    {
        return [new AiChatMessageDto { Role = "user", Content = "hello" }];
    }

    [TestMethod]
    public async Task StreamAsync_ReturnsSseDeltas()
    {
        AiProviderClient client = CreateClient(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                "data: {\"choices\":[{\"delta\":{\"content\":\"你好\"}}]}\n\n" +
                "data: {\"choices\":[{\"delta\":{\"content\":\"世界\"}}]}\n\n" +
                "data: [DONE]\n\n",
                Encoding.UTF8,
                "text/event-stream")
        });

        List<AiStreamEvent> events = [];
        await foreach (AiStreamEvent item in client.StreamAsync(CreateSetting(), "key", Messages(), CancellationToken.None))
        {
            events.Add(item);
        }

        Assert.AreEqual(2, events.Count);
        Assert.AreEqual("你好", events[0].Delta);
        Assert.AreEqual("世界", events[1].Delta);
        Assert.IsNull(events[0].Error);
    }

    [TestMethod]
    public async Task StreamAsync_FallsBackToNonStreamJson()
    {
        AiProviderClient client = CreateClient(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                "{\"choices\":[{\"message\":{\"content\":\"hello json\"}}]}",
                Encoding.UTF8,
                "application/json")
        });

        List<AiStreamEvent> events = [];
        await foreach (AiStreamEvent item in client.StreamAsync(CreateSetting(), "key", Messages(), CancellationToken.None))
        {
            events.Add(item);
        }

        Assert.AreEqual(1, events.Count);
        Assert.AreEqual("hello json", events[0].Delta);
    }

    [TestMethod]
    public async Task StreamAsync_ReturnsProviderError()
    {
        AiProviderClient client = CreateClient(_ => new HttpResponseMessage(HttpStatusCode.TooManyRequests)
        {
            Content = new StringContent("{\"error\":{\"message\":\"rate limited\"}}", Encoding.UTF8, "application/json")
        });

        List<AiStreamEvent> events = [];
        await foreach (AiStreamEvent item in client.StreamAsync(CreateSetting(), "key", Messages(), CancellationToken.None))
        {
            events.Add(item);
        }

        Assert.AreEqual(1, events.Count);
        Assert.IsNull(events[0].Delta);
        StringAssert.Contains(events[0].Error, "rate limited");
    }

    [TestMethod]
    public async Task StreamAsync_RejectsPrivateUrlInProduction()
    {
        AiProviderClient client = CreateClient(_ => new HttpResponseMessage(HttpStatusCode.OK), environment: "Production");
        List<AiStreamEvent> events = [];
        await foreach (AiStreamEvent item in client.StreamAsync(
            CreateSetting("http://127.0.0.1:11434/v1"), "key", Messages(), CancellationToken.None))
        {
            events.Add(item);
        }

        Assert.AreEqual(1, events.Count);
        StringAssert.Contains(events[0].Error, "不安全");
    }

    [TestMethod]
    public async Task TestAsync_ReportsSuccessAndHttpFailure()
    {
        AiProviderClient success = CreateClient(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                "{\"choices\":[{\"message\":{\"content\":\"OK\"}}]}",
                Encoding.UTF8,
                "application/json")
        });
        (bool ok, string message, int latency) = await success.TestAsync(CreateSetting(), "key", CancellationToken.None);
        Assert.IsTrue(ok, message);
        Assert.IsTrue(latency >= 0);

        AiProviderClient failure = CreateClient(_ => new HttpResponseMessage(HttpStatusCode.Unauthorized)
        {
            Content = new StringContent("{\"error\":{\"message\":\"bad key\"}}", Encoding.UTF8, "application/json")
        });
        (bool failed, string failedMessage, _) = await failure.TestAsync(CreateSetting(), "key", CancellationToken.None);
        Assert.IsFalse(failed);
        StringAssert.Contains(failedMessage, "bad key");
    }
}
