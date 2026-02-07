using API.Data;
using API.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers;

[ApiController] // Localhost:5001
[Route("api/[controller]")]
public class MembersController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AppUser>>> GetMembers()
    {
        var members = await context.Users.ToListAsync();

        return members;
    }

    [HttpGet("{id}")] // Le tengo que especificar en el localhost parametro
    public async Task<ActionResult<AppUser>> GetMemberById(string id)
    {
        var member = await context.Users.FindAsync(id);
        
        if(member == null) return NotFound();

        return member;
    }
}
