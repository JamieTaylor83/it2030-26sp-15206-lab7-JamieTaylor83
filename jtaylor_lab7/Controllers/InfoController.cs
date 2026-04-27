using jtaylor_lab7.Models;
using Microsoft.AspNetCore.Mvc;

namespace jtaylor_lab7.Controllers
{
    public class InfoController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Results(PersonInfo autoModel, bool useAutomaticBinding)
        {
            PersonInfo finalModel;

            if (useAutomaticBinding)
            {
                finalModel = autoModel;
                ViewBag.BindingMode = "Automatic";
            }
            else
            {
                var name = Request.Form["Name"].ToString();

                int age = 0;
                int.TryParse(Request.Form["Age"], out age);

                DateTime birthDate = DateTime.MinValue;
                DateTime.TryParse(Request.Form["BirthDate"], out birthDate);

                finalModel = new PersonInfo
                {
                    Name = name,
                    Age = age,
                    BirthDate = birthDate
                };

                ViewBag.BindingMode = "Manual";
            }

            return View(finalModel);
        }
    }
}
