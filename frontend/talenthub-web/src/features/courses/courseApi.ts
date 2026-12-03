import { CrudApi } from "../../core/api/CrudApi";
import type { CourseDto, CourseSaveDto } from "./courseDto";

export const courseApi =
  new CrudApi<CourseDto, CourseSaveDto>(
    "/api/courses"
  );