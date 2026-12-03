import { useCrud } from "../../core/hooks/useCrud";
import { orgDepartmentApi } from "./orgDepartmentApi";
import type { OrgDepartmentDto, OrgDepartmentSaveDto } from "./orgDepartmentDto";


export function useOrgDepartments() {
  return useCrud<
    OrgDepartmentDto,
    OrgDepartmentSaveDto
  >(
    "orgDepartments",
    orgDepartmentApi
  );
}
