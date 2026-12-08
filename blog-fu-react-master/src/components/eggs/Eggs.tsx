import { HttpEvent, HttpEventType, HttpResponse } from "@ngify/http";
import { Button, Input, message, Modal, Progress, Tag } from "antd";
import { useEffect, useMemo, useRef, useState, type ChangeEvent, type ReactNode } from "react";
import { useNavigate } from "react-router-dom";
import { useI18n, type Translate } from "../../i18n/I18nContext";
// 修改人：fgz
// 修改时间：2026-12-08 10:30
// 修改内容：补充 Subscription 类型导入，用于保存并取消上传请求订阅。
import { finalize, tap, type Subscription } from "rxjs";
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
// 修改人：fgz
// 修改时间：2026-12-08 13:30
// 修改内容：工具区块、按钮、弹窗与提示文案全部接入 i18n，下载文件名也按语言生成。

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
  tagColor?: "orange" | "blue";
  kind?: "upload" | "qr" | "mole";
}

interface ToolSection {
  title: string;
  hint: string;
  tools: ToolDef[];
}

// 修改人：fgz
// 修改时间：2026-12-08 13:30
// 修改内容：工具页所有用户可见中文改由 i18n 词典提供，区块与工具文案按当前语言生成。
function buildSections(t: Translate): ToolSection[] {
  return [
    {
      title: t("eggs.sectionDocs"),
      hint: t("eggs.sectionDocsHint"),
      tools: [
        {
          id: "mergePdf",
          title: t("eggs.mergePdf.title"),
          desc: t("eggs.mergePdf.desc"),
          icon: <MergeCellsOutlined />,
          accept: ".pdf",
          multiple: true,
          endpoint: "File/MergePdf",
          field: "files",
          output: "pdf",
          fixedName: t("eggs.mergeOutputName"),
          tag: t("eggs.mergePdf.tag"),
        },
        {
          id: "pdfToWord",
          title: t("eggs.pdfToWord.title"),
          desc: t("eggs.pdfToWord.desc"),
          icon: <FileWordOutlined />,
          accept: ".pdf",
          endpoint: "File/PdfToWord",
          output: "docx",
        },
        {
          id: "pdfToExcel",
          title: t("eggs.pdfToExcel.title"),
          desc: t("eggs.pdfToExcel.desc"),
          icon: <FileExcelOutlined />,
          accept: ".pdf",
          endpoint: "File/PDFToExcel",
          output: "xlsx",
        },
        {
          id: "excelToPdf",
          title: t("eggs.excelToPdf.title"),
          desc: t("eggs.excelToPdf.desc"),
          icon: <FilePdfOutlined />,
          accept: ".xls,.xlsx",
          endpoint: "File/ExcelToPDF",
          output: "pdf",
        },
        {
          id: "excelToWord",
          title: t("eggs.excelToWord.title"),
          desc: t("eggs.excelToWord.desc"),
          icon: <FileWordOutlined />,
          accept: ".xls,.xlsx",
          endpoint: "File/ExcelToWord",
          output: "docx",
        },
      ],
    },
    {
      title: t("eggs.sectionImages"),
      hint: t("eggs.sectionImagesHint"),
      tools: [
        {
          id: "compress",
          title: t("eggs.compress.title"),
          desc: t("eggs.compress.desc"),
          icon: <CompressOutlined />,
          accept: ".png,.jpg,.jpeg",
          endpoint: "File/CompressImage",
          output: "jpg",
          extra: { quality: "72" },
        },
        {
          id: "watermark",
          title: t("eggs.watermark.title"),
          desc: t("eggs.watermark.desc"),
          icon: <HighlightOutlined />,
          accept: ".png,.jpg,.jpeg",
          endpoint: "File/AddImgWatermark",
          output: "jpg",
          extra: { watermarkText: "Blog.Fu", x: "10", y: "10" },
        },
        {
          id: "icon",
          title: t("eggs.icon.title"),
          desc: t("eggs.icon.desc"),
          icon: <PictureOutlined />,
          accept: ".png,.jpg,.jpeg",
          endpoint: "File/ConvertToIcon",
          output: "ico",
        },
      ],
    },
    {
      title: t("eggs.sectionMedia"),
      hint: t("eggs.sectionMediaHint"),
      tools: [
        {
          id: "mp4ToGif",
          title: t("eggs.mp4ToGif.title"),
          desc: t("eggs.mp4ToGif.desc"),
          icon: <VideoCameraOutlined />,
          accept: ".mp4",
          endpoint: "Ffmpeg/MP4ToGifResponseStream",
          output: "gif",
          tag: t("eggs.mp4ToGif.tag"),
          tagColor: "orange",
        },
        {
          id: "qr",
          title: t("eggs.qr.title"),
          desc: t("eggs.qr.desc"),
          icon: <QrcodeOutlined />,
          kind: "qr",
        },
        {
          id: "mole",
          title: t("eggs.mole.title"),
          desc: t("eggs.mole.desc"),
          icon: <SmileOutlined />,
          kind: "mole",
          tag: t("eggs.mole.tag"),
        },
      ],
    },
  ];
}

function outputName(file: File, output: string): string {
  const index = file.name.lastIndexOf(".");
  const base = index > 0 ? file.name.slice(0, index) : file.name;
  return `${base}.${output}`;
}

