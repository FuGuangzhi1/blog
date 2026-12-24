import '@angular/compiler';
import { HttpClient } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { NzMessageService } from 'ng-zorro-antd/message';
import { of, throwError } from 'rxjs';
import { afterEach, describe, expect, it, vi } from 'vitest';
import { StudyComponent } from 'src/pages/subpage/study/study.component';
import { SystemStatusComponent } from 'src/pages/subpage/systemStatus/systemStatus.component';
import { I18nService } from 'src/shared/i18n/i18n.service';
import { StudyService } from 'src/shared/services/study.service';
import { SystemStatusService } from 'src/shared/services/system-status.service';

// 新增人：fgz
// 新增时间：2026-12-24 11:00
// 新增内容：面试刷题页、系统状态页及相关服务单测，覆盖主要交互与分支。

interface HttpMocks {
  get: ReturnType<typeof vi.fn>;
  post: ReturnType<typeof vi.fn>;
  delete: ReturnType<typeof vi.fn>;
}

function createHttp(getImpl?: (url: string) => unknown, postImpl?: (url: string, body: unknown) => unknown): HttpMocks {
  const get = vi.fn((url: string) => {
    const custom = getImpl?.(url);
    return of(custom !== undefined ? custom : { data: null });
  });
  const post = vi.fn((url: string, body: unknown) => {
    const custom = postImpl?.(url, body);
    return of(custom !== undefined ? custom : { data: { id: 'new-id' } });
  });
  const del = vi.fn(() => of({ data: true }));
  return { get, post, delete: del };
}

function setupStudy(http: HttpMocks): {
  component: StudyComponent;
  message: { success: ReturnType<typeof vi.fn>; error: ReturnType<typeof vi.fn>; warning: ReturnType<typeof vi.fn>; info: ReturnType<typeof vi.fn> };
} {
  TestBed.resetTestingModule();
  const message = { success: vi.fn(), error: vi.fn(), warning: vi.fn(), info: vi.fn() };
  TestBed.configureTestingModule({
    providers: [
      { provide: HttpClient, useValue: http },
      { provide: NzMessageService, useValue: message },
      { provide: I18nService, useValue: { t: (key: string) => key, lang: () => 'zh' } },
    ],
  });
  const component = TestBed.runInInjectionContext(() => new StudyComponent());
  return { component, message };
}

const libraries = [
  { id: 'lib-1', name: '后端题库', questionCount: 2, practicedCount: 1, masteredCount: 0, wrongCount: 1 },
];

const questions = [
  {
    id: 'q1',
    libraryId: 'lib-1',
    libraryName: '后端题库',
    name: 'Redis 持久化',
    type: 'single',
    difficulty: 2,
    analysis: '解析内容',
    answers: [
      { id: 'a1', content: 'RDB 和 AOF', isCorrect: true },
      { id: 'a2', content: '只有内存', isCorrect: false },
    ],
  },
  {
    id: 'q2',
    libraryId: 'lib-1',
    libraryName: '后端题库',
    name: '缓存穿透',
    type: 'short',
    difficulty: 3,
    analysis: '布隆过滤器',
    answers: [{ id: 'a3', content: '布隆过滤器 / 缓存空值', isCorrect: true }],
  },
];

const stats = {
  totalQuestions: 2,
  practicedQuestions: 1,
  masteredQuestions: 0,
  wrongQuestions: 1,
  dueReviewQuestions: 0,
  totalAttempts: 1,
  totalCorrect: 0,
  accuracy: 0,
  todayPracticed: 1,
  streakDays: 1,
  trend: [],
};

afterEach(() => {
  vi.restoreAllMocks();
});

