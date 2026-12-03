import re
import sys

from models import Column
from models import Table


COLUMN_PATTERN = re.compile(
    r"\[(?P<name>[^\]]+)\]\s+"
    r"\[(?P<type>[^\]]+)\]"
    r"(?:\((?P<length>\d+)\))?\s*"
    r"(?P<identity>IDENTITY\(1,1\))?\s*"
    r"(?P<null>NOT NULL|NULL)",
    re.IGNORECASE
)

TABLE_PATTERN = re.compile(
  r"CREATE TABLE\s+\[dbo\]\.\[(?P<name>[^\]]+)\]",
  re.IGNORECASE
)


def parse_create_table(sql: str) -> Table:
  table_match = TABLE_PATTERN.search(sql)

  if not table_match:
    raise ValueError("CREATE TABLE not found")

  table_name = table_match.group("name")

  columns: list[Column] = []

  for line in sql.splitlines():
    line = line.strip()

    if not line.startswith("["):
      continue

    match = COLUMN_PATTERN.match(line)

    if not match:
      continue

    column = Column(
      name=match.group("name"),
      sql_type=match.group("type"),
      nullable=match.group("null").upper() == "NULL",
      identity=match.group("identity") is not None,
      primary_key=match.group("name").lower() == "id",
      length=int(match.group("length"))
      if match.group("length")
      else None
    )

    columns.append(column)

  # print(table_name)

  # for column in columns:
  #   print(
  #     column.name,
  #     column.sql_type,
  #     column.nullable,
  #     column.identity
  #   )

  # sys.exit(1)

  return Table(
    name=table_name,
    columns=columns
  )