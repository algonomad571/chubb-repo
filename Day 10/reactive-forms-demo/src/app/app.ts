import { Component, signal } from '@angular/core';
import { CustomerAddress } from './customer-address/customer-address';

@Component({
  imports: [CustomerAddress],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('reactive-forms-demo');
}
