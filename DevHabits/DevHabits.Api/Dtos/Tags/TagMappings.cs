using System.Linq.Expressions;
using DevHabits.Api.Entities;

namespace DevHabits.Api.Dtos.Tags;

internal static class TagMappings
{
    internal static TagDto ToDto(this Tag tag)
    {
        return new TagDto
        {
            Id = tag.Id,
            Name = tag.Name,
            Description = tag.Description,
            // CreatedAtUtc = tag.CreatedAtUtc,
            // UpdatedAtUtc = tag.UpdatedAtUtc
        };
    }

    internal static Expression<Func<Tag, TagDto>> ProjectToDto()
    {
        return x => x.ToDto();
    }

    internal static Tag ToEntity(this CreateTagDto dto)
    {
        return new Tag
        {
            Id = $"t_{Guid.CreateVersion7()}",
            Name = dto.Name,
            Description = dto.Description,
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    internal static void UpdateTagFromDto(this Tag entity, CreateTagDto dto)
    {
        entity.Name = dto.Name;
        entity.Description = dto.Description;
        entity.UpdatedAtUtc = DateTime.UtcNow;
    }
}
