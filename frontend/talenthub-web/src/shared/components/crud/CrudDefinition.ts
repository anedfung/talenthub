import type { ReactNode } from "react";

export interface CrudColumn<TDto> {
  field: keyof TDto;
  header: string;
}

export interface CrudDefinition<
  TDto extends { id: number },
  TSaveDto
> {
  title: string;

  emptyForm: TSaveDto;

  columns: CrudColumn<TDto>[];

  getDeleteMessage?: (
    item: TDto
  ) => string;

  renderForm: (
    value: TSaveDto,
    onChange: (value: TSaveDto) => void
  ) => ReactNode;
}