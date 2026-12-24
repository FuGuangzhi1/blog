import { DatePipe, NgClass, NgFor, NgIf } from '@angular/common';
import { Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { finalize } from 'rxjs';
import { NzButtonComponent } from 'ng-zorro-antd/button';
import { NzEmptyComponent } from 'ng-zorro-antd/empty';
import { NzFormControlComponent, NzFormItemComponent, NzFormLabelComponent } from 'ng-zorro-antd/form';
import { NzInputDirective } from 'ng-zorro-antd/input';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzModalComponent, NzModalContentDirective } from 'ng-zorro-antd/modal';
import { NzPopconfirmDirective } from 'ng-zorro-antd/popconfirm';
import { NzOptionComponent, NzSelectComponent } from 'ng-zorro-antd/select';
import { NzSpinComponent } from 'ng-zorro-antd/spin';
import { I18nService } from 'src/shared/i18n/i18n.service';
import {
  AiInterviewEvaluation,
  AiInterviewQuestion,
  StudyAnswerResult,
  StudyLibrary,
  StudyPracticeQuestion,
  StudyQuestion,
  StudyService,
  StudyStats,
} from 'src/shared/services/study.service';
import { TranslatePipe } from '../../../shared/i18n/translate.pipe';

// 新增人：fgz
// 新增时间：2026-12-24 11:00
// 新增内容：面试刷题页。提供刷题练习（随机/错题本/到期复习）、题库与题目管理、
//           学习统计、AI 模拟面试（生成面试题 + 评估回答 + 加入题库）。
interface QuestionAnswerForm {
  content: string;
  isCorrect: boolean;
}

@Component({
  selector: 'app-study',
  templateUrl: './study.component.html',
  styleUrls: ['./study.component.scss'],
  imports: [
    DatePipe,
    NgClass,
    NgFor,
    NgIf,
    FormsModule,
    NzButtonComponent,
    NzEmptyComponent,
    NzFormControlComponent,
    NzFormItemComponent,
    NzFormLabelComponent,
    NzInputDirective,
    NzModalComponent,
    NzModalContentDirective,
    NzPopconfirmDirective,
    NzOptionComponent,
    NzSelectComponent,
    NzSpinComponent,
    TranslatePipe,
  ],
})
export class StudyComponent implements OnInit {
  private readonly studyService = inject(StudyService);
  private readonly message = inject(NzMessageService);
  private readonly i18n = inject(I18nService);

  public activeTab: 'practice' | 'manage' | 'interview' = 'practice';
  public libraries: StudyLibrary[] = [];
  public selectedLibraryId = '';
  public stats: StudyStats | null = null;
  public loadingStats = false;
  public loadingLibraries = false;

  // 刷题练习
  public practiceMode: 'random' | 'wrong' | 'review' = 'random';
  public practiceQuestions: StudyPracticeQuestion[] = [];
  public practiceIndex = 0;
  public practiceLoading = false;
  public selectedOptionIds: string[] = [];
  public shortAnswer = '';
  public submitResult: StudyAnswerResult | null = null;
  public selfCheckPending = false;
  public submitting = false;

  // 题库与题目管理
  public questions: StudyQuestion[] = [];
  public loadingQuestions = false;
  public questionKeyword = '';
  public libraryModalVisible = false;
  public editingLibraryId = '';
  public libraryFormName = '';
  public savingLibrary = false;
  public questionModalVisible = false;
  public editingQuestionId = '';
  public savingQuestion = false;
  public questionForm = {
    libraryId: '',
    name: '',
    type: 'single',
    difficulty: 1,
    analysis: '',
    answers: [
      { content: '', isCorrect: true },
      { content: '', isCorrect: false },
    ] as QuestionAnswerForm[],
  };

  // AI 模拟面试
  public interviewForm = {
    role: '后端工程师',
    topic: '综合技术',
    difficulty: 3,
  };
  public generating = false;
  public generatedQuestion: AiInterviewQuestion | null = null;
  public interviewAnswer = '';
  public evaluating = false;
  public evaluation: AiInterviewEvaluation | null = null;
  public savingGenerated = false;

  public ngOnInit(): void {
    this.loadLibraries();
    this.loadStats();
    this.loadQuestions();
  }

  public get currentQuestion(): StudyPracticeQuestion | null {
    return this.practiceQuestions[this.practiceIndex] ?? null;
  }

  public loadLibraries(): void {
    this.loadingLibraries = true;
    this.studyService
      .getLibraryList()
      .pipe(finalize(() => (this.loadingLibraries = false)))
      .subscribe({
        next: ({ data }) => {
          this.libraries = Array.isArray(data) ? data : [];
          if (!this.questionForm.libraryId && this.libraries.length > 0) {
            this.questionForm.libraryId = this.libraries[0].id;
          }
        },
        error: () => (this.libraries = []),
      });
  }

