import { Component, inject } from '@angular/core';
import { TicketService } from '../ticket.service';

@Component({
  selector: 'app-admin',
  imports: [],
  templateUrl: './admin.html',
  styleUrl: './admin.css',
})
export class Admin {
  private ticketService = inject(TicketService);

  // Admin Console reads allTickets (every user's tickets, open & resolved).
  allTickets = this.ticketService.allTickets;

  // TODO: Calls ticketService.resolveTicket(id) once you implement it.
  resolveTicket(id: number) {
    this.ticketService.resolveTicket(id);
  }
}
