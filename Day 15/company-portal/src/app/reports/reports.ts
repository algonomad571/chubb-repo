import { Component } from '@angular/core';

@Component({
  selector: 'app-reports',
  imports: [],
  templateUrl: './reports.html',
  styleUrl: './reports.css',
})
export class Reports {
  reports = [
    { title: 'Q4 Financial Summary', updated: 'Dec 15, 2026', owner: 'Finance' },
    { title: 'Annual Headcount Review', updated: 'Dec 10, 2026', owner: 'HR' },
    { title: 'Security Audit Log', updated: 'Dec 18, 2026', owner: 'IT' },
  ];
}
