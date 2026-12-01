import type { ReactNode } from "react";

export interface CrudColumn<T> {
  field: keyof T;
  header: string;
}

export interface CrudField<T> {
  name: keyof T;
  label: string;
  type?: "text" | "number";
}

export interface CrudConfig<TDto extends { id: number }, TSaveDto> {
  title: string;
  columns: CrudColumn<TDto>[];
  fields: CrudField<TSaveDto>[];
  emptyForm: TSaveDto;
  deleteMessage?: (item: TDto) => string;
  beforeEdit?: (item: TDto) => TSaveDto;
}