import { Component } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import CustomStore from 'devextreme/data/custom_store';
import notify from 'devextreme/ui/notify';
import { DxDataGridModule, DxTemplateModule } from 'devextreme-angular';

const API_TASKS = 'https://localhost:7039/api/taskservices';
const API_LINES = 'https://localhost:7039/api/tasklines';
const API_EMPS = 'https://localhost:7039/api/employees';

// (Optional) date safety for SQL Server
const DATE_FIELDS = ['startTime', 'endTime', 'receivedAt', 'deliveredAt'] as const;
const SQL_MIN = new Date('1753-01-01T00:00:00Z');
const toIso = (v: any) => (v ? new Date(v).toISOString() : null);
const clampSql = (iso: string | null) => (!iso ? null : (new Date(iso) < SQL_MIN ? SQL_MIN.toISOString() : iso));
function normalizeDates(obj: any) {
  DATE_FIELDS.forEach(f => { if (obj[f] !== undefined) obj[f] = clampSql(toIso(obj[f])); });
}

@Component({
  selector: 'app-tasks',
  standalone: true,
  imports: [DxDataGridModule, DxTemplateModule],
  templateUrl: './tasks.html'
})



export class TasksComponent {
  employeesStore = new CustomStore({
  key: 'employeeID',
  load: () => this.http.get<any[]>(API_EMPS).toPromise()
});
  tasksStore = new CustomStore({
    key: 'taskID',

    load: () =>
      this.http.get<any[]>(API_TASKS).toPromise(),

    insert: (values) => {
      const payload = { ...values };
      normalizeDates(payload);
      return this.http.post(API_TASKS, payload).toPromise();
    },

    update: (key, values) => {
      const payload = { taskID: key, ...values };
      normalizeDates(payload);
      return this.http.put(`${API_TASKS}/${key}`, payload).toPromise();
    },

    remove: (key) =>
      this.http.delete(`${API_TASKS}/${key}`).toPromise()
        .then(() => void 0) // <-- Promise<void> to satisfy CustomStore typing
        .catch(err => {
          const msg = err?.error || 'Cannot delete task (related records exist).';
          notify(msg, 'warning', 2500);
          throw err;
        })
        
  });

  constructor(private http: HttpClient) {}

  // Detail rows store per task
  getTaskLinesStore(taskId: number) {
    return new CustomStore({
      key: 'taskLineID',

      load: () =>
        this.http.get<any[]>(`${API_LINES}?taskId=${taskId}`).toPromise(),

      insert: (values) => {
        const payload = { taskID: taskId, ...values };
        // (optionally let server calc lineTotal from quantity * unitPrice)
        return this.http.post(API_LINES, payload).toPromise();
      },

      update: (key, values) =>
        this.http.put(`${API_LINES}/${key}`, values).toPromise(),

      remove: (key) =>
        this.http.delete(`${API_LINES}/${key}`).toPromise()
          .then(() => void 0) // <-- Promise<void>
          .catch(err => {
            const msg = err?.error || 'Cannot delete line (referenced by invoice?)';
            notify(msg, 'warning', 2500);
            throw err;
          })
    });
  }
  private readonly API_CREATE_FROM_TASK = 'https://localhost:7039/api/invoices/from-task';

createInvoiceFromTask(e: any) {
  const task = e?.row?.data;
  const id = task?.taskID;
  if (!id) return;

  this.http.post<any>(`${this.API_CREATE_FROM_TASK}/${id}`, {})
    .subscribe({
      next: (inv) => {
        const invId = inv?.invoiceID ?? inv?.InvoiceID;
        notify(invId ? `Invoice #${invId} created` : 'Invoice created', 'success', 1800);
        // Optionally navigate to Invoices:
        // this.router.navigateByUrl('/invoices');
      },
      error: (err) => {
        const msg = typeof err?.error === 'string'
          ? err.error
          : 'Failed to create invoice (ensure task has lines with quantity & unit price).';
        notify(msg, 'error', 2500);
      }
    });
}

}
