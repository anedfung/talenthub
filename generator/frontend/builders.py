from utils import to_camel_case

from frontend.templates import (
  API_TEMPLATE,
  CONFIG_TEMPLATE,
  DTO_TEMPLATE,
  PAGE_TEMPLATE,
  HOOK_TEMPLATE
)

from frontend.type_mapper import (
  sql_to_typescript_type
)


def build_api(entity):
  entity_pascal = to_camel_case(entity)
  return API_TEMPLATE.format(
    entity=entity,
    entity_pascal=entity_pascal
  )


def build_config(entity, table):
  entity_pascal = to_camel_case(entity)

  empty_form = []
  fields = []
  columns = []
  before_edit = []

  for column in table.columns:
    if column.identity:
      continue

    ts_type = sql_to_typescript_type(column.sql_type)

    default_value = (
      '""'
      if ts_type == "string"
      else "0"
      if ts_type == "number"
      else "false"
      if ts_type == "bool"
      else "undefined"
    )

    empty_form.append(
      f"{column.name[0].lower()}{column.name[1:]}: {default_value}"
    )

    field_type = ', type: "number"' if ts_type == "number" else ""

    fields.append(
      f'{{ name: "{column.name[0].lower()}{column.name[1:]}", label: "{column.name}"{field_type} }}'
    )

    columns.append(
      f'{{ field: "{column.name[0].lower()}{column.name[1:]}", header: "{column.name}" }}'
    )

    before_edit.append(
      f'{column.name[0].lower()}{column.name[1:]}: {entity_pascal}.{column.name[0].lower()}{column.name[1:]}'
    )

  return CONFIG_TEMPLATE.format(
    entity=entity,
    entity_pascal=entity_pascal,
    empty_form=",\n    ".join(empty_form),
    fields=",\n    ".join(fields),
    columns=",\n    ".join(columns),
    before_edit=",\n    ".join(before_edit),
    delete_field=next(
      (
        c.name[0].lower() + c.name[1:]
        for c in table.columns
        if c.name.lower().endswith("name")
      ),
      "id"
    )
  )


def build_dto(entity, table):
  entity_pascal = to_camel_case(entity)

  dto_properties = []
  save_dto_properties = []

  for column in table.columns:
    ts_type = sql_to_typescript_type(column.sql_type)

    nullable = "?" if column.nullable and ts_type != "string" else ""
    optional = "?" if column.nullable else ""

    property_name = (
      column.name[0].lower() +
      column.name[1:]
    )

    dto_properties.append(
      f"{property_name}{optional}: {ts_type}{nullable};"
    )

    if not column.identity:
      save_dto_properties.append(
        f"{property_name}{optional}: {ts_type}{nullable};"
      )

  return DTO_TEMPLATE.format(
    entity=entity,
    entity_pascal=entity_pascal,
    dto_fields="\n  ".join(dto_properties),
    save_dto_fields="\n  ".join(save_dto_properties)
  )


def build_page(entity):
  entity_pascal = to_camel_case(entity)
  return PAGE_TEMPLATE.format(
    entity=entity,
    entity_pascal=entity_pascal
  )


def build_hook(entity):
  entity_pascal = to_camel_case(entity)
  return HOOK_TEMPLATE.format(
    entity=entity,
    entity_pascal=entity_pascal
  )