export type BookCategory =
  | 'Fiction'
  | 'Non-Fiction'
  | 'Science'
  | 'Technology'
  | 'History'
  | 'Biography'
  | 'Fantasy';

export const BOOK_CATEGORIES: readonly BookCategory[] = [
  'Fiction',
  'Non-Fiction',
  'Science',
  'Technology',
  'History',
  'Biography',
  'Fantasy',
];

export interface Book {
  id: string;
  title: string;
  author: string;
  isbn: string;
  category: BookCategory;
  publishedYear: number;
  totalCopies: number;
  availableCopies: number;
}

export interface NewBookInput {
  title: string;
  author: string;
  isbn: string;
  category: BookCategory;
  publishedYear: number;
  totalCopies: number;
}

export interface Member {
  id: string;
  name: string;
  email: string;
  membershipId: string;
  joinedDate: string;
}

export interface NewMemberInput {
  name: string;
  email: string;
}

export interface BorrowRecord {
  id: string;
  bookId: string;
  memberId: string;
  borrowDate: string;
  dueDate: string;
  returnDate: string | null;
}

export interface OperationResult<T = void> {
  success: boolean;
  data?: T;
  error?: string;
}
