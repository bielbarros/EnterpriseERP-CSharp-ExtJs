using System.Threading.Tasks;
using Kripton.Erp.Modules.Auth.Infra.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Kripton.Erp.Modules.Auth.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize]
    public class RolesController : ControllerBase
    {
        private readonly AuthDbContext _db;
        public RolesController(AuthDbContext db) { _db = db; }

        [HttpGet]
        public async Task<IActionResult> List()
        {
            var roles = await _db.Roles.OrderBy(r => r.Name).Select(r => r.Name).ToListAsync();
            return Ok(roles);
        }
    }
}

