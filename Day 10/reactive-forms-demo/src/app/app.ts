import { Component, signal } from '@angular/core';
import { PurchaseOrder } from './purchase-order/purchase-order';

@Component({
  imports: [PurchaseOrder],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('reactive-forms-demo');
}
