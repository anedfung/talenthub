using Microsoft.AspNetCore.Mvc;
using talenthub.Services;

namespace talenthub.Controllers;

[ApiController]
public abstract class GenericCrudController<TEntity, TDto, TSaveDto> : ControllerBase
    where TEntity : class
    where TDto : class
    where TSaveDto : class
{
    protected readonly IService<TEntity, TDto, TSaveDto> Service;

    protected GenericCrudController(
        IService<TEntity, TDto, TSaveDto> service)
    {
        Service = service;
    }

    [HttpGet]
    public virtual async Task<ActionResult<List<TDto>>> GetAll()
    {
        return Ok(await Service.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    public virtual async Task<ActionResult<TDto>> GetById(int id)
    {
        var entity = await Service.GetByIdAsync(id);

        if (entity == null)
        {
            return NotFound();
        }

        return Ok(entity);
    }

    [HttpPost]
    public virtual async Task<ActionResult<TDto>> Create(
        [FromBody] TSaveDto dto)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var entity = await Service.CreateAsync(dto);

        var idProperty = typeof(TDto).GetProperty("Id");

        if (idProperty is not null)
        {
            var id = idProperty.GetValue(entity);

            return CreatedAtAction(
                nameof(GetById),
                new { id },
                entity);
        }

        return Created(string.Empty, entity);
    }

    [HttpPut("{id:int}")]
    public virtual async Task<ActionResult<TDto>> Update(
        int id,
        [FromBody] TSaveDto dto)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var entity = await Service.UpdateAsync(id, dto);

        if (entity == null)
        {
            return NotFound();
        }

        return Ok(entity);
    }

    [HttpDelete("{id:int}")]
    public virtual async Task<IActionResult> Delete(int id)
    {
        var deleted = await Service.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}