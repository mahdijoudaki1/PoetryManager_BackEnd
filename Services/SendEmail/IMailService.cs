using Entities.Gvex;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Services.SendEmail
{
    public interface IMailService
    {
        Task SendEmailAsync(MailRequest mailRequest, EmailSetting configEmail);
    }
}
