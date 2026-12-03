import { CrudPage } from "../../shared/crud/CrudPage";
import { useCrudPage } from "../../shared/crud/useCrudPage";

import { courseConfig } from "./courseConfig";
import { useCourses } from "./useCourses";

export function CoursePage() {
  return <CrudPage page={useCrudPage(useCourses(), courseConfig)} />;
}