import { CrudApi } from "../../core/api/CrudApi";
import type { OrgEmployeeDto, OrgEmployeeSaveDto } from "./orgEmployeeDto";

export const orgEmployeeApi =
  new CrudApi<OrgEmployeeDto, OrgEmployeeSaveDto>(
    "/api/orgEmployees"
  );
