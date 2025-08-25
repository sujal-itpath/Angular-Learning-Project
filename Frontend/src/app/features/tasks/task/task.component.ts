import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  FormBuilder,
  FormGroup,
  Validators,
  ReactiveFormsModule,
  AbstractControl,
  ValidationErrors,
} from '@angular/forms';
import { FormsModule } from '@angular/forms';
import { TableModule } from 'primeng/table';
import { ButtonModule } from 'primeng/button';
import { DialogModule } from 'primeng/dialog';
import { InputTextModule } from 'primeng/inputtext';
import { AutoComplete } from 'primeng/autocomplete';
import { ToastModule } from 'primeng/toast';
import { MessageService } from 'primeng/api';

import { TaskService } from '../../../core/services/task.service';
import { AuthService } from '../../../core/services/auth.service';
import { UserService } from '../../../core/services/user.service';
import { Task } from '../../../core/models/task.model';
import { TaskStatus } from '../../../core/enums/task-status.enum';

@Component({
  selector: 'app-task',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    FormsModule,
    TableModule,
    ButtonModule,
    DialogModule,
    InputTextModule,
    ToastModule,
  ],
  providers: [MessageService],
  templateUrl: './task.component.html',
  styleUrls: ['./task.component.scss'],
})
export class TaskComponent implements OnInit {
  tasks: Task[] = [];
  loading = true;

  taskForm: FormGroup;
  displayTaskDialog = false;
  isEditMode = false;

  // Dropdown options
  statusOptions: { label: string; value: number }[] = [];
  userOptions: { label: string; value: number }[] = [];
  filteredUsers: { label: string; value: number }[] = [];

  currentUser: any;

  constructor(
    private taskService: TaskService,
    private fb: FormBuilder,
    private authService: AuthService,
    private userService: UserService,
    private messageService: MessageService
  ) {
    this.taskForm = this.fb.group(
      {
        id: [null],
        taskName: ['', Validators.required],
        description: ['', Validators.required],
        startDate: [null, [Validators.required, this.startDateNotInPast]],
        endDate: [null, Validators.required],
        statusId: [TaskStatus.New, Validators.required],
        userId: [null, Validators.required],
      },
      { validators: this.endDateAfterStartDate } // group-level sync validator
    );

    // Build options from enum (e.g., InProgress -> In Progress)
    this.statusOptions = Object.keys(TaskStatus)
      .filter((k) => isNaN(Number(k)))
      .map((k) => ({
        label: k.replace(/([A-Z])/g, ' $1').trim(),
        value: TaskStatus[k as keyof typeof TaskStatus],
      }));
  }

  ngOnInit(): void {
    this.currentUser = this.authService.getUser();
    this.loadTasks();

    if (this.currentUser?.role === 'Admin') {
      this.loadUsers();
    }
  }

  endDateAfterStartDate(group: AbstractControl): ValidationErrors | null {
    const start = group.get('startDate')?.value;
    const end = group.get('endDate')?.value;
    if (start && end && new Date(end) < new Date(start)) {
      return { endDateAfterStartDate: true };
    }
    return null;
  }

  startDateNotInPast(control: AbstractControl): ValidationErrors | null {
    const start = control.value;
    if (!start) return null;

    const selectedDate = new Date(start);
    const now = new Date();

    // optional: remove milliseconds for accurate comparison
    now.setSeconds(0, 0);

    if (selectedDate < now) {
      return { startDateInPast: true };
    }
    return null;
  }

  loadTasks() {
    this.taskService.getTasks().subscribe({
      next: (data) => {
        this.tasks = data;
        this.loading = false;
      },
      error: (err) => {
        console.error('Failed to load tasks', err);
        this.loading = false;
      },
    });
  }

  loadUsers() {
    this.userService.getAllUsers().subscribe({
      next: (users) => {
        this.userOptions = users.map((u: any) => ({
          label: u.email,
          value: u.id,
        }));
        this.filteredUsers = [...this.userOptions];
      },
      error: (err) => console.error('Failed to load users', err),
    });
  }

