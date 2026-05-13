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
        private readonly TokenHelper _tokenService;
        private readonly CacheManager<string, User> _cacheManager;
        private readonly UserRoleRepository _userRoleRepository;

        public UserService(UserRepository userRepository, TokenHelper tokenService, UserRoleRepository userRoleRepository)
        {
            _userRepository = userRepository;
            _passwordHasher = new PasswordHasher<User>();
            _tokenService = tokenService;
            _cacheManager = new();
            _userRoleRepository = userRoleRepository;
            InitCache().Wait();
        }

        public async Task<LoginDto> Validate(LoginDto dto)
        {
            if (string.IsNullOrEmpty(dto.Email) || string.IsNullOrEmpty(dto.Password))
            {
                throw new ArgumentException("Email and password are required!");
            }
            else
            {
                var found = await _userRepository.FindByEmailAsync(dto.Email);
                var verificationResult = _passwordHasher.VerifyHashedPassword(found, found.Password, dto.Password);
                if (verificationResult == PasswordVerificationResult.Success)
                {
                    var userRole = await _userRoleRepository.FindByUserIdAsync(found.Id);
                    dto.Email = found.Email;
                    dto.Id = found.Id;
                    dto.Token = _tokenService.Create(found, userRole.Role);
                    return dto;
                }
                else
                {
                    throw new UnauthorizedAccessException("Invalid email or password!");
                }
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

        public async Task<UserDto> ManageBookCounter(int id, bool increase = true)
        {
            var user = await _userRepository.FindByIdAsync(id);
            user.BookCount = (user.BookCount ?? 0) + (increase ? 1 : -1);
            var result = await _userRepository.SaveOrUpdateAsync(user);
            return result.ToUserDto();
        }

        public async Task<UserDto> DeleteByIdAsync(int id)
        {
            var deleted = await _userRepository.DeleteByIdAsync(id);
            return deleted.ToUserDto();
        }

        public async Task<UserDto> FindByIdAsync(int id)
        {
            var found = await _userRepository.FindByIdAsync(id);
            return found.ToUserDto();
        }

        public async Task<List<UserDto>> FindAllAsync()
        {
            return (await _userRepository.FindAllAsync()).Select(u => u.ToUserDto()).ToList();
        }

        private async Task InitCache()
        {
            var users = await _userRepository.FindAllAsync();
            foreach (var user in users)
            {
                _cacheManager.Add(user.Email, user);
            }
        }
    }
}
