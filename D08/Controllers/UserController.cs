using D08.Models;
using D08.ViewModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace D08.Controllers
{
    public class UserController : Controller
    {


        private readonly UserManager<Client> UserManager;

        private readonly SignInManager<Client> SignInManager;
        public UserController(UserManager<Client> userManager , SignInManager<Client> signInManager)
        {
            UserManager = userManager;
            SignInManager = signInManager;
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Signup()
        {
            return View();
        }

        [HttpPost]

        public IActionResult Signup(SignupViewModel client)
        {

            if (ModelState.IsValid)
            {
                var newClient = new Client
                {
                    UserName = client.Email,
                    Email = client.Email,
                    FirstName = client.FirstName,
                    LastName = client.LastName,
                    Nationality = client.Nationality,
                    EducationLevel = client.EducationLevel
                };

                var res = UserManager.CreateAsync(newClient, client.Password).Result;

                if (res.Succeeded)
                {
                    return RedirectToAction("Login");
                }

            }

            return Content("Error");
        }

        public IActionResult Login()
        {
            return View();

        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel client)
        {
            if (ModelState.IsValid)
            {
                var user = await UserManager.FindByEmailAsync(client.Email);

                if(user != null)
                {
                    var val = await UserManager.CheckPasswordAsync(user, client.Password);

                    if(val)
                    {
                        await SignInManager.SignInAsync(user, true);
                        return RedirectToAction("GetAllCourses", "Course");
                    }

                }

            }

            return View(client);
        }

        public async Task<IActionResult> Logout()
        {
            await SignInManager.SignOutAsync();
            return RedirectToAction("Login");
        }


    }
}
