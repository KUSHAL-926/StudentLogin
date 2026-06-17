using Microsoft.AspNetCore.Mvc;
using StudentLogin.Models;
using System.Net;

namespace StudentLogin.Controllers
{
    public class LoginController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult LgnPage()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> LgnPage(Credentials cred)
        {
            await Task.Delay(1000);
           if(cred.UserPass=="Kushal@1926" && cred.UserName=="Kushal")
            {
                return RedirectToAction("StudPage",
             new { user = cred.UserName });
            }
           else
            {
                return View();
            }
        }
        public IActionResult StudPage(string user)
        {
            ViewBag.User = user;
            return View();
        }
        public IActionResult Attendence()
        {
            
            return View();
        }
        [HttpPost]
        public IActionResult Attendence(Attend attendence)
        {
            int knum = 21;
            if (attendence.Name == "Kushal" && attendence.Rollnum == knum)
            {
                return RedirectToAction();
            }
            
            return View();
        }

        
        
    }
}
