export type UserRole = 'admin' | 'user' | '';
export type TicketPriority = 'High' | 'Medium' | 'Low';
export type TicketStatus = 'Open' | 'Resolved';

export interface Ticket {
  id: number;
  issue: string;
  department: string;
  priority: TicketPriority;
  status: TicketStatus;
  createdBy: string;
  description: string;
}
