import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { CommonModule } from '@angular/common';
import { DxDataGridModule } from 'devextreme-angular';
import notify from 'devextreme/ui/notify';

const API = 'https://localhost:7039/api/employees';
const KEY = 'employeeID';
const DATE_FIELDS = ['hireDate', 'lastLogin', 'lastPresentDate'];
const SQL_MIN_DATE = new Date('1753-01-01T00:00:00Z');

const toISO = (v: any) => (v ? new Date(v).toISOString() : null);
const clampSql = (iso: string | null) => {
  if (!iso) return null;
  const d = new Date(iso);
  return d < SQL_MIN_DATE ? SQL_MIN_DATE.toISOString() : iso;
};
const normalizeDates = (obj: any, fields: string[]) =>
  fields.forEach(f => { if (obj[f] !== undefined) obj[f] = clampSql(toISO(obj[f])); });

@Component({
  selector: 'app-employees',
  standalone: true,
  imports: [CommonModule, DxDataGridModule],
  templateUrl: './employees.html',
})
export class EmployeesComponent implements OnInit {
  employees: any[] = [];
  constructor(private http: HttpClient, private cdr: ChangeDetectorRef) {}
  ngOnInit() { this.load(); }

  private load() {
    this.http.get<any[]>(API).subscribe({
      next: d => { this.employees = d; this.cdr.detectChanges(); },
      error: () => notify('Load failed', 'error', 2000)
    });
  }

  onSaving(e: any) {
    if (!e.changes?.length) return;
    e.cancel = true;
    const ch = e.changes[0];
    const done = (m: string) => { notify(m, 'success', 1500); this.load(); };
    const fail = (m='Save failed') => notify(m, 'error', 2000);

    if (ch.type === 'insert') {
      const payload = { ...ch.data }; normalizeDates(payload, DATE_FIELDS);
      this.http.post(API, payload).subscribe({ next: () => done('Added'), error: () => fail() });
    }
    if (ch.type === 'update') {
      const id = ch.key;
      const curr = this.employees.find(r => r[KEY] === id);
      const payload = { ...curr, ...ch.data }; normalizeDates(payload, DATE_FIELDS);
      this.http.put(`${API}/${id}`, payload).subscribe({ next: () => done('Updated'), error: () => fail() });
    }
    if (ch.type === 'remove') {
      const id = ch.key;
      this.http.delete(`${API}/${id}`).subscribe({
        next: () => done('Deleted'),
        error: (err) => notify(err?.error || 'Cannot delete: related records exist', 'warning', 3000)
      });
    }
  }
}
