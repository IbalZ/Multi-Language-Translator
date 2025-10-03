using Microsoft.AspNetCore.Mvc;
using LanguageTranslator.Services;

namespace LanguageTranslator.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult About()
        {
            // Team information - UPDATE WITH YOUR ACTUAL TEAM DETAILS
            ViewBag.TeamMembers = new[]
            {
                new { Name = "MUHAMMAD IQBAL ZULFAN BIN ZULHAIRI", StudentId = "AM2412018160", Role = "Backend Developer" },
                new { Name = "MUHAMMAD IMRAN BIN AFIZAL", StudentId = "AM2412018180", Role = "Frontend Developer" }
            };

            ViewBag.ProjectDescription = "This Multi-Language Translator is developed for SWC3633/SWC4443 Web API Development assignment. It demonstrates integration with Google Cloud Translation API to provide real-time text translation between multiple languages.";

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}