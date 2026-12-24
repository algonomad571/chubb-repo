import { Component } from '@angular/core';
import {
  FormArray,
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';

@Component({
  selector: 'app-employee-experience',
  imports: [ReactiveFormsModule],
  templateUrl: './employee-experience.html',
  styleUrl: './employee-experience.css',
})
export class EmployeeExperience {
  experienceForm = new FormGroup({
    employeeName: new FormControl('', Validators.required),
    email: new FormControl('', [Validators.required, Validators.email]),
    experiences: new FormArray([this.createExperience()]),
  });

  submitted = false;

  createExperience() {
    return new FormGroup({
      companyName: new FormControl('', Validators.required),
      designation: new FormControl('', Validators.required),
      years: new FormControl<number | null>(null, [Validators.required, Validators.min(0)]),
      previousSalary: new FormControl<number | null>(null, [
        Validators.required,
        Validators.min(0),
      ]),
    });
  }

  get experiences() {
    return this.experienceForm.controls.experiences;
  }

  get totalExperience(): number {
    let total = 0;
    for (const exp of this.experiences.controls) {
      total += exp.controls.years.value ?? 0;
    }
    return total;
  }

  addExperience() {
    this.experiences.push(this.createExperience());
    this.submitted = false;
  }

  removeExperience(index: number) {
    this.experiences.removeAt(index);
    this.submitted = false;
  }

  submitForm() {
    if (this.experienceForm.valid && this.experiences.length > 0) {
      this.submitted = true;
      console.log('Employee Experience:', this.experienceForm.value);
      console.log('Total Experience:', this.totalExperience, 'Years');
    } else {
      this.experienceForm.markAllAsTouched();
    }
  }
}
