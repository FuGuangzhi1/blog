import { useCallback, useEffect, useRef, useState } from "react";
import { Link, useNavigate, useSearchParams } from "react-router-dom";
import { Button, Checkbox, Form, Input, Spin, message } from "antd";
import {
  CheckCircleFilled,
  LockOutlined,
  MoonOutlined,
  SafetyOutlined,
  SunOutlined,
  UserOutlined,
} from "@ant-design/icons";
import { Brand } from "../../layout/Brand";
import { useAuth } from "../../auth/AuthContext";
import { useI18n, type Lang } from "../../i18n/I18nContext";
import { useTheme } from "../../theme/ThemeContext";
import { getCaptchaImage } from "../../services/api";
import { getRememberedAccount, setRememberedAccount } from "../../utils/authStorage";
import "./login.scss";

// 新增人：fgz
// 新增时间：2026-12-04 10:21
// 新增内容：登录页。账号密码 + 图形验证码，验证码每次从后端实时获取；
//           只支持“记住账号”，密码不落盘。登录成功回到来源页面或首页。
// 修改人：fgz
// 修改时间：2026-12-04 12:26
// 修改内容：登录页改为左右分栏：左侧品牌与特性介绍，右侧登录表单；
//           右上角补充主题与语言快捷切换。

interface LoginFormValues {
  account: string;
  password: string;
  captcha: string;
  remember: boolean;
}

const LANGUAGE_ORDER: Lang[] = ["zh", "en", "de", "ja"];
const LANGUAGE_LABELS: Record<Lang, string> = { zh: "中文", en: "English", de: "Deutsch", ja: "日本語" };

function nextLanguage(lang: Lang): Lang {
  return LANGUAGE_ORDER[(LANGUAGE_ORDER.indexOf(lang) + 1) % LANGUAGE_ORDER.length];
}

function nextLanguageLabel(lang: Lang): string {
  return LANGUAGE_LABELS[nextLanguage(lang)];
}

