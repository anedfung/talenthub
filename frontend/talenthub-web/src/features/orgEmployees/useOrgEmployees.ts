import { useCrud } from "../../core/hooks/useCrud";
import { orgEmployeeApi } from "./orgEmployeeApi";
import type { OrgEmployeeDto, OrgEmployeeSaveDto } from "./orgEmployeeDto";


export function useOrgEmployees() {
  return useCrud<
    OrgEmployeeDto,
    OrgEmployeeSaveDto
  >(
    "orgEmployees",
    orgEmployeeApi
  );
}
