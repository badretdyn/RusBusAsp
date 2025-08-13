using Microsoft.EntityFrameworkCore;
using RusBusDb.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RusBusDb.Reposes
{
    public static class TripRepos
    {
        public static async Task<List<Trip>> Get(RusBusContext db)
        {
            try
            {
                return await db.Trips.AsNoTracking().ToListAsync();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("error while getting users", ex);
            }
        }

        public static async Task<Trip> GetById(string id, RusBusContext db)
        {
            var trip = await db.Trips.FirstOrDefaultAsync(i => i.Id == id);
            if (trip != null) return trip;
            throw new ApplicationException("error while getting user");
        }

        public static async Task Add(string busId, string startId, string endId, DateTime date, RusBusContext db)
        {
            if (string.IsNullOrWhiteSpace(busId))
                throw new ArgumentException("busId can not be empty");
            if (string.IsNullOrWhiteSpace(startId))
                throw new ArgumentException("startId can not be empty");
            if (string.IsNullOrWhiteSpace(endId))
                throw new ArgumentException("endId can not be empty");

            db.Trips.Add(new Trip(busId, startId, endId, date.ToUniversalTime()));

            try
            {
                await db.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new ApplicationException("error while saving trip", ex);
            }
        }

        public static async Task EditById(string id, string busId, string startId, string endId, DateTime date, RusBusContext db)
        {
            var trip = db.Trips.FirstOrDefault(i => i.Id == id);
            if (trip != null)
            {
                trip.BusId = busId;
                trip.StartId = startId;
                trip.EndId = endId;
                trip.Date = date.ToUniversalTime();
                await db.SaveChangesAsync();
            }
            else throw new Exception("error while editing user");
        }

        public static async Task Delete(string id, RusBusContext db)
        {
            var trip = db.Trips.FirstOrDefault(i => i.Id == id);
            if (trip != null)
            {
                db.Trips.Remove(trip);
                await db.SaveChangesAsync();
                return;
            }
            throw new ApplicationException("error while deleting bus");
        }
    }
}
