export interface User {
  userId: number;
  username: string;
  fullName: string;
  email: string;
  role: 'Admin' | 'Librarian' | 'Reader' | string;
  readerId?: number;
  cardNumber?: string;
  readerType?: string;
  token?: string;
}

export interface BookCopy {
  copyId: number;
  bookId: number;
  barcode: string;
  status: 'Sẵn sàng' | 'Đang mượn' | 'Mất' | 'Bảo trì' | string;
  location?: string;
}

export interface Book {
  bookId: number;
  isbn: string;
  title: string;
  description?: string;
  categoryId: number;
  categoryName?: string;
  publisherId: number;
  publisherName?: string;
  authorId: number;
  authorName?: string;
  publishYear: number;
  pageCount: number;
  imageUrl?: string;
  totalCopies: number;
  availableCopies: number;
  copies: BookCopy[];
}

export interface Reader {
  readerId: number;
  userId: number;
  cardNumber: string;
  fullName: string;
  email: string;
  phone?: string;
  readerType: 'Học sinh' | 'Giáo viên' | string;
  maxBorrowLimit: number;
  issueDate: string;
  expiryDate: string;
  cardStatus: 'Hoạt động' | 'Khóa' | string;
  debtAmount: number;
  currentlyBorrowingCount: number;
}

export interface BorrowSlipDetail {
  detailId: number;
  slipId: number;
  copyId: number;
  returnDate?: string;
  overdueDays: number;
  fineAmount: number;
  bookConditionReturn?: string;
  isReturned: boolean;
  copy?: BookCopy & { book?: Book };
}

export interface BorrowSlip {
  slipId: number;
  slipCode: string;
  readerId: number;
  librarianId?: number;
  borrowDate: string;
  dueDate: string;
  status: 'Đang mượn' | 'Đã trả' | 'Quá hạn' | string;
  notes?: string;
  reader?: Reader & { user?: { fullName: string; email: string } };
  details: BorrowSlipDetail[];
}

export interface DashboardSummary {
  totalBooks: number;
  totalBookCopies: number;
  availableCopies: number;
  totalReaders: number;
  activeBorrowings: number;
  overdueBorrowings: number;
  totalFineCollected: number;
  booksByCategory: { categoryName: string; bookCount: number }[];
  monthlyBorrowStats: { monthName: string; borrowCount: number; returnCount: number }[];
  overdueAlerts: {
    slipId: number;
    slipCode: string;
    readerName: string;
    cardNumber: string;
    bookTitle: string;
    barcode: string;
    dueDate: string;
    overdueDays: number;
    estimatedFine: number;
  }[];
}

export interface Category {
  categoryId: number;
  categoryName: string;
  description?: string;
}

export interface Publisher {
  publisherId: number;
  publisherName: string;
  address?: string;
}

export interface Author {
  authorId: number;
  authorName: string;
  bio?: string;
}
