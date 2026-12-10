import { useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import { Button, Form, Input, message, Steps } from "antd";
import { LockOutlined, MailOutlined, SafetyOutlined } from "@ant-design/icons";
import { useI18n } from "../../i18n/I18nContext";
import { apiRequest } from "../../services/api";
import "./forgotPassword.scss";

// 新增人：fgz
// 新增时间：2026-12-07 17:25
// 新增内容：博客前台账号找回页。先发送邮箱验证码，再提交验证码和新密码。
interface EmailForm {
  email: string;
}

interface ResetForm {
  code: string;
  password: string;
  confirm: string;
}

export default function ForgotPassword() {
  const { t } = useI18n();
  const navigate = useNavigate();
  const [email, setEmail] = useState("");
  const [step, setStep] = useState(0);
  const [sending, setSending] = useState(false);
  const [submitting, setSubmitting] = useState(false);
  const [emailForm] = Form.useForm<EmailForm>();
  const [resetForm] = Form.useForm<ResetForm>();

  const sendCode = async (): Promise<void> => {
    // 修改人：fgz
    // 修改时间：2026-12-10 17:35
    // 修改内容：validateFields 校验失败会 reject，先捕获并直接返回，避免未处理的 Promise rejection。
    let value: EmailForm;
    try {
      value = await emailForm.validateFields();
    } catch {
      return;
    }
    setSending(true);
    try {
      await apiRequest(`account/sendPasswordResetCode?email=${encodeURIComponent(value.email.trim())}`, {
        method: "POST",
      });
      setEmail(value.email.trim());
      setStep(1);
      message.success(t("forgot.codeSent"));
    } catch (error) {
      message.error(error instanceof Error ? error.message : t("forgot.sendFailed"));
    } finally {
      setSending(false);
    }
  };

  const resetPassword = async (): Promise<void> => {
    // 修改人：fgz
    // 修改时间：2026-12-10 17:35
    // 修改内容：同上，校验失败时静默返回，由表单展示字段错误。
    let value: ResetForm;
    try {
      value = await resetForm.validateFields();
    } catch {
      return;
    }
    if (value.password !== value.confirm) {
      message.warning(t("forgot.passwordMismatch"));
      return;
    }
    setSubmitting(true);
    try {
      await apiRequest("account/resetPassword", {
        method: "POST",
        body: JSON.stringify({
          email,
          code: value.code.trim(),
          newPassword: value.password,
        }),
      });
      message.success(t("forgot.resetSuccess"));
      navigate("/login", { replace: true });
    } catch (error) {
      message.error(error instanceof Error ? error.message : t("forgot.resetFailed"));
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div className="forgot-page">
      <div className="forgot-card">
        <div className="forgot-head">
          <span className="forgot-kicker">BLOG.FU</span>
          <h1>{t("forgot.title")}</h1>
          <p>{t("forgot.subtitle")}</p>
        </div>
        <Steps
          size="small"
          current={step}
          items={[{ title: t("forgot.stepEmail") }, { title: t("forgot.stepReset") }]}
        />
        {step === 0 ? (
          <Form form={emailForm} layout="vertical" onFinish={() => void sendCode()}>
            <Form.Item
              name="email"
              label={t("forgot.email")}
              rules={[
                { required: true, message: t("forgot.emailRequired") },
                { type: "email", message: t("forgot.emailInvalid") },
              ]}
            >
              <Input prefix={<MailOutlined />} placeholder="you@example.com" autoComplete="email" />
            </Form.Item>
            <Button type="primary" htmlType="submit" block loading={sending}>
              {t("forgot.sendCode")}
            </Button>
          </Form>
        ) : (
          <Form form={resetForm} layout="vertical" onFinish={() => void resetPassword()}>
            <p className="forgot-email">{email}</p>
            <Form.Item
              name="code"
              label={t("forgot.code")}
              rules={[{ required: true, message: t("forgot.codeRequired") }]}
            >
              <Input prefix={<SafetyOutlined />} maxLength={6} autoComplete="one-time-code" />
            </Form.Item>
            <Form.Item
              name="password"
              label={t("forgot.newPassword")}
              rules={[
                { required: true, message: t("forgot.passwordRequired") },
                { min: 8, message: t("forgot.passwordMin") },
              ]}
            >
              <Input.Password prefix={<LockOutlined />} autoComplete="new-password" />
            </Form.Item>
            <Form.Item
              name="confirm"
              label={t("forgot.confirmPassword")}
              dependencies={["password"]}
              rules={[{ required: true, message: t("forgot.confirmRequired") }]}
            >
              <Input.Password prefix={<LockOutlined />} autoComplete="new-password" />
            </Form.Item>
            <Button type="primary" htmlType="submit" block loading={submitting}>
              {t("forgot.submit")}
            </Button>
            <Button type="link" block onClick={() => setStep(0)}>
              {t("forgot.changeEmail")}
            </Button>
          </Form>
        )}
        <div className="forgot-foot">
          <Link to="/login">{t("forgot.backLogin")}</Link>
        </div>
      </div>
    </div>
  );
}
