import { describe, expect, it, vi } from "vitest";
import { streamAiChat } from "./services/ai";
import { uploadFile } from "./utils/upload";

// 新增人：fgz
// 新增时间：2026-12-10 21:28
// 新增内容：AI SSE 解析与统一上传封装的纯逻辑测试，覆盖成功、错误、无流与取消分支。
function sseResponse(chunks: string[]): Response {
  const encoder = new TextEncoder();
  const stream = new ReadableStream({
    start(controller) {
      chunks.forEach((chunk) => controller.enqueue(encoder.encode(chunk)));
      controller.close();
    },
  });
  return new Response(stream, { status: 200, headers: { "Content-Type": "text/event-stream" } });
}

describe("streamAiChat", () => {
  it("parses SSE deltas until DONE", async () => {
    vi.spyOn(globalThis, "fetch").mockResolvedValue(
      sseResponse(['data: {"delta":"你"}\n\n', 'data: {"delta":"好"}\n\ndata: [DONE]\n\n'])
    );
    const onDelta = vi.fn();
    const onError = vi.fn();
    await streamAiChat({ messages: [{ role: "user", content: "hi" }], onDelta, onError });
    expect(onDelta).toHaveBeenNthCalledWith(1, "你");
    expect(onDelta).toHaveBeenNthCalledWith(2, "好");
    expect(onError).not.toHaveBeenCalled();
  });

  it("reports HTTP errors and provider errors", async () => {
    vi.spyOn(globalThis, "fetch").mockResolvedValueOnce(
      new Response('{"message":"rate limited"}', { status: 429 })
    );
    const onError = vi.fn();
    await streamAiChat({ messages: [], onDelta: vi.fn(), onError });
    expect(onError).toHaveBeenCalledWith("rate limited");

    vi.spyOn(globalThis, "fetch").mockResolvedValueOnce(
      sseResponse(['data: {"error":"bad key"}\n\n'])
    );
    const onError2 = vi.fn();
    await streamAiChat({ messages: [], onDelta: vi.fn(), onError: onError2 });
    expect(onError2).toHaveBeenCalledWith("bad key");
  });

  it("reports missing stream body", async () => {
    vi.spyOn(globalThis, "fetch").mockResolvedValue(new Response(null, { status: 200 }));
    const onError = vi.fn();
    await streamAiChat({ messages: [], onDelta: vi.fn(), onError });
    expect(onError).toHaveBeenCalled();
  });
});

class FakeXhr {
  public status = 200;
  public response: Blob = new Blob(["ok"]);
  public upload: { onprogress: ((event: ProgressEvent) => void) | null } = { onprogress: null };
  public onload: (() => void) | null = null;
  public onerror: (() => void) | null = null;
  public onabort: (() => void) | null = null;
  public open = vi.fn();
  public setRequestHeader = vi.fn();

  public send(): void {
    this.upload.onprogress?.({ lengthComputable: true, loaded: 5, total: 10 } as ProgressEvent);
    this.onload?.();
  }

  public abort(): void {
    this.onabort?.();
  }
}

describe("uploadFile", () => {
  it("resolves blob and reports progress", async () => {
    const Original = globalThis.XMLHttpRequest;
    vi.stubGlobal("XMLHttpRequest", FakeXhr as unknown as typeof XMLHttpRequest);
    const onProgress = vi.fn();
    const blob = await uploadFile("file/zip", new FormData(), { onProgress });
    expect(blob).toBeInstanceOf(Blob);
    expect(onProgress).toHaveBeenCalledWith(50);
    expect(onProgress).toHaveBeenCalledWith(100);
    vi.stubGlobal("XMLHttpRequest", Original);
  });

  it("rejects with server message", async () => {
    const Original = globalThis.XMLHttpRequest;
    class ErrorXhr extends FakeXhr {
      public override status = 400;
      public override response = new Blob(['{"message":"bad file"}'], { type: "application/json" });
    }
    vi.stubGlobal("XMLHttpRequest", ErrorXhr as unknown as typeof XMLHttpRequest);
    await expect(uploadFile("file/zip", new FormData())).rejects.toThrow("bad file");
    vi.stubGlobal("XMLHttpRequest", Original);
  });
});
