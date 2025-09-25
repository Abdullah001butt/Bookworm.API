using Bookworm.Common.Helpers;
using Bookworm.Domain.Entities;
using Bookworm.DTO.Users;
using Bookworm.Repositories.Interfaces;
using Bookworm.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace Bookworm.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly IJwtHelper _jwtHelper;
        private readonly IPasswordHasher<User> _hasher;
        private readonly ITokenBlacklistService _blacklist;

        public AuthService(IUserRepository userRepo, IJwtHelper jwtHelper, IPasswordHasher<User> hasher, ITokenBlacklistService blacklist)
        {
            _userRepo = userRepo;
            _jwtHelper = jwtHelper;
            _hasher = hasher;
            _blacklist = blacklist;
        }

        public async Task<UserResponseDto> LoginAsync(UserLoginDto dto)
        {
            var user = await _userRepo.GetByEmailAsync(dto.Email)
                ?? throw new Exception("User not found");

            var result = _hasher.VerifyHashedPassword(user, user.Password, dto.Password);
            if (result == PasswordVerificationResult.Failed)
                throw new Exception("Invalid Credentials");

            return new UserResponseDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                ProfileImage = user.ProfileImage,
                Token = _jwtHelper.GenerateToken(user.Id)
            };
        }

        public async Task<UserResponseDto> SignupAsync(UserSignupDto dto)
        {
            if (await _userRepo.ExistsByEmailAsync(dto.Email))
                throw new Exception("User already exists");

            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                Password = _hasher.HashPassword(null!, dto.Password),
                ProfileImage = $"https://api.dicebear.com/7.x/avataaars/svg?seed={dto.Username}"
            };

            await _userRepo.AddAsync(user);

            return new UserResponseDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                ProfileImage = user.ProfileImage,
                Token = _jwtHelper.GenerateToken(user.Id)
            };
        }

        public async Task LogoutAsync(string token)
        {
            await _blacklist.AddAsync(token);
        }
    }
}
