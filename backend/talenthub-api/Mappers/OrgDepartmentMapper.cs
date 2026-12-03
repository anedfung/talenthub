using talenthub.DTOs;
using talenthub.Models;

namespace talenthub.Mappers;

public class OrgDepartmentMapper : IMapper<OrgDepartment, OrgDepartmentDto, OrgDepartmentSaveDto>
{
    public OrgDepartment toEntity(OrgDepartmentDto dto)
    {
        return new OrgDepartment
        {
            Id = dto.Id,
            DepartmentName = dto.DepartmentName,
            DepartmentDescription = dto.DepartmentDescription,
        };
    }

    public OrgDepartment toEntity(OrgDepartmentSaveDto dto)
    {
        return new OrgDepartment
        {
            DepartmentName = dto.DepartmentName,
            DepartmentDescription = dto.DepartmentDescription,
        };
    }

    public OrgDepartment toEntity(OrgDepartmentSaveDto dto, OrgDepartment entity)
    {
        entity.DepartmentName = dto.DepartmentName;
        entity.DepartmentDescription = dto.DepartmentDescription;

        return entity;
    }

    public OrgDepartmentDto toDto(OrgDepartment entity)
    {
        return new OrgDepartmentDto
        {
            Id = entity.Id,
            DepartmentName = entity.DepartmentName,
            DepartmentDescription = entity.DepartmentDescription,
        };
    }
}
