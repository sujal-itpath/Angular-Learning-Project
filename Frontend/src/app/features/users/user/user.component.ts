import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule, FormsModule } from '@angular/forms';
import { UserService } from '../../../core/services/user.service';
import { User } from '../../../core/models/user.model';
import { TableModule } from 'primeng/table';
import { ButtonModule } from 'primeng/button';
import { DialogModule } from 'primeng/dialog';
import { InputTextModule } from 'primeng/inputtext';
import { AutoCompleteModule } from 'primeng/autocomplete';


@Component({
  selector: 'app-users',
  standalone: true, // make it standalone
  templateUrl: './user.component.html',
  styleUrls: ['./user.component.scss'],
  imports: [
    CommonModule,
    ReactiveFormsModule,
    TableModule,
    ButtonModule,
    DialogModule,
    InputTextModule,
    AutoCompleteModule,
    FormsModule
  ]
})
export class UsersComponent implements OnInit {
  users: User[] = [];
  loading = false;

  displayUserDialog = false;
  isEditMode = false;

  userForm!: FormGroup;

  // roles list
  roles = [
    { label: 'User', value: 1 },
    { label: 'Admin', value: 2 }
  ];
  filteredRoles: any[] = []; // for autocomplete results

  constructor(
    private userService: UserService,
    private fb: FormBuilder
  ) {}

  ngOnInit(): void {
    this.loadUsers();

    this.userForm = this.fb.group({
      id: [null],
      email: ['', [Validators.required, Validators.email]],
      name: ['', Validators.required],
      password: ['', Validators.required],
      role: [1, Validators.required]
    });
  }

  loadUsers() {
    this.loading = true;
    this.userService.getAllUsers().subscribe({
      next: (res) => {
        this.users = res;
        this.loading = false;
      },
      error: () => (this.loading = false)
    });
  }

  openNewUserDialog() {
    this.isEditMode = false;
    this.userForm.reset({ role: 1 });
    this.displayUserDialog = true;
  }

  openEditUserDialog(user: User) {
    this.isEditMode = true;
    this.userForm.patchValue(user);
    this.displayUserDialog = true;
  }

  saveUser() {
    if (this.userForm.invalid) return;

    const userData: User = this.userForm.value;

    if (this.isEditMode && userData.id) {
      this.userService.editUser(userData.id, userData).subscribe(() => {
        this.loadUsers();
        this.displayUserDialog = false;
      });
    } else {
      this.userService.createUser(userData).subscribe(() => {
        this.loadUsers();
        this.displayUserDialog = false;
      });
    }
  }

  getRoleLabel(roleValue: number): string {
  const role = this.roles.find(r => r.value === roleValue);
  return role ? role.label : 'Unknown';
}


  onRoleChange(user: User, newRole: number) {
  // Optimistic UI update
  user.role = newRole;

  // Call API to update user role
  this.userService.editUser(user.id!, { ...user, role: newRole }).subscribe({
    next: () => {
      console.log(`Role updated for user ${user.email}`);
    },
    error: () => {
      this.loadUsers(); // revert if failed
    }
  });
}


  deleteUser(userId: number) {
    if (confirm('Are you sure you want to delete this user?')) {
      this.userService.deleteUser(userId).subscribe(() => {
        this.loadUsers();
      });
    }
  }

  // autocomplete filter
  filterRoles(event: any) {
    const query = event.query.toLowerCase();
    this.filteredRoles = this.roles.filter(role =>
      role.label.toLowerCase().includes(query)
    );
  }
}
