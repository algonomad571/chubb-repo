import { Injectable, computed, signal } from '@angular/core';
import {
  Book,
  BookCategory,
  BorrowRecord,
  Member,
  NewBookInput,
  NewMemberInput,
  OperationResult,
} from '../models/library.model';

function formatDate(date: Date): string {
  return date.toISOString().split('T')[0];
}

function addDays(base: Date, days: number): Date {
  const result = new Date(base);
  result.setDate(result.getDate() + days);
  return result;
}

const INITIAL_BOOKS: Book[] = [
  {
    id: 'b-1',
    title: 'Clean Code',
    author: 'Robert C. Martin',
    isbn: '978-0132350884',
    category: 'Technology',
    publishedYear: 2008,
    totalCopies: 4,
    availableCopies: 3,
  },
  {
    id: 'b-2',
    title: 'The Pragmatic Programmer',
    author: 'David Thomas & Andrew Hunt',
    isbn: '978-0135957059',
    category: 'Technology',
    publishedYear: 2019,
    totalCopies: 3,
    availableCopies: 3,
  },
  {
    id: 'b-3',
    title: 'Dune',
    author: 'Frank Herbert',
    isbn: '978-0441172719',
    category: 'Fantasy',
    publishedYear: 1965,
    totalCopies: 2,
    availableCopies: 1,
  },
  {
    id: 'b-4',
    title: 'Sapiens: A Brief History of Humankind',
    author: 'Yuval Noah Harari',
    isbn: '978-0062316097',
    category: 'History',
    publishedYear: 2015,
    totalCopies: 5,
    availableCopies: 5,
  },
  {
    id: 'b-5',
    title: 'A Brief History of Time',
    author: 'Stephen Hawking',
    isbn: '978-0553380163',
    category: 'Science',
    publishedYear: 1988,
    totalCopies: 3,
    availableCopies: 3,
  },
  {
    id: 'b-6',
    title: 'To Kill a Mockingbird',
    author: 'Harper Lee',
    isbn: '978-0061120084',
    category: 'Fiction',
    publishedYear: 1960,
    totalCopies: 2,
    availableCopies: 1,
  },
];

const INITIAL_MEMBERS: Member[] = [
  {
    id: 'm-1',
    name: 'Aarav Sharma',
    email: 'aarav.sharma@example.com',
    membershipId: 'MEM-1001',
    joinedDate: '2025-01-12',
  },
  {
    id: 'm-2',
    name: 'Priya Nair',
    email: 'priya.nair@example.com',
    membershipId: 'MEM-1002',
    joinedDate: '2025-03-04',
  },
  {
    id: 'm-3',
    name: 'Daniel Brooks',
    email: 'daniel.brooks@example.com',
    membershipId: 'MEM-1003',
    joinedDate: '2025-06-21',
  },
];

function createInitialRecords(): BorrowRecord[] {
  const today = new Date();
  return [
    {
      id: 'r-1',
      bookId: 'b-1',
      memberId: 'm-1',
      borrowDate: formatDate(addDays(today, -5)),
      dueDate: formatDate(addDays(today, 9)),
      returnDate: null,
    },
    {
      id: 'r-2',
      bookId: 'b-3',
      memberId: 'm-2',
      borrowDate: formatDate(addDays(today, -20)),
      dueDate: formatDate(addDays(today, -6)),
      returnDate: null,
    },
    {
      id: 'r-3',
      bookId: 'b-6',
      memberId: 'm-3',
      borrowDate: formatDate(addDays(today, -2)),
      dueDate: formatDate(addDays(today, 12)),
      returnDate: null,
    },
    {
      id: 'r-4',
      bookId: 'b-2',
      memberId: 'm-1',
      borrowDate: formatDate(addDays(today, -30)),
      dueDate: formatDate(addDays(today, -16)),
      returnDate: formatDate(addDays(today, -18)),
    },
  ];
}

@Injectable({
  providedIn: 'root',
})
export class LibraryService {
  private nextBookSeq = 7;
  private nextMemberSeq = 4;
  private nextRecordSeq = 5;

  private readonly booksState = signal<Book[]>(INITIAL_BOOKS);
  private readonly membersState = signal<Member[]>(INITIAL_MEMBERS);
  private readonly recordsState = signal<BorrowRecord[]>(createInitialRecords());

