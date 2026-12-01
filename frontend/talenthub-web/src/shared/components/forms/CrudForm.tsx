import { InputNumber } from "primereact/inputnumber";
import { InputText } from "primereact/inputtext";

import type { CrudFormField } from "./CrudFormField";

interface CrudFormProps<T> {
  value: T;
  fields: CrudFormField<T>[];
  onChange: (value: T) => void;
}

export function CrudForm<T extends object>({
  value,
  fields,
  onChange
}: CrudFormProps<T>) {
  const handleChange = (
    field: keyof T,
    fieldValue: unknown
  ) => {
    onChange({
      ...value,
      [field]: fieldValue
    });
  };

  return (
    <div
      style={{
        display: "flex",
        flexDirection: "column",
        gap: "1rem"
      }}
    >
      {fields.map((field) => (
        <div
          key={String(field.name)}
          style={{
            display: "flex",
            flexDirection: "column",
            gap: ".5rem"
          }}
        >
          <label htmlFor={String(field.name)}>
            {field.label}
          </label>

          {field.type === "number" ? (
            <InputNumber
              inputId={String(field.name)}
              value={Number(
                value[field.name] ?? 0
              )}
              onValueChange={(e) =>
                handleChange(
                  field.name,
                  e.value ?? 0
                )
              }
            />
          ) : (
            <InputText
              id={String(field.name)}
              value={String(
                value[field.name] ?? ""
              )}
              onChange={(e) =>
                handleChange(
                  field.name,
                  e.target.value
                )
              }
            />
          )}
        </div>
      ))}
    </div>
  );
}