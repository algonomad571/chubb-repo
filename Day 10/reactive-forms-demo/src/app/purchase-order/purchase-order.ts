import { Component } from '@angular/core';
import { JsonPipe } from '@angular/common';

import {
  ReactiveFormsModule,
  FormGroup,
  FormControl,
  FormArray,
  Validators
} from '@angular/forms';

@Component({
  selector: 'app-purchase-order',
  imports: [ReactiveFormsModule, JsonPipe],
  templateUrl: './purchase-order.html',
  styleUrl: './purchase-order.css'
})
export class PurchaseOrder {

  orderForm = new FormGroup({

    customerName: new FormControl('', Validators.required),

    products: new FormArray([
      this.createProduct()
    ])

  });

  createProduct() {

    return new FormGroup({

      name: new FormControl('', Validators.required),

      price: new FormControl(0, [
        Validators.required,
        Validators.min(1)
      ]),

      quantity: new FormControl(1, [
        Validators.required,
        Validators.min(1)
      ])

    });

  }

  get products() {
    return this.orderForm.controls.products;
  }

  addProduct() {
    this.products.push(this.createProduct());
  }

  removeProduct(index: number) {
    this.products.removeAt(index);
  }

  get totalAmount() {

    let total = 0;

    for (let product of this.products.controls) {

      let price = product.controls.price.value ?? 0;
      let quantity = product.controls.quantity.value ?? 0;

      total += price * quantity; // total = total + (price * quantity)

    }

    return total;
  }

  submitOrder() {
    if (this.orderForm.valid && this.products.length > 0) {
      console.log(this.orderForm.value);
      console.log('Total Amount:', this.totalAmount);
    }
  }

}