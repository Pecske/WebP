using Microsoft.AspNetCore.Identity;
using WebP.Domains;
using WebP.Dto;
using WebP.Repository;
using WebP.Utils;

namespace WebP.Service
{
    public class UserService
    {
        private readonly UserRepository _userRepository;
        private readonly PasswordHasher<User> _passwordHasher;

        public UserService(UserRepository userRepository)
        {
            _userRepository = userRepository;
            _passwordHasher = new PasswordHasher<User>();
        }

        public async Task<bool> Validate(UserDto dto)
        {
            if (string.IsNullOrEmpty(dto.Email) || string.IsNullOrEmpty(dto.Password))
            {
                throw new ArgumentException("Email and password are required!");
            }
            else
            {
                var found = await _userRepository.FindByEmailAsync(dto.Email);
                var verificationResult = _passwordHasher.VerifyHashedPassword(found, found.Password, dto.Password);
                return verificationResult == PasswordVerificationResult.Success;
            }
        }

        public async Task<UserDto> SaveOrUpdateAsync(UserDto dto)
        {
            if (string.IsNullOrEmpty(dto.Email) || string.IsNullOrEmpty(dto.Password))
            {
                throw new ArgumentException("Email and password are required!");
            }
            var user = dto.ToUser();
            user.Password = _passwordHasher.HashPassword(user, dto.Password);
            var result = await _userRepository.SaveOrUpdateAsync(user);
            return result.ToUserDto();
        }

        internal async Task<UserDto> DeleteByIdAsync(int id)
        {
            var deleted = await _userRepository.DeleteByIdAsync(id);
            return deleted.ToUserDto();
        }

        internal async Task<UserDto> FindByIdAsync(int id)
        {
            var found = await _userRepository.FindByIdAsync(id);
            return found.ToUserDto();
        }

        internal async Task<List<UserDto>> FindAllAsync()
        {
            return (await _userRepository.FindAllAsync()).Select(u => u.ToUserDto()).ToList();
        }
    }
}
