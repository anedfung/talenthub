from pathlib import Path

from utils import to_camel_case

from frontend.builders import (
  build_api,
  build_config,
  build_dto,
  build_page,
  build_hook
)


def get_files(root: Path, entity: str, table):
  entity_camel = to_camel_case(entity)

  feature_path = (
    root
    / "talenthub-web"
    / "src"
    / "features"
    / f"{entity_camel}s"
  )

  return [
    (
      feature_path / f"{entity_camel}Api.ts",
      build_api(entity)
    ),
    (
      feature_path / f"{entity_camel}Config.ts",
      build_config(entity, table)
    ),
    (
      feature_path / f"{entity_camel}Dto.ts",
      build_dto(entity, table)
    ),
    (
      feature_path / f"{entity}Page.tsx",
      build_page(entity)
    ),
    (
      feature_path / f"use{entity}s.ts",
      build_hook(entity)
    )
  ]