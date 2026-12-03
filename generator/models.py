from dataclasses import dataclass


@dataclass
class Column:
  name: str
  sql_type: str
  nullable: bool
  length: int | None = None
  identity: bool = False
  primary_key: bool = False


@dataclass
class Table:
  name: str
  columns: list[Column]