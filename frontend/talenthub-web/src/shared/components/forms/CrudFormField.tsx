export interface CrudFormField<T> {
  name: keyof T;
  label: string;
  type?: "text" | "number";
}