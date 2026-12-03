def sql_to_csharp_type(sql_type: str, nullable: bool) -> str:
  sql_type = sql_type.lower()

  mapping = {
    "int": "int",
    "bigint": "long",
    "bit": "bool",
    "datetime": "DateTime",
    "datetime2": "DateTime",
    "varchar": "string",
    "nvarchar": "string",
    "char": "string",
    "nchar": "string",
    "decimal": "decimal",
    "numeric": "decimal"
  }

  csharp_type = mapping.get(sql_type, "string")

  if csharp_type == "string":
    return "string?" if nullable else "string"

  return f"{csharp_type}?" if nullable else csharp_type