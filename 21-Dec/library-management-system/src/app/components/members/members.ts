import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Member } from '../../models/library.model';
import { LibraryService } from '../../services/library.service';

@Component({
  imports: [ReactiveFormsModule],
  selector: 'app-members',
  styleUrl: './members.css',
  templateUrl: './members.html',
})
export class Members {
  private readonly fb = inject(FormBuilder);
  protected readonly library = inject(LibraryService);

  protected readonly feedback = signal<{ type: 'success' | 'error'; text: string } | null>(null);

  protected readonly memberForm = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.minLength(2)]],
    email: ['', [Validators.required, Validators.email]],
  });

  protected onSubmit(): void {
    this.feedback.set(null);
    if (this.memberForm.invalid) {
      this.memberForm.markAllAsTouched();
      return;
    }

    const result = this.library.addMember(this.memberForm.getRawValue());
    if (!result.success) {
      this.feedback.set({ type: 'error', text: result.error ?? 'Could not add member.' });
      return;
    }

    this.feedback.set({
      type: 'success',
      text: `Registered "${result.data?.name}" (${result.data?.membershipId}).`,
    });
    this.memberForm.reset({ name: '', email: '' });
  }

  protected onDelete(member: Member): void {
    this.feedback.set(null);
    const result = this.library.deleteMember(member.id);
    if (!result.success) {
      this.feedback.set({ type: 'error', text: result.error ?? 'Could not remove member.' });
      return;
    }
    this.feedback.set({ type: 'success', text: `Removed "${member.name}".` });
  }
}
