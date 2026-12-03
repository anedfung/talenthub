from pathlib import Path


IMPORT_START = "// AUTO-GENERATED IMPORTS START"
IMPORT_END = "// AUTO-GENERATED IMPORTS END"

ROUTES_START = "{/* AUTO-GENERATED ROUTES START */}"
ROUTES_END = "{/* AUTO-GENERATED ROUTES END */}"


def update_router(router_path: Path, entity: str):
  entity_lower = entity[0].lower() + entity[1:]

  import_line = (
    f'import {{ {entity}Page }} '
    f'from "../../features/{entity_lower}s/{entity}Page";'
  )

  route_line = (
    f'<Route path="/{entity_lower}s" '
    f'element={{<{entity}Page />}} />'
  )

  content = router_path.read_text(
    encoding="utf-8"
  )

  if import_line not in content:
    content = content.replace(
      IMPORT_START,
      f"{IMPORT_START}\n{import_line}"
    )

  if route_line not in content:
    content = content.replace(
      ROUTES_END,
      f"{route_line}\n\n          {ROUTES_END}"
    )

  router_path.write_text(
    content,
    encoding="utf-8"
  )


def remove_route(
  router_path: Path,
  entity: str
):
  entity_lower = entity[0].lower() + entity[1:]

  import_line = (
    f'import {{ {entity}Page }} '
    f'from "../../features/{entity_lower}s/{entity}Page";'
  )

  route_line = (
    f'\n\n          '
    f'<Route path="/{entity_lower}s" '
    f'element={{<{entity}Page />}} />'
  )

  content = router_path.read_text(
    encoding="utf-8"
  )

  content = content.replace(
    import_line,
    ""
  )

  content = content.replace(
    route_line,
    ""
  )

  router_path.write_text(
    content,
    encoding="utf-8"
  )
