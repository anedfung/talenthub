import { CrudPage } from "../../shared/crud/CrudPage";
import { useCrudPage } from "../../shared/crud/useCrudPage";

import { skillConfig } from "./skillConfig";
import { useSkills } from "./useSkills";

export function SkillPage() {
  return <CrudPage page={useCrudPage(useSkills(), skillConfig)} />;
}
