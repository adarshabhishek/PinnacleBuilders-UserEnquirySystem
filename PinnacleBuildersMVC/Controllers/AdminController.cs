using Microsoft.AspNetCore.Mvc;
using PinnacleBuildersDAL.Models;
using PinnacleBuildersMVC.Models;
using PinnacleBuildersService.Services;

namespace PinnacleBuildersMVC.Controllers
{
    public class AdminController : Controller
    {
        private readonly IService _service;

        public AdminController(IService service)
        {
            _service = service;
        }

        // LOGIN GET
        public IActionResult Login()
        {
            return View();
        }

        // LOGIN POST
        [HttpPost]
        public IActionResult Login(Admin admin)
        {
            if (ModelState.IsValid)
            {
                var validAdmin = _service.ValidateAdminUser(
                    admin.EmailId,
                    admin.Password);

                if (validAdmin != null)
                {
                    return RedirectToAction("Index");
                }

                ViewBag.Message = "Invalid Email or Password";
            }

            return View(admin);
        }

        // REGISTER GET
        public IActionResult Register()
        {
            return View();
        }

        // REGISTER POST
        [HttpPost]
        public IActionResult Register(Admin admin)
        {
            if (ModelState.IsValid)
            {
                AdminUser adminUser = new AdminUser()
                {
                    EmailId = admin.EmailId,
                    Password = admin.Password
                };

                bool result = _service.RegisterAdmin(adminUser);

                if (result)
                {
                    return RedirectToAction("Login");
                }

                ViewBag.Message = "Email already exists";
            }

            return View(admin);
        }

        // INDEX
        public IActionResult Index()
        {
            var users = _service.GetUsersList();

            return View(users);
        }


        public IActionResult Details(int id)
        {
            var userDetail = _service.GetUser(id);

            if (userDetail == null)
            {
                return NotFound();
            }

            User user = new User()
            {
                Id = userDetail.Id,
                FirstName = userDetail.FirstName,
                LastName = userDetail.LastName,
                EmailId = userDetail.EmailId,
                Phone = userDetail.Phone,
                Location = userDetail.Location,
                Property_Type = userDetail.Property_Type
            };

            return View(user);
        }

        // CREATE GET
        public IActionResult Create()
        {
            return View();
        }

        // CREATE POST
        [HttpPost]
        public IActionResult Create(User user)
        {
            if (ModelState.IsValid)
            {
                UserDetail userDetail = new UserDetail()
                {
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    EmailId = user.EmailId,
                    Phone = user.Phone,
                    Location = user.Location,
                    Property_Type = user.Property_Type
                };

                bool result = _service.AddUserDetail(userDetail);

                if (result)
                {
                    return RedirectToAction("Index");
                }
            }

            return View(user);
        }

        // EDIT GET
        public IActionResult Edit(int id)
        {
            var userDetail = _service.GetUser(id);

            if (userDetail == null)
            {
                return NotFound();
            }

            User user = new User()
            {
                Id = userDetail.Id,
                FirstName = userDetail.FirstName,
                LastName = userDetail.LastName,
                EmailId = userDetail.EmailId,
                Phone = userDetail.Phone,
                Location = userDetail.Location,
                Property_Type = userDetail.Property_Type
            };

            return View(user);
        }

        // EDIT POST
        [HttpPost]
        public IActionResult Edit(User user)
        {
            if (ModelState.IsValid)
            {
                UserDetail userDetail = new UserDetail()
                {
                    Id = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    EmailId = user.EmailId,
                    Phone = user.Phone,
                    Location = user.Location,
                    Property_Type = user.Property_Type
                };

                bool result = _service.EditUserDetail(userDetail);

                if (result)
                {
                    return RedirectToAction("Index");
                }
            }

            return View(user);
        }

        public IActionResult Delete(int id)
        {
            var userDetail = _service.GetUser(id);

            if (userDetail == null)
            {
                return NotFound();
            }

            User user = new User()
            {
                Id = userDetail.Id,
                FirstName = userDetail.FirstName,
                LastName = userDetail.LastName,
                EmailId = userDetail.EmailId,
                Phone = userDetail.Phone,
                Location = userDetail.Location,
                Property_Type = userDetail.Property_Type
            };

            return View(user);
        
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            _service.DeleteUser(id);

            return RedirectToAction("Index");
        }
    }
}