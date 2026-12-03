from backend.templates import (
    CONTROLLER_TEMPLATE,
    DTO_TEMPLATE,
    SAVE_DTO_TEMPLATE,
    MAPPER_TEMPLATE,
    TEST_TEMPLATE
)

from backend.type_mapper import (
    sql_to_csharp_type
)

from models import (
    Table
)


def build_controller(entity):
    return CONTROLLER_TEMPLATE.format(
        entity=entity,
        entity_lower=entity.lower()
    )


def build_dto(entity, table: Table):
    properties = []

    for column in table.columns:
        if column.name == "Id":
            properties.append(
                "public int Id { get; set; }"
            )
            continue

        if not column.nullable:
            properties.append("[Required]")

        if column.sql_type.lower() == "varchar":
            properties.append(
                f"[StringLength({column.length})]"
            )

        csharp_type = sql_to_csharp_type(
            column.sql_type,
            column.nullable
        )

        properties.append(
            f"public {csharp_type} {column.name} {{ get; set; }}"
        )

    return DTO_TEMPLATE.format(
        entity=entity,
        fields="\n\n    ".join(properties)
    )


def build_save_dto(entity, table):
    properties = []

    for column in table.columns:
        if column.identity:
            continue

        if not column.nullable:
            properties.append("[Required]")

        if column.sql_type.lower() == "varchar":
            properties.append(
                f"[StringLength({column.length})]"
            )

        csharp_type = sql_to_csharp_type(
            column.sql_type,
            column.nullable
        )

        properties.append(
            f"public {csharp_type} {column.name} {{ get; set; }}"
        )

    return SAVE_DTO_TEMPLATE.format(
        entity=entity,
        fields="\n\n    ".join(properties)
    )


def build_mapper(entity, table):
    dto_to_entity_assignments = []
    save_to_entity_assignments = []
    entity_to_dto_assignments = []
    update_assignments = []

    for column in table.columns:
        dto_to_entity_assignments.append(
            f"{column.name} = dto.{column.name},"
        )

        entity_to_dto_assignments.append(
            f"{column.name} = entity.{column.name},"
        )

    for column in table.columns:
        if column.identity:
            continue

        save_to_entity_assignments.append(
            f"{column.name} = dto.{column.name},"
        )

        update_assignments.append(
            f"entity.{column.name} = dto.{column.name};"
        )

    return MAPPER_TEMPLATE.format(
        entity=entity,
        dto_to_entity_assignments="\n            ".join(dto_to_entity_assignments),
        save_to_entity_assignments="\n            ".join(save_to_entity_assignments),
        entity_to_dto_assignments="\n            ".join(entity_to_dto_assignments),
        update_assignments="\n        ".join(update_assignments)
    )


def build_test(entity, table):
    create_values = []
    update_values = []
    assertions = []

    for column in table.columns:
        if column.identity:
            continue

        csharp_type = sql_to_csharp_type(
            column.sql_type,
            column.nullable
        )

        if column.name.endswith("Name"):
            create_values.append(f'{column.name} = "Test",')
            update_values.append(f'{column.name} = "Test Modified",')
            assertions.append(
                f'updated!.{column.name}.Should().Be("Test Modified");'
            )

        elif column.name.endswith("Description"):
            create_values.append(
                f'{column.name} = "Test {entity}",'
            )

            update_values.append(
                f'{column.name} = "Test {entity} Modified",'
            )

            assertions.append(
                f'updated!.{column.name}.Should().Be("Test {entity} Modified");'
            )

        elif csharp_type == "int":
            create_values.append(
                f"{column.name} = 30,"
            )

            update_values.append(
                f"{column.name} = 120,"
            )

            assertions.append(
                f"updated!.{column.name}.Should().Be(120);"
            )

    return TEST_TEMPLATE.format(
        entity=entity,
        entity_lower=entity.lower(),
        create_values="\n      ".join(create_values),
        update_values="\n      ".join(update_values),
        assertions="\n    ".join(assertions)
    )