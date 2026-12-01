import { CrudForm } from "../../../shared/components/forms/CrudForm";

import type { CourseSaveDto } from "../dto/CourseSaveDto";

interface CourseFormProps {
  value: CourseSaveDto;
  onChange: (value: CourseSaveDto) => void;
}

export function CourseForm({
  value,
  onChange
}: CourseFormProps) {
  return (
    <CrudForm<CourseSaveDto>
      value={value}
      onChange={onChange}
      fields={[
        {
          name: "courseName",
          label: "Course Name"
        },
        {
          name: "courseDescription",
          label: "Description"
        },
        {
          name: "durationMinutes",
          label: "Duration (Minutes)",
          type: "number"
        }
      ]}
    />
  );
}