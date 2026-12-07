import { IHttpConnectionOptions, LogLevel } from "@microsoft/signalr";

/**
 * HTTP request response format
 */
export interface ResponseResult<Data> {
  message: string;
  englishMessage: string;
  total: number;
  data: Data;
}
/**
 * query where
 */
export interface SqlWhere {
  queryEntities?: QueryEntity[];
  where: Where;
}
/**
 *Select data format
 */
export interface SelectData {
  id: string;
  value: string;
}
export interface Where {
  pageSize: number;
  currentPage: number;
  OrderByName: string;
  SelectName: string;
}

export interface QueryEntity {
  key: string;
  value: string;
  operator: string;
  logicalOperator: 'AND' | 'OR';
}

// 新增人：fgz
// 新增时间：2026-12-05 17:55
// 新增内容：字典树与日志行的公共类型，替代 cache/log/dictionaryData 里的 any[]。
export interface DictionaryItem {
  id?: string;
  value?: string;
  parentID?: string | null;
  key?: string;
  title?: string;
  sort?: number;
  children?: DictionaryItem[];
  /** nz-tree 事件节点会把原始数据再包一层 */
  origin?: DictionaryItem;
}

export interface LogRow {
  updateTime?: string;
  createTime?: string;
  diaryRecordTypeID: string;
  content?: string;
}
/**
 * Represents the empty string. This field is const.
 */
export const STRING_EMPTY = '';
/**
 * Database Field types
 */
export enum TypeName {
  ForeignKey,
  String,
  Number,
  Date,
}
/**
 * Represents the empty guid. This field is const.
 */
export const GUID_EMPTY = '00000000-0000-0000-0000-000000000000';

export interface SignalROptions {
  /**
   *后端 Signal 的 url
   */
  url: string;
  /**
   * Signal 的 配置
   */
  httpConnectionOptions: IHttpConnectionOptions;
  /**
   * 日志等级
   */
  logLevel?: LogLevel;
  /**
   * 重试策略
   */
  retryDelays?: number[];
}