export default function Login() {
  const { t, lang, setLang } = useI18n();
  const { login } = useAuth();
  const { resolvedMode, setMode } = useTheme();
  const navigate = useNavigate();
  const [searchParams] = useSearchParams();
  const rememberedAccount = getRememberedAccount();
  const [form] = Form.useForm<LoginFormValues>();
  const [submitting, setSubmitting] = useState(false);
  const [captchaUrl, setCaptchaUrl] = useState("");
  const [captchaKey, setCaptchaKey] = useState("");
  const [captchaLoading, setCaptchaLoading] = useState(false);
  const captchaUrlRef = useRef("");

  const refreshCaptcha = useCallback(async (): Promise<void> => {
    setCaptchaLoading(true);
    try {
      const result = await getCaptchaImage();
      if (captchaUrlRef.current) {
        URL.revokeObjectURL(captchaUrlRef.current);
      }
      captchaUrlRef.current = result.imageUrl;
      setCaptchaUrl(result.imageUrl);
      setCaptchaKey(result.codeKey);
    } catch {
      setCaptchaUrl("");
      setCaptchaKey("");
      message.error(t("auth.captchaError"));
    } finally {
      setCaptchaLoading(false);
    }
  }, [t]);

  useEffect(() => {
    void refreshCaptcha();
    return () => {
      if (captchaUrlRef.current) {
        URL.revokeObjectURL(captchaUrlRef.current);
      }
    };
  }, [refreshCaptcha]);

  // 修改人：fgz
  // 修改时间：2026-12-08 10:30
  // 修改内容：redirect 只接受以单个 "/" 开头的站内路径，拒绝 "//evil.com" 这类协议相对地址，
  //           避免登录成功后被重定向到外部站点。
  const redirectPath = (() => {
    const redirect = searchParams.get("redirect") ?? "";
    const isInternalPath =
      redirect.startsWith("/") && !redirect.startsWith("//") && !redirect.startsWith("/\\");
    return isInternalPath && !redirect.startsWith("/login") ? redirect : "/main";
  })();

  const onFinish = async (values: LoginFormValues): Promise<void> => {
    if (!captchaKey) {
      message.warning(t("auth.captchaError"));
      void refreshCaptcha();
      return;
    }
    setSubmitting(true);
    try {
      const user = await login({
        emailOrAccount: values.account.trim(),
        password: values.password,
        verificationCode: values.captcha.trim(),
        verificationCodeKey: captchaKey,
      });
      if (values.remember) {
        setRememberedAccount(values.account.trim());
      } else {
        setRememberedAccount("");
      }
      // 修改人：fgz
      // 修改时间：2026-12-08 13:30
      // 修改内容：登录成功提示带用户名时改用 i18n 占位符，避免硬编码中文逗号。
      message.success(
        user?.nickName
          ? t("auth.successWithUser", undefined, { name: user.nickName })
          : t("auth.success")
      );
      navigate(redirectPath, { replace: true });
    } catch (error) {
      message.error(error instanceof Error ? error.message : t("blog.loadError"));
      form.setFieldValue("captcha", "");
      void refreshCaptcha();
    } finally {
      setSubmitting(false);
    }
  };

  const features = [t("login.feature1"), t("login.feature2"), t("login.feature3")];

  return (
    <div className="login-page">
      <div className="login-top-actions">
        <Button
          type="text"
          icon={resolvedMode === "dark" ? <MoonOutlined /> : <SunOutlined />}
          onClick={() => setMode(resolvedMode === "dark" ? "light" : "dark")}
          aria-label={t("theme.button")}
        />
        <Button type="text" onClick={() => setLang(nextLanguage(lang))}>
          {nextLanguageLabel(lang)}
        </Button>
      </div>

      <div className="login-shell">
        <aside className="login-brand-panel">
          <div className="login-brand-top">
            <Brand />
          </div>

          <div className="login-brand-copy">
            <span className="login-kicker">WELCOME BACK</span>
            <h1>{t("login.brandTitle")}</h1>
            <p>{t("login.brandSubtitle")}</p>
            <ul className="login-features">
              {features.map((feature) => (
                <li key={feature}>
                  <CheckCircleFilled />
                  {feature}
                </li>
              ))}
            </ul>
          </div>

          <div className="login-brand-art" aria-hidden="true">
            <span className="login-orbit login-orbit-a" />
            <span className="login-orbit login-orbit-b" />
            <div className="login-art-card">
              <span className="login-art-dot" />
              <div>
                <strong>Blog.Fu v2.0</strong>
                <small>React 19 · Ant Design 6</small>
              </div>
            </div>
          </div>

          <div className="login-brand-foot">© {new Date().getFullYear()} Blog.Fu · Fu GuangZhi</div>
        </aside>

        <section className="login-form-panel">
          <div className="login-card">
            <div className="login-mobile-brand">
              <Brand />
            </div>
            <div className="login-head">
              <h2>{t("auth.loginTitle")}</h2>
              <p>{t("auth.loginSubtitle")}</p>
            </div>

            <Form<LoginFormValues>
              form={form}
              layout="vertical"
              size="large"
              initialValues={{ account: rememberedAccount, remember: Boolean(rememberedAccount) }}
              onFinish={(values) => void onFinish(values)}
            >
              <Form.Item
                name="account"
                label={t("auth.account")}
                rules={[{ required: true, message: t("auth.accountRequired") }]}
              >
                <Input
                  prefix={<UserOutlined />}
                  placeholder={t("auth.accountPlaceholder")}
                  autoComplete="username"
                />
              </Form.Item>

              <Form.Item
                name="password"
                label={t("auth.password")}
                rules={[{ required: true, message: t("auth.passwordRequired") }]}
              >
                <Input.Password
                  prefix={<LockOutlined />}
                  placeholder={t("auth.passwordPlaceholder")}
                  autoComplete="current-password"
                />
              </Form.Item>

              <Form.Item label={t("auth.captcha")} required>
                <div className="login-captcha-row">
                  <Form.Item
                    name="captcha"
                    noStyle
                    rules={[{ required: true, message: t("auth.captchaRequired") }]}
                  >
                    <Input
                      prefix={<SafetyOutlined />}
                      placeholder={t("auth.captchaPlaceholder")}
                      autoComplete="off"
                    />
                  </Form.Item>
                  <button
                    type="button"
                    className="login-captcha-img"
                    title={t("auth.captchaRefresh")}
                    onClick={() => void refreshCaptcha()}
                  >
                    {captchaLoading ? (
                      <Spin size="small" />
                    ) : captchaUrl ? (
                      <img src={captchaUrl} alt={t("auth.captcha")} />
                    ) : (
                      <span>{t("auth.captchaError")}</span>
                    )}
                  </button>
                </div>
              </Form.Item>

              <Form.Item className="login-remember">
                <Form.Item name="remember" valuePropName="checked" noStyle>
                  <Checkbox>{t("auth.remember")}</Checkbox>
                </Form.Item>
                <Link className="login-forgot" to="/forgot-password">
                  {t("auth.forgotPassword")}
                </Link>
              </Form.Item>

              <Button type="primary" htmlType="submit" block loading={submitting} className="login-submit">
                {t("auth.submit")}
              </Button>
            </Form>

            <div className="login-foot">
              <Link to="/main">{t("auth.backHome")}</Link>
            </div>
          </div>
        </section>
      </div>
    </div>
  );
}
