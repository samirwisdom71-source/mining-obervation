using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.BLL.DTOs.Email
{
    public class EmailSettings
    {
        /// <summary>Display name to show in the email sender field.</summary>
        public string DisplayName { get; set; }

        /// <summary>SMTP server host (e.g., smtp.office365.com).</summary>
        public string MailHost { get; set; }

        /// <summary>Email address used as From and authentication username.</summary>
        public string MailFrom { get; set; }

        /// <summary>Username for SMTP authentication.</summary>
        public string MailUserName { get; set; }

        /// <summary>Password for SMTP authentication.</summary>
        public string MailPassword { get; set; }

        /// <summary>SMTP server port (usually 587 for Office365 with STARTTLS).</summary>
        public string MailPort { get; set; }

        /// <summary>Enable or disable SSL (STARTTLS). true = secure connection required.</summary>
        public string EnableSSL { get; set; }
    }

    public class ForgotPasswordDto
    {
        public string Email { get; set; }
        public string TurnstileToken { get; set; }

    }
}

