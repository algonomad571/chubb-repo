import { Component } from '@angular/core';
import { FormArray, FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';

@Component({
  selector: 'app-customer-address',
  imports: [ReactiveFormsModule],
  templateUrl: './customer-address.html',
  styleUrl: './customer-address.css',
})
export class CustomerAddress {
  maxAddresses = 5;

  customerForm = new FormGroup({
    customerName: new FormControl('', Validators.required),
    mobileNumber: new FormControl('', [
      Validators.required,
      Validators.pattern(/^\d{10}$/),
    ]),
    addresses: new FormArray([
      new FormControl('', Validators.required),
    ]),
  });

  get addresses() {
    return this.customerForm.controls.addresses;
  }

  addAddress() {
    if (this.addresses.length < this.maxAddresses) {
      this.addresses.push(new FormControl('', Validators.required));
    }
  }

  removeAddress(index: number) {
    this.addresses.removeAt(index);
  }

  clearAll() {
    this.addresses.clear();
  }
}