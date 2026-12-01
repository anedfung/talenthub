import type { ReactNode } from "react";
import { Button } from "primereact/button";
import { Dialog } from "primereact/dialog";

interface CrudDialogProps {
  visible: boolean;
  title: string;
  loading?: boolean;
  children: ReactNode;
  onSave: () => void;
  onHide: () => void;
}

export function CrudDialog({
  visible,
  title,
  loading = false,
  children,
  onSave,
  onHide
}: CrudDialogProps) {
  return (
    <Dialog
      header={title}
      visible={visible}
      modal
      draggable={false}
      style={{ width: "40rem" }}
      breakpoints={{
        "960px": "75vw",
        "640px": "95vw"
      }}
      onHide={onHide}
      footer={
        <div className="flex justify-content-end gap-2">
          <Button
            label="Cancel"
            icon="pi pi-times"
            severity="secondary"
            outlined
            onClick={onHide}
          />

          <Button
            label="Save"
            icon="pi pi-check"
            loading={loading}
            onClick={onSave}
          />
        </div>
      }
    >
      {children}
    </Dialog>
  );
}