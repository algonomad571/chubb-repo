import { Injectable, computed, inject, signal } from '@angular/core';
import { Auth } from './auth';
import { Ticket } from './models/ticket.model';

@Injectable({
  providedIn: 'root',
})
export class TicketService {
  private auth = inject(Auth);

  // Sample tickets matching the screenshot
  private tickets = signal<Ticket[]>([
    {
      id: 101,
      issue: 'Laptop not working',
      department: 'IT',
      priority: 'High',
      status: 'Open',
      createdBy: 'demo-user',
      description: 'Laptop fails to boot after the latest OS update.',
    },
    {
      id: 102,
      issue: 'VPN connection failed',
      department: 'Finance',
      priority: 'High',
      status: 'Open',
      createdBy: 'alice',
      description: 'Unable to connect to the corporate VPN from home.',
    },
    {
      id: 103,
      issue: 'Password reset',
      department: 'HR',
      priority: 'Low',
      status: 'Resolved',
      createdBy: 'demo-user',
      description: 'Requested a password reset for the HR self-service portal.',
    },
    {
      id: 104,
      issue: 'Printer not responding',
      department: 'HR',
      priority: 'Medium',
      status: 'Open',
      createdBy: 'demo-user',
      description: '3rd-floor network printer is stuck in offline mode.',
    },
    {
      id: 105,
      issue: 'Software installation',
      department: 'IT',
      priority: 'Low',
      status: 'Resolved',
      createdBy: 'bob',
      description: 'Need VS Code and Node.js installed on workstation.',
    },
  ]);

  // All tickets (used by Admin Console)
  allTickets = this.tickets.asReadonly();

  visibleTickets = computed<Ticket[]>(() => {
    if (this.auth.isAdmin()) {
      return this.tickets();
    }

    return this.tickets().filter(
      (t) => t.createdBy === this.auth.username() && t.status === 'Open'
    );
  });

  // TODO (Step 2): Implement getTicketById(id):
  //   Look up the ticket inside this.visibleTickets() so users cannot
  //   access someone else's ticket (or a resolved ticket) just by typing the URL!
  getTicketById(id: number): Ticket | undefined {
    return this.visibleTickets().find((t) => t.id === id);
  }

  resolveTicket(id: number) {
    if (!this.auth.isAdmin()) {
      return;
    }

    this.tickets.update((list) =>
      list.map((t) => (t.id === id ? { ...t, status: 'Resolved' } : t))
    );
  }
}