  readonly books = this.booksState.asReadonly();
  readonly members = this.membersState.asReadonly();
  readonly records = this.recordsState.asReadonly();

  readonly totalBooks = computed(() => this.booksState().length);
  readonly totalCopies = computed(() =>
    this.booksState().reduce((sum, book) => sum + book.totalCopies, 0),
  );
  readonly availableCopies = computed(() =>
    this.booksState().reduce((sum, book) => sum + book.availableCopies, 0),
  );
  readonly borrowedCopies = computed(() => this.totalCopies() - this.availableCopies());
  readonly totalMembers = computed(() => this.membersState().length);
  readonly activeBorrows = computed(() =>
    this.recordsState().filter((record) => record.returnDate === null),
  );
  readonly activeBorrowsCount = computed(() => this.activeBorrows().length);
  readonly returnedBorrows = computed(() =>
    this.recordsState().filter((record) => record.returnDate !== null),
  );
  readonly overdueBorrows = computed(() =>
    this.activeBorrows().filter((record) => this.isOverdue(record)),
  );

  getBookById(id: string): Book | undefined {
    return this.booksState().find((book) => book.id === id);
  }

  getMemberById(id: string): Member | undefined {
    return this.membersState().find((member) => member.id === id);
  }

  searchBooks(query: string, category: BookCategory | 'All' = 'All'): Book[] {
    const normalized = query.trim().toLowerCase();
    return this.booksState().filter((book) => {
      const matchesCategory = category === 'All' || book.category === category;
      if (!matchesCategory) {
        return false;
      }
      if (!normalized) {
        return true;
      }
      return (
        book.title.toLowerCase().includes(normalized) ||
        book.author.toLowerCase().includes(normalized) ||
        book.isbn.toLowerCase().includes(normalized)
      );
    });
  }

  addBook(input: NewBookInput): OperationResult<Book> {
    const title = input.title.trim();
    const author = input.author.trim();
    const isbn = input.isbn.trim();

    if (!title || !author || !isbn) {
      return { success: false, error: 'Title, author, and ISBN are required.' };
    }
    if (input.totalCopies < 1) {
      return { success: false, error: 'Total copies must be at least 1.' };
    }
    if (this.booksState().some((b) => b.isbn.toLowerCase() === isbn.toLowerCase())) {
      return { success: false, error: `A book with ISBN "${isbn}" already exists.` };
    }

    const newBook: Book = {
      id: `b-${this.nextBookSeq++}`,
      title,
      author,
      isbn,
      category: input.category,
      publishedYear: Number(input.publishedYear),
      totalCopies: Number(input.totalCopies),
      availableCopies: Number(input.totalCopies),
    };

    this.booksState.update((books) => [newBook, ...books]);
    return { success: true, data: newBook };
  }

  updateBook(id: string, input: NewBookInput): OperationResult<Book> {
    const existing = this.getBookById(id);
    if (!existing) {
      return { success: false, error: 'Book not found.' };
    }

    const title = input.title.trim();
    const author = input.author.trim();
    const isbn = input.isbn.trim();
    if (!title || !author || !isbn) {
      return { success: false, error: 'Title, author, and ISBN are required.' };
    }

    const duplicateIsbn = this.booksState().some(
      (b) => b.id !== id && b.isbn.toLowerCase() === isbn.toLowerCase(),
    );
    if (duplicateIsbn) {
      return { success: false, error: `A book with ISBN "${isbn}" already exists.` };
    }

    const borrowedCount = existing.totalCopies - existing.availableCopies;
    if (input.totalCopies < borrowedCount) {
      return {
        success: false,
        error: `Total copies cannot be less than the ${borrowedCount} currently borrowed copy(ies).`,
      };
    }

    const updated: Book = {
      ...existing,
      title,
      author,
      isbn,
      category: input.category,
      publishedYear: Number(input.publishedYear),
      totalCopies: Number(input.totalCopies),
      availableCopies: Number(input.totalCopies) - borrowedCount,
    };

    this.booksState.update((books) => books.map((b) => (b.id === id ? updated : b)));
    return { success: true, data: updated };
  }

