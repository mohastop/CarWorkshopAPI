import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { CommonModule } from '@angular/common';
import { DxDataGridModule } from 'devextreme-angular';
import notify from 'devextreme/ui/notify';

const API = 'https://localhost:7039/api/customercars'; // <-- update port if needed
const KEY = 'carID';

// Date columns in this table:
const DATE_FIELDS: string[] = ['warrantyStartDate', 'warrantyEndDate'];

// SQL Server datetime min (avoid out-of-range if DB column type is 'datetime')
const SQL_MIN_DATE = new Date('1753-01-01T00:00:00Z');

function toISO(v: any): string | null {
  if (!v) return null;
  const d = new Date(v);
  return isNaN(d.getTime()) ? null : d.toISOString();
}

function clampSqlDate(iso: string | null): string | null {
  if (!iso) return null;
  const d = new Date(iso);
  if (isNaN(d.getTime())) return null;
  if (d < SQL_MIN_DATE) return SQL_MIN_DATE.toISOString();
  return iso;
}

function normalizeDates(obj: any, fields: string[]) {
  fields.forEach(f => {
    if (obj[f] !== undefined) obj[f] = clampSqlDate(toISO(obj[f]));
  });
}

@Component({
  selector: 'app-vehicles',
  standalone: true,
  imports: [CommonModule, DxDataGridModule],
  templateUrl: './vehicles.html',
})
export class VehiclesComponent implements OnInit {
  vehicles: any[] = [];

  constructor(private http: HttpClient, private cdr: ChangeDetectorRef) {}

  ngOnInit(): void { this.load(); }

  private load() {
    this.http.get<any[]>(API).subscribe({
      next: (data) => {
        this.vehicles = data;
        this.cdr.detectChanges(); // force grid repaint
      },
      error: (err) => {
        console.error('Load vehicles failed:', err);
        notify('Load failed', 'error', 2000);
      }
    });
  }

  onSaving(e: any) {
    if (!e.changes?.length) return;
    e.cancel = true; // prevent client-only change

    const change = e.changes[0];
    const done = (msg: string) => { notify(msg, 'success', 1500); this.load(); };
    const fail = (msg = 'Save failed') => { notify(msg, 'error', 2000); };

    if (change.type === 'insert') {
      const payload = { ...change.data };
      normalizeDates(payload, DATE_FIELDS);

      this.http.post(API, payload).subscribe({
        next: () => done('Added'),
        error: (err) => { console.error('Add failed:', err); fail(); }
      });
    }

    if (change.type === 'update') {
      const id = change.key;
      const currentRow = this.vehicles.find(r => r[KEY] === id);
      if (!currentRow) { console.warn('Row not found for update:', id); return; }

      const payload = { ...currentRow, ...change.data }; // FULL entity
      normalizeDates(payload, DATE_FIELDS);

      this.http.put(`${API}/${id}`, payload).subscribe({
        next: () => done('Updated'),
        error: (err) => { console.error('Update failed:', err); fail(); }
      });
    }

    if (change.type === 'remove') {
      const id = change.key;
      this.http.delete(`${API}/${id}`).subscribe({
        next: () => done('Deleted'),
        error: (err) => {
          console.error('Delete failed:', err);
          const msg = typeof err?.error === 'string'
            ? err.error
            : 'Delete blocked (record is referenced by other data)';
          notify(msg, 'warning', 2500);
          this.load();
        }
      });
    }
  }
}
