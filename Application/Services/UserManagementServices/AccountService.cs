using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Application.Dtos.UserManagementDtos.AccountAppDtos;
using Application.Services.Contracts.UserManagementContracts;
using Domain.Aggregates.UserManagementAggregates;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using PublicTools.Resources;

namespace Application.Services.UserManagementServices
{
    public class AccountService : IAccountService
    {
        private readonly SignInManager<User> _signInManager;
        private readonly UserManager<User> _userManager;
        private readonly IConfiguration _configuration;

        public AccountService(
            SignInManager<User> signInManager,
            UserManager<User> userManager,
            IConfiguration configuration)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _configuration = configuration;
        }
        public async Task<IResponse<SignInResultAppDto>> SignIn(SignInAppDto model)
        {
            if (string.IsNullOrWhiteSpace(model.UserName) ||
                string.IsNullOrWhiteSpace(model.Password))
            {
                return new Response<SignInResultAppDto>(
                    MessageResource.Error_InvalidUserNameOrPassword
                );
            }

            var user = await _signInManager.UserManager.FindByNameAsync(model.UserName);
            if (user == null)
            {
                return new Response<SignInResultAppDto>(MessageResource.Error_InvalidUserNameOrPassword);
            }

            var signInResult = await _signInManager.CheckPasswordSignInAsync(user, model.Password, false);
            if (!signInResult.Succeeded)
            {
                return new Response<SignInResultAppDto>(
                    MessageResource.Error_InvalidUserNameOrPassword
                );
            }

            if (user == null)
            {
                return new Response<SignInResultAppDto>(
                    MessageResource.Error_InvalidUserNameOrPassword
                );
            }

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Name, user.UserName!)
            };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Issuer"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: creds
            );

            var jwt = new JwtSecurityTokenHandler().WriteToken(token);

            return new Response<SignInResultAppDto>(
                new SignInResultAppDto
                {
                    UserName = user.UserName!,
                    Token = jwt
                },
                true,
                "Login successful",
                string.Empty,
                HttpStatusCode.OK
            );
        }

        public async Task<IResponse<object>> SignOut(HttpContext httpContext)
        {
            await _signInManager.SignOutAsync();

            return new Response<object>(
                new { },
                true,
                "Logout successful",
                string.Empty,
                HttpStatusCode.OK
            );
        }
    }
}


