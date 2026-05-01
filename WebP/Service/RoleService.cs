using System.Threading.Tasks;
using WebP.Domains;
using WebP.Dto;
using WebP.Repository;
using WebP.Utils;

namespace WebP.Service
{
    public class RoleService
    {
        private readonly RoleRepository _roleRepository;
        private readonly CacheManager<string, Role> _cacheManager;

        public RoleService(RoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
            _cacheManager = new();
            InitCache().Wait();
        }

        public async Task<RoleDto> GetRoleByNameAsync(string name)
        {
            if (_cacheManager.TryGetValue(name, out var role))
            {
                return role.ToRoleDto();
            }
            else
            {
                role = await _roleRepository.FindByNameAsync(name);
                _cacheManager.Add(name, role);
                return role.ToRoleDto();
            }
        }

        public async Task<List<RoleDto>> FindAllAsync()
        {
            return (await _roleRepository.FindAllAsync()).Select(item => item.ToRoleDto()).ToList();
        }


        private async Task InitCache()
        {
            var roles = await _roleRepository.FindAllAsync();
            foreach (var role in roles)
            {
                _cacheManager.Add(role.Name, role);
            }
        }
    }
}
