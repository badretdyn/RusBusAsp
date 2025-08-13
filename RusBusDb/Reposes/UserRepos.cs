using Microsoft.EntityFrameworkCore;
using RusBusDb.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RusBusDb.Reposes
{
    public static class UserRepos
    {
        public static async Task<List<User>> Get(RusBusContext db)
        {
            try
            {
                return await db.Users.AsNoTracking().ToListAsync();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("error while getting users", ex);
            }
        }

        public static async Task<User> GetById(string id, RusBusContext db)
        {
            var user = await db.Users.FirstOrDefaultAsync(i => i.Id == id);
            if (user != null) return user;
            throw new ApplicationException("error while getting user");
        }

        public static async Task Add(string login, string password, Role role, RusBusContext db)
        {
            if (string.IsNullOrWhiteSpace(login))
                throw new ArgumentException("login can not be empty");
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("password can not be empty");

            if (await db.Users.AnyAsync(u => u.Login == login))
                throw new InvalidOperationException("user with this login exists");

            db.Users.Add(new User(login, password, role));

            try
            {
                await db.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new ApplicationException("error while saving user", ex);
            }
        }

        public static async Task<User> Find(string login, string password, Role role, RusBusContext db)
        {
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("login or password can not be empty");

            try
            {
                var user = await db.Users
                    .AsNoTracking()
                    .FirstOrDefaultAsync(u => u.Login == login && u.Password == password && u.Role == role);

                if (user == null)
                    throw new InvalidOperationException("user is not found");

                return user;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("error while finding the user", ex);
            }
        }

        public static async Task EditById(string id, string login, string password, RusBusContext db)
        {
            var user = db.Users.FirstOrDefault(i => i.Id == id);
            if (user != null)
            {
                user.Login = login;
                user.Password = password;
                await db.SaveChangesAsync();
            }
            else throw new Exception("error while editing user");
        }

        public static async Task Delete(string id, RusBusContext db)
        {
            var user = db.Users.FirstOrDefault(i => i.Id == id);
            if (user != null)
            {
                var userTickets = db.Tickets.Where(t => t.UserId == id).ToList();
                db.Tickets.RemoveRange(userTickets);

                db.Users.Remove(user);
                await db.SaveChangesAsync();
                return;
            }
            throw new ApplicationException("error while deleting user");
        }
    }
}
