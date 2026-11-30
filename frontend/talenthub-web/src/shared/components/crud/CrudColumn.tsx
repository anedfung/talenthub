import type { ReactNode } from "react";

export interface CrudColumn<T> {
  key: keyof T;
  header: string;
  body?: (item: T) => ReactNode;
}