import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Employee } from '../models/employee';

@Injectable({
  providedIn: 'root',
})
export class EmployeeService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = 'http://localhost:5150/api/employees';

  // Calls GET /api/employees once you implement TODO 1 & TODO 2 in EmployeeApi
  getEmployees(): Observable<Employee[]> {
    return this.http.get<Employee[]>(this.apiUrl);
  }

  // TODO (Bonus): Uncomment and use after implementing GET /api/employees/{id}
  // getEmployeeById(id: number): Observable<Employee> {
  //   return this.http.get<Employee>(`${this.apiUrl}/${id}`);
  // }

  // TODO (Bonus): Uncomment and use after implementing POST /api/employees
  // addEmployee(employee: Omit<Employee, 'id'>): Observable<Employee> {
  //   return this.http.post<Employee>(this.apiUrl, employee);
  // }
}
