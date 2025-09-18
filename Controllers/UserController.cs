using Assignment___2__MVC___Project_.Models;
using Assignment___2__MVC___Project_.Models.Enum;
using Microsoft.AspNetCore.Mvc;

namespace Assignment___2__MVC___Project_.Controllers
{
    public class UserController : Controller
    {
        public IActionResult Users()
        {

            List<UserViewModel> users = new List<UserViewModel>();

            UserViewModel user1 = new UserViewModel()
            {
                UserId = 1,
                FirstName = "Md.Sabbir",
                LastName = "hossen",
                ContactNumber = "01748494985849",
                Email = "mdsjudgi@gmail.com",
                UserType = Models.Enum.UserType.Admin,
                CreatedDate = DateTime.Now.AddDays(-30)
            };

            UserViewModel user2 = new UserViewModel()
            {
                UserId = 2,
                FirstName = "Fatema",
                LastName = "Begum",
                ContactNumber = "01722222222",
                Email = "fatema@email.com",
                UserType = UserType.Gust,
                CreatedDate = DateTime.Now.AddDays(-25)
            };

            UserViewModel user3 = new UserViewModel()
            {
                UserId = 3,
                FirstName = "Karim",
                LastName = "Uddin",
                ContactNumber = "01733333333",
                Email = "karim@email.com",
                UserType = UserType.External,
                CreatedDate = DateTime.Now.AddDays(-25)
            };

            UserViewModel user4 = new UserViewModel()
            {
                UserId = 4,
                FirstName = "Nasir",
                LastName = "Hossain",
                ContactNumber = "01744444444",
                Email = "nasir@email.com",
                UserType = UserType.Standard,
                CreatedDate = DateTime.Now.AddDays(-15)
            };

            users.Add(user1);
            users.Add(user2);
            users.Add(user3);
            users.Add(user4);

            return View(users);
        }
    }
}
