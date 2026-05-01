using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebP.Dto;
using WebP.Service;

namespace WebP.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UserController : ControllerBase
    {
        private const string DEFAULT_ROLE = "BasicUser";
        private readonly ILogger<UserController> _logger;
        private readonly UserService _userService;
        private readonly UserRoleService _userRoleService;
        private readonly RoleService _roleService;

        public UserController(ILogger<UserController> logger, UserService userService, UserRoleService userRoleService, RoleService roleService)
        {
            _logger = logger;
            _userService = userService;
            _userRoleService = userRoleService;
            _roleService = roleService;
        }

        [HttpPost("/users/register")]
        public async Task<ActionResult<TransferObject<UserDto>>> Register(UserDto user)
        {
            return await ControllerHelper.Wrap<UserDto>(() => SaveOrUpdate(user));
        }
        [HttpPost("/users/login")]
        public async Task<ActionResult<TransferObject<LoginDto>>> Login(LoginDto user)
        {
            return await ControllerHelper.Wrap<LoginDto>(() => Validate(user));
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<ActionResult<TransferObject<List<UserDto>>>> FindAll()
        {
            return await ControllerHelper.Wrap<List<UserDto>>(() => _userService.FindAllAsync());
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("{id}")]
        public async Task<ActionResult<TransferObject<UserDto>>> FindById(int id)
        {
            return await ControllerHelper.Wrap<UserDto>(() => _userService.FindByIdAsync(id));
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("{id}")]
        public async Task<ActionResult<TransferObject<UserDto>>> AssignRole(int id, string roleName)
        {
            return await ControllerHelper.Wrap<UserDto>(() => AssignUserToRole(id, roleName));
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<ActionResult<TransferObject<UserDto>>> Delete(int id)
        {
            return await ControllerHelper.Wrap<UserDto>(() => _userService.DeleteByIdAsync(id));
        }

        private async Task<UserDto> AssignUserToRole(int id, string roleName)
        {
            var user = await _userService.FindByIdAsync(id);
            var role = await _roleService.GetRoleByNameAsync(roleName);
            var assignedRole = await _userRoleService.AssignRoleToUserAsync(user, role);
            return user;
        }

        private async Task<UserDto> SaveOrUpdate(UserDto user)
        {
            var saved = await _userService.SaveOrUpdateAsync(user);
            var defaultRole = await _roleService.GetRoleByNameAsync(DEFAULT_ROLE);
            var assignedRole = await _userRoleService.AssignRoleToUserAsync(saved, defaultRole);
            return saved;
        }

        private async Task<LoginDto> Validate(LoginDto dto)
        {
            dto.Token = await _userService.Validate(dto);
            return dto;
        }
    }
}
