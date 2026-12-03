namespace talenthub.Mappers;

public interface IMapper<TEntity, TDto, TSaveDto>
    where TEntity : class
    where TDto : class
    where TSaveDto : class

{
    TEntity toEntity(TDto dto);

    TEntity toEntity(TSaveDto dto);

    TEntity toEntity(TSaveDto dto, TEntity entity);

    TDto toDto(TEntity entity);
}