import { Card } from "primereact/card";

import { ConfirmationDialog } from "../../dialogs/ConfirmationDialog";

import { CrudDialog } from "./CrudDialog";
import { CrudTable } from "./CrudTable";
import { CrudToolbar } from "./CrudToolbar";

import type { CrudDefinition } from "./CrudDefinition";

interface CrudPageViewModel<
  TDto extends { id: number },
  TSaveDto
> {
  crud: {
    listQuery: {
      data?: TDto[];
      isLoading: boolean;
    };

    createMutation: {
      isPending: boolean;
    };

    updateMutation: {
      isPending: boolean;
    };

    deleteMutation: {
      isPending: boolean;
    };
  };

  definition: CrudDefinition<
    TDto,
    TSaveDto
  >;

  form: TSaveDto;

  setForm: (
    value: TSaveDto
  ) => void;

  selectedItem: TDto | null;

  dialogVisible: boolean;

  deleteDialogVisible: boolean;

  create: () => void;

  edit: (item: TDto) => void;

  remove: (item: TDto) => void;

  save: () => void;

  confirmDelete: () => void;

  closeDialog: () => void;

  closeDeleteDialog: () => void;
}

interface Props<
  TDto extends { id: number },
  TSaveDto
> {
  page: CrudPageViewModel<
    TDto,
    TSaveDto
  >;
}

export function CrudPage<
  TDto extends { id: number },
  TSaveDto
>({
  page
}: Props<TDto, TSaveDto>) {
  return (
    <Card
      title={
        page.definition.title
      }
    >
      <CrudToolbar
        onCreate={page.create}
      />

      <CrudTable
        value={
          page.crud.listQuery.data ??
          []
        }
        loading={
          page.crud.listQuery
            .isLoading
        }
        columns={
          page.definition.columns
        }
        onEdit={page.edit}
        onDelete={page.remove}
      />

      <CrudDialog
        visible={
          page.dialogVisible
        }
        title={
          page.definition.title
        }
        loading={
          page.crud
            .createMutation
            .isPending ||
          page.crud
            .updateMutation
            .isPending
        }
        onHide={
          page.closeDialog
        }
        onSave={page.save}
      >
        {page.definition.renderForm(
          page.form,
          page.setForm
        )}
      </CrudDialog>

      <ConfirmationDialog
        visible={
          page.deleteDialogVisible
        }
        title={`Delete ${page.definition.title}`}
        message={
          page.selectedItem &&
          page.definition
            .getDeleteMessage
            ? page.definition.getDeleteMessage(
                page.selectedItem
              )
            : ""
        }
        loading={
          page.crud
            .deleteMutation
            .isPending
        }
        onConfirm={
          page.confirmDelete
        }
        onHide={
          page.closeDeleteDialog
        }
      />
    </Card>
  );
}