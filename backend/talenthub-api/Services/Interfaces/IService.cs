using talenthub.DTOs;
using talenthub.Mappers;

namespace talenthub.Services;

public interface IService<TEntity, TDto, TSaveDto>
    where TEntity : class
    where TDto : class
    where TSaveDto : class
{
    Task<List<TDto>> GetAllAsync();

    Task<TDto?> GetByIdAsync(int id);

    Task<TDto> CreateAsync(TSaveDto dto);

    Task<TDto?> UpdateAsync(int id, TSaveDto dto);

    Task<bool> DeleteAsync(int id);
}