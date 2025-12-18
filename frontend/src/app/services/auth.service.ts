import { Injectable, signal, computed } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { Observable, tap, map } from 'rxjs';
import { LoginRequest, RegisterRequest, LoginResponse, LoginResponseData, ApiResponse, TokenPayload } from '../models/auth.model';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly TOKEN_KEY = 'auth_token';
  private tokenSignal = signal<string | null>(this.getStoredToken());

  isAuthenticated = computed(() => !!this.tokenSignal() && !this.isTokenExpired());
  currentUser = computed(() => this.getDecodedToken());
  isAdmin = computed(() => this.currentUser()?.role === 'Admin');

  constructor(
    private http: HttpClient,
    private router: Router
  ) {}

  login(credentials: LoginRequest): Observable<LoginResponse> {
    return this.http.post<ApiResponse<LoginResponseData>>(`${environment.apiUrl}/Auth/login`, credentials)
      .pipe(
        map(response => {
          // Extract token from ApiResponse wrapper
          const token = response.data?.token || '';
          return { token };
        }),
        tap(response => {
          if (response.token) {
            this.setToken(response.token);
          }
        })
      );
  }

  register(data: RegisterRequest): Observable<ApiResponse<void>> {
    return this.http.post<ApiResponse<void>>(`${environment.apiUrl}/Auth/register`, data);
  }

  logout(): void {
    localStorage.removeItem(this.TOKEN_KEY);
    this.tokenSignal.set(null);
    this.router.navigate(['/login']);
  }

  getToken(): string | null {
    return this.tokenSignal();
  }

  private setToken(token: string): void {
    localStorage.setItem(this.TOKEN_KEY, token);
    this.tokenSignal.set(token);
  }

  private getStoredToken(): string | null {
    if (typeof window !== 'undefined') {
      return localStorage.getItem(this.TOKEN_KEY);
    }
    return null;
  }

  private getDecodedToken(): TokenPayload | null {
    const token = this.tokenSignal();
    if (!token) return null;

    try {
      const payload = token.split('.')[1];
      const decoded = atob(payload);
      const parsed = JSON.parse(decoded);
      return {
        sub: parsed.sub,
        username: parsed.username,
        role: parsed['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'] || parsed.role,
        exp: parsed.exp
      };
    } catch {
      return null;
    }
  }

  private isTokenExpired(): boolean {
    const decoded = this.getDecodedToken();
    if (!decoded) return true;
    return decoded.exp * 1000 < Date.now();
  }
}

