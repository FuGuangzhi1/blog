import { translate } from "../i18n/I18nContext";

// 修改人：fgz
// 修改时间：2026-12-08 13:30
// 修改内容：下载完成的返回值改用 i18n 文案。
function dataURLtoBlob(dataurl: string) {
    const arr = dataurl.split(',')
    const mime = arr[0].match(/:(.*?);/)![1]
    const bstr = atob(arr[1])
    let n = bstr.length;
    const u8arr = new Uint8Array(n);
    while (n--) {
        u8arr[n] = bstr.charCodeAt(n);
    }
    return new Blob([u8arr], { type: mime });
}

function downloadFile(url: string, name = 'What\'s the fuvk') {
    const a = document.createElement("a")
    a.setAttribute("href", url)
    a.setAttribute("download", name)
    a.setAttribute("target", "_blank")
    const clickEvent = document.createEvent("MouseEvents");
    clickEvent.initEvent("click", true, true);
    a.dispatchEvent(clickEvent);
}
//下载base64文件
export const downloadFileByBase64 = (base64: string, name: string | undefined, getBase64Type: string | null = null) => {
    const myBlob = dataURLtoBlob(getBase64Type ?? '' + base64)
    const myUrl = URL.createObjectURL(myBlob)
    downloadFile(myUrl, name)
}
// JS转Base64之后的data类型
export const getBase64Type = (type: string): string | undefined => {
    switch (type) {
        case 'txt': return 'data:text/plain;base64,';
        case 'doc': return 'data:application/msword;base64,';
        case 'docx': return 'data:application/vnd.openxmlformats-officedocument.wordprocessingml.document;base64,';
        case 'xls': return 'data:application/vnd.ms-excel;base64,';
        case 'xlsx': return 'data:application/vnd.openxmlformats-officedocument.spreadsheetml.sheet;base64,';
        case 'pdf': return 'data:application/pdf;base64,';
        case 'pptx': return 'data:application/vnd.openxmlformats-officedocument.presentationml.presentation;base64,';
        case 'ppt': return 'data:application/vnd.ms-powerpoint;base64,';
        case 'png': return 'data:image/png;base64,';
        case 'jpg': return 'data:image/jpeg;base64,';
        case 'gif': return 'data:image/gif;base64,';
        case 'svg': return 'data:image/svg+xml;base64,';
        case 'ico': return 'data:image/x-icon;base64,';
        case 'bmp': return 'data:image/bmp;base64,';
    }
}
//下载bolb
export const bolbUpload = (content: BlobPart, fileName: string) => {
    const blob = new Blob([content]);
    const a = document.createElement("a");
    const url = window.URL.createObjectURL(blob);
    a.href = url;
    a.download = fileName;
    a.click();
    window.URL.revokeObjectURL(url);
}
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
            resolve(translate('file.downloadSuccess'))
        }
        catch (error) {
            reject(error)
        }
    })

