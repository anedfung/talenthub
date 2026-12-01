import { CourseForm } from "../components/CourseForm";

import type { CrudDefinition } from "../../../shared/components/crud/CrudDefinition";
import type { CourseDto } from "../dto/CourseDto";
import type { CourseSaveDto } from "../dto/CourseSaveDto";

export const courseDefinition: CrudDefinition<
  CourseDto,
  CourseSaveDto
> = {
  title: "Courses",

  emptyForm: {
    courseName: "",
    courseDescription: "",
    durationMinutes: 0
  },

  columns: [
    {
      field: "id",
      header: "Id"
    },
    {
      field: "courseName",
      header: "Course"
    },
    {
      field: "courseDescription",
      header: "Description"
    },
    {
      field: "durationMinutes",
      header: "Minutes"
    }
  ],

  getDeleteMessage: (course) =>
    `Delete "${course.courseName}"?`,

  renderForm: (
    value,
    onChange
  ) => (
    <CourseForm
      value={value}
      onChange={onChange}
    />
  )
};