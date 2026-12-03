using Microsoft.AspNetCore.Mvc;
using talenthub.DTOs;
using talenthub.Models;
using talenthub.Services;

namespace talenthub.Controllers;

[Route("api/skills")]
public class SkillController : GenericCrudController<Skill, SkillDto, SkillSaveDto>
{
    public SkillController(IService<Skill, SkillDto, SkillSaveDto> service)
        : base(service)
    {
    }
}
