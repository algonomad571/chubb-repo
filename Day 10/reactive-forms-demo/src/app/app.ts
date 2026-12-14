import { Component, signal } from '@angular/core';
import { EmployeeSkills } from './reactive-employee/reactive-employee';

@Component({
  imports: [EmployeeSkills],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('reactive-forms-demo');
}