  public loadStats(): void {
    this.loadingStats = true;
    this.studyService
      .getStats(14)
      .pipe(finalize(() => (this.loadingStats = false)))
      .subscribe({
        next: ({ data }) => (this.stats = data ?? null),
        error: () => (this.stats = null),
      });
  }

  public loadQuestions(): void {
    this.loadingQuestions = true;
    const params: { libraryId?: string; keyword?: string; page?: number; size?: number } = {
      page: 1,
      size: 200,
    };
    if (this.selectedLibraryId) {
      params.libraryId = this.selectedLibraryId;
    }
    if (this.questionKeyword.trim()) {
      params.keyword = this.questionKeyword.trim();
    }
    this.studyService
      .getQuestionList(params)
      .pipe(finalize(() => (this.loadingQuestions = false)))
      .subscribe({
        next: ({ data }) => (this.questions = data?.items ?? []),
        error: () => (this.questions = []),
      });
  }

  public onLibraryFilterChange(): void {
    this.loadQuestions();
    this.practiceQuestions = [];
    this.submitResult = null;
    this.selfCheckPending = false;
  }

  public startPractice(mode: 'random' | 'wrong' | 'review' = this.practiceMode): void {
    this.practiceMode = mode;
    this.practiceQuestions = [];
    this.practiceIndex = 0;
    this.selectedOptionIds = [];
    this.shortAnswer = '';
    this.submitResult = null;
    this.selfCheckPending = false;
    this.practiceLoading = true;
    const params: { libraryId?: string; mode: string; size: number } = { mode, size: 10 };
    if (this.selectedLibraryId) {
      params.libraryId = this.selectedLibraryId;
    }
    this.studyService
      .getPracticeQuestions(params)
      .pipe(finalize(() => (this.practiceLoading = false)))
      .subscribe({
        next: ({ data }) => {
          this.practiceQuestions = data?.items ?? [];
          if (this.practiceQuestions.length === 0) {
            this.message.info(this.i18n.t('study.noPracticeQuestions'));
          }
        },
        error: () => (this.practiceQuestions = []),
      });
  }

  public selectOption(optionId: string): void {
    if (this.submitResult) {
      return;
    }
    const type = this.currentQuestion?.type ?? 'single';
    if (type === 'multiple') {
      this.selectedOptionIds = this.selectedOptionIds.includes(optionId)
        ? this.selectedOptionIds.filter((id) => id !== optionId)
        : [...this.selectedOptionIds, optionId];
    } else {
      this.selectedOptionIds = [optionId];
    }
  }

  public isOptionSelected(optionId: string): boolean {
    return this.selectedOptionIds.includes(optionId);
  }

  public isOptionCorrect(optionId: string): boolean {
    return Boolean(this.submitResult?.correctAnswerIDs?.includes(optionId));
  }

  public isOptionWrong(optionId: string): boolean {
    return Boolean(
      this.submitResult &&
        this.selectedOptionIds.includes(optionId) &&
        !this.submitResult.correctAnswerIDs?.includes(optionId)
    );
  }

  public submitCurrent(): void {
    const question = this.currentQuestion;
    if (!question || this.submitting) {
      return;
    }
    const type = question.type ?? 'single';
    if (type === 'short' && !this.shortAnswer.trim()) {
      this.message.warning(this.i18n.t('study.answerRequired'));
      return;
    }
    if (type !== 'short' && this.selectedOptionIds.length === 0) {
      this.message.warning(this.i18n.t('study.selectRequired'));
      return;
    }
    this.submitting = true;
    this.studyService
      .submitAnswer({
        questionID: question.id,
        selectedAnswerIDs: this.selectedOptionIds,
        answerText: this.shortAnswer.trim() || undefined,
        mode: this.practiceMode,
      })
      .pipe(finalize(() => (this.submitting = false)))
      .subscribe({
        next: ({ data }) => {
          if (!data) {
            return;
          }
          this.submitResult = data;
          this.selfCheckPending = data.requiresSelfCheck;
          if (!data.requiresSelfCheck) {
            this.loadStats();
          }
        },
      });
  }

  public selfEvaluate(correct: boolean): void {
    const question = this.currentQuestion;
    if (!question || this.submitting) {
      return;
    }
    this.submitting = true;
    this.studyService
      .submitAnswer({
        questionID: question.id,
        answerText: this.shortAnswer.trim() || undefined,
        selfCorrect: correct,
        mode: this.practiceMode,
      })
      .pipe(finalize(() => (this.submitting = false)))
      .subscribe({
        next: ({ data }) => {
          if (!data) {
            return;
          }
          this.submitResult = data;
          this.selfCheckPending = false;
          this.loadStats();
        },
      });
  }

