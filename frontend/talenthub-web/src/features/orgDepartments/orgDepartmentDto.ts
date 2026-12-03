export interface OrgDepartmentDto {
  id: number;
  departmentName: string;
  departmentDescription?: string;
}

export interface OrgDepartmentSaveDto {
  departmentName: string;
  departmentDescription?: string;
}
