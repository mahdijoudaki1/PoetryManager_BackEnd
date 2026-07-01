using AutoMapper;
using AutoMapper.QueryableExtensions;
using Common.IdentityHelper;
using Data.Repositories;
using Entities;
using GVEX.API.Models;
using GVEX.API.Models.Panel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Services;
using Services.SaveImage;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using WebFramework.Api;

namespace GVEX.API.Controllers.v1.Panel
{
    [ApiVersion("1")]
    public class PanelBanerController : BaseController
    {
        private readonly IRepository<Entities.Panel> _PanelRepository;
        private readonly IMapper _mapper;

        public PanelBanerController(IRepository<Entities.Panel> PanelRepository, IMapper mapper, IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)

        {
            _mapper = mapper;
            _PanelRepository = PanelRepository;
        }

        private async Task<SaveImageDto> SaveProfilePictureAsync(IFormFile file)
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

        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("AddBaner")]
        public async Task<ApiResult> AddBaner(BanerCreateDto dto, CancellationToken cancellationToken)
        {
            try
            {
                Entities.Panel baner = new Entities.Panel();
                baner.Name = dto.Name;
                baner.Description = dto.Description;
                baner.Key = dto.Key;
                //baner.Img = dto.Img;
                //baner.TypeImg = dto.TypeImg;
                await _PanelRepository.AddAsync(baner, cancellationToken);
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("AddBanerNew")]
        public async Task<ApiResult> AddBanerNew([FromForm] BanerCreateNewDto dto, CancellationToken cancellationToken)
        {
            try
            {
                Entities.Panel baner = new Entities.Panel();
                baner.Name = dto.Name;
                baner.Description = dto.Description;
                baner.Key = dto.Key;
                if (dto.Img != null && dto.Img.Length > 0)
                {
                    var profilePicturePath = await SaveProfilePictureAsync(dto.Img);
                    if (profilePicturePath.Status)
                    {
                        baner.LinkImg = profilePicturePath.Link;
                    }
                }

                await _PanelRepository.AddAsync(baner, cancellationToken);
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("UpdateBaner")]
        public async Task<ApiResult> Update(BanerCreateDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var baner = await _PanelRepository.GetByIdAsync(cancellationToken, dto.Id);
                if (baner == null)
                    return BadRequest("Data Not Found");
                baner.Name = dto.Name;
                baner.Description = dto.Description;
                baner.Key = dto.Key;
                //baner.Img = dto.Img;
                //baner.TypeImg = dto.TypeImg;
                await _PanelRepository.UpdateAsync(baner, cancellationToken);
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }


        }

        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("UpdateBanerNew")]
        public async Task<ApiResult> UpdateBanerNew([FromForm] BanerCreateNewDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var baner = await _PanelRepository.GetByIdAsync(cancellationToken, dto.Id);
                if (baner == null)
                    return BadRequest("Data Not Found");
                baner.Name = dto.Name;
                baner.Description = dto.Description;
                baner.Key = dto.Key;

                if (dto.Img != null && dto.Img.Length > 0)
                {
                    var profilePicturePath = await SaveProfilePictureAsync(dto.Img);
                    if (profilePicturePath.Status)
                    {
                        baner.LinkImg = profilePicturePath.Link;
                    }
                }


                await _PanelRepository.UpdateAsync(baner, cancellationToken);
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }


        }


        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("DeleteBaner/{id:int}")]
        public async Task<ApiResult> Delete(int id, CancellationToken cancellationToken)
        {
            try
            {
                var baner = await _PanelRepository.GetByIdAsync(cancellationToken, id);
                if (baner == null)
                    return BadRequest("Data Not Found");

                baner.IsDeleted = true;
                await _PanelRepository.UpdateAsync(baner, cancellationToken);

                return Ok();

            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }

        }


        [AllowAnonymous]
        [HttpGet("GetBaner")]
        public async Task<ApiResult<BanerFilterResultDto>> GetBaner(CancellationToken cancellationToken)
        {
            try
            {
                BanerFilterResultDto UserList = new BanerFilterResultDto();
                List<BanerCreateDto> lstUsers = new List<BanerCreateDto>();
                lstUsers = await _PanelRepository.TableNoTracking.ProjectTo<BanerCreateDto>(_mapper.ConfigurationProvider).ToListAsync(cancellationToken);
                long resultCount = lstUsers.LongCount();
                UserList.DataList = lstUsers;
                UserList.ResultCount = resultCount;
                return Ok(UserList);
            }
            catch (Exception e)
            {
                return BadRequest(e);
            }


        }

        [AllowAnonymous]
        [HttpGet("GetBanerById/{id:int}")]
        public async Task<ApiResult<BanerFilterResultDto>> GetBanerById(int id, CancellationToken cancellationToken)
        {
            try
            {
                BanerFilterResultDto UserList = new BanerFilterResultDto();
                List<BanerCreateDto> lstUsers = new List<BanerCreateDto>();
                lstUsers = await _PanelRepository.TableNoTracking.ProjectTo<BanerCreateDto>(_mapper.ConfigurationProvider).Where(e => e.Id == id).ToListAsync(cancellationToken);
                if (lstUsers.Count == 0)
                {
                    return BadRequest("Data Not Found");
                }
                long resultCount = lstUsers.LongCount();
                UserList.DataList = lstUsers;
                UserList.ResultCount = resultCount;
                return Ok(UserList);
            }
            catch (Exception e)
            {
                return BadRequest(e);
            }


        }
    }
}