  public nextQuestion(): void {
    if (this.practiceIndex + 1 < this.practiceQuestions.length) {
      this.practiceIndex += 1;
      this.selectedOptionIds = [];
      this.shortAnswer = '';
      this.submitResult = null;
      this.selfCheckPending = false;
      return;
    }
    this.practiceQuestions = [];
    this.practiceIndex = 0;
    this.selectedOptionIds = [];
    this.shortAnswer = '';
    this.submitResult = null;
    this.selfCheckPending = false;
    this.message.success(this.i18n.t('study.roundComplete'));
    this.loadStats();
  }

  public typeLabel(type?: string): string {
    if (type === 'multiple') {
      return this.i18n.t('study.typeMultiple');
    }
    if (type === 'short') {
      return this.i18n.t('study.typeShort');
    }
    return this.i18n.t('study.typeSingle');
  }

  public difficultyLabel(difficulty?: number): string {
    const value = Math.min(5, Math.max(1, difficulty ?? 1));
    return `${this.i18n.t('study.difficultyLabel')} ${value}`;
  }

  public openLibraryCreate(): void {
    this.editingLibraryId = '';
    this.libraryFormName = '';
    this.libraryModalVisible = true;
  }

  public openLibraryEdit(library: StudyLibrary): void {
    this.editingLibraryId = library.id;
    this.libraryFormName = library.name ?? '';
    this.libraryModalVisible = true;
  }

  public saveLibrary(): void {
    if (!this.libraryFormName.trim()) {
      this.message.warning(this.i18n.t('study.libraryNameRequired'));
      return;
    }
    this.savingLibrary = true;
    this.studyService
      .saveLibrary({
        id: this.editingLibraryId || undefined,
        name: this.libraryFormName.trim(),
      })
      .pipe(finalize(() => (this.savingLibrary = false)))
      .subscribe({
        next: ({ data }) => {
          this.message.success(this.i18n.t('study.saveSuccess'));
          this.libraryModalVisible = false;
          if (!this.questionForm.libraryId && data?.id) {
            this.questionForm.libraryId = data.id;
          }
          this.loadLibraries();
        },
      });
  }

  public removeLibrary(id: string): void {
    this.studyService.removeLibrary(id).subscribe({
      next: () => {
        this.message.success(this.i18n.t('study.deleteSuccess'));
        if (this.selectedLibraryId === id) {
          this.selectedLibraryId = '';
        }
        this.loadLibraries();
        this.loadQuestions();
        this.loadStats();
      },
    });
  }

  public selectLibrary(libraryId: string): void {
    this.selectedLibraryId = libraryId;
    this.loadQuestions();
  }

  public openQuestionCreate(): void {
    this.editingQuestionId = '';
    this.questionForm = {
      libraryId: this.selectedLibraryId || this.libraries[0]?.id || '',
      name: '',
      type: 'single',
      difficulty: 1,
      analysis: '',
      answers: [
        { content: '', isCorrect: true },
        { content: '', isCorrect: false },
      ],
    };
    this.questionModalVisible = true;
  }

  public openQuestionEdit(question: StudyQuestion): void {
    this.editingQuestionId = question.id;
    const answers: QuestionAnswerForm[] = (question.answers ?? []).map((answer) => ({
      content: answer.content ?? '',
      isCorrect: answer.isCorrect,
    }));
    if (answers.length === 0) {
      answers.push({ content: '', isCorrect: true });
    }
    this.questionForm = {
      libraryId: question.libraryId,
      name: question.name ?? '',
      type: question.type ?? 'single',
      difficulty: question.difficulty ?? 1,
      analysis: question.analysis ?? '',
      answers,
    };
    this.questionModalVisible = true;
  }

  public addAnswerOption(): void {
    this.questionForm.answers = [...this.questionForm.answers, { content: '', isCorrect: false }];
  }

  public removeAnswerOption(index: number): void {
    if (this.questionForm.answers.length <= 2) {
      return;
    }
    this.questionForm.answers = this.questionForm.answers.filter((_, idx) => idx !== index);
  }

  public selectSingleCorrect(index: number): void {
    this.questionForm.answers = this.questionForm.answers.map((answer, idx) => ({
      ...answer,
      isCorrect: idx === index,
    }));
  }

  public onQuestionTypeChange(): void {
    if (this.questionForm.type === 'short') {
      const reference = this.questionForm.answers.find((answer) => answer.isCorrect) ?? this.questionForm.answers[0];
      this.questionForm.answers = [{ content: reference?.content ?? '', isCorrect: true }];
    } else if (this.questionForm.answers.length < 2) {
      this.questionForm.answers = [
        ...this.questionForm.answers,
        { content: '', isCorrect: false },
        { content: '', isCorrect: false },
      ].slice(0, 2);
    }
  }

