import { Component, inject, signal } from '@angular/core';
import { Auth } from '../auth';

interface PortalUser {
  name: string;
  username: string;
  role: 'admin' | 'user';
  active: boolean;
}

@Component({
  selector: 'app-admin',
  imports: [],
  templateUrl: './admin.html',
  styleUrl: './admin.css',
})
export class Admin {
  auth = inject(Auth);

  maintenanceMode = signal(false);
  statusMessage = signal('');

  users = signal<PortalUser[]>([
    { name: 'Emily Smith', username: 'emilys', role: 'admin', active: true },
    { name: 'Olivia Wilson', username: 'oliviaw', role: 'user', active: true },
    { name: 'James Davis', username: 'jamesd', role: 'user', active: false },
  ]);

  toggleMaintenance() {
    this.maintenanceMode.update((v) => !v);
    this.statusMessage.set(
      this.maintenanceMode()
        ? 'Maintenance mode enabled for non-admin users.'
        : 'Maintenance mode disabled.'
    );
  }

  toggleRole(username: string) {
    this.users.update((list) =>
      list.map((u) =>
        u.username === username
          ? { ...u, role: u.role === 'admin' ? 'user' : 'admin' }
          : u
      )
    );
    this.statusMessage.set(`Updated role for ${username}.`);
  }

  toggleStatus(username: string) {
    this.users.update((list) =>
      list.map((u) =>
        u.username === username ? { ...u, active: !u.active } : u
      )
    );
    this.statusMessage.set(`Updated account status for ${username}.`);
  }

  approveAllPayroll() {
    this.statusMessage.set('All pending payroll records have been approved.');
  }
}
