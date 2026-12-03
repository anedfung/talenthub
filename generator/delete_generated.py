from pathlib import Path

from backend.generators import get_files as get_backend_files
from frontend.generators import get_files as get_frontend_files

from frontend.router_generator import (
  remove_route
)

from parser import parse_create_table


ROOT = Path(__file__).parent
PROJECT_ROOT = ROOT.parent
SQL_PATH = ROOT / "sql"


def to_entity_name(table_name: str) -> str:
  singular_name = table_name.removesuffix("S")

  return "".join(
    part.capitalize()
    for part in singular_name.lower().split("_")
  )


def delete_file(path: Path):
  if path.exists():
    path.unlink()
    print(f"Deleted {path}")


def process(sql_file: Path):
  sql = sql_file.read_text(encoding="utf-8")

  table = parse_create_table(sql)

  entity = to_entity_name(table.name)

  backend_files = get_backend_files(
    PROJECT_ROOT / "backend",
    entity,
    table
  )

  frontend_files = get_frontend_files(
    PROJECT_ROOT / "frontend",
    entity,
    table
  )

  for file_path, _ in [
    *backend_files,
    *frontend_files
  ]:
    delete_file(file_path)

  router_path = (
    PROJECT_ROOT
    / "frontend"
    / "talenthub-web"
    / "src"
    / "app"
    / "router"
    / "AppRouter.tsx"
  )

  remove_route(
    router_path,
    entity
  )


def main():
  for sql_file in SQL_PATH.glob("*.sql"):
    process(sql_file)


if __name__ == "__main__":
  main()