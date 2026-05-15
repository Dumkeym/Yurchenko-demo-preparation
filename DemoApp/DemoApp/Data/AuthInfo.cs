using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoApp
{
    public class AuthInfo
    {
        public enum UserRole
        {
            Guest,
            Client,
            Manager,
            Administrator
        }

        public static UserRole Role { get; set; } = UserRole.Guest;
        public static string UserName { get; set; } = "Неавторизованный пользователь";
    }
}
