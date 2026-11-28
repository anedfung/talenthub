using talenthub.DTOs;
using talenthub.Models;
using talenthub.Repositories;

namespace talenthub.Services;

public class CourseService : ICourseService
{
	private readonly IRepository<Course> _repository;

	public CourseService(IRepository<Course> repository)
	{
		_repository = repository;
	}

	public async Task<List<CourseDto>> GetAllAsync()
	{
		var entities = await _repository.GetAllAsync();

		return entities
			.Select(MapToDto)
			.ToList();
	}

	public async Task<CourseDto?> GetByIdAsync(int id)
	{
		var entity = await _repository.GetByIdAsync(id);

		return entity == null
			? null
			: MapToDto(entity);
	}

	public async Task<CourseDto> CreateAsync(CourseSaveDto dto)
	{
		var entity = new Course
		{
			CourseName = dto.CourseName,
			CourseDescription = dto.CourseDescription,
			DurationMinutes = dto.DurationMinutes
		};

		await _repository.CreateAsync(entity);

		return MapToDto(entity);
	}

	public async Task<CourseDto?> UpdateAsync(int id, CourseSaveDto dto)
	{
		var entity = await _repository.GetByIdAsync(id);

		if (entity == null)
		{
			return null;
		}

		entity.CourseName = dto.CourseName;
		entity.CourseDescription = dto.CourseDescription;
		entity.DurationMinutes = dto.DurationMinutes;

		await _repository.UpdateAsync(entity);

		return MapToDto(entity);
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

	private static CourseDto MapToDto(Course entity)
	{
		return new CourseDto
		{
			Id = entity.Id,
			CourseName = entity.CourseName,
			CourseDescription = entity.CourseDescription,
			DurationMinutes = entity.DurationMinutes
		};
	}
}