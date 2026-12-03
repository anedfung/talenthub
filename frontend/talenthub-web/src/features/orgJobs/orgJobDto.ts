export interface OrgJobDto {
  id: number;
  jobName: string;
  jobDescription?: string;
}

export interface OrgJobSaveDto {
  jobName: string;
  jobDescription?: string;
}
