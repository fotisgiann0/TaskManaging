import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

interface LoginRequest {
  email: string;
  password: string;
}

interface LoginResponse {
  token: string;
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  private apiUrl = 'https://localhost:7216/api/Auth';

  constructor(private http: HttpClient) {}

  login(email: string, password: string): Observable<LoginResponse> {
    const loginData: LoginRequest = {
      email: email,
      password: password
    };

    return this.http.post<LoginResponse>(
      `${this.apiUrl}/login`,
      loginData
    );
  }
  private readonly tokenKey = 'auth_token';

saveToken(token: string): void {
  localStorage.setItem(this.tokenKey, token);
}

getToken(): string | null {
  return localStorage.getItem(this.tokenKey);
}

removeToken(): void {
  localStorage.removeItem(this.tokenKey);
}
}