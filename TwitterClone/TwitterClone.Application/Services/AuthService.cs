using System;
using System.Collections.Generic;
using System.Text;
using TwitterClone.Application.Dtos;
using TwitterClone.Application.Interfaces;
using TwitterClone.Application.Mappings;

namespace TwitterClone.Application.Services
{
    public class AuthService : IAutheService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenService _tokenService;
        public AuthService(IUserRepository userRepository, IPasswordHasher passwordHasher, ITokenService tokenService) {    
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
        }
        public AuthResponseDto? Login(LoginDto loginDto)
        {
            var user = _userRepository.GetUserByEmail(loginDto.Email);
            if(user is null)
            {
                return null;
            }

            var userAuthorized = _passwordHasher.VerifyPassword(user.ToDto(),loginDto.Password, user.PasswordHash);

            if (userAuthorized)
            {
                var (token, expiryTime) = _tokenService.GetToken(user.ToDto());
                return new AuthResponseDto
                {
                    AccessToken = token,
                    ExpiryAt = expiryTime,
                    UserDto = user.ToDto(),
                };
            }
            return null;
        }

        public bool ChangePassword(Guid userId, ChangePasswordDto changePasswordDto)
        {
            var user = _userRepository.GetUserById(userId);

            if (user is null ||
                !_passwordHasher.VerifyPassword(user.ToDto(), changePasswordDto.CurrentPassword, user.PasswordHash))
            {
                return false;
            }

            user.PasswordHash = _passwordHasher.Hash(user.ToDto(), changePasswordDto.NewPassword);
            user.MarkAsModified();
            _userRepository.UpdateUser(user);

            return true;
        }

    }
}