describe('面试刷题页', () => {
  it('加载题库、统计与题目，并支持题库和题目管理', () => {
    const http = createHttp((url) => {
      if (url.includes('getLibraryList')) return { data: libraries };
      if (url.includes('getStats')) return { data: stats };
      if (url.includes('getQuestionList')) return { data: { total: 2, items: questions } };
      return undefined;
    });
    const { component, message } = setupStudy(http);
    component.ngOnInit();
    expect(component.libraries.length).toBe(1);
    expect(component.stats?.totalQuestions).toBe(2);
    expect(component.questions.length).toBe(2);
    expect(component.typeLabel('multiple')).toBe('study.typeMultiple');
    expect(component.typeLabel('short')).toBe('study.typeShort');
    expect(component.typeLabel('single')).toBe('study.typeSingle');
    expect(component.difficultyLabel(9)).toBe('study.difficultyLabel 5');

    // 题库管理
    component.openLibraryCreate();
    component.libraryFormName = ' ';
    component.saveLibrary();
    expect(message.warning).toHaveBeenCalled();
    component.libraryFormName = '新题库';
    component.saveLibrary();
    expect(http.post).toHaveBeenCalledWith('study/saveLibrary', expect.objectContaining({ name: '新题库' }), expect.anything());
    component.openLibraryEdit(libraries[0]);
    expect(component.libraryFormName).toBe('后端题库');
    component.saveLibrary();
    expect(http.post).toHaveBeenCalledWith('study/saveLibrary', expect.objectContaining({ id: 'lib-1' }), expect.anything());
    component.selectLibrary('lib-1');
    expect(component.selectedLibraryId).toBe('lib-1');
    component.onLibraryFilterChange();
    component.removeLibrary('lib-1');
    expect(http.delete).toHaveBeenCalledWith('study/removeLibrary?id=lib-1', expect.anything());

    // 题目管理
    component.openQuestionCreate();
    component.questionForm.name = '';
    component.saveQuestion();
    expect(message.warning).toHaveBeenCalledTimes(2);
    component.questionForm.name = '新题';
    component.questionForm.answers = [
      { content: 'A', isCorrect: false },
      { content: 'B', isCorrect: false },
    ];
    component.saveQuestion();
    expect(message.warning).toHaveBeenCalledTimes(3);
    component.selectSingleCorrect(1);
    component.saveQuestion();
    expect(http.post).toHaveBeenCalledWith('study/saveQuestion', expect.objectContaining({ name: '新题', type: 'single' }), expect.anything());

    component.openQuestionEdit(questions[0]);
    expect(component.questionForm.answers.length).toBe(2);
    component.addAnswerOption();
    expect(component.questionForm.answers.length).toBe(3);
    component.removeAnswerOption(2);
    expect(component.questionForm.answers.length).toBe(2);
    component.questionForm.type = 'short';
    component.onQuestionTypeChange();
    expect(component.questionForm.answers.length).toBe(1);
    component.questionForm.answers[0].content = '';
    component.saveQuestion();
    expect(message.warning).toHaveBeenCalledTimes(4);
    component.questionForm.answers[0].content = '参考答案';
    component.saveQuestion();
    expect(http.post).toHaveBeenCalledWith('study/saveQuestion', expect.objectContaining({ type: 'short' }), expect.anything());

    component.removeQuestion('q1');
    expect(http.delete).toHaveBeenCalledWith('study/removeQuestion?id=q1', expect.anything());

    // 多选题校验与题型切换补选项
    component.questionForm.type = 'multiple';
    component.onQuestionTypeChange();
    expect(component.questionForm.answers.length).toBe(2);
    component.questionForm.name = '多选题';
    component.questionForm.answers = [
      { content: 'A', isCorrect: true },
      { content: 'B', isCorrect: true },
    ];
    component.saveQuestion();
    expect(http.post).toHaveBeenCalledWith('study/saveQuestion', expect.objectContaining({ type: 'multiple' }), expect.anything());
    component.questionForm.libraryId = '';
    component.saveQuestion();
    expect(message.warning).toHaveBeenCalledTimes(5);
  });

  it('刷题练习：选择、提交、简答自评、下一题与空题库', () => {
    let submitCall = 0;
    const http = createHttp(
      (url) => {
        if (url.includes('getLibraryList')) return { data: libraries };
        if (url.includes('getStats')) return { data: stats };
        if (url.includes('getQuestionList')) return { data: { total: 2, items: questions } };
        if (url.includes('getPracticeQuestions')) {
          return {
            data: {
              total: 2,
              items: [
                {
                  id: 'q1',
                  libraryId: 'lib-1',
                  libraryName: '后端题库',
                  name: 'Redis 持久化',
                  type: 'single',
                  difficulty: 2,
                  options: [
                    { id: 'a1', content: 'RDB 和 AOF' },
                    { id: 'a2', content: '只有内存' },
                  ],
                  record: { attemptCount: 1, correctCount: 0, lastCorrect: false, masteryLevel: 0, isMastered: false },
                },
                {
                  id: 'q2',
                  libraryId: 'lib-1',
                  libraryName: '后端题库',
                  name: '缓存穿透',
                  type: 'short',
                  difficulty: 3,
                  options: [{ id: 'a3', content: '布隆过滤器 / 缓存空值' }],
                  record: null,
                },
              ],
            },
          };
        }
        return undefined;
      },
      (url) => {
        if (url.includes('submitAnswer')) {
          submitCall += 1;
          if (submitCall === 1) {
            return {
              data: {
                questionID: 'q1',
                correct: false,
                requiresSelfCheck: false,
                correctAnswerIDs: ['a1'],
                analysis: '解析',
                masteryLevel: 0,
                isMastered: false,
              },
            };
          }
          if (submitCall === 2) {
            return {
              data: {
                questionID: 'q2',
                requiresSelfCheck: true,
                referenceAnswer: '布隆过滤器 / 缓存空值',
                correctAnswerIDs: ['a3'],
                analysis: '解析',
                masteryLevel: 0,
                isMastered: false,
              },
            };
          }
          return {
            data: {
              questionID: 'q2',
              correct: true,
              requiresSelfCheck: false,
              referenceAnswer: '布隆过滤器',
              correctAnswerIDs: ['a3'],
              masteryLevel: 1,
              isMastered: false,
            },
          };
        }
        return undefined;
      }
    );
    const { component, message } = setupStudy(http);
    component.ngOnInit();
    component.selectedLibraryId = 'lib-1';
    component.startPractice('random');
    expect(component.practiceQuestions.length).toBe(2);
    expect(component.currentQuestion?.id).toBe('q1');

    component.submitCurrent();
    expect(message.warning).toHaveBeenCalledWith('study.selectRequired');
    component.selectOption('a2');
    expect(component.isOptionSelected('a2')).toBe(true);
    component.submitCurrent();
    expect(component.submitResult?.correct).toBe(false);
    expect(component.isOptionCorrect('a1')).toBe(true);
    expect(component.isOptionWrong('a2')).toBe(true);
    expect(component.isOptionSelected('a2')).toBe(true);

    component.nextQuestion();
    expect(component.practiceIndex).toBe(1);
    expect(component.currentQuestion?.id).toBe('q2');
    component.submitCurrent();
    expect(message.warning).toHaveBeenCalledWith('study.answerRequired');
    component.shortAnswer = '使用布隆过滤器';
    component.submitCurrent();
    expect(component.selfCheckPending).toBe(true);
    component.selfEvaluate(true);
    expect(component.submitResult?.correct).toBe(true);
    expect(component.selfCheckPending).toBe(false);
    component.nextQuestion();
    expect(component.practiceQuestions.length).toBe(0);
    expect(message.success).toHaveBeenCalledWith('study.roundComplete');

    // 多选题切换选项
    component.practiceQuestions = [
      {
        id: 'q3',
        libraryId: 'lib-1',
        name: '多选',
        type: 'multiple',
        difficulty: 1,
        options: [
          { id: 'o1', content: 'A' },
          { id: 'o2', content: 'B' },
        ],
      },
    ];
    component.practiceIndex = 0;
    component.submitResult = null;
    component.selectOption('o1');
    component.selectOption('o2');
    expect(component.selectedOptionIds).toEqual(['o1', 'o2']);
    component.selectOption('o1');
    expect(component.selectedOptionIds).toEqual(['o2']);

    // 空题集提示
    const emptyHttp = createHttp((url) => {
      if (url.includes('getPracticeQuestions')) return { data: { total: 0, items: [] } };
      if (url.includes('getLibraryList')) return { data: [] };
      return { data: null };
    });
    const emptySetup = setupStudy(emptyHttp);
    emptySetup.component.ngOnInit();
    emptySetup.component.startPractice('wrong');
    expect(emptySetup.message.info).toHaveBeenCalledWith('study.noPracticeQuestions');
  });

  it('AI 模拟面试：生成、评估、加入题库与校验', () => {
    const http = createHttp(
      (url) => {
        if (url.includes('getLibraryList')) return { data: libraries };
        if (url.includes('getStats')) return { data: stats };
        if (url.includes('getQuestionList')) return { data: { total: 0, items: [] } };
        return undefined;
      },
      (url) => {
        if (url.includes('generateQuestion')) {
          return {
            data: {
              question: 'Redis 为什么快？',
              referenceAnswer: '内存存储 + 单线程 + IO 多路复用',
              keyPoints: ['内存', '单线程', 'IO 多路复用'],
            },
          };
        }
        if (url.includes('evaluateAnswer')) {
          return {
            data: { score: 85, verdict: '回答不错', strengths: ['要点完整'], improvements: ['补充细节'], sampleAnswer: '参考' },
          };
        }
        return undefined;
      }
    );
    const { component, message } = setupStudy(http);
    component.ngOnInit();
    component.interviewForm.role = ' ';
    component.interviewForm.topic = ' ';
    component.generateInterviewQuestion();
    expect(message.warning).toHaveBeenCalledWith('study.interviewTopicRequired');

    component.interviewForm.role = '后端工程师';
    component.interviewForm.topic = 'Redis';
    component.generateInterviewQuestion();
    expect(component.generatedQuestion?.question).toBe('Redis 为什么快？');
    component.evaluateInterviewAnswer();
    expect(message.warning).toHaveBeenCalledWith('study.answerRequired');
    component.interviewAnswer = '因为基于内存';
    component.evaluateInterviewAnswer();
    expect(component.evaluation?.score).toBe(85);
    component.saveGeneratedToBank();
    expect(http.post).toHaveBeenCalledWith('study/saveQuestion', expect.objectContaining({ type: 'short' }), expect.anything());

    // 没有题库时加入失败
    component.libraries = [];
    component.questionForm.libraryId = '';
    component.saveGeneratedToBank();
    expect(message.warning).toHaveBeenCalledWith('study.needLibraryFirst');
  });

  it('StudyService 封装接口', () => {
    const http = createHttp(() => ({ data: { total: 0, items: [] } }));
    TestBed.resetTestingModule();
    TestBed.configureTestingModule({ providers: [{ provide: HttpClient, useValue: http }] });
    const service = TestBed.runInInjectionContext(() => new StudyService());
    componentServiceSmoke(service, http);
  });
});

