using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebP.Dto;
using WebP.Service;

namespace WebP.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RoleController : ControllerBase
    {
        private readonly RoleService _roleService;

        public RoleController(RoleService roleService)
        {
            _roleService = roleService;
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<ActionResult<TransferObject<List<RoleDto>>>> Get()
        {
            return await ControllerHelper.Wrap(() => _roleService.FindAllAsync());
        }
    }
}