export default function Eggs() {
  const { t } = useI18n();
  const navigate = useNavigate();
  const sections = useMemo(() => buildSections(t), [t]);
  const fileInputRef = useRef<HTMLInputElement>(null);
  const qrContainerRef = useRef<HTMLDivElement>(null);
  const logoInputRef = useRef<HTMLInputElement>(null);
  // 修改人：fgz
  // 修改时间：2026-12-08 10:30
  // 修改内容：保存当前上传请求的订阅句柄，组件卸载或发起新请求时可取消。
  const subscriptionRef = useRef<Subscription | null>(null);
  const [activeTool, setActiveTool] = useState<ToolDef | null>(null);
  const [busy, setBusy] = useState(false);
  const [percent, setPercent] = useState(0);
  const [busyText, setBusyText] = useState(() => t("eggs.processing"));

  const [qrOpen, setQrOpen] = useState(false);
  const [qrText, setQrText] = useState(OPEN_SOURCE_URL);
  const [qrSize, setQrSize] = useState(220);
  const [qrLogoSize, setQrLogoSize] = useState(34);
  const [qrColor, setQrColor] = useState("#1e88e5");
  const [qrLogo, setQrLogo] = useState("");

  // 修改人：fgz
  // 修改时间：2026-12-08 10:30
  // 修改内容：组件卸载时取消未完成的上传订阅，避免离开页面后继续处理并更新状态。
  useEffect(() => {
    return () => {
      subscriptionRef.current?.unsubscribe();
      subscriptionRef.current = null;
    };
  }, []);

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
    // 修改人：fgz
    // 修改时间：2026-12-08 10:30
    // 修改内容：发起新上传前取消上一次订阅，避免多个请求并发写进度。
    subscriptionRef.current?.unsubscribe();
    setBusy(true);
    setPercent(0);
    setBusyText(
      files.length > 1
        ? t("eggs.processingFiles", undefined, { count: files.length })
        : t("eggs.processingFile", undefined, { name: files[0].name })
    );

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

    // 修改人：fgz
    // 修改时间：2026-12-08 10:30
    // 修改内容：保存订阅句柄，供组件卸载时统一取消。
    subscriptionRef.current = request$.subscribe({
      // 修改人：fgz 修改时间：2026-12-05 17:51
      // 修改内容：事件参数由 any 改为 HttpEvent<Blob>，与 post 的响应类型保持一致。
      next: async (event: HttpEvent<Blob>) => {
        const response = event as HttpResponse<Blob>;
        if (response.type !== HttpEventType.Response || !response.body) {
          return;
        }
        if (response.body.type.includes("application/json")) {
          const text = await response.body.text();
          let errorMessage = t("eggs.processFailed");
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
        message.success(files.length > 1 ? t("eggs.mergeSuccess") : t("eggs.processSuccess"));
      },
      error: () => {
        // httpClient 拦截器已经统一提示错误，这里只结束 loading。
      },
    });
  };

  const downloadQrCode = (): void => {
    const canvas = qrContainerRef.current?.querySelector("canvas");
    if (!canvas) {
      message.warning(t("eggs.qrMissing"));
      return;
    }
    const anchor = document.createElement("a");
    anchor.download = t("eggs.qrFileName");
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
        <h1>{t("eggs.title")}</h1>
        <p>{t("eggs.subtitle")}</p>
        <div className="tools-meta">
          <span><ThunderboltOutlined /> {t("eggs.metaTools")}</span>
          <span>{t("eggs.metaSize")}</span>
          <span>{t("eggs.metaGuest")}</span>
        </div>
      </header>

      {sections.map((section) => (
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
                    {tool.tag ? <Tag color={tool.tagColor ?? "blue"}>{tool.tag}</Tag> : null}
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
            <FileImageOutlined /> {t("eggs.uploadingHint")}
          </span>
        </div>
      </Modal>

      <Modal
        open={qrOpen}
        onCancel={() => setQrOpen(false)}
        onOk={downloadQrCode}
        okText={t("eggs.qrDownload")}
        cancelText={t("eggs.close")}
        title={t("eggs.qrTitle")}
        width={460}
      >
        <div className="qr-form">
          <label>
            {t("eggs.qrContent")}
            <Input value={qrText} onChange={(event) => setQrText(event.target.value)} />
          </label>
          <div className="qr-row">
            <label>
              {t("eggs.qrSize")}
              <Input
                type="number"
                value={qrSize}
                onChange={(event) => setQrSize(Math.max(120, Number(event.target.value) || 220))}
              />
            </label>
            <label>
              {t("eggs.qrLogoSize")}
              <Input
                type="number"
                value={qrLogoSize}
                onChange={(event) => setQrLogoSize(Math.max(16, Number(event.target.value) || 34))}
              />
            </label>
            <label>
              {t("eggs.qrColor")}
              <input
                className="qr-color"
                type="color"
                value={qrColor}
                onChange={(event) => setQrColor(event.target.value)}
              />
            </label>
          </div>
          <div className="qr-actions">
            <Button onClick={() => logoInputRef.current?.click()}>{t("eggs.qrUploadLogo")}</Button>
            {qrLogo ? (
              <Button type="text" danger onClick={() => setQrLogo("")}>
                {t("eggs.qrRemoveLogo")}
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
              <span className="qr-empty">{t("eggs.qrEmpty")}</span>
            )}
          </div>
        </div>
      </Modal>
    </div>
  );
}
