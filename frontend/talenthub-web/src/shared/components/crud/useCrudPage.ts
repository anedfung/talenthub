import { useState } from "react";

import type { CrudDefinition } from "./CrudDefinition";

interface CrudResource<
  TDto extends { id: number },
  TSaveDto
> {
  listQuery: {
    data?: TDto[];
    isLoading: boolean;
  };

  createMutation: {
    mutateAsync: (data: TSaveDto) => Promise<unknown>;
    isPending: boolean;
  };

  updateMutation: {
    mutateAsync: (request: {
      id: number;
      data: TSaveDto;
    }) => Promise<unknown>;

    isPending: boolean;
  };

  deleteMutation: {
    mutateAsync: (id: number) => Promise<unknown>;
    isPending: boolean;
  };
}

export function useCrudPage<
  TDto extends { id: number },
  TSaveDto
>(
  crud: CrudResource<TDto, TSaveDto>,
  definition: CrudDefinition<
    TDto,
    TSaveDto
  >
) {
  const [dialogVisible, setDialogVisible] =
    useState(false);

  const [
    deleteDialogVisible,
    setDeleteDialogVisible
  ] = useState(false);

  const [selectedItem, setSelectedItem] =
    useState<TDto | null>(null);

  const [form, setForm] =
    useState(definition.emptyForm);

  const create = () => {
    setSelectedItem(null);
    setForm(definition.emptyForm);
    setDialogVisible(true);
  };

  const edit = (item: TDto) => {
    setSelectedItem(item);
    setDialogVisible(true);
  };

  const remove = (item: TDto) => {
    setSelectedItem(item);
    setDeleteDialogVisible(true);
  };

  const save = async () => {
    if (selectedItem) {
      await crud.updateMutation.mutateAsync({
        id: selectedItem.id,
        data: form
      });
    } else {
      await crud.createMutation.mutateAsync(
        form
      );
    }

    setDialogVisible(false);
  };

  const confirmDelete = async () => {
    if (!selectedItem) {
      return;
    }

    await crud.deleteMutation.mutateAsync(
      selectedItem.id
    );

    setDeleteDialogVisible(false);
  };

  return {
    crud,

    definition,

    form,
    setForm,

    selectedItem,

    dialogVisible,
    deleteDialogVisible,

    create,
    edit,
    remove,

    save,
    confirmDelete,

    closeDialog: () =>
      setDialogVisible(false),

    closeDeleteDialog: () =>
      setDeleteDialogVisible(false)
  };
}