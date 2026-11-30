import type { CourseDto } from "../dto/CourseDto";
import type { CourseSaveDto } from "../dto/CourseSaveDto";
import { CrudService } from "../../../core/services/crudService";

export const courseService =
  new CrudService<CourseDto, CourseSaveDto>(
    "/courses"
  );