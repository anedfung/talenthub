import { CrudPage } from "../../shared/crud/CrudPage";
import { useCrudPage } from "../../shared/crud/useCrudPage";

import { orgDepartmentConfig } from "./orgDepartmentConfig";
import { useOrgDepartments } from "./useOrgDepartments";

export function OrgDepartmentPage() {
  return <CrudPage page={useCrudPage(useOrgDepartments(), orgDepartmentConfig)} />;
}
