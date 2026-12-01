import { Button } from "primereact/button";
import { Dialog } from "primereact/dialog";

interface ConfirmationDialogProps {
  visible: boolean;
  title: string;
  message: string;
  loading?: boolean;
  onConfirm: () => void;
  onHide: () => void;
}

export function ConfirmationDialog({
  visible,
  title,
  message,
  loading = false,
  onConfirm,
  onHide
}: ConfirmationDialogProps) {
  return (
    <Dialog
      header={title}
      visible={visible}
      modal
      draggable={false}
      style={{ width: "30rem" }}
      onHide={onHide}
      footer={
        <div>
          <Button
            label="Cancel"
            severity="secondary"
            outlined
            onClick={onHide}
          />

          <Button
            label="Delete"
            severity="danger"
            loading={loading}
            onClick={onConfirm}
          />
        </div>
      }
    >
      <p>{message}</p>
    </Dialog>
  );
}