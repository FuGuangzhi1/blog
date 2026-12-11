import { translate } from "../i18n/I18nContext";

// 修改人：fgz
// 修改时间：2026-12-10 18:30
// 修改内容：只保留实际使用的 bolbUploadAsync，删除未引用的下载/Base64 辅助函数与错误默认文件名。
export const bolbUploadAsync = (content: BlobPart, fileName: string) =>
    new Promise((resolve, reject) => {
        try {
            const blob = new Blob([content]);
            const a = document.createElement("a");
            const url = window.URL.createObjectURL(blob);
            a.href = url;
            a.download = fileName;
            a.click();
            window.URL.revokeObjectURL(url);
            resolve(translate('file.downloadSuccess'));
        }
        catch (error) {
            reject(error);
        }
    });
