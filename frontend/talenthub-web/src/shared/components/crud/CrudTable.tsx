import { Column } from "primereact/column";
import { DataTable } from "primereact/datatable";
import type { ReactNode } from "react";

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
}

export function CrudTable<T extends object>({
  value,
  columns,
  loading = false,
  rows = 10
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
      // stripedRows
      // showGridlines
      responsiveLayout="scroll"
      emptyMessage="No records found"
    >
      {columns.map((column) => (
        <Column
          key={String(column.field)}
          field={String(column.field)}
          header={column.header}
          body={
            column.body
              ? (rowData) => column.body!(rowData as T)
              : undefined
          }
          sortable
        />
      ))}
    </DataTable>
  );
}