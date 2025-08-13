using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RusBusDb.Entities
{
    public class Ticket
    {
        public string Id { get; set; }

        public string TripId { get; set; }

        public string UserId { get; set; }

        public string Surname { get; set; }

        public string Name { get; set; }

        public string Fathername { get; set; }

        public int Seat { get; set; }

        public Ticket(string tripId, string userId, string surname, string name, string fathername, int seat)
        {
            Id = Guid.NewGuid().ToString();
            TripId = tripId;
            UserId = userId;
            Surname = surname;
            Name = name;
            Fathername = fathername;
            Seat = seat;
        }
    }
}
