using IMERP.Application.DTOs.InstitueSetup.RequestDTO;
using IMERP.Application.DTOs.InstitueSetup.ResponseDTO;
using IMERP.Application.Enums;
using IMERP.Application.Interfaces.InstituteSetup;
using Microsoft.EntityFrameworkCore;
using Shared.Authentication;
using Shared.Base.Wrapper;
using Shared.Data;
using System.Text.Json;

namespace IMERP.Application.Services.InstituteSetup
{
    public class AuthService : IAuthService
    {
        private readonly ITokenHelper _tokenHelper;
        private readonly AppDbContext _dbcontext;

        public AuthService(AppDbContext context, ITokenHelper tokenHelper)
        {
            _tokenHelper = tokenHelper;
            _dbcontext = context;
        }

        public async Task<DataWrapper<LoginResponseDTO>> Login(LoginRequestDTO dto)
        {
            var user = await _dbcontext.Users
                .FirstOrDefaultAsync(u => u.Email == dto.Email && u.PasswordHash == dto.Password);

            if (user == null)
            {
                return new DataWrapper<LoginResponseDTO>(
                    false,
                    ((int)ResponseCode.Unauthorized).ToString(),
                    "Invalid credentials",
                    null);
            }

            var roleNames = await ResolveRoleNamesAsync(user.AccessRoleJson);
            string authToken = _tokenHelper.GenerateToken(user.UserId, roleNames);

            return new DataWrapper<LoginResponseDTO>(
                true,
                ((int)ResponseCode.Success).ToString(),
                "Login successful",
                new LoginResponseDTO { authToken = authToken });
        }

        private async Task<List<string>> ResolveRoleNamesAsync(string? accessRoleJson)
        {
            if (string.IsNullOrWhiteSpace(accessRoleJson))
            {
                return new List<string>();
            }

            int[] roleIds;
            try
            {
                roleIds = JsonSerializer.Deserialize<int[]>(accessRoleJson) ?? Array.Empty<int>();
            }
            catch (JsonException)
            {
                return new List<string>();
            }

            if (roleIds.Length == 0)
            {
                return new List<string>();
            }

            return await _dbcontext.AccessRoles
                .Where(r => roleIds.Contains(r.AccessRoleId) && r.IsActive != false)
                .Select(r => r.AccessRoleName!)
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .ToListAsync();
        }
    }
}
