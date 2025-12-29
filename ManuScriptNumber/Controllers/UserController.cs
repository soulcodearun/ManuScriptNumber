using ManuScriptNumber.CustomClass;
using ManuScriptNumber.Helpers;
using ManuScriptNumber.Models;
using ManuScriptNumber.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MimeKit;
using MailKit.Net.Smtp;
using MailKit.Security;

namespace ManuScriptNumber.Controllers
{
    public class UserController : Controller
    {
        private readonly PublicationContext _context;
        private readonly IEmailService _emailService;

        public UserController(PublicationContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        // =============================
        // GET: Register
        // =============================
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // =============================
        // POST: Register
        // =============================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(UserViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (model.Password != model.ConfirmPassword)
            {
                ModelState.AddModelError("Password", "Passwords do not match.");
                return View(model);
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // check if email already exists
                bool emailExists = await _context.Users.AnyAsync(u => u.EMail == model.EMail);
                if (emailExists)
                {
                    ModelState.AddModelError("EMail", "Email is already registered.");
                    return View(model);
                }

                // password salt/hash
                using var hmac = new System.Security.Cryptography.HMACSHA512();
                var passwordHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(model.Password));
                var passwordSalt = hmac.Key;

                // create user
                var user = new User
                {
                    UserId = model.UserId,
                    EMail = model.EMail,
                    PasswordHash = passwordHash,
                    Salt = passwordSalt,
                    CreatedAt = DateTime.Now,
                    IsVerified = false // NEW FIELD
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                // ==============================
                // 1️⃣ Send Verification Email
                // ==============================
                await SendEmailVerificationLinkAsync(user);

                // ==============================
                // 2️⃣ Send Admin Notification
                // ==============================
                await SendAdminNotificationAsync(user);

                await transaction.CommitAsync();

                TempData["SuccessMessage"] = "Registration successful! Check your email to verify your account.";
                TempData["ShowLoginModal"] = true;
                return RedirectToAction("Index", "Home");

            }
            catch
            {
                await transaction.RollbackAsync();
                ModelState.AddModelError("", "An error occurred while registering.");
                return View(model);
            }
        }

        // ======================================================
        // SEND VERIFICATION EMAIL
        // ======================================================
        private async Task SendEmailVerificationLinkAsync(User user)
        {
            // Create token
            var token = Guid.NewGuid().ToString();

            // Save token in DB
            var verify = new EmailToken
            {
                UserId = user.UserId,
                Token = token,
                Type = "EmailVerification",
                Expiry = DateTime.Now.AddHours(24)
            };

            _context.EmailTokens.Add(verify);
            await _context.SaveChangesAsync();

            // Create link
            var link = Url.Action("ConfirmEmail", "User",
                new { userId = user.UserId, token = token },
                protocol: HttpContext.Request.Scheme);

            // Email
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("CDRI Publication System", "no-reply@cdri.res.in"));
            message.To.Add(new MailboxAddress("", user.EMail));
            message.Subject = "Verify your Email - CDRI System";

            message.Body = new BodyBuilder
            {
                HtmlBody = $@"
                    <p>Dear <strong>{user.UserId}</strong>,</p>
                    <p>Please verify your email to activate your account.</p>
                    <p><a href='{link}' style='padding:10px 20px;background:#4CAF50;color:white;text-decoration:none;'>Verify Email</a></p>
                    <p>This link is valid for 24 hours.</p>
                    <br/>
                    <p>Regards,<br/>CDRI Publication Team</p>"
            }.ToMessageBody();

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync("arunkumar627281@gmail.com", "aqyw qjlt lrxi pclw");
            await smtp.SendAsync(message);
            await smtp.DisconnectAsync(true);
        }

        public IActionResult ConfirmEmail(string userId, string token)
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(token))
            {
                return Content("Invalid link.");
            }

            // 1. Validate token
            var emailToken = _context.EmailTokens
                .FirstOrDefault(t => t.UserId == userId &&
                                     t.Token == token &&
                                     t.Type == "EmailVerification");

            if (emailToken == null || emailToken.Expiry < DateTime.UtcNow)
            {
                return Content("Invalid or expired token.");
            }

            // 2. Mark user as verified
            var user = _context.Users.FirstOrDefault(u => u.UserId == userId);
            if (user == null)
            {
                return Content("User not found.");
            }

            user.IsVerified = true;
            _context.EmailTokens.Remove(emailToken);
            _context.SaveChanges();

            // 3. Show login popup after verification
            TempData["ShowLoginModal"] = true;

            return RedirectToAction("Index", "Home");
        }

        //private bool VerifyEmailToken(string userId, string token)
        //{
        //    var record = _context.EmailTokens
        //        .FirstOrDefault(x => x.UserId == userId && x.Token == token && x.Type == "EmailVerify");

        //    if (record == null || record.Expiry < DateTime.Now)
        //        return false;

        //    _context.EmailTokens.Remove(record); // remove token after verification
        //    _context.SaveChanges();

        //    return true;
        //}


        // ======================================================
        // SEND ADMIN NOTIFICATION
        // ======================================================
        private async Task SendAdminNotificationAsync(User user)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("CDRI Publication System", "no-reply@cdri.res.in"));
            message.To.Add(new MailboxAddress("", "arunkumar627281@cdri.res.in"));

            message.Subject = "New User Registered";

            message.Body = new BodyBuilder
            {
                HtmlBody = $@"
                    <p>New user registered:</p>
                    <p><strong>User ID:</strong> {user.UserId}</p>
                    <p><strong>Email:</strong> {user.EMail}</p>
                    <p><strong>Created At:</strong> {user.CreatedAt}</p>"
            }.ToMessageBody();

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync("arunkumar627281@gmail.com", "aqyw qjlt lrxi pclw");
            await smtp.SendAsync(message);
            await smtp.DisconnectAsync(true);
        }
        public IActionResult EmailVerified()
        {
            return View();
        }
        // ======================================================
        // EMAIL AVAILABILITY VALIDATION
        // ======================================================
        
        public IActionResult Index()
        {
            return View();
        }
    }
}
