import { Card } from "primereact/card";

import { ConfirmationDialog } from "../dialogs/ConfirmationDialog";

import { CrudDialog } from "./CrudDialog";
import { CrudForm } from "./CrudForm";
import { CrudTable } from "./CrudTable";
import { CrudToolbar } from "./CrudToolbar";

interface Props {
  page: any;
}

export function CrudPage({ page }: Props) {
  return (
    <Card title={page.config.title}>
      <CrudToolbar
        onCreate={page.create}
        onRefresh={page.crud.listQuery.refetch}
      />

      <CrudTable
        value={page.crud.listQuery.data ?? []}
        loading={page.crud.listQuery.isLoading}
        columns={page.config.columns}
        onEdit={page.edit}
        onDelete={page.remove}
      />

      <CrudDialog
        visible={page.dialogVisible}
        title={
          page.selectedItem
            ? `Edit ${page.config.title}`
            : `Create ${page.config.title}`
        }
        loading={
          page.crud.createMutation.isPending ||
          page.crud.updateMutation.isPending
        }
        onHide={page.closeDialog}
        onSave={page.save}
      >
        <CrudForm
          value={page.form}
          fields={page.config.fields}
          onChange={page.setForm}
        />
      </CrudDialog>

      <ConfirmationDialog
        visible={page.deleteDialogVisible}
        title={`Delete ${page.config.title}`}
        message={
          page.selectedItem && page.config.deleteMessage
            ? page.config.deleteMessage(page.selectedItem)
            : ""
        }
        loading={page.crud.deleteMutation.isPending}
        onConfirm={page.confirmDelete}
        onHide={page.closeDeleteDialog}
      />
    </Card>
  );
}