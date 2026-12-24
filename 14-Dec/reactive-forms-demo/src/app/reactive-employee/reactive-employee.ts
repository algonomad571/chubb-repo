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
  selector: 'app-employee-skills',
  imports: [ReactiveFormsModule, JsonPipe],
  templateUrl: './reactive-employee.html',
  styleUrl: './reactive-employee.css'
})
export class EmployeeSkills {

  employeeForm = new FormGroup({

    name: new FormControl('', Validators.required),

    skills: new FormArray([
      new FormControl('', Validators.required)
    ])

  });

  get skills() {
    return this.employeeForm.controls.skills;
  }

  addSkill() {
    this.skills.push(
      new FormControl('', Validators.required)
    );
  }

  removeSkill(index: number) {
    this.skills.removeAt(index);
  }

  submitForm() {
    if (this.employeeForm.valid) {
      console.log(this.employeeForm.value);
    }
  }

}