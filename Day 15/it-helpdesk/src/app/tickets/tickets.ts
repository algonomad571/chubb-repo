import { Component, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Auth } from '../auth';
import { TicketService } from '../ticket.service';

@Component({
  selector: 'app-tickets',
  imports: [RouterLink],
  templateUrl: './tickets.html',
  styleUrl: './tickets.css',
})
export class Tickets {
  auth = inject(Auth);
  private ticketService = inject(TicketService);

  selectedPriority = signal<string>('All');

  // TODO: Filter this.ticketService.visibleTickets() by selectedPriority().
  //   - If selectedPriority() === 'All', return all visibleTickets()
  //   - Otherwise, return only tickets where ticket.priority === selectedPriority()
  filteredTickets = computed(() => {
    const priority = this.selectedPriority();
    const list = this.ticketService.visibleTickets();
    return priority === 'All' ? list : list.filter((t) => t.priority === priority);
  });

  onPriorityChange(priority: string) {
    this.selectedPriority.set(priority);
  }
}
