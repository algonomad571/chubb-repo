using System;
using System.Collections.Generic;

namespace CollectionsExercises
{
    public class Ticket
    {
        public int TicketId { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }

        public Ticket(int ticketId, string description, string status)
        {
            TicketId = ticketId;
            Description = description;
            Status = status;
        }

        public override string ToString()
        {
            return $"Ticket #{TicketId} | {Description} | Status: {Status}";
        }
    }

    public class SupportSystem
    {
        private Queue<Ticket> pendingTickets = new Queue<Ticket>();
        private Stack<Ticket> resolvedTickets = new Stack<Ticket>();

        public void AddTicket(Ticket ticket)
        {
            if (ticket == null)
            {
                Console.WriteLine("Cannot add a null ticket.");
                return;
            }

            if (ContainsTicketId(ticket.TicketId))
            {
                Console.WriteLine($"Error: Ticket #{ticket.TicketId} already exists. Duplicate not added.");
                return;
            }

            pendingTickets.Enqueue(ticket);
            Console.WriteLine($"Queued -> {ticket}");
        }

        private bool ContainsTicketId(int ticketId)
        {
            foreach (Ticket t in pendingTickets)
            {
                if (t.TicketId == ticketId)
                {
                    return true;
                }
            }

            foreach (Ticket t in resolvedTickets)
            {
                if (t.TicketId == ticketId)
                {
                    return true;
                }
            }

            return false;
        }

        public void ProcessNextTicket()
        {
            if (pendingTickets.Count == 0)
            {
                Console.WriteLine("No pending tickets to process.");
                return;
            }

            Ticket ticket = pendingTickets.Dequeue();
            ticket.Status = "Resolved";
            resolvedTickets.Push(ticket);
            Console.WriteLine($"Processed & Resolved (FIFO) -> {ticket}");
        }

        public void DisplayPendingTickets()
        {
            Console.WriteLine("\n--- Pending Tickets (Queue Order) ---");
            if (pendingTickets.Count == 0)
            {
                Console.WriteLine("No pending tickets.");
                return;
            }

            foreach (Ticket t in pendingTickets)
            {
                Console.WriteLine(t);
            }
        }

        public void PeekMostRecentlyResolved()
        {
            Console.WriteLine("\n--- Most Recently Resolved Ticket (Peek) ---");
            if (resolvedTickets.Count == 0)
            {
                Console.WriteLine("No resolved tickets in the stack.");
                return;
            }

            Ticket latest = resolvedTickets.Peek();
            Console.WriteLine(latest);
        }

        public void ReopenMostRecentlyResolved()
        {
            Console.WriteLine("\n--- Reopening Most Recently Resolved Ticket ---");
            if (resolvedTickets.Count == 0)
            {
                Console.WriteLine("Cannot reopen: No resolved tickets in the stack.");
                return;
            }

            Ticket ticket = resolvedTickets.Pop();
            ticket.Status = "Pending";
            pendingTickets.Enqueue(ticket);
            Console.WriteLine($"Reopened & re-queued -> {ticket}");
        }

        public void DisplayCounts()
        {
            Console.WriteLine($"\nTicket Counts -> Pending: {pendingTickets.Count} | Resolved: {resolvedTickets.Count}");
        }
    }

    class Program
    {
        static void Main()
        {
            SupportSystem support = new SupportSystem();

            // Initialize the queue
            support.AddTicket(new Ticket(101, "Password reset", "Pending"));
            support.AddTicket(new Ticket(102, "Network issue", "Pending"));
            support.AddTicket(new Ticket(103, "Software installation", "Pending"));
            support.AddTicket(new Ticket(104, "Printer issue", "Pending"));
            support.AddTicket(new Ticket(105, "Email configuration", "Pending"));

            Console.WriteLine("\n--- Testing Operations ---");

            // 1. Add new tickets (unique + duplicate check)
            support.AddTicket(new Ticket(106, "VPN access", "Pending"));
            support.AddTicket(new Ticket(101, "Duplicate ticket", "Pending"));

            // 2, 3, 4. Process tickets in FIFO order, mark Resolved, push to stack
            support.ProcessNextTicket();
            support.ProcessNextTicket();

            // 5. Display all pending tickets
            support.DisplayPendingTickets();

            // 6. Peek most recently resolved ticket without removing it
            support.PeekMostRecentlyResolved();
            support.DisplayCounts();

            // 7. Reopen most recently resolved ticket (pop -> Pending -> enqueue)
            support.ReopenMostRecentlyResolved();

            // 8. Display pending and resolved ticket counts & final queue
            support.DisplayCounts();
            support.DisplayPendingTickets();
            support.PeekMostRecentlyResolved();
        }
    }
}