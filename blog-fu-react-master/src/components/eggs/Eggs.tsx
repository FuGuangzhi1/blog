import { HttpEvent, HttpEventType, HttpResponse } from "@ngify/http";
import { Button, Input, message, Modal, Progress, Tag } from "antd";
import { useRef, useState, type ChangeEvent, type ReactNode } from "react";
import { useNavigate } from "react-router-dom";
import { finalize, tap } from "rxjs";
import {
  CompressOutlined,
  FileExcelOutlined,
  FileImageOutlined,
  FilePdfOutlined,
  FileWordOutlined,
  HighlightOutlined,
  MergeCellsOutlined,
  PictureOutlined,
  QrcodeOutlined,
  SmileOutlined,
  ThunderboltOutlined,
  VideoCameraOutlined,
} from "@ant-design/icons";
import { QRCodeCanvas } from "qrcode.react";
import { bolbUploadAsync } from "../../utils/file-helper";
import { http as httpClient } from "../../utils/httpClient";
import { OPEN_SOURCE_URL } from "../../config/siteLinks";
import "./eggs.scss";

// 新增人：fgz
// 新增时间：2026-12-05 10:50
// 新增内容：重做博客小工具页。把后端已有的文件转换能力接入统一卡片式界面，
//           并补齐 PDF 合并、PDF→Word、Excel→Word；移除“开发中”占位按钮。

interface ToolDef {
  id: string;
  title: string;
  desc: string;
  icon: ReactNode;
  accept?: string;
  multiple?: boolean;
  endpoint?: string;
  field?: "file" | "files";
  output?: string;
  fixedName?: string;
  extra?: Record<string, string>;
  tag?: string;
  kind?: "upload" | "qr" | "mole";
}

interface ToolSection {
  title: string;
  hint: string;
  tools: ToolDef[];
}

const SECTIONS: ToolSection[] = [
  {
    title: "文档转换",
    hint: "PDF / Excel / Word 互转与合并，单个文件不超过 20MB",
    tools: [
      {
        id: "mergePdf",
        title: "PDF 合并",
        desc: "多个 PDF 按选择顺序合并为一个文件",
        icon: <MergeCellsOutlined />,
        accept: ".pdf",
        multiple: true,
        endpoint: "File/MergePdf",
        field: "files",
        output: "pdf",
        fixedName: "合并文件.pdf",
        tag: "多文件",
      },
      {
        id: "pdfToWord",
        title: "PDF 转 Word",
        desc: "把 PDF 内容提取为可编辑的 Word 文档",
        icon: <FileWordOutlined />,
        accept: ".pdf",
        endpoint: "File/PdfToWord",
        output: "docx",
      },
      {
        id: "pdfToExcel",
        title: "PDF 转 Excel",
        desc: "提取 PDF 表格与文本到 XLSX",
        icon: <FileExcelOutlined />,
        accept: ".pdf",
        endpoint: "File/PDFToExcel",
        output: "xlsx",
      },
      {
        id: "excelToPdf",
        title: "Excel 转 PDF",
        desc: "把工作簿导出为便于分享的 PDF",
        icon: <FilePdfOutlined />,
        accept: ".xls,.xlsx",
        endpoint: "File/ExcelToPDF",
        output: "pdf",
      },
      {
        id: "excelToWord",
        title: "Excel 转 Word",
        desc: "把表格内容转换为 Word 文档",
        icon: <FileWordOutlined />,
        accept: ".xls,.xlsx",
        endpoint: "File/ExcelToWord",
        output: "docx",
      },
    ],
  },
  {
    title: "图片处理",
    hint: "处理后的文件直接下载，不在服务器保存",
    tools: [
      {
        id: "compress",
        title: "图片压缩",
        desc: "体积更小，画质仍然在线",
        icon: <CompressOutlined />,
        accept: ".png,.jpg,.jpeg",
        endpoint: "File/CompressImage",
        output: "jpg",
        extra: { quality: "72" },
      },
      {
        id: "watermark",
        title: "图片加水印",
        desc: "给图片加上文字水印",
        icon: <HighlightOutlined />,
        accept: ".png,.jpg,.jpeg",
        endpoint: "File/AddImgWatermark",
        output: "jpg",
        extra: { watermarkText: "Blog.Fu", x: "10", y: "10" },
      },
      {
        id: "icon",
        title: "图片转 ICO",
        desc: "生成 64×64 的站点图标",
        icon: <PictureOutlined />,
        accept: ".png,.jpg,.jpeg",
        endpoint: "File/ConvertToIcon",
        output: "ico",
      },
    ],
  },
  {
    title: "媒体与趣味",
    hint: "GIF 转换需要管理员身份；其余工具对访客开放",
    tools: [
      {
        id: "mp4ToGif",
        title: "MP4 转 GIF",
        desc: "截取前 8 秒生成动图，最大 18MB",
        icon: <VideoCameraOutlined />,
        accept: ".mp4",
        endpoint: "Ffmpeg/MP4ToGifResponseStream",
        output: "gif",
        tag: "管理员",
      },
      {
        id: "qr",
        title: "二维码生成",
        desc: "文字、链接转二维码，可加 Logo",
        icon: <QrcodeOutlined />,
        kind: "qr",
      },
      {
        id: "mole",
        title: "坤坤打地鼠",
        desc: "写代码累了，来放松一下",
        icon: <SmileOutlined />,
        kind: "mole",
        tag: "小游戏",
      },
    ],
  },
];

