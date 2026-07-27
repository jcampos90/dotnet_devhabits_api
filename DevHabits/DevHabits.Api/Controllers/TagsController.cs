using DevHabits.Api.Database;
using DevHabits.Api.Dtos.Common;
using DevHabits.Api.Dtos.Tags;
using DevHabits.Api.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DevHabits.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class TagsController(AppDbContext dbContext): ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ResponseDto<TagDto>>> GetAllTags()
    {
        List<TagDto> tags = await dbContext.Tags
            .Select(TagMappings.ProjectToDto())
            .ToListAsync();
        
        return Ok(new ResponseDto<List<TagDto>>
        {
            Data = tags
        });
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<ResponseDto<TagDto>>> GetAllTags(string id)
    {
        TagDto tags = await dbContext.Tags
            .Where(x => x.Id == id)
            .Select(TagMappings.ProjectToDto())
            .FirstOrDefaultAsync();
        
        return Ok(new ResponseDto<TagDto?>
        {
            Data = tags
        });
    }

    [HttpPost]
    public async Task<ActionResult<ResponseDto<TagDto>>> CreateTag([FromBody] CreateTagDto createTagDto)
    {
        Tag tag = createTagDto.ToEntity();
        dbContext.Tags.Add(tag);
        await dbContext.SaveChangesAsync();

        return Ok(new ResponseDto<TagDto>
        {
            Data = tag.ToDto()
        });
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(string id, CreateTagDto updateTagDto)
    {
        Tag tag = await dbContext.Tags.FirstOrDefaultAsync(x => x.Id == id);

        if (tag == null)
        {
            return NotFound();
        }
        
        tag.UpdateTagFromDto(updateTagDto);
        await dbContext.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(string id)
    {
        int deletedCount = await dbContext.Tags
            .Where(x => x.Id == id)
            .ExecuteDeleteAsync();
        if (deletedCount == 0)
        {
            return NotFound();
        }
        return NoContent();
    }
}
