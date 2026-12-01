import {
  useMutation,
  useQuery,
  useQueryClient
} from "@tanstack/react-query";

import { CrudApi } from "../api/CrudApi";

export function useCrud<TDto, TSaveDto>(
  queryKey: string,
  api: CrudApi<TDto, TSaveDto>
) {
  const queryClient = useQueryClient();

  const listQuery = useQuery({
    queryKey: [queryKey],
    queryFn: async () => {
      const response = await api.getAll();

      return response.data;
    }
  });

  const createMutation = useMutation({
    mutationFn: async (data: TSaveDto) => {
      const response = await api.create(data);

      return response.data;
    },
    onSuccess: async () => {
      await queryClient.invalidateQueries({
        queryKey: [queryKey]
      });
    }
  });

  const updateMutation = useMutation({
    mutationFn: async ({
      id,
      data
    }: {
      id: number;
      data: TSaveDto;
    }) => {
      const response = await api.update(id, data);

      return response.data;
    },
    onSuccess: async () => {
      await queryClient.invalidateQueries({
        queryKey: [queryKey]
      });
    }
  });

  const deleteMutation = useMutation({
    mutationFn: async (id: number) => {
      await api.delete(id);
    },
    onSuccess: async () => {
      await queryClient.invalidateQueries({
        queryKey: [queryKey]
      });
    }
  });

  return {
    listQuery,
    createMutation,
    updateMutation,
    deleteMutation
  };
}