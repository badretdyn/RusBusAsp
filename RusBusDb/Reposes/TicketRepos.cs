using Microsoft.EntityFrameworkCore;
using RusBusDb.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RusBusDb.Reposes
{
    public static class TicketRepos
    {
        public static async Task Add(string tripId, string userId, string surname, string name, string fathername, int seat, RusBusContext db)
        {
            if (string.IsNullOrWhiteSpace(surname) || string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(fathername))
                throw new ArgumentException("data can not be empty");

            db.Tickets.Add(new Ticket(tripId, userId, surname, name, fathername, seat));

            try
            {
                await db.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new ApplicationException("error while saving ticket", ex);
            }
        }

        public static async Task<List<Ticket>> GetUserTickets(string userId, RusBusContext db)
        {
            return await db.Tickets
                   .Where(ticket => ticket.UserId == userId)
                   .ToListAsync();
        }

        public static async Task Delete(string id, RusBusContext db)
        {
            var ticket = db.Tickets.FirstOrDefault(i => i.Id == id);
            if (ticket != null)
            {
                db.Tickets.Remove(ticket);
                await db.SaveChangesAsync();
                return;
            }
            throw new ApplicationException("error while deleting ticket");
        }
    }
}
