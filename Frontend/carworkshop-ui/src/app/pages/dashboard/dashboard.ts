import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { CommonModule } from '@angular/common';
import { DxChartModule, DxPieChartModule } from 'devextreme-angular';
import { forkJoin, of } from 'rxjs';
import { catchError } from 'rxjs/operators';
import notify from 'devextreme/ui/notify';

type Invoice = { invoiceID:number; totalAmount:number; dateIssued?:string; status?:string; };
type Task    = { taskID:number; status?:string; startTime?:string; };

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, DxChartModule, DxPieChartModule],
  templateUrl: './dashboard.html',
})
export class DashboardComponent implements OnInit {
  // KPIs
  totalCustomers = 0;
  totalVehicles  = 0;
  totalProjects  = 0;
  totalTasks     = 0;
  totalInvoices  = 0;
  totalRevenue   = 0;

  // Charts
  taskStatusData: { status:string; count:number }[] = [];
  revenueByMonth: { month:string; amount:number }[] = [];

  private api = {
    customers: 'https://localhost:7039/api/customers',
    vehicles:  'https://localhost:7039/api/customercars',
    projects:  'https://localhost:7039/api/projects',
    tasks:     'https://localhost:7039/api/TaskServices',
    invoices:  'https://localhost:7039/api/invoices',
  };

  constructor(private http: HttpClient, private cdr: ChangeDetectorRef) {}

  ngOnInit(): void { this.loadAll(); }

  private loadAll() {
    forkJoin({
      customers: this.http.get<any[]>(this.api.customers).pipe(catchError(err => { console.error('customers', err); return of([]); })),
      vehicles:  this.http.get<any[]>(this.api.vehicles ).pipe(catchError(err => { console.error('vehicles',  err); return of([]); })),
      projects:  this.http.get<any[]>(this.api.projects ).pipe(catchError(err => { console.error('projects',  err); return of([]); })),
      tasks:     this.http.get<Task[]>( this.api.tasks    ).pipe(catchError(err => { console.error('tasks',     err); return of([] as Task[]); })),
      invoices:  this.http.get<Invoice[]>(this.api.invoices).pipe(catchError(err => { console.error('invoices',  err); return of([] as Invoice[]); })),
    }).subscribe({
      next: ({ customers, vehicles, projects, tasks, invoices }) => {
        // counts
        this.totalCustomers = customers.length;
        this.totalVehicles  = vehicles.length;
        this.totalProjects  = projects.length;
        this.totalTasks     = tasks.length;
        this.totalInvoices  = invoices.length;

        // revenue
        this.totalRevenue = invoices.reduce((sum, x) => sum + (Number(x.totalAmount) || 0), 0);

        // task status pie
        const statusMap = new Map<string, number>();
        tasks.forEach(t => {
          const s = (t.status || 'Unknown').trim() || 'Unknown';
          statusMap.set(s, (statusMap.get(s) || 0) + 1);
        });
        this.taskStatusData = Array.from(statusMap.entries()).map(([status, count]) => ({ status, count }));

        // revenue by month (YYYY-MM)
        const monthMap = new Map<string, number>();
        invoices.forEach(inv => {
          if (!inv.dateIssued) return;
          const d = new Date(inv.dateIssued);
          if (isNaN(d.getTime())) return;
          const key = `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, '0')}`;
          monthMap.set(key, (monthMap.get(key) || 0) + (Number(inv.totalAmount) || 0));
        });
        this.revenueByMonth = Array.from(monthMap.entries())
          .sort(([a],[b]) => a.localeCompare(b))
          .map(([month, amount]) => ({ month, amount }));

        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('dashboard load error', err);
        notify('Failed to load dashboard data', 'error', 2000);
      }
    });
  }
}
