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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using WebFramework.Api;

namespace GVEX.API.Controllers.v1.Panel
{
    [ApiVersion("1")]
    public class PanelConfigDashboardController : BaseController
    {
        private readonly IRepository<ConfigDashboard> _ConfigDashboardRepository;
        private readonly IMapper _mapper;

        public PanelConfigDashboardController(IRepository<ConfigDashboard> ConfigDashboardRepository, IMapper mapper, IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)

        {
            _mapper = mapper;
            _ConfigDashboardRepository = ConfigDashboardRepository;
        }


        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("AddConfig")]
        public async Task<ApiResult> AddConfig(ConfigCreateDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var check = await _ConfigDashboardRepository.TableNoTracking.Where(e => e.Name == dto.Name).ToListAsync(cancellationToken);
                if (check.Count > 0)
                {
                    return BadRequest("Duplicate Name");
                }
                ConfigDashboard baner = new ConfigDashboard();
                baner.Name = dto.Name;
                baner.Description = dto.Description;
                baner.Key = dto.Key;
                baner.Value = dto.Value;
                await _ConfigDashboardRepository.AddAsync(baner, cancellationToken);
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("UpdateConfig")]
        public async Task<ApiResult> UpdateConfig(ConfigCreateDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var baner = await _ConfigDashboardRepository.GetByIdAsync(cancellationToken, dto.Id);
                if (baner == null)
                    return BadRequest("Data Not Found");
                baner.Name = dto.Name;
                baner.Description = dto.Description;
                baner.Key = dto.Key;
                baner.Value = dto.Value;
                await _ConfigDashboardRepository.UpdateAsync(baner, cancellationToken);
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }


        }


        [ClaimBasedAuthorization(IdentityControllerClaimValues.Admin)]
        [HttpPost("DeleteConfig/{id:int}")]
        public async Task<ApiResult> DeleteConfig(int id, CancellationToken cancellationToken)
        {
            try
            {
                var baner = await _ConfigDashboardRepository.GetByIdAsync(cancellationToken, id);
                if (baner == null)
                    return BadRequest("Data Not Found");

                baner.IsDeleted = true;
                await _ConfigDashboardRepository.UpdateAsync(baner, cancellationToken);

                return Ok();

            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }

        }


        [AllowAnonymous]
        [HttpGet("GetConfig")]
        public async Task<ApiResult<ConfigFilterResultDto>> GetConfig(CancellationToken cancellationToken)
        {
            try
            {
                ConfigFilterResultDto UserList = new ConfigFilterResultDto();
                List<ConfigCreateDto> lstUsers = new List<ConfigCreateDto>();
                lstUsers = await _ConfigDashboardRepository.TableNoTracking.ProjectTo<ConfigCreateDto>(_mapper.ConfigurationProvider).ToListAsync(cancellationToken);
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
        [HttpGet("GetConfigById/{id:int}")]
        public async Task<ApiResult<ConfigFilterResultDto>> GetConfigById(int id, CancellationToken cancellationToken)
        {
            try
            {
                ConfigFilterResultDto UserList = new ConfigFilterResultDto();
                List<ConfigCreateDto> lstUsers = new List<ConfigCreateDto>();
                lstUsers = await _ConfigDashboardRepository.TableNoTracking.ProjectTo<ConfigCreateDto>(_mapper.ConfigurationProvider).Where(e => e.Id == id).ToListAsync(cancellationToken);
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
