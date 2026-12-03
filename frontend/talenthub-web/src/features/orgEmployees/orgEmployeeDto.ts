export interface OrgEmployeeDto {
  id: number;
  nationalId: string;
  firstName: string;
  surname: string;
  email?: string;
  telephone?: string;
  departmentId?: number;
  jobId?: number;
  entryDate: Temporal.PlainDateTime;
  active?: bool;
}

export interface OrgEmployeeSaveDto {
  nationalId: string;
  firstName: string;
  surname: string;
  email?: string;
  telephone?: string;
  departmentId?: number;
  jobId?: number;
  entryDate: Temporal.PlainDateTime;
  active?: bool;
}

// test

// {
//     "nationalId": "000000001",
//     "firstName": "FirstName1",
//     "surname": "Surname1",
//     "email": "email@company.org",
//     "telephone": "00000001",
//     "departmentId": 1,
//     "jobId": 1,
//     "entryDate": "2009-05-08 14:40:52,531",
//     "active": "true"
// }