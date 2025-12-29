

namespace ManuScriptNumber.Services
{
    public class EmailSettings
    {
        public string SmtpServer { get; set; } = "smtp.gmail.com";
        public int SmtpPort { get; set; } = 587;
        public bool UseStartTls { get; set; } = true;
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
