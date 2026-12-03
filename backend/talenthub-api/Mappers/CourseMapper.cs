using talenthub.DTOs;
using talenthub.Models;

namespace talenthub.Mappers
{
    public class CourseMapper : IMapper<Course, CourseDto, CourseSaveDto>
    {
        public Course toEntity(CourseDto dto)
        {
            return new Course()
            {
                Id = dto.Id,
                CourseName = dto.CourseName,
                CourseDescription = dto.CourseDescription,
                DurationMinutes = dto.DurationMinutes,
            };
        }

        public Course toEntity(CourseSaveDto dto)
        {
            return new Course()
            {
                CourseName = dto.CourseName,
                CourseDescription = dto.CourseDescription,
                DurationMinutes = dto.DurationMinutes,
            };
        }

        public Course toEntity(CourseSaveDto dto, Course entity)
        {
            entity.CourseName = dto.CourseName;
            entity.CourseDescription = dto.CourseDescription;
            entity.DurationMinutes = dto.DurationMinutes;

            return entity;
        }

        public CourseDto toDto(Course entity)
        {
            return new CourseDto()
            {
                Id = entity.Id,
                CourseName = entity.CourseName,
                CourseDescription = entity.CourseDescription,
                DurationMinutes = entity.DurationMinutes
            };
        }
    }
}