function outputName(file: File, output: string): string {
  const index = file.name.lastIndexOf(".");
  const base = index > 0 ? file.name.slice(0, index) : file.name;
  return `${base}.${output}`;
}

export default function Eggs() {
  const navigate = useNavigate();
  const fileInputRef = useRef<HTMLInputElement>(null);
  const qrContainerRef = useRef<HTMLDivElement>(null);
  const logoInputRef = useRef<HTMLInputElement>(null);
  const [activeTool, setActiveTool] = useState<ToolDef | null>(null);
  const [busy, setBusy] = useState(false);
  const [percent, setPercent] = useState(0);
  const [busyText, setBusyText] = useState("正在处理…");

  const [qrOpen, setQrOpen] = useState(false);
  const [qrText, setQrText] = useState(OPEN_SOURCE_URL);
  const [qrSize, setQrSize] = useState(220);
  const [qrLogoSize, setQrLogoSize] = useState(34);
  const [qrColor, setQrColor] = useState("#1e88e5");
  const [qrLogo, setQrLogo] = useState("");

  const pickFile = (tool: ToolDef): void => {
    if (tool.kind === "qr") {
      setQrOpen(true);
      return;
    }
    if (tool.kind === "mole") {
      navigate("/whackAMole");
      return;
    }
    setActiveTool(tool);
    const input = fileInputRef.current;
    if (!input) return;
    input.accept = tool.accept ?? "";
    input.multiple = Boolean(tool.multiple);
    input.value = "";
    input.click();
  };

  const handleFileChange = (event: ChangeEvent<HTMLInputElement>): void => {
    const tool = activeTool;
    const selected = Array.from(event.target.files ?? []);
    event.target.value = "";
    if (!tool || selected.length === 0) return;

    const files = tool.multiple ? selected : selected.slice(0, 1);
    const formData = new FormData();
    if (tool.multiple) {
      files.forEach((file) => formData.append(tool.field ?? "files", file));
    } else {
      formData.append(tool.field ?? "file", files[0]);
    }
    Object.entries(tool.extra ?? {}).forEach(([key, value]) => formData.append(key, value));

    upload(tool, files, formData);
  };

  const upload = (tool: ToolDef, files: File[], formData: FormData): void => {
    setBusy(true);
    setPercent(0);
    setBusyText(`正在处理 ${files.length > 1 ? `${files.length} 个文件` : files[0].name}`);

    const request$ = httpClient
      .post(tool.endpoint!, formData, {
        responseType: "blob",
        reportProgress: true,
        observe: "events",
      })
      .pipe(
        tap((event: HttpEvent<Blob>) => {
          if (event.type === HttpEventType.UploadProgress && event.total) {
            setPercent(Math.min(95, Math.round((event.loaded / event.total) * 100)));
          } else if (event.type === HttpEventType.Response) {
            setPercent(100);
          }
        }),
        finalize(() => setBusy(false))
      );

    request$.subscribe({
      // 修改人：fgz 修改时间：2026-12-05 17:51
      // 修改内容：事件参数由 any 改为 HttpEvent<Blob>，与 post 的响应类型保持一致。
      next: async (event: HttpEvent<Blob>) => {
        const response = event as HttpResponse<Blob>;
        if (response.type !== HttpEventType.Response || !response.body) {
          return;
        }
        if (response.body.type.includes("application/json")) {
          const text = await response.body.text();
          let errorMessage = "处理失败";
          try {
            errorMessage = (JSON.parse(text) as { message?: string }).message ?? errorMessage;
          } catch {
            if (text) errorMessage = text.slice(0, 200);
          }
          message.error(errorMessage);
          return;
        }

        const name = tool.fixedName ?? outputName(files[0], tool.output ?? "bin");
        await bolbUploadAsync(response.body, name);
        message.success(files.length > 1 ? "文件已合并" : "文件已处理");
      },
      error: () => {
        // httpClient 拦截器已经统一提示错误，这里只结束 loading。
      },
    });
  };

  const downloadQrCode = (): void => {
    const canvas = qrContainerRef.current?.querySelector("canvas");
    if (!canvas) {
      message.warning("请先生成二维码");
      return;
    }
    const anchor = document.createElement("a");
    anchor.download = "二维码.png";
    anchor.href = canvas.toDataURL("image/png");
    document.body.appendChild(anchor);
    anchor.click();
    anchor.remove();
  };

  const onLogoChange = (event: ChangeEvent<HTMLInputElement>): void => {
    const file = event.target.files?.[0];
    event.target.value = "";
    if (!file) return;
    const reader = new FileReader();
    reader.onload = () => setQrLogo(String(reader.result ?? ""));
    reader.readAsDataURL(file);
  };

  return (
    <div id="eggs" className="tools-page page">
      <header className="tools-hero">
        <span className="tools-kicker">TOOLBOX</span>
        <h1>小工具</h1>
        <p>文件转换、图片处理、二维码生成。上传即处理，文件不会留在服务器。</p>
        <div className="tools-meta">
          <span><ThunderboltOutlined /> 11 个实用工具</span>
          <span>单文件 ≤ 20MB</span>
          <span>访客可用</span>
        </div>
      </header>

      {SECTIONS.map((section) => (
        <section className="tools-section" key={section.title}>
          <div className="tools-section-head">
            <h2>{section.title}</h2>
            <span>{section.hint}</span>
          </div>
          <div className="tools-grid">
            {section.tools.map((tool) => (
              <button
                type="button"
                className="tool-card"
                key={tool.id}
                onClick={() => pickFile(tool)}
              >
                <span className="tool-icon">{tool.icon}</span>
                <span className="tool-copy">
                  <span className="tool-title">
                    {tool.title}
                    {tool.tag ? <Tag color={tool.tag === "管理员" ? "orange" : "blue"}>{tool.tag}</Tag> : null}
                  </span>
                  <span className="tool-desc">{tool.desc}</span>
                </span>
                <span className="tool-arrow">→</span>
              </button>
            ))}
          </div>
        </section>
      ))}

      <input
        ref={fileInputRef}
        type="file"
        onChange={handleFileChange}
        style={{ display: "none" }}
      />

      <Modal
        open={busy}
        footer={null}
        closable={false}
        maskClosable={false}
        centered
        width={360}
        title={busyText}
      >
        <div className="tool-progress">
          <Progress percent={percent} status="active" />
          <span>
            <FileImageOutlined /> 正在上传并处理，请勿关闭页面
          </span>
        </div>
      </Modal>

      <Modal
        open={qrOpen}
        onCancel={() => setQrOpen(false)}
        onOk={downloadQrCode}
        okText="下载二维码"
        cancelText="关闭"
        title="二维码生成"
        width={460}
      >
        <div className="qr-form">
          <label>
            内容
            <Input value={qrText} onChange={(event) => setQrText(event.target.value)} />
          </label>
          <div className="qr-row">
            <label>
              尺寸
              <Input
                type="number"
                value={qrSize}
                onChange={(event) => setQrSize(Math.max(120, Number(event.target.value) || 220))}
              />
            </label>
            <label>
              Logo 尺寸
              <Input
                type="number"
                value={qrLogoSize}
                onChange={(event) => setQrLogoSize(Math.max(16, Number(event.target.value) || 34))}
              />
            </label>
            <label>
              颜色
              <input
                className="qr-color"
                type="color"
                value={qrColor}
                onChange={(event) => setQrColor(event.target.value)}
              />
            </label>
          </div>
          <div className="qr-actions">
            <Button onClick={() => logoInputRef.current?.click()}>上传 Logo</Button>
            {qrLogo ? (
              <Button type="text" danger onClick={() => setQrLogo("")}>
                移除 Logo
              </Button>
            ) : null}
            <input
              ref={logoInputRef}
              type="file"
              accept="image/png,image/jpeg"
              hidden
              onChange={onLogoChange}
            />
          </div>
          <div className="qr-preview" ref={qrContainerRef}>
            {qrText ? (
              <QRCodeCanvas
                value={qrText}
                size={qrSize}
                fgColor={qrColor}
                bgColor="#ffffff"
                level="M"
                imageSettings={
                  qrLogo
                    ? { src: qrLogo, width: qrLogoSize, height: qrLogoSize, excavate: true }
                    : undefined
                }
              />
            ) : (
              <span className="qr-empty">输入内容后生成二维码</span>
            )}
          </div>
        </div>
      </Modal>
    </div>
  );
}
