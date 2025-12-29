namespace ManuScriptNumber.CustomClass
{
    using Newtonsoft.Json;
    using System.Net.Http;
    using System.Text;
    using System.Threading.Tasks;

    public class EmailService()
    {
        HttpClient client = new HttpClient();
        /// <summary>
        /// SendEmailAsync
        /// </summary>
        /// <param name="to"></param>
        /// <param name="subject"></param>
        /// <param name="body"></param>
        /// <returns></returns>
        public async Task<bool> SendEmailAsync(string to, string name)
        {
            // Safely encode URL parameters
            //string encodedRegNo = Uri.EscapeDataString(regNo);

            // Compose email body
            var body = $@"
                    <p>Dear {name},</p>

                    <p>Thank you for registering for the <strong>CDRI Alumni Meet 2025</strong>, 
                    being held on <strong>18–19 December 2025</strong> at 
                    <strong>CSIR–Central Drug Research Institute, Lucknow</strong>. 
                    We are delighted to welcome you back to your alma mater as we celebrate 
                    <strong>75 years of CDRI</strong> and our very first Alumni Meet.</p>

                    <p>We will be sharing the detailed program schedule shortly.</p>

                    <p>Use your registered email ID <strong>{to}</strong> for login.</p>

                    <p>Should you have any queries, please feel free to reach out to us at 
                    <a href='mailto:sanjeev.yadav.cdri@csir.res.in'>sanjeev.yadav.cdri@csir.res.in</a>, 
                    or call us at <strong>+91 72757 31110</strong>.</p>

                    <p>We look forward to seeing you in Lucknow for this memorable celebration!</p>

                    <p><em>This is an automated message, please do not reply.</em></p>

                    <br/>
                    <p>Warm regards,</p>
                    <p>
                        <strong>Organizing Committee</strong><br/>
                        CDRI Alumni Meet 2025<br/>
                        CSIR–CDRI, Lucknow
                    </p>";

            // Create the email request payload
            var emailRequest = new EmailRequest
            {
                To = to,
                Subject = "Confirmation of Registration - CDRI Alumni Meet 2025",
                Body = body
            };

            var jsonContent = JsonConvert.SerializeObject(emailRequest);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            try
            {
                var response = await client.PostAsync("http://172.16.0.65:9024/api/mail/sendAlumniMeetMail", content);
                response.EnsureSuccessStatusCode(); // Will throw if not successful
                return true;
            }
            catch (HttpRequestException ex)
            {
                // Log exception as needed, e.g., _logger.LogError(ex, "Email sending failed.");
                return false;
            }
        }

        // Send email with link

        public async Task<bool> SendResetPasswordEmailAsync(string to, string body)
        {
            // Safely encode URL parameters
            //string encodedRegNo = Uri.EscapeDataString(regNo);

            // Compose email body


            // Create the email request payload
            var emailRequest = new EmailRequest
            {
                To = to,
                Subject = "Confirmation of Registration - CDRI Alumni Meet 2025",
                Body = body
            };

            var jsonContent = JsonConvert.SerializeObject(emailRequest);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            try
            {
                var response = await client.PostAsync("http://172.16.0.65:9024/api/mail/sendAlumniMeetMail", content);
                response.EnsureSuccessStatusCode(); // Will throw if not successful
                return true;
            }
            catch (HttpRequestException ex)
            {
                // Log exception as needed, e.g., _logger.LogError(ex, "Email sending failed.");
                return false;
            }
        }

    }

    // Model for Email Request
    public class EmailRequest
    {
        public required string To { get; set; }
        public required string Subject { get; set; }
        public required string Body { get; set; }
    }


}

