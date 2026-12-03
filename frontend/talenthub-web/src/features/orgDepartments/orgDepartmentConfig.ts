import type { CrudConfig } from "../../shared/crud/CrudConfig";

import type { OrgDepartmentDto, OrgDepartmentSaveDto } from "./orgDepartmentDto";

export const orgDepartmentConfig: CrudConfig<
  OrgDepartmentDto,
  OrgDepartmentSaveDto
> = {
  title: "OrgDepartments",

  emptyForm: {
    departmentName: "",
    departmentDescription: ""
  },

  fields: [
    { name: "departmentName", label: "DepartmentName" },
    { name: "departmentDescription", label: "DepartmentDescription" }
  ],

  columns: [
    { field: "departmentName", header: "DepartmentName" },
    { field: "departmentDescription", header: "DepartmentDescription" }
  ],

  deleteMessage: (orgDepartment) =>
    `Delete "${orgDepartment.departmentName}"?`,

  beforeEdit: (orgDepartment) => ({
    departmentName: orgDepartment.departmentName,
    departmentDescription: orgDepartment.departmentDescription
  })
};
