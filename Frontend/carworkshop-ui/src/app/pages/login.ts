import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { HttpClientModule } from '@angular/common/http';
import notify from 'devextreme/ui/notify';
import { AuthService } from '../../app/auth/auth';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule, HttpClientModule],
  templateUrl: './login.html'
})
export class LoginComponent {
  username = '';
  password = '';
  loading = false;

  constructor(private auth: AuthService, private router: Router) {}

  submit() {
    if (!this.username || !this.password) {
      notify('Enter username and password', 'warning', 1500);
      return;
    }
    this.loading = true;
    this.auth.login(this.username, this.password).subscribe({
      next: (res: any) => {
        // Expect backend to return: { token: '...', employeeID, name, ... }
        const token = res?.token || res?.Token;
        const user  = {
          employeeID: res?.employeeID ?? res?.EmployeeID,
          name: res?.name ?? res?.Name,
          username: this.username
        };
        if (!token) {
          this.loading = false;
          notify('Invalid login response', 'error', 1800);
          return;
        }
        this.auth.setSession({ token, user });
        notify('Welcome!', 'success', 1200);
        this.router.navigateByUrl('/dashboard');
      },
      error: () => {
        this.loading = false;
        notify('Invalid credentials', 'error', 1800);
      }
    });
  }
}
