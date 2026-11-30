import { CrudApi } from "../../../core/api/CrudApi";

import type { CourseDto } from "../dto/CourseDto";
import type { CourseSaveDto } from "../dto/CourseSaveDto";

export const courseApi = new CrudApi<
  CourseDto,
  CourseSaveDto
>("/api/courses");