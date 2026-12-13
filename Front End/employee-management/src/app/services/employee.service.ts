import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class EmployeeService {
  private getEmployeeUrl = 'https://localhost:7178/api/employees';
  private getDepartmentUrl = 'https://localhost:7178/api/departments';

  private http = inject(HttpClient);

  getEmployees(): Observable<Employee[]> {
    return this.http.get<Employee[]>(this.getEmployeeUrl);
  }

  getDepartments(): Observable<Department[]> {
    return this.http.get<Department[]>(this.getDepartmentUrl);
  }

  getEmployeeById(id: number): Observable<Employee> {
    return this.http.get<Employee>(`${this.getEmployeeUrl}/${id}`);
  }

  createEmployee(data: CreateEmployee): Observable<Employee> {
    return this.http.post<Employee>(this.getEmployeeUrl, data);
  }

  updateEmployee(id: number, data: CreateEmployee): Observable<Employee> {
    return this.http.put<Employee>(`${this.getEmployeeUrl}/${id}`, data);
  }

  deleteEmployee(id: number): Observable<void> {
    return this.http.delete<void>(`${this.getEmployeeUrl}/${id}`);
  }
}

export interface Employee {
  employeeId: number;
  firstName: string;
  lastName: string | null;
  email: string | null;
  phoneNumber: string;
  departmentId: number;
  departmentName: string;
  position: string | null;
  dateJoined: string;
}

export interface Department {
  departmentId: number;
  departmentName: string;
}

export interface CreateEmployee {
  firstName: string;
  lastName: string | null;
  email: string | null;
  phoneNumber: string;
  departmentId: number;
  position: string | null;
  dateJoined: string;
}
