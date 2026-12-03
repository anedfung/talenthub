import { CrudApi } from "../../core/api/CrudApi";
import type { OrgDepartmentDto, OrgDepartmentSaveDto } from "./orgDepartmentDto";

export const orgDepartmentApi =
  new CrudApi<OrgDepartmentDto, OrgDepartmentSaveDto>(
    "/api/orgDepartments"
  );
