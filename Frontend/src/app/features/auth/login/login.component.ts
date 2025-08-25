import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../../core/services/auth.service';
import { compileNgModule } from '@angular/compiler';
import { Router } from '@angular/router';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule], 
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.scss']           
})
export class LoginComponent {
  loginForm: FormGroup;

  constructor(private fb: FormBuilder, private authService: AuthService, private router: Router) {
   this.loginForm = this.fb.group({
  email: ['', [Validators.required, Validators.email]],
  password: ['', [Validators.required]],
});

  }

  onSubmit() {
    if(this.loginForm.valid){
      this.authService.login(this.loginForm.value).subscribe({
        next : (res) => {
          localStorage.setItem('token', res.token);
          this.router.navigate(['/tasks'])
        },
        error : (err) => {
          console.error('Login failed', err);
          alert('Login failed. Please check your credentials and try again.');
        }
      });
    }else{
      console.error('Form is invalid');
    }
  }
}
