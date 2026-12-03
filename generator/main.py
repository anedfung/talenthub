from pathlib import Path
import subprocess

from backend.generators import get_files as get_backend_files
from frontend.generators import get_files as get_frontend_files

from frontend.router_generator import update_router

from parser import parse_create_table


ROOT = Path(__file__).parent
PROJECT_ROOT = ROOT.parent
SQL_PATH = ROOT / "sql"


def write_file(path: Path, content: str):
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(content, encoding="utf-8")


def to_entity_name(table_name: str) -> str:
    return "".join(
        part.capitalize()
        for part in table_name.lower().split("_")
    )


def format_backend_files(files: list[Path]):
    backend_root = PROJECT_ROOT / "backend" / "talenthub-api"

    cs_files = [
        str(file.resolve())
        for file in files
        if file.suffix == ".cs"
    ]

    if not cs_files:
        return

    try:
        subprocess.run(
            [
                "dotnet",
                "format",
                "talenthub.slnx",
                "--include",
                *cs_files
            ],
            cwd=backend_root,
            check=True
        )

        print("Generated backend files formatted successfully")
    except Exception as ex:
        print(f"dotnet format failed: {ex}")


def generate(sql_file: Path) -> list[Path]:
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

    generated_files: list[Path] = []

    for file_path, content in [
        *backend_files,
        *frontend_files
    ]:
        write_file(file_path, content)
        
        generated_files.append(file_path)

        print(f"Generated {file_path}")

    router_path = (
        PROJECT_ROOT
        / "frontend"
        / "talenthub-web"
        / "src"
        / "app"
        / "router"
        / "AppRouter.tsx"
    )
  
    update_router(
        router_path,
        entity
    )

    print(f"Updated {file_path}")

    return generated_files


def main():
    generated_files: list[Path] = []

    for sql_file in SQL_PATH.glob("*.sql"):
        generated_files.extend(
            generate(sql_file)
        )

    format_backend_files(generated_files)


if __name__ == "__main__":
    main()