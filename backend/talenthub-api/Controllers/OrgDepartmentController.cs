using Microsoft.AspNetCore.Mvc;
using talenthub.DTOs;
using talenthub.Models;
using talenthub.Services;

namespace talenthub.Controllers;

[Route("api/orgdepartments")]
public class OrgDepartmentController : GenericCrudController<OrgDepartment, OrgDepartmentDto, OrgDepartmentSaveDto>
{
    public OrgDepartmentController(IService<OrgDepartment, OrgDepartmentDto, OrgDepartmentSaveDto> service)
        : base(service)
    {
    }
}
