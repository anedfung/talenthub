import { InputNumber } from "primereact/inputnumber";
import { InputText } from "primereact/inputtext";

import type { CrudField } from "./CrudConfig";

interface Props<T> {
  value: T;
  fields: CrudField<T>[];
  onChange: (value: T) => void;
}

export function CrudForm<T extends object>({
  value,
  fields,
  onChange
}: Props<T>) {
  const setValue = (field: keyof T, fieldValue: unknown) => {
    onChange({
      ...value,
      [field]: fieldValue
    });
  };

  return (
    <div style={{ display: "flex", flexDirection: "column", gap: "1rem" }}>
      {fields.map((field) => (
        <div key={String(field.name)} style={{ display: "flex", flexDirection: "column", gap: ".5rem" }}>
          <label>{field.label}</label>

          {field.type === "number" ? (
            <InputNumber
              value={Number(value[field.name] ?? 0)}
              onValueChange={(e) => setValue(field.name, e.value ?? 0)}
            />
          ) : (
            <InputText
              value={String(value[field.name] ?? "")}
              onChange={(e) => setValue(field.name, e.target.value)}
            />
          )}
        </div>
      ))}
    </div>
  );
}