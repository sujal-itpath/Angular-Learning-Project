import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { Task } from '../models/task.model';
import { environment } from '../../../../src/environments/environment';
import { AuthService } from './auth.service';

@Injectable({ providedIn: 'root' })
export class TaskService {
  private apiUrl = `${environment.apiUrl}/Task`;

  constructor(private http: HttpClient, private authService: AuthService) {}

  getTasks(): Observable<Task[]> {
  return this.http.get<Task[]>(`${this.apiUrl}/all`).pipe(
    map((tasks) => {
      const user = this.authService.getUser();
      if (!user) return [];

      const { userId, role } = user;

      if (role === 'Admin') {
        // Admin sees tasks created by admin (for others)
        return tasks.filter(t => t.createdByAdmin && t.userId !== userId);
      } else if (role === 'User') {
        // User sees tasks assigned to him OR created by self
        return tasks.filter(t => t.userId === userId);
      }

      return [];
    })
  );
}



  createTask(task: Partial<Task>): Observable<Task> {
    return this.http.post<Task>(`${this.apiUrl}/create`, task);
  }

  editTask(id: number, task: Partial<Task>): Observable<Task> {
    return this.http.put<Task>(`${this.apiUrl}/edit/${id}`, task);
  }

  deleteTask(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
