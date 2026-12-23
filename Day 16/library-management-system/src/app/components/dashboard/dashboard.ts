import { Component, computed, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { LibraryService } from '../../services/library.service';

@Component({
  imports: [RouterLink],
  selector: 'app-dashboard',
  styleUrl: './dashboard.css',
  templateUrl: './dashboard.html',
})
export class Dashboard {
  protected readonly library = inject(LibraryService);

  protected readonly categories = computed(() => this.library.getCategoryBreakdown());

  protected readonly recentActiveLoans = computed(() =>
    this.library
      .activeBorrows()
      .slice(0, 5)
      .map((record) => ({
        ...record,
        bookTitle: this.library.getBookById(record.bookId)?.title ?? 'Unknown Book',
        memberName: this.library.getMemberById(record.memberId)?.name ?? 'Unknown Member',
        overdue: this.library.isOverdue(record),
      })),
  );
}
