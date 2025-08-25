import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { CommonModule } from '@angular/common';
import { DxDataGridModule, DxTemplateModule } from 'devextreme-angular';
import CustomStore from 'devextreme/data/custom_store';
import notify from 'devextreme/ui/notify';

const API = 'https://localhost:7039/api/customers';            
const API_CONTACTS = 'https://localhost:7039/api/customercontacts'; 
const KEY = 'customerID';


const DATE_FIELDS: string[] = ['createdAt']; 


const SQL_MIN_DATE = new Date('1753-01-01T00:00:00Z');

// Helpers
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
    if (obj[f] !== undefined) {
      obj[f] = clampSqlDate(toISO(obj[f]));
    }
  });
}

@Component({
  selector: 'app-customers',
  standalone: true,
  imports: [CommonModule, DxDataGridModule, DxTemplateModule], 
  templateUrl: './customers.html',
})
export class CustomersComponent implements OnInit {
  customers: any[] = [];

  constructor(private http: HttpClient, private cdr: ChangeDetectorRef) {}

  ngOnInit(): void {
    this.load();
  }

  private load() {
    this.http.get<any[]>(API).subscribe({
      next: (data) => {
        this.customers = data;
        this.cdr.detectChanges(); 
      },
      error: (err) => {
        console.error('Load customers failed:', err);
        notify('Load failed', 'error', 2000);
      }
    });
  }

  
 getContactsStore(customerID: number) {
  const API_CONTACTS = 'https://localhost:7039/api/CustomerContacts';

  return new CustomStore({
    key: 'contactID',

    
    load: () => new Promise<any[]>((resolve) => {
      this.http.get<any[]>(`${API_CONTACTS}?customerId=${customerID}`).subscribe({
        next: (rows) => {
          const list = Array.isArray(rows) ? rows : [];
          resolve(list.filter(r => r?.customerID === customerID));
          
        },
        error: (err) => {
          
          resolve([]);
        }
      });
    }),

    insert: (values) => {
      const payload = { customerID, ...values }; // auto attach FK
      return this.http.post(API_CONTACTS, payload).toPromise();
    },

    update: (key, values) =>
      this.http.put(`${API_CONTACTS}/${key}`, values).toPromise(),

    remove: (key) =>
      this.http.delete(`${API_CONTACTS}/${key}`).toPromise()
        .then(() => void 0)
        .catch(err => {
          const msg = typeof err?.error === 'string'
            ? err.error
            : 'Cannot delete contact (related data exists).';
          notify(msg, 'warning', 2500);
          throw err;
        })
  });
}
  // ------------------------------------------------------

  onSaving(e: any) {
    if (!e.changes?.length) return;
    e.cancel = true; 

    const change = e.changes[0];

    const done = (msg: string) => {
      notify(msg, 'success', 1500);
      this.load();
    };
    const fail = (msg = 'Save failed') => {
      notify(msg, 'error', 2000);
    };

    if (change.type === 'insert') {
      const payload = { ...change.data };
      normalizeDates(payload, DATE_FIELDS);

      this.http.post(API, payload).subscribe({
        next: () => done('Added'),
        error: (err) => {
          console.error('Add failed:', err);
          fail();
        }
      });
    }

    if (change.type === 'update') {
      const id = change.key;
      const currentRow = this.customers.find(r => r[KEY] === id);
      if (!currentRow) {
        console.warn('Row not found for update key:', id);
        return;
      }

      const payload = { ...currentRow, ...change.data };
      normalizeDates(payload, DATE_FIELDS);

      this.http.put(`${API}/${id}`, payload).subscribe({
        next: () => done('Updated'),
        error: (err) => {
          console.error('Update failed:', err);
          fail();
        }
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
