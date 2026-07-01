using Common;
using Data.Repositories;
using Entities;
using Entities.Gvex;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Services.SendEmail
{
    public class MailService : IMailService, ITransientDependency
    {
        public MailService()
        {
        }
        public async Task SendEmailAsync(MailRequest mailRequest, EmailSetting configEmail)
        {
            try
            {
                var email = new MimeMessage();
                var a = configEmail.Mail;
                email.Sender = MailboxAddress.Parse(a);
                email.To.Add(MailboxAddress.Parse(mailRequest.ToEmail));
                email.Subject = mailRequest.Subject;
                var builder = new BodyBuilder();
                if (mailRequest.Attachments != null)
                {
                    byte[] fileBytes;
                    foreach (var file in mailRequest.Attachments)
                    {
                        if (file.Length > 0)
                        {
                            using (var ms = new MemoryStream())
                            {
                                file.CopyTo(ms);
                                fileBytes = ms.ToArray();
                            }
                            builder.Attachments.Add(file.FileName, fileBytes, ContentType.Parse(file.ContentType));
                        }
                    }
                }
                builder.HtmlBody = mailRequest.Body;
                email.Body = builder.ToMessageBody();
                using var smtp = new SmtpClient();
                smtp.Connect(configEmail.Host, configEmail.Port, SecureSocketOptions.StartTls);
                smtp.Authenticate(configEmail.Mail, configEmail.Password);
                await smtp.SendAsync(email);
                smtp.Disconnect(true);
            }
            catch (Exception e)
            {

                throw;
            }
        }
    }
}
