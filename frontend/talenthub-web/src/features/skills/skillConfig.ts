import type { CrudConfig } from "../../shared/crud/CrudConfig";

import type { SkillDto, SkillSaveDto } from "./skillDto";

export const skillConfig: CrudConfig<
  SkillDto,
  SkillSaveDto
> = {
  title: "Skills",

  emptyForm: {
    skillName: "",
    skillCategoryId: 0,
    skillDescription: ""
  },

  fields: [
    { name: "skillName", label: "SkillName" },
    { name: "skillCategoryId", label: "SkillCategoryId", type: "number" },
    { name: "skillDescription", label: "SkillDescription" }
  ],

  columns: [
    { field: "skillName", header: "SkillName" },
    { field: "skillCategoryId", header: "SkillCategoryId" },
    { field: "skillDescription", header: "SkillDescription" }
  ],

  deleteMessage: (skill) =>
    `Delete "${skill.skillName}"?`,

  beforeEdit: (skill) => ({
    skillName: skill.skillName,
    skillCategoryId: skill.skillCategoryId,
    skillDescription: skill.skillDescription
  })
};
