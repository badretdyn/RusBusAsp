using Microsoft.EntityFrameworkCore;
using RusBusDb.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RusBusDb.Reposes
{
    public static class CityRepos
    {
        public static async Task<List<City>> Get(RusBusContext db)
        {
            try
            {
                return await db.Cities.AsNoTracking().ToListAsync();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("error while getting cities", ex);
            }
        }

        public static async Task<City> GetById(string id, RusBusContext db)
        {
            var city = await db.Cities.FirstOrDefaultAsync(i => i.Id == id);
            if (city != null) return city;
            throw new ApplicationException("error while getting city");
        }

        public static async Task Add(string name, RusBusContext db)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("name can not be empty");

            if (await db.Cities.AnyAsync(i => i.Name == name))
                throw new InvalidOperationException("city with this name exists");

            db.Cities.Add(new City(name));

            try
            {
                await db.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new ApplicationException("error while saving city", ex);
            }
        }

        public static async Task EditById(string id, string name, RusBusContext db)
        {
            var city = db.Cities.FirstOrDefault(i => i.Id == id);
            if (city != null)
            {
                city.Name = name;
                await db.SaveChangesAsync();
            }
            else throw new Exception("error while editing city");
        }

        public static async Task Delete(string id, RusBusContext db)
        {
            var city = db.Cities.FirstOrDefault(i => i.Id == id);
            if (city != null)
            {
                db.Cities.Remove(city);
                await db.SaveChangesAsync();
                return;
            }
            throw new ApplicationException("error while deleting city");
        }
    }
}
