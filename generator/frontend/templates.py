API_TEMPLATE = """import {{ CrudApi }} from "../../core/api/CrudApi";
import type {{ {entity}Dto, {entity}SaveDto }} from "./{entity_pascal}Dto";

export const {entity_pascal}Api =
  new CrudApi<{entity}Dto, {entity}SaveDto>(
    "/api/{entity_pascal}s"
  );
"""

CONFIG_TEMPLATE = """import type {{ CrudConfig }} from "../../shared/crud/CrudConfig";

import type {{ {entity}Dto, {entity}SaveDto }} from "./{entity_pascal}Dto";

export const {entity_pascal}Config: CrudConfig<
  {entity}Dto,
  {entity}SaveDto
> = {{
  title: "{entity}s",

  emptyForm: {{
    {empty_form}
  }},

  fields: [
    {fields}
  ],

  columns: [
    {columns}
  ],

  deleteMessage: ({entity_pascal}) =>
    `Delete "${{{entity_pascal}.{delete_field}}}"?`,

  beforeEdit: ({entity_pascal}) => ({{
    {before_edit}
  }})
}};
"""

DTO_TEMPLATE = """export interface {entity}Dto {{
  {dto_fields}
}}

export interface {entity}SaveDto {{
  {save_dto_fields}
}}
"""

PAGE_TEMPLATE = """import {{ CrudPage }} from "../../shared/crud/CrudPage";
import {{ useCrudPage }} from "../../shared/crud/useCrudPage";

import {{ {entity_pascal}Config }} from "./{entity_pascal}Config";
import {{ use{entity}s }} from "./use{entity}s";

export function {entity}Page() {{
  return <CrudPage page={{useCrudPage(use{entity}s(), {entity_pascal}Config)}} />;
}}
"""

HOOK_TEMPLATE = """import {{ useCrud }} from "../../core/hooks/useCrud";
import {{ {entity_pascal}Api }} from "./{entity_pascal}Api";
import type {{ {entity}Dto, {entity}SaveDto }} from "./{entity_pascal}Dto";


export function use{entity}s() {{
  return useCrud<
    {entity}Dto,
    {entity}SaveDto
  >(
    "{entity_pascal}s",
    {entity_pascal}Api
  );
}}
"""