using Microsoft.AspNetCore.Mvc;
using talenthub.DTOs;
using talenthub.Models;
using talenthub.Services;

namespace talenthub.Controllers;

[Route("api/orgjobs")]
public class OrgJobController : GenericCrudController<OrgJob, OrgJobDto, OrgJobSaveDto>
{
    public OrgJobController(IService<OrgJob, OrgJobDto, OrgJobSaveDto> service)
        : base(service)
    {
    }
}
