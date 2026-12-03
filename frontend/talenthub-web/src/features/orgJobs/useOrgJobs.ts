import { useCrud } from "../../core/hooks/useCrud";
import { orgJobApi } from "./orgJobApi";
import type { OrgJobDto, OrgJobSaveDto } from "./orgJobDto";


export function useOrgJobs() {
  return useCrud<
    OrgJobDto,
    OrgJobSaveDto
  >(
    "orgJobs",
    orgJobApi
  );
}
