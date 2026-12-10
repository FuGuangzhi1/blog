import { AbstractControl, FormGroup } from '@angular/forms';
import { ResponseResult } from './entities';

/**
 * Display failed validation styles
 * @param validateForm
 */
export const verifyTheDisplay = (validateForm: FormGroup) => {
  Object.values(validateForm.controls).forEach((control: AbstractControl) => {
    if (control.invalid) {
      control.markAsDirty();
      control.updateValueAndValidity({ onlySelf: true });
    }
  });
};
/**
 * @param {String} text What needs to be copied
 * @return {Boolean} Replication success :true or replication failure :false
 */
export const copyText = (text: string) => {
  const textarea = document.createElement('textarea');
  textarea.setAttribute('readonly', 'readonly'); //设置只读属性防止手机上弹出软键盘
  textarea.value = text;
  document.body.appendChild(textarea); //将textarea添加为body子元素
  textarea.select();
  const isCopyOK = document.execCommand('copy');
  document.body.removeChild(textarea); //移除DOM元素
  return isCopyOK;
};
/**
 *
 * @param array 删除数组索引数据
 * @param index
 */
// 修改人：fgz
// 修改时间：2026-12-05 17:50
// 修改内容：去掉显式 any，改为泛型，保持原地删除语义的同时保留调用方的元素类型。
export function deleteByIndex<T>(array: Array<T>, index: number) {
  const length = array.length - 1;
  for (let i = index; i < length; i++) array[i] = array[i + 1];
  array.length = length;
}
/**
 * base64  to blob二进制
 */
export function dataURItoBlob(dataURI: string) {
  const mimeString = dataURI.split(',')[0].split(':')[1].split(';')[0]; // mime类型
  const byteString = atob(dataURI.split(',')[1]); //base64 解码
  const arrayBuffer = new ArrayBuffer(byteString.length); //创建缓冲数组
  const intArray = new Uint8Array(arrayBuffer); //创建视图

  for (let i = 0; i < byteString.length; i++) {
    intArray[i] = byteString.charCodeAt(i);
  }
  return new Blob([intArray], { type: mimeString });
}

/**
 *
 * blob二进制 to base64
 **/
export function blobToDataURI(
  blob: Blob,
  callback: (arg0: string | ArrayBuffer | null) => void
) {
  const reader = new FileReader();
  reader.onload = function (e) {
    callback(e.target?.result ?? '');
  };
  reader.readAsDataURL(blob);
}
/**
 *
 * @param data 响应数据处理
 * @returns
 */
// 修改人：fgz
// 修改时间：2026-12-05 17:50
// 修改内容：改用泛型返回值，调用方可直接拿到 ResponseResult 里的具体数据类型，不再退化为 any。
export function formatData<Data>(data: ResponseResult<Data>): Data {
  return data.data;
}
/**
 * 精确加法函数
 * @param {number} operand1 - 第一个操作数
 * @param {number} operand2 - 第二个操作数
 * @returns {number} - 两个操作数的精确加法结果
 */
// 修改人：fgz
// 修改时间：2026-12-05 17:50
// 修改内容：四个精确运算函数的入参明确为 number，去掉 any；行为不变。
export const accurateAddition = (operand1: number, operand2: number) => {
  // 获取参数的小数位数
  const getDecimalPlaces = (number: number) => {
    try {
      return number.toString().split(".")[1].length;
    } catch {
      return 0;
    }
  };

  // 去除小数点并将字符串转换为数字
  const removeDecimal = (number: number) => {
    return Number(number.toString().replace(".", ""));
  };

  const decimalPlaces1 = getDecimalPlaces(operand1);
  const decimalPlaces2 = getDecimalPlaces(operand2);
  const difference = Math.abs(decimalPlaces1 - decimalPlaces2);
  const multiplier = Math.pow(10, Math.max(decimalPlaces1, decimalPlaces2));

  let processedOperand1 = removeDecimal(operand1);
  let processedOperand2 = removeDecimal(operand2);

  if (difference > 0) {
    const commonMultiplier = Math.pow(10, difference);
    if (decimalPlaces1 > decimalPlaces2) {
      processedOperand2 *= commonMultiplier;
    } else {
      processedOperand1 *= commonMultiplier;
    }
  }

  return (processedOperand1 + processedOperand2) / multiplier;
};

/**
 * 精确减法函数
 * @param {number} operand1 - 被减数
 * @param {number} operand2 - 减数
 * @returns {number} - 两个操作数的精确减法结果
 */
export const accurateSubtraction = (operand1: number, operand2: number) => {
  const getDecimalPlaces = (number: number) => {
    try {
      return number.toString().split(".")[1].length;
    } catch {
      return 0;
    }
  };


  const decimalPlaces1 = getDecimalPlaces(operand1);
  const decimalPlaces2 = getDecimalPlaces(operand2);
  const difference = Math.abs(decimalPlaces1 - decimalPlaces2);
  const multiplier = Math.pow(10, Math.max(decimalPlaces1, decimalPlaces2));

  let processedOperand1 = removeDecimal(operand1);
  let processedOperand2 = removeDecimal(operand2);

  if (difference > 0) {
    const commonMultiplier = Math.pow(10, difference);
    if (decimalPlaces1 > decimalPlaces2) {
      processedOperand2 *= commonMultiplier;
    } else {
      processedOperand1 *= commonMultiplier;
    }
  }

  return (processedOperand1 - processedOperand2) / multiplier;
};

/**
 * 精确乘法函数
 * @param {number} operand1 - 第一个乘数
 * @param {number} operand2 - 第二个乘数
 * @returns {number} - 两个操作数的精确乘法结果
 */
export const accurateMultiplication = (operand1: number, operand2: number) => {
  const getDecimalPlaces = (number: number) => {
    try {
      return number.toString().split(".")[1].length;
    } catch {
      return 0;
    }
  };

  const decimalPlaces1 = getDecimalPlaces(operand1);
  const decimalPlaces2 = getDecimalPlaces(operand2);
  const multiplier = Math.pow(10, decimalPlaces1 + decimalPlaces2);

  let processedOperand1 = operand1;
  let processedOperand2 = operand2;

  processedOperand1 = removeDecimal(operand1);
  processedOperand2 = removeDecimal(operand2);

  return (processedOperand1 * processedOperand2) / multiplier;
};

/**
 * 精确除法函数
 * @param {number} dividend - 被除数
 * @param {number} divisor - 除数
 * @returns {number} - 两个操作数的精确除法结果
 */
// 修改人：fgz
// 修改时间：2026-12-05 17:51
// 修改内容：修复小数位不同时除法结果差 10 倍的问题（如 1 / 0.2 原返回 0.05）。
//           先各自转为整数相除，再乘以 10^(d2-d1)，而不是除以该系数。
export const accurateDivision = (dividend: number, divisor: number) => {
  const getDecimalPlaces = (number: number) => {
    try {
      return number.toString().split(".")[1].length;
    } catch {
      return 0;
    }
  };

  const decimalPlaces1 = getDecimalPlaces(dividend);
  const decimalPlaces2 = getDecimalPlaces(divisor);
  const multiplier = Math.pow(10, decimalPlaces2 - decimalPlaces1);

  const processedDividend = removeDecimal(dividend);
  const processedDivisor = removeDecimal(divisor);

  return (processedDividend / processedDivisor) * multiplier;
};

// 去除小数点并将字符串转换为数字
const removeDecimal = (number: number) => {
  return Number(number.toString().replace(".", ""));
};