using talenthub.DTOs;
using talenthub.Models;

namespace talenthub.Mappers;

public class SkillMapper : IMapper<Skill, SkillDto, SkillSaveDto>
{
    public Skill toEntity(SkillDto dto)
    {
        return new Skill
        {
            Id = dto.Id,
            SkillName = dto.SkillName,
            SkillCategoryId = dto.SkillCategoryId,
            SkillDescription = dto.SkillDescription,
        };
    }

    public Skill toEntity(SkillSaveDto dto)
    {
        return new Skill
        {
            SkillName = dto.SkillName,
            SkillCategoryId = dto.SkillCategoryId,
            SkillDescription = dto.SkillDescription,
        };
    }

    public Skill toEntity(SkillSaveDto dto, Skill entity)
    {
        entity.SkillName = dto.SkillName;
        entity.SkillCategoryId = dto.SkillCategoryId;
        entity.SkillDescription = dto.SkillDescription;

        return entity;
    }

    public SkillDto toDto(Skill entity)
    {
        return new SkillDto
        {
            Id = entity.Id,
            SkillName = entity.SkillName,
            SkillCategoryId = entity.SkillCategoryId,
            SkillDescription = entity.SkillDescription,
        };
    }
}
