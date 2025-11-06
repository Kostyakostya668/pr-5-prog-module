using add_pol_library.Models;
using add_pol_library_method;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace add_pol_library
{
    public class Helper
    {
        //private static BdCon _context;

        //public static BdCon GetContext()
        //{
        //    if (_context == null)
        //    {
        //        _context = new BdCon();
        //    }
        //    return _context;
        //}

        public void CreateUser()
        {

            Console.WriteLine("Создание новой учетной записи\nВводите данные для создания вашего профиля в доме");
            Console.Write("Имя пользователя:"); string username = Console.ReadLine();
            Console.Write("Почта:"); string email = Console.ReadLine();

            Console.Write("Пароль:"); string password0 = Console.ReadLine();
            HashPass hash = new HashPass();
            string password1 = hash.hash(password0);
            Console.Write($"Хэшированный пароль для пользвателя:{password1}\n");

            Console.Write("Ваш статус (резидент, работник):"); string role = Console.ReadLine();

            
            var user = new users
            {
                username = username,
                email = email,
                password = password1,
                role = role
            };

            using (var context = new BdCon())
            {
                context.users.Add(user);
                context.SaveChanges();
            }

        }

    }
}
