using AutoMapper;
using AutoMapper.QueryableExtensions;
using Data.Repositories;
using Entities;
using Entities.Gvex;
using GVEX.API.Models.Base;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Services;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using WebFramework.Api;

namespace GVEX.API.Controllers.v1.Admin
{
    [ApiVersion("1")]
    public class AdminEmailSettingController : BaseController
    {
        private readonly IRepository<EmailSetting> _EmailSettingRepository;
        private readonly IMapper _mapper;

        public AdminEmailSettingController(IRepository<EmailSetting> EmailSettingRepository,
            IHttpContextAccessor httpContextAccessor, IMapper mapper) : base(httpContextAccessor)
        {
            _mapper = mapper;
            _EmailSettingRepository = EmailSettingRepository;
        }


        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpGet("GetEmailSetting")]
        public async Task<ApiResult<EmailSettingDTO>> GetEmailSetting(CancellationToken cancellationToken)
        {
            try
            {
                var Setting = await _EmailSettingRepository.TableNoTracking.ProjectTo<EmailSettingDTO>(_mapper.ConfigurationProvider).FirstOrDefaultAsync(cancellationToken);
                if (Setting != null)
                {
                    Setting.Password = "";
                }
                return Ok(Setting);
            }
            catch (System.Exception e)
            {
                return BadRequest(e.Message);
            }
        }


        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("SetEmailSetting")]
        public async Task<ApiResult> SetEmailSetting(EmailSettingDTO dto, CancellationToken cancellationToken)
        {
            try
            {
                var setting = await _EmailSettingRepository.GetByIdAsync(cancellationToken, dto.Id);
                if (setting == null)
                {
                    EmailSetting model = new EmailSetting();
                    model.Mail = dto.Mail;
                    model.UserName = dto.UserName;
                    model.Password = dto.Password;
                    model.Host = dto.Host;
                    model.Port = dto.Port;
                    await _EmailSettingRepository.AddAsync(model, cancellationToken);
                }
                else
                {
                    setting.Mail = dto.Mail;
                    setting.UserName = dto.UserName;
                    setting.Password = dto.Password;
                    setting.Host = dto.Host;
                    setting.Port = dto.Port;
                    await _EmailSettingRepository.UpdateAsync(setting, cancellationToken);
                }
                return Ok();
            }
            catch (System.Exception e)
            {

                return BadRequest(e.Message);
            }
        }
    }
}
