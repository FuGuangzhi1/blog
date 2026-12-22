// 新增人：fgz
// 新增时间：2026-12-22 09:40
// 新增内容：E2E 端口重写辅助函数。只允许改写 localhost/127.0.0.1 上指定端口，
//           其他主机或端口原样返回，避免把任意 URL 转发到非预期目标。
const LOCAL_HOSTS = new Set(["localhost", "127.0.0.1"]);

export function rewriteLocalPort(rawUrl: string, sourcePort: string, targetPort: string): string {
  let parsed: URL;
  try {
    parsed = new URL(rawUrl);
  } catch {
    return rawUrl;
  }
  if (!LOCAL_HOSTS.has(parsed.hostname) || parsed.port !== sourcePort) {
    return rawUrl;
  }
  parsed.port = targetPort;
  return parsed.toString();
}
