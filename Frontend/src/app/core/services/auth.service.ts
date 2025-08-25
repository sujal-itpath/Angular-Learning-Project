import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, tap } from 'rxjs';
import { LoginRequest, LoginResponse } from '../models/auth.model';
import { environment } from '../../../../src/environments/environment';
import { parseJwt } from '../../utils/jwt.utils';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private apiUrl = environment.apiUrl;
  private tokenSubject = new BehaviorSubject<string | null>(
    localStorage.getItem('token')
  );

  token$ = this.tokenSubject.asObservable();

  constructor(private http: HttpClient) {}

  login(credentials: LoginRequest) {
    return this.http
      .post<LoginResponse>(`${this.apiUrl}/User/login`, credentials)
      .pipe(
        tap((response) => {
          localStorage.setItem('token', response.token);
          this.tokenSubject.next(response.token);
        })
      );
  }

  logout() {
    localStorage.removeItem('token');
    this.tokenSubject.next(null);
    window.location.href = '/auth/login';
  }

  getToken(): string | null {
    return this.tokenSubject.value;
  }

  getUser(): { userId: number; role: string } | null {
    const token = this.getToken();
    if (!token) return null;

    const payload = parseJwt(token);
    if (!payload) return null;

    return {
      userId: Number(payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier']),
      role: payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role']
    };
  }

  isLoggedIn(): boolean {
    return !!this.getToken();
  }
}
