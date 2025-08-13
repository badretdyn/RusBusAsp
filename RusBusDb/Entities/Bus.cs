using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RusBusDb.Entities
{
    public class Bus
    {
        public Bus(string number, int seats)
        {
            Id = Guid.NewGuid().ToString(); ;
            Number = number;
            Seats = seats;
        }

        public string Id { get; set; }

        public string Number { get; set; }

        public int Seats { get; set; }
    }
}
