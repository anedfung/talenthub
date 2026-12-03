from pathlib import Path

from backend.builders import (
  build_controller,
  build_dto,
  build_save_dto,
  build_mapper,
  build_test
)


def get_files(root: Path, entity: str, table):
  api_path = root / "talenthub-api"
  test_path = root / "talenthub.tests"

  return [
    (
      api_path / "Controllers" / f"{entity}Controller.cs",
      build_controller(entity)
    ),
    (
      api_path / "DTOs" / entity / f"{entity}Dto.cs",
      build_dto(entity, table)
    ),
    (
      api_path / "DTOs" / entity / f"{entity}SaveDto.cs",
      build_save_dto(entity, table)
    ),
    (
      api_path / "Mappers" / f"{entity}Mapper.cs",
      build_mapper(entity, table)
    ),
    (
      test_path / "Integration" / f"{entity}CrudWorkflowTests.cs",
      build_test(entity, table)
    )
  ]