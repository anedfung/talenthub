import { useCrud } from "../../../core/hooks/useCrud";
import { courseApi } from "../api/courseApi";
import type { CourseDto } from "../dto/CourseDto";
import type { CourseSaveDto } from "../dto/CourseSaveDto";

export function useCourses() {
  return useCrud<
    CourseDto,
    CourseSaveDto
  >(
    "courses",
    courseApi
  );
}