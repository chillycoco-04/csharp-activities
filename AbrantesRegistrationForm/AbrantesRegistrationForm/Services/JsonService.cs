using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using AbrantesRegistrationForm.Models;
using System.IO;
using System.Threading.Tasks;
using static AbrantesRegistrationForm.Models.User;
using System.Runtime.InteropServices;

namespace AbrantesRegistrationForm.Services
{
    public class JsonService
    {
        private string path = "users.json";

        // Load all users
        public List<User> LoadUsers()
        {
            if (!File.Exists(path))
                return new List<User>();

            string json = File.ReadAllText(path);
            return JsonConvert.DeserializeObject<List<User>>(json) ?? new List<User>();
        }

        // Save all users
        public void SaveUsers(List<User> users)
        {
            string json = JsonConvert.SerializeObject(users, Formatting.Indented);
            File.WriteAllText(path, json);
        }

        // Add new user
        public bool AddUser(User user)
        {
            var users = LoadUsers();

            // Prevent duplicate username
            if (users.Any(u => u.Username == user.Username))
                return false;

            users.Add(user);
            SaveUsers(users);
            return true;
        }

        // Validate username + password
        public bool ValidateUser(string username, string password)
        {
            var users = LoadUsers();
            return users.Any(u => u.Username == username && u.Password == password);
        }

        // Get user by username
        public User GetUser(string username)
        {
            var users = LoadUsers();
            return users.FirstOrDefault(u => u.Username == username);
        }

        // Optional: Delete user
        public bool DeleteUser(string username)
        {
            var users = LoadUsers();
            var user = users.FirstOrDefault(u => u.Username == username);

            if (user == null)
                return false;

            users.Remove(user);
            SaveUsers(users);
            return true;
        }
    }
}
