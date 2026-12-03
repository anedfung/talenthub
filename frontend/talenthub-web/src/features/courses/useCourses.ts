import { useCrud } from "../../core/hooks/useCrud";
import { courseApi } from "./courseApi";
import type { CourseDto, CourseSaveDto } from "./courseDto";


export function useCourses() {
  return useCrud<
    CourseDto,
    CourseSaveDto
  >(
    "courses",
    courseApi
  );
}