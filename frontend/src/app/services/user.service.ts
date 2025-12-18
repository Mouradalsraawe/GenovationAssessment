import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { User, CreateUserDto, UpdateUserDto } from '../models/user.model';
import { ApiResponse } from '../models/auth.model';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class UserService {
  private readonly apiUrl = `${environment.apiUrl}/Users`;
  private readonly authUrl = `${environment.apiUrl}/Auth`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<User[]> {
    return this.http.get<ApiResponse<User[]>>(this.apiUrl).pipe(
      map(response => response.data || [])
    );
  }

  getById(id: string): Observable<User> {
    return this.http.get<ApiResponse<User>>(`${this.apiUrl}/${id}`).pipe(
      map(response => response.data!)
    );
  }

  update(id: string, user: UpdateUserDto): Observable<void> {
    return this.http.put<ApiResponse<void>>(`${this.apiUrl}/${id}`, user).pipe(
      map(() => void 0)
    );
  }

  delete(id: string): Observable<void> {
    return this.http.delete<ApiResponse<void>>(`${this.apiUrl}/${id}`).pipe(
      map(() => void 0)
    );
  }

  // Admin only - create user with any role
  createAdmin(user: CreateUserDto): Observable<void> {
    return this.http.post<ApiResponse<void>>(`${this.authUrl}/register-admin`, user).pipe(
      map(() => void 0)
    );
  }
}

