import { BASE_URL } from "../config/APIURL";
import { translate } from "../i18n/I18nContext";
import { getAccessToken } from "./authStorage";
import {
  HttpClient,
  HttpContext,
  HttpContextToken,
  HttpErrorResponse,
  HttpEvent,
  HttpEventType,
  HttpHandler,
  HttpInterceptor,
  HttpRequest,
} from "@ngify/http";
import {
  Observable,
  debounceTime,
  timeout,
  catchError,
  tap,
  finalize,
  ObservableInput,
  TimeoutError,
} from "rxjs";
import { message } from "antd";

// 修改人：fgz
// 修改时间：2026-12-05 17:51
// 修改内容：拦截器参数由 any 改为 HttpRequest/HttpHandler 真实类型；
//           同时把 clone 选项里的 Headers 修正为 headers，原来大写 H 不生效，上传请求实际没带 AccessToken。
// 修改人：fgz
// 修改时间：2026-12-08 13:30
// 修改内容：超时、网络故障与 404 提示改用 i18n 文案。
const authInterceptor: HttpInterceptor = {
  intercept(
    request: HttpRequest<unknown>,
    next: HttpHandler
  ): Observable<HttpEvent<unknown>> {
    request = request.clone({
      url: BASE_URL + request.url,
      headers: request.headers.set("AccessToken", getAccessToken()),
    });
    let requestResult: Observable<HttpEvent<unknown>> = next.handle(request).pipe(
      debounceTime(1 * 1000), //节流
      timeout(600 * 1000), //超时时间
      catchError(error) //统一错误处理
    );
    if (request.context.get(IS_LOADING) === true) {
      //是否加载中
      requestResult = requestResult.pipe(
        tap(loding),
        finalize(finaliy) //最后肯定会走的一个函数
      );
    }
    if (request.context.get(IS_MESSAGE) === true) {
      //是否成功提示
      requestResult = requestResult.pipe(tap(response)); //响应拦截
    }
    return requestResult;
  },
};

export const http = new HttpClient([authInterceptor]);

const loding = (): void => { };
//响应处理
// 修改人：fgz 修改时间：2026-12-05 16:25 修改内容：移除空的 if 代码块，避免 ESLint no-empty 报错。
const response = (result: HttpEvent<unknown>): void => {
  if (result.type === HttpEventType.Response) {
    // 响应拦截目前不需要额外处理，保留函数以维持 tap 管道结构。
  }
};
//错误处理
const error = (
  errorInfo: HttpErrorResponse,
  _caught: Observable<HttpEvent<unknown>>
): ObservableInput<never> => {
  console.error("错误响应", errorInfo);
  let result: ResponseResult<unknown> | null = null;
  // 处理下载文件错误
  if (errorInfo?.error && errorInfo?.error instanceof Blob) {
    const reader = new FileReader();
    reader.onload = () => {
      if (errorInfo?.error.size > 0) {
        result = JSON.parse(reader.result as string) as ResponseResult<unknown>;
        if (result?.message) {
          message.error(result?.message);
        } else {
          message.error(errorInfo?.message);
        }
      } else {
        message.error(errorInfo?.message);
      }
    };
    reader.readAsText(errorInfo?.error);
  } else if (errorInfo instanceof TimeoutError) {
    message.error(translate("error.timeout"));
  } else if (errorInfo.status === 0) {
    message.error(translate("error.networkDown"));
  } else if (errorInfo.status === 404) {
    message.error(translate("error.apiPath"));
  } else {
    result = errorInfo.error as ResponseResult<unknown> | null;
    if (result?.message) {
      if (errorInfo.status === 401) {
        // timer(2 * 1000).subscribe(() => this.router.navigate(['/login']));
      }
      message.error(result?.message);
    } else {
      message.error(errorInfo?.message);
    }
  }
  throw result?.message ?? errorInfo.message;
};
//最后执行的函数
const finaliy = (): void => { };

const IS_LOADING = new HttpContextToken<boolean>(() => false);
const IS_MESSAGE = new HttpContextToken<boolean>(() => false);
export const isLoading = {
  context: new HttpContext().set(IS_LOADING, true),
};
export const isMessage = {
  context: new HttpContext().set(IS_MESSAGE, true),
};
export interface ResponseResult<Data> {
  state: number;
  message: string;
  total: number;
  data?: Data;
}
