using API.Entities;
using API.Data;
using Microsoft.AspNetCore.Mvc;
using SQLitePCL;
using Microsoft.EntityFrameworkCore;

namespace API;

[ApiController]
[Route("api/[controller]")] // Route for the UsersController /api/users
public class UsersController(DataContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<AppUser>>> GetUsers()
    {
        // This method will return a list of users.
        var users = await context.Users.ToListAsync();
        return Ok(users);
    }

    [HttpGet("{id:int}")] // Route for getting a user by ID /api/users/{id}
    public async Task<ActionResult<IEnumerable<AppUser>>>  GetUsers(int id)
    {
        // This method will return a user by ID.
        var user = await context.Users.FindAsync(id);
        // If the user is not found, return a NotFound result.
        if (user == null) return NotFound();
        
        return Ok(user);
    }
}