using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ZIMBULKTANKERS.Models;
using System.Net;
using System.Net.Mail;
using Microsoft.AspNetCore.Mvc;

namespace ZIMBULKTANKERS.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult SouthAfrica()
        {
            return View();
        }

        public ActionResult Zimbabwe()
        {
            return View();
        }

        public ActionResult Zambia()
        {
            return View();
        }


        public ActionResult Certifications()
        {
            return View();
        }

        public ActionResult Memberships()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }


        public IActionResult SendContactEmail(ContactFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("Index");
            }

            var mail = new MailMessage();
            mail.To.Add("echoinfluence01@gmail.com"); // CHANGE if needed
            mail.From = new MailAddress("echoinfluence01@gmail.com");
            mail.Subject = "Website Contact Form Enquiry";
            mail.Body =
                $"Name: {model.Name}\n" +
                $"Email: {model.Email}\n\n" +
                $"Message:\n{model.Message}";
            mail.IsBodyHtml = false;          //LOOOK here Jival this is the code to add the company email

            var smtp = new SmtpClient("smtp.gmail.com")
            {
                Port = 587,
                Credentials = new NetworkCredential(
                  "echoinfluence01@gmail.com",   // YOUR GMAIL
                  "snnc fpqc jkns mgex"       // the 16-char app password
      ),
                EnableSsl = true
            };


            smtp.Send(mail);

            TempData["Success"] = "Your message has been sent successfully.";
            return RedirectToAction("Index");
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
