// src/app/pages/attendance/attendance.ts
import { Component, OnInit, ChangeDetectorRef, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { DxDataGridModule } from 'devextreme-angular';
import CustomStore from 'devextreme/data/custom_store';
import notify from 'devextreme/ui/notify';
import { AuthService } from '../auth/auth'; // <-- make sure this path is correct

const API_ATT = 'https://localhost:7039/api/Attendance';

@Component({
  selector: 'app-attendance',
  standalone: true,
  imports: [CommonModule, DxDataGridModule],
  templateUrl: './attendance.html'
})
export class AttendanceComponent implements OnInit {
  private http = inject(HttpClient);
  private cdr = inject(ChangeDetectorRef);
  private auth = inject(AuthService); // <-- no constructor token issues

  store!: CustomStore;
  employeeID: number | null = null;

  ngOnInit(): void {
    this.employeeID = this.auth.getEmployeeId();

    // If you want to show only this employee's records, hit a filtered endpoint or filter client-side.
    // Here we pass employeeID as a query param if your backend supports it. Otherwise, load all then filter.
    this.store = new CustomStore({
      key: 'attendanceID',
      load: () =>
        new Promise<any[]>((resolve) => {
          const url = this.employeeID
            ? `${API_ATT}?employeeId=${this.employeeID}`
            : API_ATT;

          this.http.get<any[]>(url).subscribe({
            next: rows => resolve(Array.isArray(rows) ? rows : []),
            error: err => {
              console.warn('Attendance load failed:', err);
              resolve([]);
            }
          });
        })
    });
  }

private errMsg(err: any): string {
  return (typeof err?.error === 'string' && err.error)
      || err?.error?.title
      || err?.error?.message
      || err?.message
      || 'Operation failed';
}

checkIn() {
  if (!this.employeeID) { notify('Unknown employee', 'error', 1600); return; }

  // Backend usually expects { employeeID: <number> }
  const payload = { employeeID: this.employeeID };

  this.http.post(`${API_ATT}/check-in`, payload).subscribe({
    next: () => { notify('Checked in', 'success', 1200); this.refresh(); },
    error: (err) => notify(this.errMsg(err), 'error', 2200)
  });
}

checkOut() {
  if (!this.employeeID) { notify('Unknown employee', 'error', 1600); return; }

  const payload = { employeeID: this.employeeID };

  this.http.post(`${API_ATT}/check-out`, payload).subscribe({
    next: () => { notify('Checked out', 'success', 1200); this.refresh(); },
    error: (err) => notify(this.errMsg(err), 'error', 2200)
  });
}


  refresh() {
    (this.store as any).load().then(() => this.cdr.detectChanges());
  }
}
