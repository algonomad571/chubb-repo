import { Component, signal } from '@angular/core';
import { ReactiveEmployee } from './reactive-employee/reactive-employee';

@Component({
  imports: [ReactiveEmployee],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('reactive-forms-demo');
}
