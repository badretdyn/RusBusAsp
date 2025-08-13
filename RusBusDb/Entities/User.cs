using System.Text.Json.Serialization;

namespace RusBusDb.Entities
{
    public class User
    {
        public string Id { get; set; }

        public string Login { get; set; }

        public string Password { get; set; }

        public Role Role { get; set; }

        //[JsonConstructor]
        //public User(string login, string password)
        //{
        //    Id = Guid.NewGuid().ToString();
        //    Login = login;
        //    Password = password;
        //    Role = Role.User;
        //}

        [JsonConstructor]
        public User(string login, string password, Role role)
        {
            Id = Guid.NewGuid().ToString();
            Login = login;
            Password = password;
            Role = role;
        }
    }

    public enum Role
    {
        User,
        Admin
    }
}
