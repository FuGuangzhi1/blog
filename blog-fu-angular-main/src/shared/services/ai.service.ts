import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';
import { ResponseResult } from '../uilts/entities';
import { getAuthToken } from '../uilts/auth';
import { I18nService } from '../i18n/i18n.service';
import { isErrorSilent } from '../uilts/httpContextToken';

// 新增人：fgz
// 新增时间：2026-12-05 09:40
// 新增内容：后台 AI 设置与流式对话服务。设置走动态 API，对话走 SSE fetch，
//           这样后台助手可以逐字输出，而不是等整段回答完成。
export interface AiSettingView {
  configured: boolean;
  provider: string;
  baseUrl: string;
  model: string;
  apiKeyMasked: string;
  hasKey: boolean;
  temperature: number;
  maxTokens: number;
  systemPrompt: string;
  isEnabled: boolean;
  updateTime?: string;
}

export interface AiSettingInput {
  provider: string;
  baseUrl: string;
  model: string;
  apiKey?: string;
  clearApiKey: boolean;
  temperature: number;
  maxTokens: number;
  systemPrompt: string;
  isEnabled: boolean;
}

export interface AiChatMessage {
  role: 'user' | 'assistant';
  content: string;
}

export interface AiStreamOptions {
  messages: AiChatMessage[];
  admin?: boolean;
  articleId?: string;
  mode?: 'chat' | 'summary';
  onDelta: (delta: string) => void;
  onError: (message: string) => void;
  signal?: AbortSignal;
}

@Injectable({ providedIn: 'root' })
export class AiService {
  private readonly http = inject(HttpClient);
  // 新增人：fgz 新增时间：2026-12-08 13:30 新增内容：流式对话失败提示接入 i18n。
  private readonly i18n = inject(I18nService);

  // 修改人：fgz
  // 修改时间：2026-12-08 10:30
  // 修改内容：AI 设置页用页面内 nz-alert 展示错误，这里改用 isErrorSilent，
  //           避免拦截器 toast 与页面提示同一次失败出现两条。
  public getSetting(): Observable<ResponseResult<AiSettingView>> {
    return this.http.get<ResponseResult<AiSettingView>>('aiSetting/getSetting', { ...isErrorSilent });
  }

  // 修改人：fgz
  // 修改时间：2026-12-08 10:30
  // 修改内容：同 getSetting，错误由页面内 nz-alert 展示，不再叠加拦截器 toast。
  public saveSetting(input: AiSettingInput): Observable<ResponseResult<boolean>> {
    return this.http.post<ResponseResult<boolean>>('aiSetting/saveSetting', input, { ...isErrorSilent });
  }

  // 修改人：fgz
  // 修改时间：2026-12-08 10:30
  // 修改内容：同 getSetting，连接测试失败由页面内 nz-alert 展示，不再叠加拦截器 toast。
  public testConnection(): Observable<ResponseResult<{ latencyMs: number; reply: string }>> {
    return this.http.post<ResponseResult<{ latencyMs: number; reply: string }>>(
      'aiSetting/testConnection',
      {},
      { ...isErrorSilent }
    );
  }

  /**
   * 流式对话。逐段回调 onDelta，结束时正常返回；出错走 onError 或抛出。
   */
  public async streamChat(options: AiStreamOptions): Promise<void> {
    const endpoint = options.admin ? 'ai/admin/chat' : 'ai/chat';
    const headers: Record<string, string> = { 'Content-Type': 'application/json' };
    const token = getAuthToken();
    if (token) {
      headers['AccessToken'] = token;
    }

    const response = await fetch(environment.baseURL + endpoint, {
      method: 'POST',
      headers,
      credentials: 'include',
      body: JSON.stringify({
        messages: options.messages,
        articleId: options.articleId,
        mode: options.mode ?? 'chat',
      }),
      signal: options.signal,
    });

    if (!response.ok) {
      const text = await response.text().catch(() => '');
      let message = this.i18n.t('aiAssistant.statusFailed').replace('{0}', String(response.status));
      try {
        const parsed = JSON.parse(text) as { message?: string };
        if (parsed?.message) message = parsed.message;
      } catch {
        if (text) message = text.slice(0, 300);
      }
      options.onError(message);
      return;
    }

    const reader = response.body?.getReader();
    if (!reader) {
      options.onError(this.i18n.t('aiAssistant.streamUnsupported'));
      return;
    }

    const decoder = new TextDecoder('utf-8');
    let buffer = '';
    while (true) {
      const { done, value } = await reader.read();
      if (done) break;
      buffer += decoder.decode(value, { stream: true }).replace(/\r\n/g, '\n');
      let boundary = buffer.indexOf('\n\n');
      while (boundary >= 0) {
        const chunk = buffer.slice(0, boundary);
        buffer = buffer.slice(boundary + 2);
        if (!this.handleChunk(chunk, options)) {
          return;
        }
        boundary = buffer.indexOf('\n\n');
      }
    }
    if (buffer.trim()) {
      this.handleChunk(buffer, options);
    }
  }

  private handleChunk(chunk: string, options: AiStreamOptions): boolean {
    for (const rawLine of chunk.split('\n')) {
      const line = rawLine.trim();
      if (!line.startsWith('data:')) continue;
      const data = line.slice(5).trim();
      if (!data) continue;
      if (data === '[DONE]') return false;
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
}
