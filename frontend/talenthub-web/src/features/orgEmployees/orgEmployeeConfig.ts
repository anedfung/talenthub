import type { CrudConfig } from "../../shared/crud/CrudConfig";

import type { OrgEmployeeDto, OrgEmployeeSaveDto } from "./orgEmployeeDto";

export const orgEmployeeConfig: CrudConfig<
  OrgEmployeeDto,
  OrgEmployeeSaveDto
> = {
  title: "OrgEmployees",

  emptyForm: {
    nationalId: "",
    firstName: "",
    surname: "",
    email: "",
    telephone: "",
    departmentId: 0,
    jobId: 0,
    entryDate: undefined,
    active: false
  },

  fields: [
    { name: "nationalId", label: "NationalId" },
    { name: "firstName", label: "FirstName" },
    { name: "surname", label: "Surname" },
    { name: "email", label: "Email" },
    { name: "telephone", label: "Telephone" },
    { name: "departmentId", label: "DepartmentId", type: "number" },
    { name: "jobId", label: "JobId", type: "number" },
    { name: "entryDate", label: "EntryDate" },
    { name: "active", label: "Active" }
  ],

  columns: [
    { field: "nationalId", header: "NationalId" },
    { field: "firstName", header: "FirstName" },
    { field: "surname", header: "Surname" },
    { field: "email", header: "Email" },
    { field: "telephone", header: "Telephone" },
    { field: "departmentId", header: "DepartmentId" },
    { field: "jobId", header: "JobId" },
    { field: "entryDate", header: "EntryDate" },
    { field: "active", header: "Active" }
  ],

  deleteMessage: (orgEmployee) =>
    `Delete "${orgEmployee.firstName}"?`,

  beforeEdit: (orgEmployee) => ({
    nationalId: orgEmployee.nationalId,
    firstName: orgEmployee.firstName,
    surname: orgEmployee.surname,
    email: orgEmployee.email,
    telephone: orgEmployee.telephone,
    departmentId: orgEmployee.departmentId,
    jobId: orgEmployee.jobId,
    entryDate: orgEmployee.entryDate,
    active: orgEmployee.active
  })
};
