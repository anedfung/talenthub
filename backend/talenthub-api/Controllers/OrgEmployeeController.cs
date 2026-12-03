using Microsoft.AspNetCore.Mvc;
using talenthub.DTOs;
using talenthub.Models;
using talenthub.Services;

namespace talenthub.Controllers;

[Route("api/orgemployees")]
public class OrgEmployeeController : GenericCrudController<OrgEmployee, OrgEmployeeDto, OrgEmployeeSaveDto>
{
    public OrgEmployeeController(IService<OrgEmployee, OrgEmployeeDto, OrgEmployeeSaveDto> service)
        : base(service)
    {
    }
}
