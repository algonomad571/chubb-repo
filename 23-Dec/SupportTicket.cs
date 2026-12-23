using System;
using System.Collections.Generic;

namespace CSharpAdvancedExercises
{
    public class SupportTicket
    {
        public int TicketId { get; set; }
        public string Description { get; set; }
        public int Priority { get; set; }
        public string Status { get; set; }
    }

    class Program
    {
        // 1. Switch expression to classify priorities
        static string ClassifyPriority(int priority) => priority switch
        {
            1 => "Critical",
            2 => "High",
            3 => "Medium",
            4 => "Low",
            _ => "Invalid"
        };

        // Combined helper demonstrating null pattern matching and property pattern matching
        static void DisplayTicketInfo(SupportTicket ticket)
        {
            // 3. Null pattern matching to handle a missing ticket
            if (ticket is null)
            {
                Console.WriteLine("   [Missing Ticket] No ticket data available.");
                return;
            }

            string classification = ClassifyPriority(ticket.Priority);
            Console.Write($"   Ticket #{ticket.TicketId}: \"{ticket.Description}\" | Priority: {ticket.Priority} ({classification}) | Status: {ticket.Status}");

            // 2. Property pattern matching to identify tickets with Priority 1 and Status "Open"
            if (ticket is { Priority: 1, Status: "Open" })
            {
                Console.Write("  --> [URGENT ACTION REQUIRED]");
            }

            Console.WriteLine();
        }

        static void Main(string[] args)
        {
            // Initialize five tickets with different priorities and statuses
            List<SupportTicket> tickets = new List<SupportTicket>
            {
                new SupportTicket { TicketId = 1, Description = "Database server down", Priority = 1, Status = "Open" },
                new SupportTicket { TicketId = 2, Description = "Payment gateway timeout", Priority = 2, Status = "In Progress" },
                new SupportTicket { TicketId = 3, Description = "UI alignment issue on mobile", Priority = 3, Status = "Open" },
                new SupportTicket { TicketId = 4, Description = "Update footer copyright year", Priority = 4, Status = "Closed" },
                new SupportTicket { TicketId = 5, Description = "Login page bug", Priority = 1, Status = "Closed" },
                null // Added to demonstrate null pattern matching
            };

            // 4. Display the classification of every ticket
            Console.WriteLine("=== Support Ticket Classifications ===");
            foreach (var ticket in tickets)
            {
                DisplayTicketInfo(ticket);
            }
        }
    }
}