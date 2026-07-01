using Common;
using Entities.Gvex;
using System;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace Services.SendCalender
{
    public class CalenderService : ICalenderService, ITransientDependency
    {
        public async Task SendCalenderAsync(CalenderRequest calenderRequest, EmailSetting configEmail)
        {
            try
            {
                string fromEmail = configEmail.Mail;
                string fromPassword = configEmail.Password;

                string toEmail = calenderRequest.ToEmail;

                StringBuilder calendarContent = new StringBuilder();
                calendarContent.AppendLine("BEGIN:VCALENDAR");
                calendarContent.AppendLine("VERSION:2.0");
                calendarContent.AppendLine("PRODID:-//Your Organization//Your Product//EN");
                calendarContent.AppendLine("BEGIN:VEVENT");
                calendarContent.AppendLine("UID:" + Guid.NewGuid().ToString());
                calendarContent.AppendLine("DTSTAMP:" + DateTime.UtcNow.ToString("yyyyMMddTHHmmssZ"));
                calendarContent.AppendLine("DTSTART:" + new DateTime(calenderRequest.Start.Year, calenderRequest.Start.Month, calenderRequest.Start.Day, calenderRequest.Start.Hour, calenderRequest.Start.Minute, calenderRequest.Start.Second).ToString("yyyyMMddTHHmmss"));
                calendarContent.AppendLine("DTEND:" + new DateTime(calenderRequest.End.Year, calenderRequest.End.Month, calenderRequest.End.Day, calenderRequest.End.Hour, calenderRequest.End.Minute, calenderRequest.End.Second).ToString("yyyyMMddTHHmmss"));
                calendarContent.AppendLine("SUMMARY:Meeting Subject");
                calendarContent.AppendLine("DESCRIPTION:Description of the meeting");
                calendarContent.AppendLine("LOCATION:Location of the meeting");
                calendarContent.AppendLine("END:VEVENT");
                calendarContent.AppendLine("END:VCALENDAR");

                MailMessage message = new MailMessage();
                message.From = new MailAddress(fromEmail);
                message.To.Add(new MailAddress(toEmail));
                message.Subject = calenderRequest.Subject;
                message.Body = calenderRequest.Body;
                message.IsBodyHtml = false;

                Attachment calendarAttachment = Attachment.CreateAttachmentFromString(calendarContent.ToString(), "meeting.ics", Encoding.UTF8, "text/calendar");
                message.Attachments.Add(calendarAttachment);

                System.Net.Mail.SmtpClient smtpClient = new SmtpClient(configEmail.Host)
                {
                    Port = configEmail.Port,
                    Credentials = new NetworkCredential(fromEmail, fromPassword),
                    EnableSsl = true,
                };

                smtpClient.Send(message);

             
            }
            catch (Exception ex)
            {
               
            }
        }
    }
}