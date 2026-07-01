using Entities.Gvex;
using Microsoft.AspNetCore.Http;
using Services.SaveImage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Services.SaveImage
{
    public interface ISaveImage
    {
        Task<SaveImageDto> SavePictureAsync(IFormFile file);
    }
}
