using talenthub.DTOs;

namespace talenthub.Services;

public interface ICourseService
{
	Task<List<CourseDto>> GetAllAsync();

	Task<CourseDto?> GetByIdAsync(int id);

	Task<CourseDto> CreateAsync(CourseSaveDto dto);

	Task<CourseDto?> UpdateAsync(int id, CourseSaveDto dto);

	Task<bool> DeleteAsync(int id);
}