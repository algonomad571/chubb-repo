import { Component, computed, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { BOOK_CATEGORIES, Book, BookCategory } from '../../models/library.model';
import { LibraryService } from '../../services/library.service';

@Component({
  imports: [ReactiveFormsModule],
  selector: 'app-books',
  styleUrl: './books.css',
  templateUrl: './books.html',
})
export class Books {
  private readonly fb = inject(FormBuilder);
  protected readonly library = inject(LibraryService);

  protected readonly categories = BOOK_CATEGORIES;
  protected readonly searchQuery = signal('');
  protected readonly selectedCategory = signal<BookCategory | 'All'>('All');
  protected readonly editingBookId = signal<string | null>(null);
  protected readonly feedback = signal<{ type: 'success' | 'error'; text: string } | null>(null);

  protected readonly bookForm = this.fb.nonNullable.group({
    title: ['', [Validators.required, Validators.minLength(2)]],
    author: ['', [Validators.required, Validators.minLength(2)]],
    isbn: ['', [Validators.required, Validators.minLength(5)]],
    category: ['Technology' as BookCategory, Validators.required],
    publishedYear: [
      new Date().getFullYear(),
      [Validators.required, Validators.min(1450), Validators.max(2100)],
    ],
    totalCopies: [1, [Validators.required, Validators.min(1), Validators.max(500)]],
  });

  protected readonly filteredBooks = computed(() =>
    this.library.searchBooks(this.searchQuery(), this.selectedCategory()),
  );

  protected onSearchInput(event: Event): void {
    const value = (event.target as HTMLInputElement).value;
    this.searchQuery.set(value);
  }

  protected onCategoryChange(event: Event): void {
    const value = (event.target as HTMLSelectElement).value as BookCategory | 'All';
    this.selectedCategory.set(value);
  }

  protected startEdit(book: Book): void {
    this.feedback.set(null);
    this.editingBookId.set(book.id);
    this.bookForm.setValue({
      title: book.title,
      author: book.author,
      isbn: book.isbn,
      category: book.category,
      publishedYear: book.publishedYear,
      totalCopies: book.totalCopies,
    });
  }

  protected cancelEdit(): void {
    this.editingBookId.set(null);
    this.bookForm.reset({
      title: '',
      author: '',
      isbn: '',
      category: 'Technology',
      publishedYear: new Date().getFullYear(),
      totalCopies: 1,
    });
  }

  protected onSubmit(): void {
    this.feedback.set(null);
    if (this.bookForm.invalid) {
      this.bookForm.markAllAsTouched();
      return;
    }

    const value = this.bookForm.getRawValue();
    const editingId = this.editingBookId();

    const result = editingId
      ? this.library.updateBook(editingId, value)
      : this.library.addBook(value);

    if (!result.success) {
      this.feedback.set({ type: 'error', text: result.error ?? 'Operation failed.' });
      return;
    }

    this.feedback.set({
      type: 'success',
      text: editingId
        ? `Updated "${result.data?.title}".`
        : `Added "${result.data?.title}" to the catalog.`,
    });
    this.cancelEdit();
  }

  protected onDelete(book: Book): void {
    this.feedback.set(null);
    const result = this.library.deleteBook(book.id);
    if (!result.success) {
      this.feedback.set({ type: 'error', text: result.error ?? 'Could not delete book.' });
      return;
    }
    if (this.editingBookId() === book.id) {
      this.cancelEdit();
    }
    this.feedback.set({ type: 'success', text: `Deleted "${book.title}".` });
  }
}