function componentServiceSmoke(service: StudyService, http: HttpMocks): void {
  service.getLibraryList().subscribe();
  service.saveLibrary({ name: '题库' }).subscribe();
  service.removeLibrary('l1').subscribe();
  service.getQuestionList({ libraryId: 'l1', keyword: 'k' }).subscribe();
  service.saveQuestion({}).subscribe();
  service.removeQuestion('q1').subscribe();
  service.getPracticeQuestions({ mode: 'random' }).subscribe();
  service.submitAnswer({ questionID: 'q1' }).subscribe();
  service.getWrongBook('l1').subscribe();
  service.getStats(7).subscribe();
  service.generateInterviewQuestion({ topic: 'Redis' }).subscribe();
  service.evaluateInterviewAnswer({ question: 'q', answer: 'a' }).subscribe();
  expect(http.get).toHaveBeenCalledWith('study/getWrongBook', expect.anything());
  expect(http.post).toHaveBeenCalledWith('aiInterview/evaluateAnswer', expect.anything(), expect.anything());
}

describe('系统状态页', () => {
  it('加载状态、格式化运行时间与销毁定时器', () => {
    const statusService = {
      getStatus: vi.fn(() =>
        of({
          data: {
            serverTime: '2026-12-24T10:00:00',
            uptimeSeconds: 90061,
            environment: 'Development',
            runtimeVersion: '.NET 10',
            appVersion: '1.0.0',
            workingSetMb: 120.5,
            managedMemoryMb: 42.1,
            gen0Collections: 1,
            gen1Collections: 2,
            gen2Collections: 3,
            threadCount: 12,
            dbProvider: 'Microsoft.EntityFrameworkCore.Sqlite',
            dbConnected: true,
            dbLatencyMs: 1.2,
            articleCount: 5,
            commentCount: 3,
            userCount: 2,
            diaryCount: 1,
            aiConfigured: true,
            mailConfigured: false,
            scheduledPublisherLastRun: '2026-12-24T09:59:00',
            scheduledPublisherLastCount: 2,
          },
        })
      ),
    };
    TestBed.resetTestingModule();
    TestBed.configureTestingModule({
      providers: [{ provide: SystemStatusService, useValue: statusService }],
    });
    const component = TestBed.runInInjectionContext(() => new SystemStatusComponent());
    component.ngOnInit();
    expect(statusService.getStatus).toHaveBeenCalled();
    expect(component.status?.articleCount).toBe(5);
    expect(component.lastLoaded).toBeTruthy();
    expect(component.formatUptime(90061)).toBe('1d 01:01:01');
    expect(component.formatUptime(61)).toBe('00:01:01');
    expect(component.formatUptime(undefined)).toBe('00:00:00');
    component.load();
    component.ngOnDestroy();

    // 出错时清空状态
    const failing = {
      getStatus: vi.fn(() => throwError(() => new Error('boom'))),
    };
    TestBed.resetTestingModule();
    TestBed.configureTestingModule({
      providers: [{ provide: SystemStatusService, useValue: failing }],
    });
    const failed = TestBed.runInInjectionContext(() => new SystemStatusComponent());
    failed.status = null;
    failed.load();
    expect(failed.status).toBeNull();
    failed.ngOnDestroy();
  });
});
