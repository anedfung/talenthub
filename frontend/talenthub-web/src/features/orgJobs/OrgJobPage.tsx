import { CrudPage } from "../../shared/crud/CrudPage";
import { useCrudPage } from "../../shared/crud/useCrudPage";

import { orgJobConfig } from "./orgJobConfig";
import { useOrgJobs } from "./useOrgJobs";

export function OrgJobPage() {
  return <CrudPage page={useCrudPage(useOrgJobs(), orgJobConfig)} />;
}
