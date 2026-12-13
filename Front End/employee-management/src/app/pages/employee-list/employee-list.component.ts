import { Component, inject, OnInit, signal } from '@angular/core';
import { Employee, EmployeeService } from '../../services/employee.service';
import { DatePipe } from '@angular/common';
import { Router } from '@angular/router';
import { finalize } from 'rxjs';

@Component({
  imports: [DatePipe],
  selector: 'app-employee-list',
  styleUrl: './employee-list.component.css',
  templateUrl: './employee-list.component.html',
})
export class EmployeeListComponent implements OnInit {
  employees = signal<Employee[]>([]);
  errorMessage = signal<string | null>(null);
  isLoading = signal(false);
  isDeleting = signal(false);
  showDeleteModal = signal(false);
  selectedEmployeeId = signal<number | null>(null);

  private employeeService = inject(EmployeeService);
  private router = inject(Router);

  ngOnInit(): void {
    this.loadEmployees();
  }

  loadEmployees(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    this.employeeService.getEmployees().subscribe({
      next: (data) => {
        this.employees.set(data);
        this.isLoading.set(false);
      },
      error: (error) => {
        console.error('Failed to retrieve employees:', error);
        this.errorMessage.set('Failed to load employees. Please try again.');
        this.isLoading.set(false);
      },
    });
  }

  addEmployee(): void {
    this.router.navigate(['/employees/new']);
  }

  editEmployee(employeeId: number): void {
    this.router.navigate(['/employees/edit', employeeId]);
  }

  confirmDelete(): void {
    const employeeId = this.selectedEmployeeId();

    if (employeeId === null || this.isDeleting()) {
      return;
    }

    this.isDeleting.set(true);

    this.employeeService
      .deleteEmployee(employeeId)
      .pipe(
        finalize(() => {
          this.isDeleting.set(false);
        }),
      )
      .subscribe({
        next: () => {
          this.closeDeleteModal();
          this.loadEmployees();
        },
        error: (error) => {
          console.error('Failed to delete employee:', error);
          this.closeDeleteModal();
          this.errorMessage.set('Failed to delete employee. Please try again.');
        },
      });
  }

  openDeleteModal(employeeId: number): void {
    this.selectedEmployeeId.set(employeeId);
    this.showDeleteModal.set(true);
  }

  closeDeleteModal(): void {
    this.showDeleteModal.set(false);
    this.selectedEmployeeId.set(null);
  }
}