  deleteBook(id: string): OperationResult {
    const existing = this.getBookById(id);
    if (!existing) {
      return { success: false, error: 'Book not found.' };
    }

    const hasActiveLoan = this.activeBorrows().some((r) => r.bookId === id);
    if (hasActiveLoan) {
      return {
        success: false,
        error: 'Cannot delete a book that currently has active loans.',
      };
    }

    this.booksState.update((books) => books.filter((b) => b.id !== id));
    return { success: true };
  }

  addMember(input: NewMemberInput): OperationResult<Member> {
    const name = input.name.trim();
    const email = input.email.trim().toLowerCase();

    if (!name || !email) {
      return { success: false, error: 'Name and email are required.' };
    }
    if (this.membersState().some((m) => m.email.toLowerCase() === email)) {
      return { success: false, error: `A member with email "${email}" already exists.` };
    }

    const seq = this.nextMemberSeq++;
    const newMember: Member = {
      id: `m-${seq}`,
      name,
      email,
      membershipId: `MEM-${1000 + seq}`,
      joinedDate: formatDate(new Date()),
    };

    this.membersState.update((members) => [newMember, ...members]);
    return { success: true, data: newMember };
  }

  deleteMember(id: string): OperationResult {
    const existing = this.getMemberById(id);
    if (!existing) {
      return { success: false, error: 'Member not found.' };
    }

    const hasActiveLoan = this.activeBorrows().some((r) => r.memberId === id);
    if (hasActiveLoan) {
      return {
        success: false,
        error: 'Cannot remove a member who has unreturned books.',
      };
    }

    this.membersState.update((members) => members.filter((m) => m.id !== id));
    return { success: true };
  }

  getActiveLoanCountForMember(memberId: string): number {
    return this.activeBorrows().filter((r) => r.memberId === memberId).length;
  }

  borrowBook(bookId: string, memberId: string, loanDays = 14): OperationResult<BorrowRecord> {
    const book = this.getBookById(bookId);
    if (!book) {
      return { success: false, error: 'Selected book was not found.' };
    }
    const member = this.getMemberById(memberId);
    if (!member) {
      return { success: false, error: 'Selected member was not found.' };
    }
    if (book.availableCopies < 1) {
      return { success: false, error: `"${book.title}" has no available copies.` };
    }
    if (loanDays < 1) {
      return { success: false, error: 'Loan duration must be at least 1 day.' };
    }

    const today = new Date();
    const record: BorrowRecord = {
      id: `r-${this.nextRecordSeq++}`,
      bookId,
      memberId,
      borrowDate: formatDate(today),
      dueDate: formatDate(addDays(today, loanDays)),
      returnDate: null,
    };

    this.booksState.update((books) =>
      books.map((b) => (b.id === bookId ? { ...b, availableCopies: b.availableCopies - 1 } : b)),
    );
    this.recordsState.update((records) => [record, ...records]);
    return { success: true, data: record };
  }

  returnBook(recordId: string): OperationResult<BorrowRecord> {
    const record = this.recordsState().find((r) => r.id === recordId);
    if (!record) {
      return { success: false, error: 'Loan record not found.' };
    }
    if (record.returnDate !== null) {
      return { success: false, error: 'This book has already been returned.' };
    }

    const returnDate = formatDate(new Date());
    const updatedRecord: BorrowRecord = { ...record, returnDate };

    this.recordsState.update((records) =>
      records.map((r) => (r.id === recordId ? updatedRecord : r)),
    );
    this.booksState.update((books) =>
      books.map((b) =>
        b.id === record.bookId
          ? { ...b, availableCopies: Math.min(b.totalCopies, b.availableCopies + 1) }
          : b,
      ),
    );
    return { success: true, data: updatedRecord };
  }

  isOverdue(record: BorrowRecord, referenceDate: Date = new Date()): boolean {
    if (record.returnDate !== null) {
      return false;
    }
    const todayStr = formatDate(referenceDate);
    return record.dueDate < todayStr;
  }

  getCategoryBreakdown(): { category: BookCategory; count: number; copies: number }[] {
    const map = new Map<BookCategory, { count: number; copies: number }>();
    for (const book of this.booksState()) {
      const current = map.get(book.category) ?? { count: 0, copies: 0 };
      map.set(book.category, {
        count: current.count + 1,
        copies: current.copies + book.totalCopies,
      });
    }
    return Array.from(map.entries())
      .map(([category, stats]) => ({ category, ...stats }))
      .sort((a, b) => b.copies - a.copies);
  }
}