  filterUsers(event: any) {
    const query = event.query.toLowerCase();
    this.filteredUsers = this.userOptions.filter((user) =>
      user.label.toLowerCase().includes(query)
    );
  }

  openNewTaskDialog() {
    this.isEditMode = false;
    this.taskForm.reset({
      id: null,
      taskName: '',
      description: '',
      startDate: null,
      endDate: null,
      statusId: TaskStatus.New,
      userId: null,
    });
    this.displayTaskDialog = true;
  }

 openEditTaskDialog(task: Task) {
  this.isEditMode = true;
  this.taskForm.patchValue({
    id: task.id,
    taskName: task.taskName,
    description: task.description,
    startDate: task.startDate,
    endDate: task.endDate,
    statusId: task.statusId,
    userId: task.userId,
  });
  this.displayTaskDialog = true;
}


  canEdit(task: Task): boolean {
    const user = this.currentUser;
    if (!user) return false;
    if (user.role === 'Admin') return true;
    if (user.role === 'User')
      return !task.createdByAdmin && task.userId === user.userId;
    return false;
  }

  getStatusName(statusId: number): string {
    return TaskStatus[statusId] || 'Unknown';
  }

  saveTask() {
    if (this.taskForm.invalid) return;

    const formValue = this.taskForm.value;

    let taskData: any = {
      taskName: formValue.taskName,
      description: formValue.description,
      startDate: formValue.startDate,
      endDate: formValue.endDate,
      statusId: Number(formValue.statusId),
      userId: null,
    };

    if (this.currentUser?.role === 'Admin') {
      taskData.userId = Number(formValue.userId);
    } else if (this.currentUser?.role === 'User') {
      taskData.userId = this.currentUser.userId;
    }

    if (this.isEditMode) {
      this.taskService.editTask(formValue.id, taskData).subscribe({
        next: (updatedTask) => {
          const index = this.tasks.findIndex((t) => t.id === updatedTask.id);
          if (index !== -1) this.tasks[index] = updatedTask;
          this.displayTaskDialog = false;

          this.messageService.add({
            severity: 'success',
            summary: 'Success',
            detail: 'Task updated successfully',
          });
        },
        error: (err) => {
          console.error('Failed to update task', err);
          this.messageService.add({
            severity: 'error',
            summary: 'Error',
            detail: 'Failed to update task',
          });
        },
      });
    } else {
      this.taskService.createTask(taskData).subscribe({
        next: (newTask) => {
          this.tasks.push(newTask);
          this.displayTaskDialog = false;

          this.messageService.add({
            severity: 'success',
            summary: 'Success',
            detail: 'Task created successfully',
          });
        },
        error: (err) => {
          console.error('Failed to create task', err);
          this.messageService.add({
            severity: 'error',
            summary: 'Error',
            detail: 'Failed to create task',
          });
        },
      });
    }
  }

  updateTaskStatus(task: Task) {
    const payload = { ...task, statusId: Number(task.statusId) };
    this.taskService.editTask(task.id, payload).subscribe({
      next: (updated) => {
        const idx = this.tasks.findIndex((t) => t.id === updated.id);
        if (idx !== -1) this.tasks[idx] = updated;

        this.messageService.add({
          severity: 'success',
          summary: 'Success',
          detail: 'Task status updated',
        });
      },
      error: (err) => {
        console.error('Failed to update status', err);
        this.messageService.add({
          severity: 'error',
          summary: 'Error',
          detail: 'Failed to update status',
        });
      },
    });
  }

  deleteTask(id: number) {
    this.taskService.deleteTask(id).subscribe({
      next: () => {
        this.tasks = this.tasks.filter((t) => t.id !== id);

        this.messageService.add({
          severity: 'success',
          summary: 'Success',
          detail: 'Task deleted successfully',
        });
      },
      error: (err) => {
        console.error('Failed to delete task', err);
        this.messageService.add({
          severity: 'error',
          summary: 'Error',
          detail: 'Failed to delete task',
        });
      },
    });
  }
}
