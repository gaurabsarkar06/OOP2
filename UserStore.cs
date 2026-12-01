#nullable disable
using System.Collections.Generic;

namespace DetailsForm
{
    public class UserInfo
    {
        public string FullName;
        public string Email;
        public string Username;
        public string Password;
    }

    public static class UserStore
    {
        public static List<UserInfo> Users = new List<UserInfo>();

        static UserStore()
        {
            UserInfo admin = new UserInfo();
            admin.FullName = "Admin";
            admin.Email = "admin@mail.com";
            admin.Username = "admin";
            admin.Password = "1234";
            Users.Add(admin);
        }

        public static bool UsernameExists(string username)
        {
            foreach (UserInfo u in Users)
            {
                if (u.Username.ToLower() == username.ToLower())
                    return true;
            }
            return false;
        }

        public static void AddUser(string fullName, string email, string username, string password)
        {
            UserInfo u = new UserInfo();
            u.FullName = fullName;
            u.Email = email;
            u.Username = username;
            u.Password = password;
            Users.Add(u);
        }

        public static bool CheckLogin(string username, string password)
        {
            foreach (UserInfo u in Users)
            {
                if (u.Username.ToLower() == username.ToLower() && u.Password == password)
                    return true;
            }
            return false;
        }
    }
}