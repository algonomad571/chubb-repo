import { Component, computed, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { LibraryService } from '../../services/library.service';

@Component({
  imports: [ReactiveFormsModule],
  selector: 'app-loans',
  styleUrl: './loans.css',
  templateUrl: './loans.html',
})
export class Loans {
  private readonly fb = inject(FormBuilder);
  protected readonly library = inject(LibraryService);

  protected readonly feedback = signal<{ type: 'success' | 'error'; text: string } | null>(null);

  protected readonly availableBooks = computed(() =>
    this.library.books().filter((book) => book.availableCopies > 0),
  );

  protected readonly activeLoanRows = computed(() =>
    this.library.activeBorrows().map((record) => ({
      ...record,
      bookTitle: this.library.getBookById(record.bookId)?.title ?? 'Unknown Book',
      memberName: this.library.getMemberById(record.memberId)?.name ?? 'Unknown Member',
      overdue: this.library.isOverdue(record),
    })),
  );

  protected readonly returnedLoanRows = computed(() =>
    this.library.returnedBorrows().map((record) => ({
      ...record,
      bookTitle: this.library.getBookById(record.bookId)?.title ?? 'Unknown Book',
      memberName: this.library.getMemberById(record.memberId)?.name ?? 'Unknown Member',
    })),
  );

  protected readonly loanForm = this.fb.nonNullable.group({
    bookId: ['', Validators.required],
    memberId: ['', Validators.required],
    loanDays: [14, [Validators.required, Validators.min(1), Validators.max(90)]],
  });

  protected onIssueBook(): void {
    this.feedback.set(null);
    if (this.loanForm.invalid) {
      this.loanForm.markAllAsTouched();
      return;
    }

    const { bookId, memberId, loanDays } = this.loanForm.getRawValue();
    const result = this.library.borrowBook(bookId, memberId, Number(loanDays));

    if (!result.success) {
      this.feedback.set({ type: 'error', text: result.error ?? 'Could not issue book.' });
      return;
    }

    const book = this.library.getBookById(bookId);
    const member = this.library.getMemberById(memberId);
    this.feedback.set({
      type: 'success',
      text: `Issued "${book?.title ?? 'Book'}" to ${member?.name ?? 'member'}. Due ${result.data?.dueDate}.`,
    });
    this.loanForm.reset({ bookId: '', memberId: '', loanDays: 14 });
  }

  protected onReturn(recordId: string): void {
    this.feedback.set(null);
    const result = this.library.returnBook(recordId);
    if (!result.success) {
      this.feedback.set({ type: 'error', text: result.error ?? 'Could not return book.' });
      return;
    }

    const bookTitle = this.library.getBookById(result.data!.bookId)?.title ?? 'Book';
    this.feedback.set({
      type: 'success',
      text: `Marked "${bookTitle}" as returned.`,
    });
  }
}
