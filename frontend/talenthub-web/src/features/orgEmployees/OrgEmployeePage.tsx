import { CrudPage } from "../../shared/crud/CrudPage";
import { useCrudPage } from "../../shared/crud/useCrudPage";

import { orgEmployeeConfig } from "./orgEmployeeConfig";
import { useOrgEmployees } from "./useOrgEmployees";

export function OrgEmployeePage() {
  return <CrudPage page={useCrudPage(useOrgEmployees(), orgEmployeeConfig)} />;
}
