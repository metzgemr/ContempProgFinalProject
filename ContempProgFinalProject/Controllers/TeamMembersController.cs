using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class TeamMembersController : ControllerBase
{
    private readonly AppDbContext _context;

    public TeamMembersController(AppDbContext context)
    {
        _context = context;
    }

    // GET: TeamMembers
    // Returns the first five team members.

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TeamMember>>> GetTeamMembers(
        [FromQuery] int? id)
    {
        if (id is null or 0)
        {
            return await _context.TeamMembers
                .OrderBy(m => m.Id)
                .Take(5)
                .ToListAsync();
        }

        var member = await _context.TeamMembers.FindAsync(id.Value);

        if (member is null)
        {
            return NotFound($"TeamMember with ID {id.Value} was not found.");
        }

        return Ok(new List<TeamMember> { member });
    }

    // GET: TeamMembers

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TeamMember>> GetTeamMemberById(int id)
    {
        var member = await _context.TeamMembers.FindAsync(id);

        if (member is null)
        {
            return NotFound();
        }

        return Ok(member);
    }

    // POST: TeamMembers

    [HttpPost]
    public async Task<ActionResult<TeamMember>> CreateTeamMember(
        [FromBody] TeamMember teamMember)
    {
        teamMember.Id = 0;

        _context.TeamMembers.Add(teamMember);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetTeamMemberById),
            new { id = teamMember.Id },
            teamMember);
    }

    // PUT:TeamMembers

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateTeamMember(
        int id,
        [FromBody] TeamMember updatedMember)
    {
        if (id != updatedMember.Id)
        {
            return BadRequest("Route ID does not match the TeamMember ID.");
        }

        var existingMember = await _context.TeamMembers.FindAsync(id);

        if (existingMember is null)
        {
            return NotFound();
        }

        existingMember.FullName = updatedMember.FullName;
        existingMember.BirthDate = updatedMember.BirthDate;
        existingMember.CollegeProgram = updatedMember.CollegeProgram;
        existingMember.YearInProgram = updatedMember.YearInProgram;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: TeamMembers

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteTeamMember(int id)
    {
        var member = await _context.TeamMembers.FindAsync(id);

        if (member is null)
        {
            return NotFound();
        }

        _context.TeamMembers.Remove(member);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
