using Entities.Gvex;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Services.SendCalender
{
    public interface ICalenderService
    {
        Task SendCalenderAsync(CalenderRequest calenderRequest, EmailSetting configEmail);
    }
}
