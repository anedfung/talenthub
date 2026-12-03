import type { CrudConfig } from "../../shared/crud/CrudConfig";

import type { OrgJobDto, OrgJobSaveDto } from "./orgJobDto";

export const orgJobConfig: CrudConfig<
  OrgJobDto,
  OrgJobSaveDto
> = {
  title: "OrgJobs",

  emptyForm: {
    jobName: "",
    jobDescription: ""
  },

  fields: [
    { name: "jobName", label: "JobName" },
    { name: "jobDescription", label: "JobDescription" }
  ],

  columns: [
    { field: "jobName", header: "JobName" },
    { field: "jobDescription", header: "JobDescription" }
  ],

  deleteMessage: (orgJob) =>
    `Delete "${orgJob.jobName}"?`,

  beforeEdit: (orgJob) => ({
    jobName: orgJob.jobName,
    jobDescription: orgJob.jobDescription
  })
};
