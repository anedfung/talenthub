import { CrudApi } from "../../core/api/CrudApi";
import type { OrgJobDto, OrgJobSaveDto } from "./orgJobDto";

export const orgJobApi =
  new CrudApi<OrgJobDto, OrgJobSaveDto>(
    "/api/orgJobs"
  );
