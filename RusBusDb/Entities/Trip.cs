using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RusBusDb.Entities
{
    public class Trip
    {
        public Trip(string busId, string startId, string endId, DateTime date)
        {
            Id = Guid.NewGuid().ToString();
            BusId = busId;
            StartId = startId;
            EndId = endId;
            Date = date;
        }

        public string Id { get; set; }

        public string BusId { get; set; }

        public string StartId {  get; set; }

        public string EndId { get; set; }

        public DateTime Date {  get; set; }
    }
}
