import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, catchError, of } from 'rxjs';
import { Book, Category, Publisher, Author, Reader, BorrowSlip, DashboardSummary } from '../models/library.models';

@Injectable({
  providedIn: 'root'
})
export class ApiService {
  private baseUrl = 'http://localhost:5000/api';

  constructor(private http: HttpClient) {}

  // --- DASHBOARD ---
  getDashboardSummary(): Observable<DashboardSummary> {
    return this.http.get<DashboardSummary>(`${this.baseUrl}/dashboard/summary`).pipe(
      catchError(() => of(this.getMockDashboard()))
    );
  }

  getSystemHealth(): Observable<any> {
    return this.http.get<any>('http://localhost:5000/health').pipe(
      catchError(() => of({ status: 'unreachable', environment: 'Unknown', uptimeSeconds: 0, database: { provider: 'Unknown', connected: false }, memoryUsageMb: 0, timestamp: new Date().toISOString() }))
    );
  }

  // --- NOTIFICATIONS ---
  getNotifications(role: string): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/notifications`, { params: { role } }).pipe(
      catchError(() => of([]))
    );
  }

  markNotificationAsRead(id: number): Observable<any> {
    return this.http.put(`${this.baseUrl}/notifications/${id}/read`, {}).pipe(
      catchError(() => of({ id, isRead: true }))
    );
  }

  markAllNotificationsAsRead(role: string): Observable<any> {
    return this.http.put(`${this.baseUrl}/notifications/read-all`, {}, { params: { role } }).pipe(
      catchError(() => of({}))
    );
  }

  // --- BOOKS ---
  getBooks(search?: string, categoryId?: number, authorId?: number, onlyAvailable?: boolean): Observable<Book[]> {
    let params = new HttpParams();
    if (search) params = params.set('search', search);
    if (categoryId) params = params.set('categoryId', categoryId.toString());
    if (authorId) params = params.set('authorId', authorId.toString());
    if (onlyAvailable) params = params.set('onlyAvailable', 'true');

    return this.http.get<Book[]>(`${this.baseUrl}/books`, { params }).pipe(
      catchError(() => of(this.getMockBooks()))
    );
  }

  getBookById(id: number): Observable<Book | null> {
    return this.http.get<Book>(`${this.baseUrl}/books/${id}`).pipe(
      catchError(() => of(null))
    );
  }

  createBook(book: any): Observable<Book> {
    return this.http.post<Book>(`${this.baseUrl}/books`, book);
  }

  updateBook(id: number, book: any): Observable<Book> {
    return this.http.put<Book>(`${this.baseUrl}/books/${id}`, book);
  }

  deleteBook(id: number): Observable<any> {
    return this.http.delete(`${this.baseUrl}/books/${id}`);
  }

  addBookCopy(bookId: number, barcode: string, location?: string): Observable<any> {
    return this.http.post(`${this.baseUrl}/books/${bookId}/copies`, { barcode, location });
  }

  deleteBookCopy(copyId: number): Observable<any> {
    return this.http.delete(`${this.baseUrl}/books/copies/${copyId}`);
  }

  getCategories(): Observable<Category[]> {
    return this.http.get<Category[]>(`${this.baseUrl}/books/categories`).pipe(
      catchError(() => of([
        { categoryId: 1, categoryName: 'Công nghệ thông tin' },
        { categoryId: 2, categoryName: 'Văn học & Tiểu thuyết' },
        { categoryId: 3, categoryName: 'Khoa học & Kỹ thuật' },
        { categoryId: 4, categoryName: 'Kinh tế & Kỹ năng' }
      ]))
    );
  }

  getPublishers(): Observable<Publisher[]> {
    return this.http.get<Publisher[]>(`${this.baseUrl}/books/publishers`).pipe(
      catchError(() => of([
        { publisherId: 1, publisherName: 'NXB Trẻ' },
        { publisherId: 2, publisherName: 'NXB Giáo Dục Việt Nam' },
        { publisherId: 3, publisherName: 'NXB Kim Đồng' },
        { publisherId: 4, publisherName: 'NXB Tổng Hợp TP.HCM' }
      ]))
    );
  }

  getAuthors(): Observable<Author[]> {
    return this.http.get<Author[]>(`${this.baseUrl}/books/authors`).pipe(
      catchError(() => of([
        { authorId: 1, authorName: 'Robert C. Martin' },
        { authorId: 2, authorName: 'Nguyễn Nhật Ánh' },
        { authorId: 3, authorName: 'Dale Carnegie' },
        { authorId: 4, authorName: 'Andrew S. Tanenbaum' }
      ]))
    );
  }

  // --- READERS ---
  getReaders(search?: string, type?: string, status?: string): Observable<Reader[]> {
    let params = new HttpParams();
    if (search) params = params.set('search', search);
    if (type) params = params.set('type', type);
    if (status) params = params.set('status', status);

    return this.http.get<Reader[]>(`${this.baseUrl}/readers`, { params }).pipe(
      catchError(() => of(this.getMockReaders()))
    );
  }

  getReaderByCard(cardNumber: string): Observable<Reader> {
    return this.http.get<Reader>(`${this.baseUrl}/readers/card/${cardNumber}`);
  }

  createReader(data: any): Observable<Reader> {
    return this.http.post<Reader>(`${this.baseUrl}/readers`, data);
  }

  updateReader(id: number, data: any): Observable<Reader> {
    return this.http.put<Reader>(`${this.baseUrl}/readers/${id}`, data);
  }

  toggleReaderStatus(id: number): Observable<any> {
    return this.http.post(`${this.baseUrl}/readers/${id}/toggle-status`, {});
  }

  payReaderDebt(id: number, amount: number): Observable<any> {
    return this.http.post(`${this.baseUrl}/readers/${id}/pay-debt`, { amount });
  }

  extendReaderCard(id: number, months: number = 12): Observable<any> {
    return this.http.post(`${this.baseUrl}/readers/${id}/extend`, { months });
  }

  // --- BORROW & RETURN ---
  validateBorrow(cardNumber: string, barcodes: string[]): Observable<any> {
    return this.http.post(`${this.baseUrl}/borrow/validate`, { cardNumber, barcodes });
  }

  createBorrowSlip(cardNumber: string, barcodes: string[], notes?: string): Observable<BorrowSlip> {
    return this.http.post<BorrowSlip>(`${this.baseUrl}/borrow/create`, { cardNumber, barcodes, notes });
  }

  returnBook(barcode: string, bookCondition: string, compensationAmount: number = 0, payFineImmediately: boolean = true): Observable<any> {
    return this.http.post(`${this.baseUrl}/borrow/return`, {
      barcode,
      bookCondition,
      compensationAmount,
      payFineImmediately
    });
  }

  getBorrowSlips(status?: string, search?: string): Observable<BorrowSlip[]> {
    let params = new HttpParams();
    if (status) params = params.set('status', status);
    if (search) params = params.set('search', search);

    return this.http.get<BorrowSlip[]>(`${this.baseUrl}/borrow/slips`, { params }).pipe(
      catchError(() => of([]))
    );
  }

  getReaderHistory(readerId: number): Observable<BorrowSlip[]> {
    return this.http.get<BorrowSlip[]>(`${this.baseUrl}/borrow/reader-history/${readerId}`).pipe(
      catchError(() => of([]))
    );
  }

  // --- RAG AI ASSISTANT ---
  askRag(question: string, topK: number = 5): Observable<{
    answer: string;
    sources: {
      bookId: number;
      title: string;
      author: string;
      category: string;
      availableCopies: number;
      totalCopies: number;
      location?: string;
      score: number;
    }[];
  }> {
    return this.http.post<{
      answer: string;
      sources: {
        bookId: number;
        title: string;
        author: string;
        category: string;
        availableCopies: number;
        totalCopies: number;
        location?: string;
        score: number;
      }[];
    }>(`${this.baseUrl}/rag/ask`, { question, topK });
  }

  reindexRag(): Observable<{ message: string; count: number }> {
    return this.http.post<{ message: string; count: number }>(`${this.baseUrl}/rag/reindex`, {});
  }

  // Fallback mocks
  private getMockDashboard(): DashboardSummary {
    return {
      totalBooks: 5,
      totalBookCopies: 11,
      availableCopies: 7,
      totalReaders: 3,
      activeBorrowings: 3,
      overdueBorrowings: 2,
      totalFineCollected: 30000,
      booksByCategory: [
        { categoryName: 'Công nghệ thông tin', bookCount: 2 },
        { categoryName: 'Văn học & Tiểu thuyết', bookCount: 2 },
        { categoryName: 'Kinh tế & Kỹ năng', bookCount: 1 }
      ],
      monthlyBorrowStats: [
        { monthName: 'T06/2026', borrowCount: 12, returnCount: 10 },
        { monthName: 'T07/2026', borrowCount: 15, returnCount: 14 },
        { monthName: 'T08/2026', borrowCount: 18, returnCount: 16 },
        { monthName: 'T09/2026', borrowCount: 25, returnCount: 22 },
        { monthName: 'T10/2026', borrowCount: 30, returnCount: 28 },
        { monthName: 'T11/2026', borrowCount: 22, returnCount: 19 }
      ],
      overdueAlerts: [
        {
          slipId: 2,
          slipCode: 'PM20261102',
          readerName: 'Lê Hoàng Cường',
          cardNumber: 'DG2026003',
          bookTitle: 'Cho Tôi Xin Một Vé Đi Tuổi Thơ',
          barcode: 'BC-VT001',
          dueDate: new Date(Date.now() - 3 * 86400000).toISOString(),
          overdueDays: 3,
          estimatedFine: 15000
        }
      ]
    };
  }

  private getMockBooks(): Book[] {
    return [
      {
        bookId: 1,
        isbn: '978-0132350884',
        title: 'Clean Code - Nghệ Thuật Viết Code Sạch',
        description: 'Cẩm nang hướng dẫn lập trình viên viết code chuyên nghiệp, dễ đọc và dễ bảo trì.',
        categoryId: 1,
        categoryName: 'Công nghệ thông tin',
        publisherId: 2,
        publisherName: 'NXB Giáo Dục Việt Nam',
        authorId: 1,
        authorName: 'Robert C. Martin',
        publishYear: 2021,
        pageCount: 464,
        imageUrl: 'https://images.unsplash.com/photo-1532012164546-f432f2e3edd4?w=500&auto=format&fit=crop&q=60',
        totalCopies: 3,
        availableCopies: 2,
        copies: [
          { copyId: 1, bookId: 1, barcode: 'BC-CC001', status: 'Sẵn sàng', location: 'Kệ IT-01' },
          { copyId: 2, bookId: 1, barcode: 'BC-CC002', status: 'Đang mượn', location: 'Kệ IT-01' },
          { copyId: 3, bookId: 1, barcode: 'BC-CC003', status: 'Sẵn sàng', location: 'Kệ IT-01' }
        ]
      },
      {
        bookId: 2,
        isbn: '978-6041088435',
        title: 'Cho Tôi Xin Một Vé Đi Tuổi Thơ',
        description: 'Truyện dài đoạt giải thưởng Văn học ASEAN của nhà văn Nguyễn Nhật Ánh.',
        categoryId: 2,
        categoryName: 'Văn học & Tiểu thuyết',
        publisherId: 1,
        publisherName: 'NXB Trẻ',
        authorId: 2,
        authorName: 'Nguyễn Nhật Ánh',
        publishYear: 2022,
        pageCount: 212,
        imageUrl: 'https://images.unsplash.com/photo-1544716278-ca5e3f4abd8c?w=500&auto=format&fit=crop&q=60',
        totalCopies: 2,
        availableCopies: 1,
        copies: [
          { copyId: 4, bookId: 2, barcode: 'BC-VT001', status: 'Đang mượn', location: 'Kệ VH-03' },
          { copyId: 5, bookId: 2, barcode: 'BC-VT002', status: 'Sẵn sàng', location: 'Kệ VH-03' }
        ]
      },
      {
        bookId: 3,
        isbn: '978-6045624739',
        title: 'Đắc Nhân Tâm (How to Win Friends and Influence People)',
        description: 'Cuốn sách nghệ thuật thu phục lòng người và dẫn lối đến thành công.',
        categoryId: 4,
        categoryName: 'Kinh tế & Kỹ năng',
        publisherId: 4,
        publisherName: 'NXB Tổng Hợp TP.HCM',
        authorId: 3,
        authorName: 'Dale Carnegie',
        publishYear: 2023,
        pageCount: 320,
        imageUrl: 'https://images.unsplash.com/photo-1512820790803-83ca734da794?w=500&auto=format&fit=crop&q=60',
        totalCopies: 2,
        availableCopies: 1,
        copies: [
          { copyId: 6, bookId: 3, barcode: 'BC-DNT001', status: 'Sẵn sàng', location: 'Kệ KN-02' },
          { copyId: 7, bookId: 3, barcode: 'BC-DNT002', status: 'Đang mượn', location: 'Kệ KN-02' }
        ]
      }
    ];
  }

  private getMockReaders(): Reader[] {
    return [
      {
        readerId: 1,
        userId: 3,
        cardNumber: 'DG2026001',
        fullName: 'Nguyễn Văn An',
        email: 'an.nguyen@student.edu.vn',
        phone: '0987654321',
        readerType: 'Học sinh',
        maxBorrowLimit: 3,
        issueDate: '2026-09-01',
        expiryDate: '2027-09-01',
        cardStatus: 'Hoạt động',
        debtAmount: 0,
        currentlyBorrowingCount: 1
      },
      {
        readerId: 2,
        userId: 4,
        cardNumber: 'DG2026002',
        fullName: 'ThS. Trần Thị Bình',
        email: 'binh.tran@teacher.edu.vn',
        phone: '0976543210',
        readerType: 'Giáo viên',
        maxBorrowLimit: 5,
        issueDate: '2026-08-01',
        expiryDate: '2027-08-01',
        cardStatus: 'Hoạt động',
        debtAmount: 0,
        currentlyBorrowingCount: 0
      },
      {
        readerId: 3,
        userId: 5,
        cardNumber: 'DG2026003',
        fullName: 'Lê Hoàng Cường',
        email: 'cuong.le@student.edu.vn',
        phone: '0965432109',
        readerType: 'Học sinh',
        maxBorrowLimit: 3,
        issueDate: '2026-07-01',
        expiryDate: '2027-07-01',
        cardStatus: 'Hoạt động',
        debtAmount: 15000,
        currentlyBorrowingCount: 2
      }
    ];
  }
}
