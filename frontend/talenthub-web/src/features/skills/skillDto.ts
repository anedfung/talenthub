export interface SkillDto {
  id: number;
  skillName: string;
  skillCategoryId?: number?;
  skillDescription?: string;
}

export interface SkillSaveDto {
  skillName: string;
  skillCategoryId?: number?;
  skillDescription?: string;
}
