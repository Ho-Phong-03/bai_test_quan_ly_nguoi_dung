using System.Text.Json;
using Baitest.Models;

namespace Baitest.Services
{
    public class UserService : IUserService
    {
        private readonly string filePath = "Data/users.json";

        public UserService()
        {
            var dir = Path.GetDirectoryName(filePath);

            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir!);

            if (!File.Exists(filePath))
                File.WriteAllText(filePath, "[]");
        }

        public List<User> GetAll()
        {
            var json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
        }

        public User? GetById(int id)
        {
            return GetAll().FirstOrDefault(x => x.Id == id);
        }

        public void Add(User user)
        {
            var users = GetAll();

            user.Id = users.Any() ? users.Max(x => x.Id) + 1 : 1;

            users.Add(user);

            Save(users);
        }

        public void Update(User user)
        {
            var users = GetAll();

            var existing = users.FirstOrDefault(x => x.Id == user.Id);

            if (existing == null) return;

            existing.FullName = user.FullName;
            existing.BirthDate = user.BirthDate;
            existing.Email = user.Email;
            existing.Phone = user.Phone;
            existing.Address = user.Address;

            Save(users);
        }

        public void Delete(int id)
        {
            var users = GetAll();

            var user = users.FirstOrDefault(x => x.Id == id);

            if (user != null)
            {
                users.Remove(user);
                Save(users);
            }
        }

        private void Save(List<User> users)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            var json = JsonSerializer.Serialize(users, options);

            File.WriteAllText(filePath, json);
        }
    }
}