import {
  createContext,
  useCallback,
  useContext,
  useEffect,
  useMemo,
  useState,
  type ReactNode,
} from "react";
import { login as loginRequest, LoginParams } from "../services/blog";
import { refreshSession, setUnauthorizedHandler } from "../services/api";
import { clearAuth, getStoredUser, saveAuth } from "../utils/authStorage";
import { BASE_URL } from "../config/APIURL";
import { AuthUser } from "../types/blog";

// 新增人：fgz
// 新增时间：2026-12-04 10:20
// 新增内容：全局登录态。登录成功后保存 token 与解析出的用户信息，退出或 token 失效时统一清理。

interface AuthContextValue {
  user: AuthUser | null;
  isAuthenticated: boolean;
  login: (params: LoginParams) => Promise<AuthUser | null>;
  logout: () => void;
}

const AuthContext = createContext<AuthContextValue | null>(null);

// 修改人：fgz 修改时间：2026-12-04 22:32
// 修改内容：令牌不再从 localStorage 读取；先用缓存的用户信息渲染，再通过 HttpOnly Cookie 恢复会话。
function resolveInitialUser(): AuthUser | null {
  return getStoredUser();
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<AuthUser | null>(resolveInitialUser);

  const logout = useCallback(() => {
    void fetch(`${BASE_URL}account/logout`, {
      method: "POST",
      credentials: "include",
    }).catch(() => undefined);
    clearAuth();
    setUser(null);
  }, []);

  useEffect(() => {
    // 请求层遇到 401 时同步清理页面上的登录态
    setUnauthorizedHandler(() => setUser(null));
    return () => setUnauthorizedHandler(null);
  }, []);

  useEffect(() => {
    if (!getStoredUser()) {
      return;
    }
    // 页面刷新后尝试用 Cookie 恢复会话，失败则清理本地用户信息
    void refreshSession().then((ok) => {
      if (!ok) {
        clearAuth();
        setUser(null);
      }
    });
  }, []);

  const login = useCallback(async (params: LoginParams): Promise<AuthUser | null> => {
    const tokens = await loginRequest(params);
    if (!tokens) {
      return null;
    }
    const nextUser = saveAuth(tokens);
    setUser(nextUser);
    return nextUser;
  }, []);

  const value = useMemo<AuthContextValue>(
    () => ({
      user,
      isAuthenticated: user !== null,
      login,
      logout,
    }),
    [user, login, logout]
  );

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth(): AuthContextValue {
  const value = useContext(AuthContext);
  if (!value) {
    throw new Error("useAuth must be used inside AuthProvider");
  }
  return value;
}
