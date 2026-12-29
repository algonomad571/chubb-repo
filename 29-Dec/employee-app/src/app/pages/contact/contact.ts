import { Component, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  imports: [FormsModule],
  selector: 'app-contact',
  styleUrl: './contact.css',
  templateUrl: './contact.html',
})
export class Contact {
  protected name = '';
  protected email = '';
  protected message = '';
  protected readonly submitted = signal(false);

  protected onSubmit(): void {
    this.submitted.set(true);
    this.name = '';
    this.email = '';
    this.message = '';
  }
}
