using AutoEscola.Application.Interfaces;
using AutoEscola.Application.Services;
using AutoEscola.Domain.Models;
using AutoEscola.Infra.Caching;
using AutoEscola.Infra.Data.Repository.Interfaces;
using Microsoft.AspNetCore.Http;
using System.IdentityModel.Tokens.Jwt;

namespace AutoEscola.Api.Middlewars
{
    public class CheckRoleJwtMidleware
    {
      
        private readonly IUserRepository _userRepository;
        private readonly IAuthUser _authUserService;
        private readonly RequestDelegate _next;
        private readonly IServiceScopeFactory _scopeFactory;

        public CheckRoleJwtMidleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, IUserRepository userRepository, ICachingService cacheService, IAuthUser authUserService)
        {

            if (!context.Request.Headers.TryGetValue("x-access-token", out var tokenValues))
            {
                await _next(context);
                return;

            }

            var decodedRequestToken = new JwtSecurityTokenHandler().ReadJwtToken(tokenValues);
            string tokenRole = decodedRequestToken.Claims.FirstOrDefault(c => c.Type == "http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value;
            string tokenUserId = decodedRequestToken.Claims.FirstOrDefault(c => c.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")?.Value;

            if (string.IsNullOrEmpty(tokenUserId))
            {
                await _next(context);
                return;
            }

            string userRole;

            if (await cacheService.GetAsync(tokenUserId) != null)
            {
                userRole = await cacheService.GetAsync(tokenUserId);
            }
            else
            {
                userRole = await userRepository.GetUserRole(Guid.Parse(tokenUserId));
                await cacheService.SetAsync(tokenUserId, userRole);
            }

            if (userRole != tokenRole)
            {
                User user = await userRepository.GetForId(Guid.Parse(tokenUserId));

                var newToken = authUserService.GenerateToken(user);

                context.Response.Headers.Add("Authorization", newToken);

            }

            await _next(context);
        }
    }
}