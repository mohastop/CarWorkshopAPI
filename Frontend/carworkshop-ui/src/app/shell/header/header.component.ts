// src/app/layout/shell.ts
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { DxToolbarModule } from 'devextreme-angular';

@Component({
  selector: 'app-shell',
  standalone: true,
  imports: [CommonModule, RouterModule, DxToolbarModule],
  template: `
    <dx-toolbar [items]="items"></dx-toolbar>
    <div style="padding:16px">
      <router-outlet></router-outlet>
    </div>
  `
})
export class ShellComponent {
  items = [
    { location: 'before', widget: 'dxButton', options: { text: 'Car Workshop', stylingMode: 'text', onClick: () => location.assign('/dashboard') } },

    { location: 'center', widget: 'dxButton', options: { text: 'Dashboard',  stylingMode: 'text', onClick: () => location.assign('/dashboard') } },
    { location: 'center', widget: 'dxButton', options: { text: 'Customers',  stylingMode: 'text', onClick: () => location.assign('/customers') } },
    { location: 'center', widget: 'dxButton', options: { text: 'Vehicles',   stylingMode: 'text', onClick: () => location.assign('/vehicles') } },
    { location: 'center', widget: 'dxButton', options: { text: 'Inventory',  stylingMode: 'text', onClick: () => location.assign('/inventory') } },
    { location: 'center', widget: 'dxButton', options: { text: 'Employees',  stylingMode: 'text', onClick: () => location.assign('/employees') } },
    { location: 'center', widget: 'dxButton', options: { text: 'Projects',   stylingMode: 'text', onClick: () => location.assign('/projects') } },
    { location: 'center', widget: 'dxButton', options: { text: 'Tasks',      stylingMode: 'text', onClick: () => location.assign('/tasks') } },
    { location: 'center',  widget: 'dxButton', options: { text: 'Invoices',   stylingMode: 'text', onClick: () => location.assign('/invoices') } },
    
    { location: 'after',  widget: 'dxButton', options: { text: 'Attendance',     stylingMode: 'text', onClick: () => { localStorage.removeItem('token'); location.assign('/attendance'); } } },
    { location: 'after',  widget: 'dxButton', options: { text: 'Logout',     stylingMode: 'text', onClick: () => { localStorage.removeItem('token'); location.assign('/logout'); } } },
  ];
}
