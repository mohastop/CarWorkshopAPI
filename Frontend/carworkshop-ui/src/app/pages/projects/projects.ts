import { Component } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import CustomStore from 'devextreme/data/custom_store';
import notify from 'devextreme/ui/notify';
import { DxDataGridModule, DxTemplateModule } from 'devextreme-angular';

const API_PROJECTS = 'https://localhost:7039/api/projects';
const API_TASKS    = 'https://localhost:7039/api/taskservices';
const API_INV_FROM_PROJECT = 'https://localhost:7039/api/invoices/from-project';

// SQL Server date safety
const PROJ_DATE_FIELDS = ['startDate', 'endDate'] as const;
const TASK_DATE_FIELDS = ['startTime', 'endTime', 'receivedAt', 'deliveredAt'] as const;
const SQL_MIN = new Date('1753-01-01T00:00:00Z');
const toIso = (v: any) => (v ? new Date(v).toISOString() : null);
const clampSql = (iso: string | null) => (!iso ? null : (new Date(iso) < SQL_MIN ? SQL_MIN.toISOString() : iso));
function normalizeDates(obj: any, fields: readonly string[]) {
  fields.forEach(f => { if (obj[f] !== undefined) obj[f] = clampSql(toIso(obj[f])); });
}

@Component({
  selector: 'app-projects',
  standalone: true,
  imports: [DxDataGridModule, DxTemplateModule],
  templateUrl: './projects.html'
})
export class ProjectsComponent {

  // Top grid store: Projects
  projectsStore = new CustomStore({
    key: 'projectID',

    load: () =>
      this.http.get<any[]>(API_PROJECTS).toPromise(),

    insert: (values) => {
      const payload = { ...values };
      normalizeDates(payload, PROJ_DATE_FIELDS);
      return this.http.post(API_PROJECTS, payload).toPromise();
    },

    update: (key, values) => {
      const payload = { projectID: key, ...values };
      normalizeDates(payload, PROJ_DATE_FIELDS);
      return this.http.put(`${API_PROJECTS}/${key}`, payload).toPromise();
    },

    remove: (key) =>
      this.http.delete(`${API_PROJECTS}/${key}`).toPromise()
        .then(() => void 0)
        .catch(err => {
          const msg = err?.error || 'Cannot delete project (related records exist).';
          notify(msg, 'warning', 2500);
          throw err;
        })
  });

  constructor(private http: HttpClient) {}

  // Detail store per Project: its Tasks
  getProjectTasksStore(projectId: number) {
    return new CustomStore({
      key: 'taskID',

      load: () =>
        this.http.get<any[]>(`${API_TASKS}?projectId=${projectId}`).toPromise(),

      insert: (values) => {
        const payload = { projectID: projectId, ...values };
        normalizeDates(payload, TASK_DATE_FIELDS);
        return this.http.post(API_TASKS, payload).toPromise();
      },

      update: (key, values) => {
        const payload = { taskID: key, projectID: projectId, ...values };
        normalizeDates(payload, TASK_DATE_FIELDS);
        return this.http.put(`${API_TASKS}/${key}`, payload).toPromise();
      },

      remove: (key) =>
        this.http.delete(`${API_TASKS}/${key}`).toPromise()
          .then(() => void 0)
          .catch(err => {
            const msg = err?.error || 'Cannot delete task (related data exists).';
            notify(msg, 'warning', 2500);
            throw err;
          })
    });
  }

  // Create invoice from Project
  createInvoiceFromProject(e: any) {
    const row = e?.row?.data;
    const id = row?.projectID;
    if (!id) return;
    this.http.post<any>(`${API_INV_FROM_PROJECT}/${id}`, {})
      .subscribe({
        next: (inv) => {
          const invId = inv?.invoiceID ?? inv?.InvoiceID;
          notify(invId ? `Invoice #${invId} created from project` : 'Invoice created', 'success', 1800);
        },
        error: (err) => {
          const msg = typeof err?.error === 'string'
            ? err.error
            : 'Failed to create invoice (project tasks must have lines).';
          notify(msg, 'error', 2500);
        }
      });
  }
}
