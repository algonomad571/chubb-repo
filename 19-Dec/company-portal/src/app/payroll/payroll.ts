import { Component } from '@angular/core';

@Component({
  selector: 'app-payroll',
  imports: [],
  templateUrl: './payroll.html',
  styleUrl: './payroll.css',
})
export class Payroll {
  records = [
    { employee: 'Emily Smith', department: 'Engineering', amount: '$6,500', status: 'Paid' },
    { employee: 'Michael Johnson', department: 'Design', amount: '$5,800', status: 'Paid' },
    { employee: 'Sophia Williams', department: 'Finance', amount: '$6,200', status: 'Pending' },
  ];
}
