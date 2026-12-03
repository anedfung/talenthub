import { useCrud } from "../../core/hooks/useCrud";
import { skillApi } from "./skillApi";
import type { SkillDto, SkillSaveDto } from "./skillDto";


export function useSkills() {
  return useCrud<
    SkillDto,
    SkillSaveDto
  >(
    "skills",
    skillApi
  );
}
