using System;
using System.Collections.Generic;

namespace CollectionsExercises
{
    public class TrainingRegistrationSystem
    {
        private Dictionary<string, HashSet<string>> courses =
            new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);

        public void AddCourse(string courseName)
        {
            if (string.IsNullOrWhiteSpace(courseName))
            {
                Console.WriteLine("Course name cannot be empty.");
                return;
            }

            if (courses.ContainsKey(courseName))
            {
                Console.WriteLine($"Error: Course '{courseName}' already exists. Duplicate not added.");
                return;
            }

            courses[courseName] = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            Console.WriteLine($"Added course: {courseName}");
        }

        public void RegisterParticipant(string courseName, string participantName)
        {
            if (string.IsNullOrWhiteSpace(participantName))
            {
                Console.WriteLine("Participant name cannot be empty.");
                return;
            }

            if (!courses.ContainsKey(courseName))
            {
                Console.WriteLine($"Cannot register '{participantName}': Course '{courseName}' does not exist.");
                return;
            }

            bool added = courses[courseName].Add(participantName);
            if (added)
            {
                Console.WriteLine($"Registered '{participantName}' for '{courseName}'.");
            }
            else
            {
                Console.WriteLine($"Duplicate skipped: '{participantName}' is already registered for '{courseName}'.");
            }
        }

        public void RemoveParticipant(string courseName, string participantName)
        {
            if (!courses.ContainsKey(courseName))
            {
                Console.WriteLine($"Cannot remove '{participantName}': Course '{courseName}' does not exist.");
                return;
            }

            bool removed = courses[courseName].Remove(participantName);
            if (removed)
            {
                Console.WriteLine($"Removed '{participantName}' from '{courseName}'.");
            }
            else
            {
                Console.WriteLine($"Missing record: '{participantName}' is not registered in '{courseName}'.");
            }
        }

        public HashSet<string> GetAllUniqueParticipants()
        {
            HashSet<string> uniqueParticipants = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (KeyValuePair<string, HashSet<string>> entry in courses)
            {
                foreach (string participant in entry.Value)
                {
                    uniqueParticipants.Add(participant);
                }
            }

            return uniqueParticipants;
        }

        public void DisplayAllUniqueParticipants()
        {
            Console.WriteLine("\n--- All Unique Participants Across Courses ---");
            HashSet<string> unique = GetAllUniqueParticipants();

            if (unique.Count == 0)
            {
                Console.WriteLine("No participants registered.");
                return;
            }

            foreach (string participant in unique)
            {
                Console.WriteLine($"- {participant}");
            }
        }

        public void DisplayParticipantsInBoth(string courseA, string courseB)
        {
            Console.WriteLine($"\n--- Participants Attending Both '{courseA}' and '{courseB}' ---");
            if (!courses.ContainsKey(courseA) || !courses.ContainsKey(courseB))
            {
                Console.WriteLine("One or both courses do not exist.");
                return;
            }

            HashSet<string> intersection = new HashSet<string>(courses[courseA], StringComparer.OrdinalIgnoreCase);
            intersection.IntersectWith(courses[courseB]);

            if (intersection.Count == 0)
            {
                Console.WriteLine("No participants attend both courses.");
                return;
            }

            foreach (string participant in intersection)
            {
                Console.WriteLine($"- {participant}");
            }
        }

        public void DisplayParticipantsInAllCourses()
        {
            Console.WriteLine("\n--- Participants Attending All Courses ---");
            if (courses.Count == 0)
            {
                Console.WriteLine("No courses available.");
                return;
            }

            HashSet<string> common = null;
            foreach (KeyValuePair<string, HashSet<string>> entry in courses)
            {
                if (common == null)
                {
                    common = new HashSet<string>(entry.Value, StringComparer.OrdinalIgnoreCase);
                }
                else
                {
                    common.IntersectWith(entry.Value);
                }
            }

            if (common == null || common.Count == 0)
            {
                Console.WriteLine("No participants attend all courses.");
                return;
            }

            foreach (string participant in common)
            {
                Console.WriteLine($"- {participant}");
            }
        }

        public void DisplayCourseCounts()
        {
            Console.WriteLine("\n--- Course-Wise Participant Counts ---");
            if (courses.Count == 0)
            {
                Console.WriteLine("No courses available.");
                return;
            }

            foreach (KeyValuePair<string, HashSet<string>> entry in courses)
            {
                Console.WriteLine($"{entry.Key}: {entry.Value.Count}");
            }
        }

        public int CalculateTotalUniqueParticipants()
        {
            return GetAllUniqueParticipants().Count;
        }
    }

    class Program
    {
        static void Main()
        {
            TrainingRegistrationSystem system = new TrainingRegistrationSystem();

            // Initialize courses
            system.AddCourse("C#");
            system.AddCourse("Angular");
            system.AddCourse("SQL");

            // Initialize participants
            system.RegisterParticipant("C#", "Rahul");
            system.RegisterParticipant("C#", "Priya");
            system.RegisterParticipant("C#", "Amit");

            system.RegisterParticipant("Angular", "Priya");
            system.RegisterParticipant("Angular", "Sneha");
            system.RegisterParticipant("Angular", "Rahul");

            system.RegisterParticipant("SQL", "Amit");
            system.RegisterParticipant("SQL", "Kiran");
            system.RegisterParticipant("SQL", "Sneha");

            Console.WriteLine("\n--- Testing Operations ---");

            // 1 & 2. Register new participant + prevent duplicate within a course
            system.RegisterParticipant("SQL", "Rahul");
            system.RegisterParticipant("C#", "Rahul");
            system.RegisterParticipant("Python", "Meera");

            // 3. Remove a participant (existing + missing)
            system.RemoveParticipant("C#", "Amit");
            system.RemoveParticipant("C#", "Unknown");

            // 4. Display all unique participants across courses
            system.DisplayAllUniqueParticipants();

            // 5. Participants attending both C# and Angular
            system.DisplayParticipantsInBoth("C#", "Angular");

            // 6. Participants attending all three courses
            system.DisplayParticipantsInAllCourses();

            // 7. Course-wise participant count
            system.DisplayCourseCounts();

            // 8. Total number of unique participants
            Console.WriteLine($"\nTotal Unique Participants: {system.CalculateTotalUniqueParticipants()}");
        }
    }
}