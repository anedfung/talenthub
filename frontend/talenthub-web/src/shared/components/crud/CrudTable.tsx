import { Button } from "primereact/button";
import { Column } from "primereact/column";
import { DataTable } from "primereact/datatable";
import type { ReactNode } from "react";

import { AppIcon } from "../../icons/AppIcon";
import { AppIconComponent } from "../../icons/AppIconComponent";

export interface CrudColumn<T> {
  field: keyof T;
  header: string;
  body?: (rowData: T) => ReactNode;
}

interface CrudTableProps<T> {
  value: T[];
  columns: CrudColumn<T>[];
  loading?: boolean;
  rows?: number;
  onEdit?: (row: T) => void;
  onDelete?: (row: T) => void;
}

export function CrudTable<T extends object>({
  value,
  columns,
  loading = false,
  rows = 10,
  onEdit,
  onDelete
}: CrudTableProps<T>) {
  const safeValue = Array.isArray(value)
    ? value
    : [];

  return (
    <DataTable
      value={safeValue}
      loading={loading}
      paginator
      rows={rows}
      responsiveLayout="scroll"
      emptyMessage="No records found"
      size="small"
    >
      {columns.map((column) => (
        <Column
          key={String(column.field)}
          field={String(column.field)}
          header={column.header}
          sortable
          body={
            column.body
              ? (rowData) => column.body!(rowData as T)
              : undefined
          }
        />
      ))}

      <Column
        key="actions"
        header="Actions"
        body={(rowData) => (
          <div
            style={{
              display: "flex",
              justifyContent: "center",
              alignItems: "center",
              gap: "0.5rem"
            }}
          >
            <Button
              rounded
              // outlined
              severity="info"
              // tooltip="Edit"
              onClick={() => onEdit?.(rowData as T)}
              icon={
                <AppIconComponent
                  icon={AppIcon.Edit}
                />
              }
            />

            <Button
              rounded
              // outlined
              severity="danger"
              // tooltip="Delete"
              onClick={() => onDelete?.(rowData as T)}
              icon={
                <AppIconComponent
                  icon={AppIcon.Delete}
                />
              }
            />
          </div>
        )}
      />
    </DataTable>
  );
}