  public saveQuestion(): void {
    if (!this.questionForm.libraryId) {
      this.message.warning(this.i18n.t('study.libraryRequired'));
      return;
    }
    if (!this.questionForm.name.trim()) {
      this.message.warning(this.i18n.t('study.questionNameRequired'));
      return;
    }
    const answers =
      this.questionForm.type === 'short'
        ? [{ content: this.questionForm.answers[0]?.content ?? '', isCorrect: true }]
        : this.questionForm.answers.map((answer) => ({
            content: answer.content,
            isCorrect: answer.isCorrect,
          }));
    if (this.questionForm.type === 'short') {
      if (!answers[0].content.trim()) {
        this.message.warning(this.i18n.t('study.answerContentRequired'));
        return;
      }
    } else {
      const valid = answers.filter((answer) => answer.content.trim().length > 0);
      if (valid.length < 2) {
        this.message.warning(this.i18n.t('study.optionsRequired'));
        return;
      }
      if (!valid.some((answer) => answer.isCorrect)) {
        this.message.warning(this.i18n.t('study.correctRequired'));
        return;
      }
      if (this.questionForm.type === 'single' && valid.filter((answer) => answer.isCorrect).length !== 1) {
        this.message.warning(this.i18n.t('study.singleCorrectRequired'));
        return;
      }
    }

    this.savingQuestion = true;
    this.studyService
      .saveQuestion({
        id: this.editingQuestionId || undefined,
        libraryID: this.questionForm.libraryId,
        name: this.questionForm.name.trim(),
        type: this.questionForm.type,
        difficulty: Number(this.questionForm.difficulty) || 1,
        analysis: this.questionForm.analysis.trim(),
        answers,
      })
      .pipe(finalize(() => (this.savingQuestion = false)))
      .subscribe({
        next: () => {
          this.message.success(this.i18n.t('study.saveSuccess'));
          this.questionModalVisible = false;
          this.loadQuestions();
          this.loadLibraries();
          this.loadStats();
        },
      });
  }

  public removeQuestion(id: string): void {
    this.studyService.removeQuestion(id).subscribe({
      next: () => {
        this.message.success(this.i18n.t('study.deleteSuccess'));
        this.loadQuestions();
        this.loadLibraries();
        this.loadStats();
      },
    });
  }

  public generateInterviewQuestion(): void {
    if (!this.interviewForm.role.trim() && !this.interviewForm.topic.trim()) {
      this.message.warning(this.i18n.t('study.interviewTopicRequired'));
      return;
    }
    this.generating = true;
    this.evaluation = null;
    this.studyService
      .generateInterviewQuestion({
        role: this.interviewForm.role.trim() || undefined,
        topic: this.interviewForm.topic.trim() || undefined,
        difficulty: Number(this.interviewForm.difficulty) || 3,
      })
      .pipe(finalize(() => (this.generating = false)))
      .subscribe({
        next: ({ data }) => {
          this.generatedQuestion = data ?? null;
          this.interviewAnswer = '';
        },
        error: () => (this.generatedQuestion = null),
      });
  }

  public evaluateInterviewAnswer(): void {
    if (!this.generatedQuestion) {
      this.message.warning(this.i18n.t('study.generateQuestionFirst'));
      return;
    }
    if (!this.interviewAnswer.trim()) {
      this.message.warning(this.i18n.t('study.answerRequired'));
      return;
    }
    this.evaluating = true;
    this.studyService
      .evaluateInterviewAnswer({
        role: this.interviewForm.role.trim() || undefined,
        question: this.generatedQuestion.question,
        answer: this.interviewAnswer.trim(),
      })
      .pipe(finalize(() => (this.evaluating = false)))
      .subscribe({
        next: ({ data }) => (this.evaluation = data ?? null),
        error: () => (this.evaluation = null),
      });
  }

  public saveGeneratedToBank(): void {
    if (!this.generatedQuestion) {
      return;
    }
    const libraryId = this.questionForm.libraryId || this.libraries[0]?.id || '';
    if (!libraryId) {
      this.message.warning(this.i18n.t('study.needLibraryFirst'));
      return;
    }
    this.savingGenerated = true;
    this.studyService
      .saveQuestion({
        libraryID: libraryId,
        name: this.generatedQuestion.question,
        type: 'short',
        difficulty: Number(this.interviewForm.difficulty) || 3,
        analysis: (this.generatedQuestion.keyPoints ?? []).join('；'),
        answers: [{ content: this.generatedQuestion.referenceAnswer || '略', isCorrect: true }],
      })
      .pipe(finalize(() => (this.savingGenerated = false)))
      .subscribe({
        next: () => {
          this.message.success(this.i18n.t('study.savedToBank'));
          this.loadQuestions();
          this.loadLibraries();
          this.loadStats();
        },
      });
  }
}
