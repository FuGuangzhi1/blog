import { BASE_URL } from "../config/APIURL";
import { translate } from "../i18n/I18nContext";
// 修改人：fgz
// 修改时间：2026-12-08 10:30
// 修改内容：补充 getLanguageTag 导入，修复 AI 助手/导读请求时抛 ReferenceError。
import { getLanguageTag } from "../utils/authStorage";

// 新增人：fgz
// 新增时间：2026-12-05 10:30
// 新增内容：博客前台 AI 流式请求。走后端 /api/ai/chat，逐段读取 SSE，
//           支持携带当前文章 ID 作为上下文。
// 修改人：fgz
// 修改时间：2026-12-08 13:30
// 修改内容：请求失败与浏览器不支持的提示改用 i18n 文案。
export interface AiMessage {
  role: "user" | "assistant";
  content: string;
}

export interface AiStreamOptions {
  messages: AiMessage[];
  articleId?: string;
  mode?: "chat" | "summary";
  onDelta: (delta: string) => void;
  onError: (message: string) => void;
  signal?: AbortSignal;
}

export async function streamAiChat(options: AiStreamOptions): Promise<void> {
  const response = await fetch(`${BASE_URL}ai/chat`, {
    method: "POST",
    headers: { "Content-Type": "application/json", language: getLanguageTag() },
    body: JSON.stringify({
      messages: options.messages,
      articleId: options.articleId,
      mode: options.mode ?? "chat",
    }),
    signal: options.signal,
  });

  if (!response.ok) {
    const text = await response.text().catch(() => "");
    let message = translate("ai.requestFailedStatus", undefined, { status: response.status });
    try {
      const parsed = JSON.parse(text) as { message?: string };
      if (parsed?.message) {
        message = parsed.message;
      }
    } catch {
      if (text) {
        message = text.slice(0, 300);
      }
    }
    options.onError(message);
    return;
  }

  const reader = response.body?.getReader();
  if (!reader) {
    options.onError(translate("ai.noStream"));
    return;
  }

  const decoder = new TextDecoder("utf-8");
  let buffer = "";
  // 修改人：fgz 修改时间：2026-12-05 16:25 修改内容：ESLint 禁止 while(true) 常量条件，改为等价的 for(;;)。
  for (;;) {
    const { done, value } = await reader.read();
    if (done) {
      break;
    }
    buffer += decoder.decode(value, { stream: true }).replace(/\r\n/g, "\n");
    let boundary = buffer.indexOf("\n\n");
    while (boundary >= 0) {
      const chunk = buffer.slice(0, boundary);
      buffer = buffer.slice(boundary + 2);
      if (!handleChunk(chunk, options)) {
        return;
      }
      boundary = buffer.indexOf("\n\n");
    }
  }
  if (buffer.trim()) {
    handleChunk(buffer, options);
  }
}

function handleChunk(chunk: string, options: AiStreamOptions): boolean {
  for (const rawLine of chunk.split("\n")) {
    const line = rawLine.trim();
    if (!line.startsWith("data:")) {
      continue;
    }
    const data = line.slice(5).trim();
    if (!data) {
      continue;
    }
    if (data === "[DONE]") {
      return false;
    }
    try {
      const parsed = JSON.parse(data) as { delta?: string; error?: string };
      if (parsed.error) {
        options.onError(parsed.error);
        return false;
      }
      if (parsed.delta) {
        options.onDelta(parsed.delta);
      }
    } catch {
      // 忽略无法解析的心跳/注释行
    }
  }
  return true;
}
