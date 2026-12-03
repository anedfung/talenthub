using talenthub.DTOs;
using talenthub.Models;

namespace talenthub.Mappers;

public class OrgJobMapper : IMapper<OrgJob, OrgJobDto, OrgJobSaveDto>
{
    public OrgJob toEntity(OrgJobDto dto)
    {
        return new OrgJob
        {
            Id = dto.Id,
            JobName = dto.JobName,
            JobDescription = dto.JobDescription,
        };
    }

    public OrgJob toEntity(OrgJobSaveDto dto)
    {
        return new OrgJob
        {
            JobName = dto.JobName,
            JobDescription = dto.JobDescription,
        };
    }

    public OrgJob toEntity(OrgJobSaveDto dto, OrgJob entity)
    {
        entity.JobName = dto.JobName;
        entity.JobDescription = dto.JobDescription;

        return entity;
    }

    public OrgJobDto toDto(OrgJob entity)
    {
        return new OrgJobDto
        {
            Id = entity.Id,
            JobName = entity.JobName,
            JobDescription = entity.JobDescription,
        };
    }
}
