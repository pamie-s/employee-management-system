import { Component, inject, OnInit, signal } from '@angular/core';
import { CreateEmployee, Department, EmployeeService } from '../../services/employee.service';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { finalize } from 'rxjs';

@Component({
  imports: [ReactiveFormsModule],
  selector: 'app-employee-form',
  styleUrl: './employee-form.component.css',
  templateUrl: './employee-form.component.html',
})
export class EmployeeFormComponent implements OnInit {
  private formBuilder = inject(FormBuilder);
  private employeeService = inject(EmployeeService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);

  isEditMode = false;
  employeeId: number | null = null;
  departments = signal<Department[]>([]);
  errorMessage = signal<string | null>(null);
  departmentError = signal<string | null>(null);
  isSubmitting = signal(false);

  employeeForm = this.formBuilder.group({
    firstName: ['', [Validators.required, Validators.maxLength(100)]],
    lastName: ['', [Validators.maxLength(100)]],
    email: ['', [Validators.email]],
    phoneNumber: ['', [Validators.required, Validators.maxLength(20)]],
    departmentId: [null as number | null, [Validators.required, Validators.min(1)]],
    position: ['', [Validators.maxLength(100)]],
    dateJoined: ['', [Validators.required]],
  });

  ngOnInit(): void {
    this.loadDepartments();

    const id = this.route.snapshot.paramMap.get('id');

    if (id) {
      this.isEditMode = true;
      this.employeeId = Number(id);
      this.loadEmployee(this.employeeId);
    }
  }

  loadDepartments(): void {
    this.departmentError.set(null);

    this.employeeService.getDepartments().subscribe({
      next: (data) => {
        this.departments.set(data);
      },
      error: (error) => {
        console.error('Failed to load departments:', error);
        this.departmentError.set('Failed to load departments. Please try again.');
      },
    });
  }

  loadEmployee(id: number): void {
    this.employeeService.getEmployeeById(id).subscribe({
      next: (employee) => {
        this.employeeForm.patchValue({
          firstName: employee.firstName,
          lastName: employee.lastName,
          email: employee.email,
          phoneNumber: employee.phoneNumber,
          departmentId: employee.departmentId,
          position: employee.position,
          dateJoined: employee.dateJoined.substring(0, 10),
        });

        this.employeeForm.controls.firstName.disable();
        this.employeeForm.controls.lastName.disable();
        this.employeeForm.controls.dateJoined.disable();
      },
      error: (error) => {
        console.error('Failed to load employee', error);
      },
    });
  }

  onSubmit(): void {
    if (this.isSubmitting()) {
      return;
    }

    this.errorMessage.set(null);

    if (this.employeeForm.invalid) {
      this.employeeForm.markAllAsTouched();
      return;
    }

    this.isSubmitting.set(true);

    const employeeData = this.employeeForm.getRawValue() as CreateEmployee;

    const request$ =
      this.isEditMode && this.employeeId !== null
        ? this.employeeService.updateEmployee(this.employeeId, employeeData)
        : this.employeeService.createEmployee(employeeData);

    request$
      .pipe(
        finalize(() => {
          this.isSubmitting.set(false);
        }),
      )
      .subscribe({
        next: () => {
          this.router.navigate(['/employees']);
        },
        error: (error) => {
          this.errorMessage.set(
            error.error?.message || 'Failed to save employee. Please try again.',
          );

          console.error('Failed to save employee:', error);
        },
      });
  }
}
