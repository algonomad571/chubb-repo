import { Component, computed, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { map } from 'rxjs';
import { Auth } from '../auth';
import { TicketService } from '../ticket.service';

@Component({
  selector: 'app-ticket-details',
  imports: [RouterLink],
  templateUrl: './ticket-details.html',
  styleUrl: './ticket-details.css',
})
export class TicketDetails {
  auth = inject(Auth);
  private route = inject(ActivatedRoute);
  private ticketService = inject(TicketService);

  private ticketId = toSignal(
    this.route.paramMap.pipe(
      map((params) => {
        const raw = Number(params.get('id'));
        return Number.isInteger(raw) && raw > 0 ? raw : null;
      })
    ),
    { initialValue: null }
  );

  ticket = computed(() => {
    const id = this.ticketId();
    return id === null ? undefined : this.ticketService.getTicketById(id);
  });

  markResolved(id: number) {
    this.ticketService.resolveTicket(id);
  }
}
