using Common;
using Data.Repositories;
using Entities;
using Entities.Gvex;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using MimeKit;
using Services.SendEmail;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Services.SaveImage
{
    public class SaveImage : ISaveImage , ITransientDependency
    {
        public async Task<SaveImageDto> SavePictureAsync(IFormFile file)
        {
            SaveImageDto res = new SaveImageDto();
            var wwwRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            var uploadsFolder = Path.Combine(wwwRootPath, "Image");
            Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            res.Link = Path.Combine("Image", fileName);
            res.Status = true;
            return res;
        }
    }
}
