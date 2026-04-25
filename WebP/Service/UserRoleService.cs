using WebP.Domains;
using WebP.Dto;
using WebP.Repository;
using WebP.Utils;

namespace WebP.Service
{
    public class UserRoleService
    {
        private readonly RoleRepository _roleRepository;
        private readonly UserRepository _userRepository;
        private readonly UserRoleRepository _userRoleRepository;

        public UserRoleService(RoleRepository roleRepository, UserRepository userRepository, UserRoleRepository userRoleRepository)
        {
            _roleRepository = roleRepository;
            _userRepository = userRepository;
            _userRoleRepository = userRoleRepository;
        }

        public async Task<List<Role>> GetRolesAsync()
        {
            return await _roleRepository.FindAllAsync();
        }

        public async Task<UserRole> AssignRoleToUserAsync(UserDto user, RoleDto role)
        {
            if (user == null || role == null)
            {
                throw new Exception("User or Role not found.");
            }
            var userRole = new Domains.UserRole
            {
                User = user.ToUser(),
                Role = role.ToRole()
            };
            await _userRoleRepository.SaveOrUpdateAsync(userRole);
            return userRole;
        }
    }
}
