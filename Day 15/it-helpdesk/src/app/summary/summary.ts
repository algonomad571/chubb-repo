import { Component, computed, inject } from '@angular/core';
import { Auth } from '../auth';
import { TicketService } from '../ticket.service';

@Component({
  selector: 'app-summary',
  imports: [],
  templateUrl: './summary.html',
  styleUrl: './summary.css',
})
export class Summary {
  auth = inject(Auth);
  private ticketService = inject(TicketService);

  // TODO: Each count is automatically scoped by role because it reads from visibleTickets()!
  totalCount = computed(() => this.ticketService.visibleTickets().length);
  openCount = computed(
    () => this.ticketService.visibleTickets().filter((t) => t.status === 'Open').length
  );
  resolvedCount = computed(
    () => this.ticketService.visibleTickets().filter((t) => t.status === 'Resolved').length
  );
  highPriorityCount = computed(
    () => this.ticketService.visibleTickets().filter((t) => t.priority === 'High').length
  );
}
