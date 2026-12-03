def sql_to_typescript_type(sql_type: str) -> str:
  sql_type = sql_type.lower()

  mapping = {
    "int": "number",
    "bigint": "number",
    "bit": "bool",
    "datetime": "Temporal.PlainDateTime",
    "datetime2": "Temporal.PlainDateTime",
    "varchar": "string",
    "nvarchar": "string",
    "char": "string",
    "nchar": "string",
    "decimal": "number",
    "numeric": "number"
  }

  return mapping.get(sql_type, "string")


def sql_to_nullable_typescript_type(sql_type: str, nullable):

  csharp_type = sql_to_typescript_type(sql_type)

  if csharp_type == "string":
    return "string?" if nullable else "string"

  return f"{csharp_type}?" if nullable else csharp_type