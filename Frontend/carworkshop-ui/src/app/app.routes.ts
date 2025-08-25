// src/app/app.routes.ts
import { Routes } from '@angular/router';
import { ShellComponent } from './shell/header/header.component';

// Standalone page components (direct imports are fine)
import { DashboardComponent } from './pages/dashboard/dashboard';
import { CustomersComponent } from './pages/customers/customers.component';
import { VehiclesComponent } from './pages/vehicles/vehicles';
import { InventoryComponent } from './pages/inventory/inventory';
import { EmployeesComponent } from './pages/employees/employees';
import { ProjectsComponent } from './pages/projects/projects';
import { TasksComponent } from './pages/tasks/tasks';
import { InvoicesComponent } from './pages/invoices/invoices';
import { AttendanceComponent } from './pages/attendance';

// ✅ make sure this path matches your guard file name.
// If your file is `auth.guard.ts`, use './auth/auth.guard' (shown below).
// If you actually created `auth-guard.ts`, keep './auth/auth-guard'.
import { authGuard } from './auth/auth-guard';

export const routes: Routes = [
  // Public
  { path: 'login', loadComponent: () => import('./pages/login').then(m => m.LoginComponent) },

  // Protected shell + all children
  {
    path: '',
    component: ShellComponent,
    canActivate: [authGuard],
    children: [
      {path: 'attendance', component: AttendanceComponent},
      { path: 'dashboard', component: DashboardComponent },
      { path: 'customers', component: CustomersComponent },
      { path: 'vehicles',  component: VehiclesComponent },
      { path: 'inventory', component: InventoryComponent },
      { path: 'employees', component: EmployeesComponent },
      { path: 'projects',  component: ProjectsComponent },
      { path: 'tasks',     component: TasksComponent },
      { path: 'invoices',  component: InvoicesComponent },
      { path: '', redirectTo: 'dashboard', pathMatch: 'full' }
    ]
  },

  // Fallback
  { path: '**', redirectTo: '' }
];
