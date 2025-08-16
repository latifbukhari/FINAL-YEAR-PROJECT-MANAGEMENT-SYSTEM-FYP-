using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Web;
using System.Web.Mvc;
using WebApplication13.Models;
using System.Net.Mail;
using System.Net;


namespace WebApplication13.Controllers
{
    public class HomeController : Controller
    {
        private DbContext db = new DbContext();
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Contact()
        {
            return View();
        }

        // GET: About page
        //[HttpPost]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Contact(Contact model)
        {
            if (ModelState.IsValid)
            {
                db.Contacts.Add(model);
                db.SaveChanges();

                // Send Email Notification to Admin
                NotifyAdmin(model);

                TempData["Success"] = "Your message has been sent successfully!";
                return RedirectToAction("Contact");
            }
            return View(model);
        }
        [HttpPost]
        //public ActionResult Contact(ContactViewModel model)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        // Save data to the database
        //        using (var db = new DbContext())
        //        {
        //            var contact = new Contact
        //            {
        //                Name = model.Name,
        //                Email = model.Email,
        //                Message = model.Message,
        //                SubmittedAt = DateTime.Now
        //            };
        //            db.Contacts.Add(contact);
        //            db.SaveChanges();
        //        }

        //        // Return a JSON response for AJAX success handling
        //        return Json(new { success = true });
        //    }

        //    return Json(new { success = false });
        //}
        private void NotifyAdmin(Contact contact)
        {
            string adminEmail = System.Configuration.ConfigurationManager.AppSettings["AdminEmail"];
            string senderEmail = System.Configuration.ConfigurationManager.AppSettings["SenderEmail"];
            string senderPassword = System.Configuration.ConfigurationManager.AppSettings["SenderPassword"];

            string subject = "New Contact Form Submission";
            string body = $"Name: {contact.Name}\nEmail: {contact.Email}\nMessage: {contact.Message}\nSubmitted On: {contact.SubmittedAt}";

            try
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(senderEmail);
                mail.To.Add(adminEmail);
                mail.Subject = subject;
                mail.Body = body;
                mail.IsBodyHtml = false;
                mail.ReplyToList.Add(new MailAddress(contact.Email));

                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.Credentials = new NetworkCredential(senderEmail, senderPassword);
                smtp.EnableSsl = true;
                smtp.Send(mail);

                Console.WriteLine("Email sent successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending email: {ex.Message}");
            }
        }

        //private void NotifyAdmin(Contact contact)
        //{
        //    string adminEmail = "hafizlatif314@gmail.com"; // Admin email (YOU)
        //    string senderEmail = "latifbukhari64@gmail.com"; // System email (must match credentials)
        //    string senderPassword = "banyamaffcjwmerz"; // Use a Gmail App Password, NOT your real password

        //    string subject = "New Contact Form Submission";
        //    string body = $"Name: {contact.Name}\nEmail: {contact.Email}\nMessage: {contact.Message}\nSubmitted On: {contact.SubmittedAt}";

        //    try
        //    {
        //        MailMessage mail = new MailMessage();
        //        mail.From = new MailAddress(senderEmail);
        //        mail.To.Add(adminEmail);
        //        mail.Subject = subject;
        //        mail.Body = body;
        //        mail.IsBodyHtml = false; // Use true if sending HTML content
        //        mail.ReplyToList.Add(new MailAddress(contact.Email)); // Allows replying to user

        //        SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
        //        smtp.Credentials = new NetworkCredential(senderEmail, senderPassword);
        //        smtp.EnableSsl = true;
        //        smtp.Send(mail);

        //        Console.WriteLine("Email sent successfully!");
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Error sending email: {ex.Message}");
        //    }

            //using (var smtp = new SmtpClient("smtp.gmail.com", 587))
            //{
            //    smtp.Credentials = new NetworkCredential("your-email@example.com", "your-password");
            //    smtp.EnableSsl = true;
            //    smtp.Send("hafizlatif314@gmail.com", adminEmail, subject, body);
            //}
        //}


        public ActionResult About()
        {
            return View();
        }

        // Simulating a token store (in-memory for demo only)
        private static Dictionary<string, Tuple<string, DateTime>> tokenStore = new Dictionary<string, Tuple<string, DateTime>>();

        [HttpGet]
        public ActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Check if username exists in groups
            var user = db.Groups.FirstOrDefault(g => g.GroupName == model.Username);
            if (user == null)
            {
                ModelState.AddModelError(nameof(model.Username), "Username not found.");
                return View(model);
            }

            // OPTIONAL: Add a basic mapping of username to email for verification
            // In real apps, email must come from DB, but we skip that per your request
            var validEmail = GetExpectedEmailForGroup(model.Username);

            if (string.IsNullOrEmpty(validEmail) || !model.Email.Trim().Equals(validEmail, StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError(nameof(model.Email), "Email does not match the provided username.");
                return View(model);
            }

            // Generate token
            string token = Guid.NewGuid().ToString();
            DateTime expiry = DateTime.Now.AddHours(1);

            // Store in memory (simulate DB storage)
            tokenStore[model.Username] = Tuple.Create(token, expiry);

            // Build reset URL
            string resetUrl = Url.Action("ResetPassword", "Home", new { token = token, username = model.Username }, protocol: Request.Url.Scheme);

            // Send email
            SendPasswordResetEmail(model.Email, resetUrl);

            ViewBag.Message = "Password reset link has been sent to your email.";
            return View();
        }

        private void SendPasswordResetEmail(string toEmail, string resetLink)
        {
            string senderEmail = System.Configuration.ConfigurationManager.AppSettings["SenderEmail"];
            string senderPassword = System.Configuration.ConfigurationManager.AppSettings["SenderPassword"];

            string subject = "Password Reset Request";
            string body = $"Please click the following link to reset your password:<br/><a href='{resetLink}'>Reset Password</a><br/>This link will expire in 1 hour.";

            try
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(senderEmail);
                mail.To.Add(toEmail);
                mail.Subject = subject;
                mail.Body = body;
                mail.IsBodyHtml = true;

                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.Credentials = new NetworkCredential(senderEmail, senderPassword);
                smtp.EnableSsl = true;
                smtp.Send(mail);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error sending password reset email: " + ex.Message);
            }
        }

        // Simulated email lookup based on username (you may use config or flat file)
        private string GetExpectedEmailForGroup(string username)
        {
            // Simulate known email mapping
            var knownEmails = new Dictionary<string, string>
    {
        { "group1", "group1@example.com" },
        { "group2", "group2@example.com" },
        // Add more if needed
    };

            return knownEmails.ContainsKey(username.ToLower()) ? knownEmails[username.ToLower()] : null;
        }


    }
}