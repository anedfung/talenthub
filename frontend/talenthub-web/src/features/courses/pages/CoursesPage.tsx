import { CrudPage } from "../../../shared/components/crud/CrudPage";
import { useCrudPage } from "../../../shared/components/crud/useCrudPage";

import { courseDefinition } from "../config/courseDefinition";
import { useCourses } from "../hooks/useCourses";

export function CoursesPage() {
  const crud = useCourses();

  const page = useCrudPage(
    crud,
    courseDefinition
  );

  return <CrudPage page={page} />;
}