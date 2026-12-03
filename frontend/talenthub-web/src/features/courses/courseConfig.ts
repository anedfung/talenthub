import type { CrudConfig } from "../../shared/crud/CrudConfig";

import type { CourseDto } from "./courseDto";
import type { CourseSaveDto } from "./courseDto";

export const courseConfig: CrudConfig<
  CourseDto,
  CourseSaveDto
> = {
  title: "Courses",

  emptyForm: {
    courseName: "",
    courseDescription: "",
    durationMinutes: 0
  },

  fields: [
    { name: "courseName", label: "Name" },
    { name: "courseDescription", label: "Description" },
    { name: "durationMinutes", label: "Minutes", type: "number" }
  ],

  columns: [
    { field: "id", header: "Id" },
    { field: "courseName", header: "Name" },
    { field: "courseDescription", header: "Description" },
    { field: "durationMinutes", header: "Minutes" }
  ],

  deleteMessage: (course) => `Delete "${course.courseName}"?`,

  beforeEdit: (course) => ({
    courseName: course.courseName,
    courseDescription: course.courseDescription ?? "",
    durationMinutes: course.durationMinutes
  })
};