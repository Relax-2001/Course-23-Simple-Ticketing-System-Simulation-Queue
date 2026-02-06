using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course_23_Simple_Ticketing_System_Simulation_Queue
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Queue<string> Tickets = new Queue<string>();
            
            for (int i = 101; i < 106; i++)
            {
                Tickets.Enqueue(i.ToString());
            }

            foreach (var item in Tickets)
            {
                Console.WriteLine($"Ticket Issued : Ticket {item}");
            }

            Console.WriteLine("\nTicket system simulation started.");
            while(Tickets.Count > 0)
            {
                Console.WriteLine($"\nProcessing Ticket {Tickets.Dequeue()}");

                if(Tickets.Count > 0)
                {
                    Console.WriteLine($"\nTickets Remaining {string.Join(", ", Tickets)}");
                }
                else
                {
                    Console.WriteLine("\nNo more tickets in the queue.");
                }

            }

            Console.WriteLine("\nTicketing System Simulation Ended.");

            Console.ReadKey();
        }
    }
}
