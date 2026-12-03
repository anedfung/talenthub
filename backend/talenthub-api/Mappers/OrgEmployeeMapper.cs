using talenthub.DTOs;
using talenthub.Models;

namespace talenthub.Mappers;

public class OrgEmployeeMapper : IMapper<OrgEmployee, OrgEmployeeDto, OrgEmployeeSaveDto>
{
    public OrgEmployee toEntity(OrgEmployeeDto dto)
    {
        return new OrgEmployee
        {
            Id = dto.Id,
            NationalId = dto.NationalId,
            FirstName = dto.FirstName,
            Surname = dto.Surname,
            Email = dto.Email,
            Telephone = dto.Telephone,
            DepartmentId = dto.DepartmentId,
            JobId = dto.JobId,
            EntryDate = dto.EntryDate,
            Active = dto.Active,
        };
    }

    public OrgEmployee toEntity(OrgEmployeeSaveDto dto)
    {
        return new OrgEmployee
        {
            NationalId = dto.NationalId,
            FirstName = dto.FirstName,
            Surname = dto.Surname,
            Email = dto.Email,
            Telephone = dto.Telephone,
            DepartmentId = dto.DepartmentId,
            JobId = dto.JobId,
            EntryDate = dto.EntryDate,
            Active = dto.Active,
        };
    }

    public OrgEmployee toEntity(OrgEmployeeSaveDto dto, OrgEmployee entity)
    {
        entity.NationalId = dto.NationalId;
        entity.FirstName = dto.FirstName;
        entity.Surname = dto.Surname;
        entity.Email = dto.Email;
        entity.Telephone = dto.Telephone;
        entity.DepartmentId = dto.DepartmentId;
        entity.JobId = dto.JobId;
        entity.EntryDate = dto.EntryDate;
        entity.Active = dto.Active;

        return entity;
    }

    public OrgEmployeeDto toDto(OrgEmployee entity)
    {
        return new OrgEmployeeDto
        {
            Id = entity.Id,
            NationalId = entity.NationalId,
            FirstName = entity.FirstName,
            Surname = entity.Surname,
            Email = entity.Email,
            Telephone = entity.Telephone,
            DepartmentId = entity.DepartmentId,
            JobId = entity.JobId,
            EntryDate = entity.EntryDate,
            Active = entity.Active,
        };
    }
}
