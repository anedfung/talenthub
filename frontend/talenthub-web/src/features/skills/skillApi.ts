import { CrudApi } from "../../core/api/CrudApi";
import type { SkillDto, SkillSaveDto } from "./skillDto";

export const skillApi =
  new CrudApi<SkillDto, SkillSaveDto>(
    "/api/skills"
  );
