import { Injectable, signal, computed } from '@angular/core';
import { HttpClient } from '@angular/common/http';

const API_LOGIN = 'https://localhost:7039/api/auth/login';
const TOKEN_KEY = 'jwttoken';
const USER_KEY  = 'authuser';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private _token = signal<string | null>(localStorage.getItem(TOKEN_KEY));
  private _user  = signal<any | null>(JSON.parse(localStorage.getItem(USER_KEY) || 'null'));

  token = computed(() => this._token());
  user  = computed(() => this._user());
  isLoggedIn = computed(() => !!this._token());

  constructor(private http: HttpClient) {}

  login(username: string, password: string) {
    return this.http.post<any>(API_LOGIN, { username, password });
  }

  setSession(payload: { token: string, user?: any }) {
    localStorage.setItem(TOKEN_KEY, payload.token);
    this._token.set(payload.token);

    if (payload.user) {
      localStorage.setItem(USER_KEY, JSON.stringify(payload.user));
      this._user.set(payload.user);
    }
  }

  logout() {
    localStorage.removeItem(TOKEN_KEY);
    localStorage.removeItem(USER_KEY);
    this._token.set(null);
    this._user.set(null);
  }

  getEmployeeId(): number | null {
    const u = this._user();
    return u?.employeeID ?? u?.EmployeeID ?? null;
  }
}
