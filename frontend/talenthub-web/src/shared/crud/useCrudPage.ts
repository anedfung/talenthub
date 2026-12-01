import { useState } from "react";

import type { CrudConfig } from "./CrudConfig";

interface CrudResource<TDto extends { id: number }, TSaveDto> {
  listQuery: {
    data?: TDto[];
    isLoading: boolean;
    refetch: () => void;
  };

  createMutation: {
    mutateAsync: (data: TSaveDto) => Promise<unknown>;
    isPending: boolean;
  };

  updateMutation: {
    mutateAsync: (request: { id: number; data: TSaveDto }) => Promise<unknown>;
    isPending: boolean;
  };

  deleteMutation: {
    mutateAsync: (id: number) => Promise<unknown>;
    isPending: boolean;
  };
}

export function useCrudPage<TDto extends { id: number }, TSaveDto>(
  crud: CrudResource<TDto, TSaveDto>,
  config: CrudConfig<TDto, TSaveDto>
) {
  const [form, setForm] = useState(config.emptyForm);
  const [selectedItem, setSelectedItem] = useState<TDto | null>(null);
  const [dialogVisible, setDialogVisible] = useState(false);
  const [deleteDialogVisible, setDeleteDialogVisible] = useState(false);

  const create = () => {
    setSelectedItem(null);
    setForm(config.emptyForm);
    setDialogVisible(true);
  };

  const edit = (item: TDto) => {
    setSelectedItem(item);

    if (config.beforeEdit) {
      setForm(config.beforeEdit(item));
    }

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
      await crud.createMutation.mutateAsync(form);
    }

    setDialogVisible(false);
  };

  const confirmDelete = async () => {
    if (!selectedItem) {
      return;
    }

    await crud.deleteMutation.mutateAsync(selectedItem.id);

    setDeleteDialogVisible(false);
  };

  return {
    crud,
    config,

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

    closeDialog: () => setDialogVisible(false),
    closeDeleteDialog: () => setDeleteDialogVisible(false)
  };
}