using talenthub.DTOs;
using talenthub.Mappers;
using talenthub.Models;
using talenthub.Repositories;

namespace talenthub.Services;

public class Service<TEntity, TDto, TSaveDto> : IService<TEntity, TDto, TSaveDto>
    where TEntity : class
    where TDto : class
    where TSaveDto : class
{
    private readonly IRepository<TEntity> _repository;

    private readonly IMapper<TEntity, TDto, TSaveDto> _mapper;

    public Service(IRepository<TEntity> repository, IMapper<TEntity, TDto, TSaveDto> mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<TDto>> GetAllAsync()
    {
        var entities = await _repository.GetAllAsync();

        return entities
            .Select(_mapper.toDto)
            .ToList();
    }

    public async Task<TDto?> GetByIdAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);

        return entity == null
            ? null
            : _mapper.toDto(entity);
    }

    public async Task<TDto> CreateAsync(TSaveDto dto)
    {
        var entity = _mapper.toEntity(dto);

        await _repository.CreateAsync(entity);

        return _mapper.toDto(entity);
    }

    public async Task<TDto?> UpdateAsync(int id, TSaveDto dto)
    {
        var entity = await _repository.GetByIdAsync(id);

        if (entity == null)
        {
            return null;
        }

        entity = _mapper.toEntity(dto, entity);

        await _repository.UpdateAsync(entity);

        return _mapper.toDto(entity);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);

        if (entity == null)
        {
            return false;
        }

        await _repository.DeleteAsync(entity);

        return true;
    }
}