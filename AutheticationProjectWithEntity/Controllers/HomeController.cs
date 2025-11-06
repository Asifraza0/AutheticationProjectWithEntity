using AutheticationProjectWithEntity.Data;
using AutheticationProjectWithEntity.Models;
using Microsoft.AspNetCore.Mvc;
using System;

namespace AutheticationProjectWithEntity.Controllers
{
    public class HomeController : Controller
    {
        private readonly DataContext _db;
        public HomeController(DataContext db) => _db = db;


        [HttpGet]
        public IActionResult Auth()
        {
            return View(new Authentication());
        }

        [HttpPost]
        public async Task<IActionResult> Auth(Authentication a)
        {
            if (!ModelState.IsValid)
                return View(a);
            _db.UserInfo.Add(a);
            await _db.SaveChangesAsync();

            TempData["me"] = "Registered";
            return RedirectToAction("Login");
            
        }
        public IActionResult Error()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Forget()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Forget(Authentication a)
        {
            if (!ModelState.IsValid)
                return View(a);

            string  gmail = a.Gmail.Trim(); 
          

            if (!string.IsNullOrEmpty(gmail))
            {
                var user = _db.UserInfo.FirstOrDefault(u =>
                    u.IsDelete == false &&
                    (u.UserName.ToString() == gmail || u.Gmail.ToString() == gmail)
                );

              
          
            if (user != null)
            {

                
                user.Password = a.Password;
                _db.SaveChanges();
             
                TempData["me"] = "Password reset successfully";
                return RedirectToAction("Login");
            }
            else
            {
               
                //ViewBag.ErrorMessage = "User not found";
                    TempData["me"] = "User not found";
                    return RedirectToAction("Forget");
            }
                
            }

            return View();
        }


        [HttpPost]
        public IActionResult Login(LoginM l)
        {
            if (!ModelState.IsValid)
            {
                return View(l);
            }

            var user = _db.UserInfo
                .Where(s =>
                    ((l.Gmail.ToString() ?? "") == s.Gmail.ToString() || (l.Gmail.ToString() ?? "") == s.UserName.ToString())
                    && ((l.Password.ToString() ?? "") == s.Password.ToString()) && s.IsDelete == false).ToList();

            if (user.Count > 0)
            {
                TempData["me"] = "Login Successful";
                return RedirectToAction("Index", "Dashboard");
            }
            else
            {
                TempData["me"] = "Invalid Password or UserName";
                return RedirectToAction("Login");
            }
        }

    }
}
