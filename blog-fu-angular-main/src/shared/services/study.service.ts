import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ResponseResult } from '../utils/entities';
import { isError } from '../utils/httpContextToken';

// 新增人：fgz
// 新增时间：2026-12-24 11:00
// 新增内容：面试刷题与 AI 模拟面试接口封装。

export interface StudyLibrary {
  id: string;
  name?: string;
  questionCount: number;
  practicedCount: number;
  masteredCount: number;
  wrongCount: number;
  createTime?: string;
}

export interface StudyAnswer {
  id: string;
  content?: string;
  isCorrect: boolean;
}

export interface StudyQuestion {
  id: string;
  libraryId: string;
  libraryName?: string;
  name?: string;
  type?: string;
  difficulty: number;
  analysis?: string;
  answers: StudyAnswer[];
  createTime?: string;
}

export interface StudyOption {
  id: string;
  content?: string;
}

export interface StudyRecordBrief {
  attemptCount: number;
  correctCount: number;
  lastCorrect?: boolean;
  masteryLevel: number;
  isMastered: boolean;
  lastAnswerTime?: string;
  nextReviewTime?: string;
}

export interface StudyPracticeQuestion {
  id: string;
  libraryId: string;
  libraryName?: string;
  name?: string;
  type?: string;
  difficulty: number;
  options: StudyOption[];
  record?: StudyRecordBrief | null;
}

export interface StudyAnswerResult {
  questionID: string;
  correct?: boolean;
  requiresSelfCheck: boolean;
  referenceAnswer?: string;
  correctAnswerIDs: string[];
  analysis?: string;
  masteryLevel: number;
  isMastered: boolean;
  nextReviewTime?: string;
  record?: StudyRecordBrief | null;
}

export interface StudyWrongBookItem {
  question: StudyQuestion;
  record: StudyRecordBrief;
}

export interface StudyStats {
  totalQuestions: number;
  practicedQuestions: number;
  masteredQuestions: number;
  wrongQuestions: number;
  dueReviewQuestions: number;
  totalAttempts: number;
  totalCorrect: number;
  accuracy: number;
  todayPracticed: number;
  streakDays: number;
  trend: Array<{ date: string; count: number; correct: number }>;
}

export interface AiInterviewQuestion {
  question: string;
  referenceAnswer: string;
  keyPoints: string[];
}

export interface AiInterviewEvaluation {
  score: number;
  verdict: string;
  strengths: string[];
  improvements: string[];
  sampleAnswer: string;
}

@Injectable({ providedIn: 'root' })
export class StudyService {
  private readonly http = inject(HttpClient);

  public getLibraryList(): Observable<ResponseResult<StudyLibrary[]>> {
    return this.http.get<ResponseResult<StudyLibrary[]>>('study/getLibraryList', { ...isError });
  }

  public saveLibrary(body: { id?: string; name: string }): Observable<ResponseResult<{ id: string }>> {
    return this.http.post<ResponseResult<{ id: string }>>('study/saveLibrary', body, { ...isError });
  }

  public removeLibrary(id: string): Observable<ResponseResult<boolean>> {
    return this.http.delete<ResponseResult<boolean>>(`study/removeLibrary?id=${id}`, { ...isError });
  }

  public getQuestionList(params: {
    libraryId?: string;
    keyword?: string;
    difficulty?: number;
    page?: number;
    size?: number;
  }): Observable<ResponseResult<{ total: number; items: StudyQuestion[] }>> {
    return this.http.get<ResponseResult<{ total: number; items: StudyQuestion[] }>>(
      'study/getQuestionList',
      { params: { ...params }, ...isError }
    );
  }

  public saveQuestion(body: unknown): Observable<ResponseResult<{ id: string }>> {
    return this.http.post<ResponseResult<{ id: string }>>('study/saveQuestion', body, { ...isError });
  }

  public removeQuestion(id: string): Observable<ResponseResult<boolean>> {
    return this.http.delete<ResponseResult<boolean>>(`study/removeQuestion?id=${id}`, { ...isError });
  }

  public getPracticeQuestions(params: {
    libraryId?: string;
    mode?: string;
    size?: number;
  }): Observable<ResponseResult<{ total: number; items: StudyPracticeQuestion[] }>> {
    return this.http.get<ResponseResult<{ total: number; items: StudyPracticeQuestion[] }>>(
      'study/getPracticeQuestions',
      { params: { ...params }, ...isError }
    );
  }

  public submitAnswer(body: {
    questionID: string;
    selectedAnswerIDs?: string[];
    answerText?: string;
    selfCorrect?: boolean;
    mode?: string;
  }): Observable<ResponseResult<StudyAnswerResult>> {
    return this.http.post<ResponseResult<StudyAnswerResult>>('study/submitAnswer', body, {
      ...isError,
    });
  }

  public getWrongBook(libraryId?: string): Observable<ResponseResult<StudyWrongBookItem[]>> {
    return this.http.get<ResponseResult<StudyWrongBookItem[]>>('study/getWrongBook', {
      params: libraryId ? { libraryId } : {},
      ...isError,
    });
  }

  public getStats(days = 14): Observable<ResponseResult<StudyStats>> {
    return this.http.get<ResponseResult<StudyStats>>('study/getStats', {
      params: { days },
      ...isError,
    });
  }

  public generateInterviewQuestion(body: {
    role?: string;
    topic?: string;
    difficulty?: number;
  }): Observable<ResponseResult<AiInterviewQuestion>> {
    return this.http.post<ResponseResult<AiInterviewQuestion>>(
      'aiInterview/generateQuestion',
      body,
      { ...isError }
    );
  }

  public evaluateInterviewAnswer(body: {
    role?: string;
    question?: string;
    answer?: string;
  }): Observable<ResponseResult<AiInterviewEvaluation>> {
    return this.http.post<ResponseResult<AiInterviewEvaluation>>(
      'aiInterview/evaluateAnswer',
      body,
      { ...isError }
    );
  }
}
