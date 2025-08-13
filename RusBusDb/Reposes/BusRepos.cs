using Microsoft.EntityFrameworkCore;
using RusBusDb.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RusBusDb.Reposes
{
    public static class BusRepos
    {
        public static async Task<List<Bus>> Get(RusBusContext db)
        {
            try
            {
                return await db.Buses.AsNoTracking().ToListAsync();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("error while getting users", ex);
            }
        }

        public static async Task<Bus> GetById(string id, RusBusContext db)
        {
            var bus = await db.Buses.FirstOrDefaultAsync(i => i.Id == id);
            if (bus != null) return bus;
            throw new ApplicationException("error while getting user");
        }

        public static async Task Add(string number, int seats, RusBusContext db)
        {
            if (string.IsNullOrWhiteSpace(number))
                throw new ArgumentException("login can not be empty");

            if (await db.Buses.AnyAsync(i => i.Number == number))
                throw new InvalidOperationException("user with this login exists");

            db.Buses.Add(new Bus(number, seats));

            try
            {
                await db.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new ApplicationException("error while saving user", ex);
            }
        }

        public static async Task EditById(string id, string number, int seats, RusBusContext db)
        {
            var bus = db.Buses.FirstOrDefault(i => i.Id == id);
            if (bus != null)
            {
                bus.Number = number;
                bus.Seats = seats;
                await db.SaveChangesAsync();
            }
            else throw new Exception("error while editing user");
        }

        public static async Task Delete(string id, RusBusContext db)
        {
            var bus = db.Buses.FirstOrDefault(i => i.Id == id);
            if (bus != null)
            {
                db.Buses.Remove(bus);
                await db.SaveChangesAsync();
                return;
            }
            throw new ApplicationException("error while deleting bus");
        }
    }
}
