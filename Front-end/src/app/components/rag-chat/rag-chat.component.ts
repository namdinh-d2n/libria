import { ChangeDetectorRef, Component, ElementRef, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ApiService } from '../../services/api.service';

interface ChatMessage {
  role: 'user' | 'assistant';
  text: string;
  sources?: RagSource[];
}

interface RagSource {
  bookId: number;
  title: string;
  author: string;
  category: string;
  availableCopies: number;
  totalCopies: number;
  location?: string;
  score: number;
}

@Component({
  selector: 'app-rag-chat',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="rag-widget">
      <button class="rag-fab" (click)="toggle()" [title]="isOpen ? 'Đóng trợ lý AI' : 'Hỏi trợ lý AI Libria'">
        <span *ngIf="!isOpen"><i class="bi bi-book-half me-1"></i> Trợ lý Libria</span>
        <span *ngIf="isOpen">✕</span>
      </button>

      <div class="rag-drawer" *ngIf="isOpen">
        <div class="rag-header">
          <div>
            <strong>Trợ lý Thư viện AI</strong>
            <div class="rag-subtitle">Tìm sách theo nghĩa + từ khóa, tồn kho realtime</div>
          </div>
          <button class="rag-reindex-btn" (click)="reindex()" [disabled]="isLoading" title="Cập nhật lại chỉ mục sách">
            ↻
          </button>
        </div>

        <div class="rag-messages" #msgBox>
          <div *ngIf="messages.length === 0" class="rag-empty">
            <p>Xin chào! Bạn cần tìm sách hay hỏi thông tin gì trong thư viện?</p>
            <div class="rag-suggestions">
              <button *ngFor="let q of suggestions" (click)="sendQuestion(q)">{{ q }}</button>
            </div>
          </div>

          <div *ngFor="let msg of messages" class="rag-msg" [class.user]="msg.role === 'user'" [class.assistant]="msg.role === 'assistant'">
            <div class="rag-bubble">{{ msg.text }}</div>
            <div class="rag-sources" *ngIf="msg.sources && msg.sources.length > 0">
              <div class="rag-sources-title">Nguồn đã truy xuất</div>
              <button type="button" class="rag-source-card" *ngFor="let s of msg.sources" (click)="openCatalog()">
                <div class="source-title">{{ s.title }}</div>
                <div class="source-meta">{{ s.author }} • {{ s.category }} • Còn {{ s.availableCopies }}/{{ s.totalCopies }} ({{ s.location }})</div>
                <div class="source-score">Độ liên quan {{ (s.score * 100) | number:'1.0-0' }}%</div>
              </button>
            </div>
          </div>

          <div *ngIf="isLoading" class="rag-msg assistant">
            <div class="rag-bubble loading">Đang truy xuất sách liên quan và soạn câu trả lời...</div>
          </div>
        </div>

        <form class="rag-input-row" (ngSubmit)="sendQuestion()">
          <input
            type="text"
            [(ngModel)]="inputText"
            name="question"
            placeholder="Nhập câu hỏi về sách..."
            [disabled]="isLoading"
          />
          <button type="submit" [disabled]="isLoading || !inputText.trim()">Gửi</button>
        </form>
      </div>
    </div>
  `,
  styles: [`
    .rag-widget { position: fixed; bottom: 24px; right: 24px; z-index: 1000; font-family: inherit; }
    .rag-fab {
      background: linear-gradient(135deg, #059669, #10b981);
      color: #fff; border: none; border-radius: 999px;
      padding: 12px 20px; font-weight: 600; cursor: pointer;
      box-shadow: 0 8px 24px rgba(37, 99, 235, 0.35);
    }
    .rag-drawer {
      position: fixed; bottom: 80px; right: 24px; width: 380px; max-width: calc(100vw - 32px);
      height: 520px; max-height: calc(100vh - 110px);
      background: #fff; border-radius: 16px; border: 1px solid #e2e8f0;
      box-shadow: 0 16px 40px rgba(15, 23, 42, 0.18);
      display: flex; flex-direction: column; overflow: hidden;
    }
    .rag-header {
      padding: 14px 16px; background: #1e293b; color: #fff;
      display: flex; justify-content: space-between; align-items: center;
    }
    .rag-subtitle { font-size: 12px; color: #94a3b8; }
    .rag-reindex-btn {
      background: rgba(255,255,255,0.12); color: #fff; border: none;
      border-radius: 8px; width: 32px; height: 32px; cursor: pointer; font-size: 16px;
    }
    .rag-messages { flex: 1; padding: 14px; overflow-y: auto; display: flex; flex-direction: column; gap: 12px; background: #f8fafc; }
    .rag-empty { color: #475569; font-size: 14px; }
    .rag-suggestions { display: flex; flex-direction: column; gap: 6px; margin-top: 10px; }
    .rag-suggestions button {
      text-align: left; background: #fff; border: 1px solid #cbd5e1; border-radius: 8px;
      padding: 8px 10px; font-size: 13px; cursor: pointer; color: #1e293b;
    }
    .rag-suggestions button:hover { background: #eff6ff; border-color: #93c5fd; }
    .rag-msg { display: flex; flex-direction: column; gap: 6px; }
    .rag-msg.user { align-items: flex-end; }
    .rag-msg.assistant { align-items: flex-start; }
    .rag-bubble {
      max-width: 85%; padding: 10px 12px; border-radius: 12px; font-size: 14px;
      line-height: 1.45; white-space: pre-wrap;
    }
    .rag-msg.user .rag-bubble { background: #2563eb; color: #fff; border-bottom-right-radius: 4px; }
    .rag-msg.assistant .rag-bubble { background: #fff; color: #0f172a; border: 1px solid #e2e8f0; border-bottom-left-radius: 4px; }
    .rag-bubble.loading { color: #64748b; font-style: italic; }
    .rag-sources { width: 100%; display: flex; flex-direction: column; gap: 6px; }
    .rag-sources-title { font-size: 11px; font-weight: 600; color: #64748b; text-transform: uppercase; }
    .rag-source-card {
      background: #fff; border: 1px solid #e2e8f0; border-radius: 8px; padding: 8px 10px; font-size: 12px;
      text-align: left; cursor: pointer; width: 100%;
    }
    .rag-source-card:hover { border-color: #93c5fd; background: #f8fbff; }
    .source-title { font-weight: 600; color: #0f172a; }
    .source-meta { color: #64748b; margin-top: 2px; }
    .source-score { color: #2563eb; margin-top: 4px; font-weight: 600; }
    .rag-input-row {
      display: flex; gap: 8px; padding: 10px 12px; border-top: 1px solid #e2e8f0; background: #fff;
    }
    .rag-input-row input {
      flex: 1; border: 1px solid #cbd5e1; border-radius: 8px; padding: 8px 12px; font-size: 14px; outline: none;
    }
    .rag-input-row button {
      background: #2563eb; color: #fff; border: none; border-radius: 8px; padding: 0 16px; font-weight: 600; cursor: pointer;
    }
    .rag-input-row button:disabled { opacity: 0.5; cursor: not-allowed; }
  `]
})
export class RagChatComponent {
  @ViewChild('msgBox') private msgBox?: ElementRef<HTMLDivElement>;

  isOpen = false;
  isLoading = false;
  inputText = '';
  messages: ChatMessage[] = [];

  suggestions = [
    'Gợi ý cho tôi một vài cuốn sách hay đang có sẵn',
    'Thư viện có sách nào về lập trình hoặc công nghệ không?',
    'Tìm sách văn học Việt Nam đang sẵn sàng để mượn',
    'Hướng dẫn nghiệp vụ quét mã & quy định thư viện'
  ];

  constructor(
    private apiService: ApiService,
    private router: Router,
    private cdr: ChangeDetectorRef
  ) {}

  toggle(): void {
    this.isOpen = !this.isOpen;
    this.cdr.detectChanges();
    if (this.isOpen) this.scrollToBottom();
  }

  openCatalog(): void {
    this.router.navigate(['/catalog']);
  }

  sendQuestion(preset?: string): void {
    const q = (preset ?? this.inputText).trim();
    if (!q || this.isLoading) return;

    this.messages.push({ role: 'user', text: q });
    if (!preset) this.inputText = '';
    this.isLoading = true;
    this.cdr.detectChanges();
    this.scrollToBottom();

    this.apiService.askRag(q, 5).subscribe({
      next: (res: any) => {
        const answer = res?.answer ?? res?.Answer ?? 'Không có nội dung phản hồi.';
        const rawSources = res?.sources ?? res?.Sources ?? [];
        const sources: RagSource[] = rawSources
          .map((s: any) => ({
            bookId: s?.bookId ?? s?.BookId ?? 0,
            title: s?.title ?? s?.Title ?? '',
            author: s?.author ?? s?.Author ?? '',
            category: s?.category ?? s?.Category ?? '',
            availableCopies: s?.availableCopies ?? s?.AvailableCopies ?? 0,
            totalCopies: s?.totalCopies ?? s?.TotalCopies ?? 0,
            location: s?.location ?? s?.Location,
            score: s?.score ?? s?.Score ?? 0
          }))
          .filter((s: RagSource) => s.score >= 0.3);

        this.messages.push({ role: 'assistant', text: answer, sources });
        this.isLoading = false;
        this.cdr.detectChanges();
        this.scrollToBottom();
      },
      error: (err: any) => {
        const msg = err?.error?.message || err?.error?.Message || 'Không thể kết nối tới trợ lý AI. Vui lòng kiểm tra backend.';
        this.messages.push({ role: 'assistant', text: msg });
        this.isLoading = false;
        this.cdr.detectChanges();
        this.scrollToBottom();
      }
    });
  }

  reindex(): void {
    if (this.isLoading) return;
    this.isLoading = true;
    this.cdr.detectChanges();

    this.apiService.reindexRag().subscribe({
      next: (res: any) => {
        this.messages.push({ role: 'assistant', text: res?.message ?? res?.Message ?? 'Đã cập nhật chỉ mục.' });
        this.isLoading = false;
        this.cdr.detectChanges();
        this.scrollToBottom();
      },
      error: (err: any) => {
        const msg = err?.error?.message || err?.error?.Message || 'Lỗi khi cập nhật chỉ mục.';
        this.messages.push({ role: 'assistant', text: msg });
        this.isLoading = false;
        this.cdr.detectChanges();
        this.scrollToBottom();
      }
    });
  }

  private scrollToBottom(): void {
    requestAnimationFrame(() => {
      if (this.msgBox?.nativeElement) {
        this.msgBox.nativeElement.scrollTop = this.msgBox.nativeElement.scrollHeight;
      }
    });
  }
}