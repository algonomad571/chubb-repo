import { Component, signal } from '@angular/core';
import { EmployeeExperience } from './employee-experience/employee-experience';

@Component({
  imports: [EmployeeExperience],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('reactive-forms-demo');
}
