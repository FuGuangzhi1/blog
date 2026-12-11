import { Component, type ErrorInfo, type ReactNode } from "react";
import { Button, Result } from "antd";
import { translate } from "../../i18n/I18nContext";

// 新增人：fgz
// 新增时间：2026-12-10 17:36
// 新增内容：路由级错误边界，渲染异常或懒加载 chunk 失败时展示可恢复页面，避免整站白屏。
interface ErrorBoundaryProps {
  children: ReactNode;
}

interface ErrorBoundaryState {
  hasError: boolean;
}

export class ErrorBoundary extends Component<ErrorBoundaryProps, ErrorBoundaryState> {
  public state: ErrorBoundaryState = { hasError: false };

  public static getDerivedStateFromError(): ErrorBoundaryState {
    return { hasError: true };
  }

  public componentDidCatch(error: Error, info: ErrorInfo): void {
    console.error("未捕获的页面错误", error, info.componentStack);
  }

  private readonly reload = (): void => {
    window.location.reload();
  };

  public render(): ReactNode {
    if (!this.state.hasError) {
      return this.props.children;
    }

    return (
      <Result
        status="500"
        title={translate("error.boundaryTitle")}
        subTitle={translate("error.boundaryDesc")}
        extra={
          <Button type="primary" onClick={this.reload}>
            {translate("error.reload")}
          </Button>
        }
      />
    );
  }
}
