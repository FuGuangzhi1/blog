import {
  HttpEvent,
  HttpEventType,
  HttpResponse,
  HttpClient,
} from "@ngify/http";
import { Button, Card, Input, message, Modal, Progress } from "antd";
import { useState } from "react";
import { useNavigate } from "react-router-dom";
import {  finalize, tap } from "rxjs";
import { bolbUploadAsync } from "../../utils/file-helper";
import { http as httpClient } from "../../utils/httpClient";
import "./eggs.scss";
import { QRCodeCanvas } from "qrcode.react";
interface ButtonArray {
  event: () => void;
  buttonName: string;
}
// 修改人：fgz 修改时间：2026-12-04 11:12
// 修改内容：适配 qrcode.react 4（默认导出改为 QRCodeCanvas），并去掉 React 19 类型下已移除的全局 JSX.Element 注解。
export default function Eggs() {
  const navigate = useNavigate();
  let actionName: string | undefined = void window; //区分后端api请求
  let fileExtensionBefore: string | undefined = void window; //文件转化前后缀
  let fileExtensionAfter: string | undefined = void window; //文件转化后后缀
  const [isQRCodeModalOpen, setIsQRCodeModalOpen] = useState<boolean>(false); //二维码模态框
  const [percent, setPercent] = useState<number>(0); //进度条
  const [isHazy, setIsHazy] = useState<boolean>(false); //打开朦胧
  const qRCodeModalOpen = (): void => setIsQRCodeModalOpen(true); //二维码模态框开关
  const qRCodeModalClose = (): void => setIsQRCodeModalOpen(false);
  const [isQRCode, setIsQRCode] = useState<boolean>(false); //二维码显示隐藏
  const [qRCodeText, setQRCodeText] = useState<string>("hello"); //二维码文字
  const [qRCodeSize, setQRCodeSize] = useState<number>(200); //二维码文字
  const [qRCodeLogoSize, setQRCodeLogoSize] = useState<number>(18); //二维码文字
  const [qRCodeColor, setQRCodeColor] = useState<string>("#000000"); //二维码文字
  const [qRCodeImg, setQRCodeImg] = useState<string>(""); //二维码文字

  //单文件上传
  const fileUpload = (): void => {
    const fileInput = document.getElementById("fileInput") as HTMLInputElement;
    if (!(fileInput.files && fileInput.files[0])) return;
    const file = fileInput.files[0];
    const formData = new FormData();
    formData.append("file", file);
    // console.log(file.type)
    switch (actionName) {
      case "Ffmpeg/MP4ToGifResponseStream":
        if (file.type !== "video/mp4") {
          message.warning("文件格式必须为MP4");
          return;
        }
        break;
      default:
        break;
    }
    send(formData, file.name);
  };
  //多单文件上传
  const fileUploads = (): void => {
    const filesInput = document.getElementById(
      "filesInput"
    ) as HTMLInputElement;
    const files = filesInput.files;
    if (!files) return;
    send(files, files[0].name);
  };
  //发送请求
  const send = (data: FormData | FileList, fileName: string): void => {
    setIsHazy(true);
    const request$ = httpClient
      .post(actionName!, data, {
        responseType: "blob",
        reportProgress: true,
        observe: "events",
      })
      .pipe(
        tap((event: HttpEvent<Blob>) => {
          switch (event.type) {
            case HttpEventType.Sent:
              setPercent(0);
              break;
            case HttpEventType.UploadProgress:
              const { total, loaded } = event;
              if (total && total > 0) {
                const percent = +((loaded / total) * 100).toFixed(); // 计算进读条
                setPercent(percent);
              }
              break;
            case HttpEventType.Response:
              setPercent(100);
              break;
          }
        }),
        finalize(() => {
          setIsHazy(false);
        })
      );
    request$.subscribe(async (response: any) => {
      const result: HttpResponse<Blob> = response as HttpResponse<Blob>;
      if (
        result.body &&
        result.body.type !== "application/json" &&
        data &&
        data instanceof FormData
      ) {
        await bolbUploadAsync(
          result.body,
          fileName.replace(fileExtensionBefore!, fileExtensionAfter!) ??
            "default.txt"
        );
        message.success(`${fileName}文件转化成功`);
        const element = document.getElementById(
          "fileInput"
        ) as HTMLInputElement;
        element.value = "";
      }
    });
  };
  //mp4转gif
  const mP4ToGifResponseStream = (): void => {
    actionName = "Ffmpeg/MP4ToGifResponseStream";
    fileExtensionBefore = ".mp4";
    fileExtensionAfter = ".gif";
    document.getElementById("fileInput")?.click();
  };
  //PDF合并
  // const pDFMerge = (): void => {
  //     fileExtensionBefore = '.pdf'
  //     fileExtensionAfter = '.pdf'
  //     actionName = 'File/PDFMerge'
  //     document.getElementById('filesInput')?.click();
  // }
  //开发中
  const test = (): void => {
    message.info("亲开发中了");
  };
  //坤坤打地鼠页面跳转
  const toWhackAMole = (): void => {
    navigate("WhackAMole");
  };
  //测试
  const test1 = () => {
    const http1 = new HttpClient();
    http1
      .get("http://localhost:5177/api/test/testForm")
      .subscribe((data: any) => {});
  };
  //文字转文字
  const textToQRCode = () => {
    qRCodeModalOpen();
  };
  //创建二维码
  const createQRCode = () => {
    const [qRCodeTextDom, qRCodeSizeDom, qRCodeLogoSizeDom, qRCodeColorDom] = [
      document.querySelector("#qRCodeText") as HTMLInputElement,
      document.querySelector("#qRCodeSize") as HTMLInputElement,
      document.querySelector("#qRCodeLogoSize") as HTMLInputElement,
      document.querySelector("#qRCodeColor") as HTMLInputElement,
    ];

    setIsQRCode(true);
    qRCodeTextDom.value && setQRCodeText(qRCodeTextDom.value);
    qRCodeColorDom.value && setQRCodeColor(qRCodeColorDom.value);
    qRCodeSizeDom.value && setQRCodeSize(parseInt(qRCodeSizeDom.value));
    qRCodeLogoSizeDom.value &&
      setQRCodeLogoSize(parseInt(qRCodeLogoSizeDom.value));
  };
  const addQRCodeLogo = () => {
    const qRCodeLogoDom = document.querySelector(
      "#qRCodeLogo"
    ) as HTMLInputElement;
    qRCodeLogoDom.click();
  };
  const addLogoFile = () => {
    const qRCodeLogoDom = document.querySelector(
      "#qRCodeLogo"
    ) as HTMLInputElement;
    if (qRCodeLogoDom.files) {
      const img = qRCodeLogoDom.files[0];
      // 获取FileReader实例
      var reader = new FileReader();
      // 将文件加载进入
      reader.readAsDataURL(img);
      reader.onload = function (e) {
        // 转换完成输出该文件base64编码
        setQRCodeImg(this.result as string);
      };
    }
  };
  const uploadQRCode = () => {
    const canvasImg = document.getElementById("qrCode") as HTMLCanvasElement; // 获取canvas类型的二维码
    if (!canvasImg) return;
    const img = new Image();
    img.src = canvasImg.toDataURL("image/png"); // 将canvas对象转换为图片的data url
    let a = document.createElement("a");
    a.download = "二维码"; // 设置下载的文件名，默认是'下载'
    a.href = img.src;
    document.body.appendChild(a);
    a.click();
    a.remove(); // 下载之后把创建的元素删除
  };

  //小工具按钮
  const toolButtonArray: Array<ButtonArray> = [
    {
      event: mP4ToGifResponseStream,
      buttonName: "Mp4转Gif",
    },
    {
      event: test,
      buttonName: "PDF合并",
    },
    {
      event: test,
      buttonName: "PDF转Execl",
    },
    {
      event: test,
      buttonName: "PDF转Word",
    },
    {
      event: test,
      buttonName: "Word转PDF",
    },
    {
      event: test,
      buttonName: "Word转Execl",
    },
    {
      event: test,
      buttonName: "Execl转PDF",
    },
    {
      event: test,
      buttonName: "Execl转Word",
    },
    {
      event: textToQRCode,
      buttonName: "二维码生成",
    },
    {
      event: test,
      buttonName: "发邮件",
    },
    {
      event: test1,
      buttonName: "测试",
    },
  ];
  //坤坤
  const IKUNButtonArray: Array<ButtonArray> = [
    {
      event: test,
      buttonName: "真爱粉答题",
    },
    {
      event: test,
      buttonName: "坤坤跑酷",
    },
    {
      event: toWhackAMole,
      buttonName: "坤坤打地鼠",
    },
  ];

  return (
    <div id="eggs">
      <div
        style={{
          width: "100%",
          height: "100%",
          backgroundColor: "gray",
          zIndex: "2",
          position: "fixed",
          top: "0",
          opacity: 0.5,
          display: isHazy ? "block" : "none",
        }}
      >
        <Progress
          style={{
            opacity: "1 !important",
            position: "absolute",
            top: "50% ",
            left: "50%",
            transition: 'transform("-50%","-50%")',
          }}
          // type="circle"
          percent={percent}
          format={(percent) => `${percent} %`}
        />
      </div>
      <Modal
        title="文字转二维码"
        open={isQRCodeModalOpen}
        onOk={createQRCode}
        onCancel={qRCodeModalClose}
        cancelText={"关闭"}
        okText={"生成二维码"}
      >
        二维码文字： <Input type="text" id="qRCodeText" />
        二维码大小： <Input type="text" id="qRCodeSize" />
        二维码商标大小： <Input type="text" id="qRCodeLogoSize" />
        二维码颜色：
        <Input
          placeholder="十六进制或者颜色英文"
          type="text"
          id="qRCodeColor"
        />
        <input type="file" onChange={addLogoFile} hidden id="qRCodeLogo" />
        <p></p>
        {isQRCode ? (
          <QRCodeCanvas
            id="qrCode"
            value={qRCodeText as string}
            size={qRCodeSize} // 二维码的大小
            fgColor={qRCodeColor} // 二维码的颜色
            style={{ margin: "auto" }}
            imageSettings={{
              src: qRCodeImg,
              height: qRCodeLogoSize,
              width: qRCodeLogoSize,
              excavate: true, // 中间图片所在的位置是否镂空
            }}
          />
        ) : null}
        <Button onClick={addQRCodeLogo}>添加Logo</Button>{" "}
        <Button onClick={uploadQRCode}>图片下载</Button>
      </Modal>
      <Card title="小工具">
        {toolButtonArray.map((toolButton, index) => (
          <Button
            key={index}
            style={{ margin: "12px" }}
            onClick={toolButton.event}
          >
            {toolButton.buttonName}
          </Button>
        ))}
        <input
          id="fileInput"
          name="file"
          onChange={fileUpload}
          type="file"
          style={{ visibility: "hidden", width: 0, height: 0 }}
        />
        <input
          id="filesInput"
          multiple
          onChange={fileUploads}
          type="file"
          style={{ visibility: "hidden", width: 0, height: 0 }}
        />
      </Card>
      <Card title="IKUN">
        {IKUNButtonArray.map((iKUNButton, index) => (
          <Button
            key={index}
            style={{ margin: "12px" }}
            onClick={iKUNButton.event}
          >
            {iKUNButton.buttonName}
          </Button>
        ))}
      </Card>
    </div>
  );
}
