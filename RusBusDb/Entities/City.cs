using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RusBusDb.Entities
{
    public class City
    {
        public string Id { get; set; }

        public string Name { get; set; }

        public City(string name)
        {
            Id = Guid.NewGuid().ToString();
            Name = name;
        }
    }
}
