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

      console.log("response", response);

      return response.data;
    }
  });

  const createMutation = useMutation({
    mutationFn: (data: TSaveDto) => api.create(data),
    onSuccess: () =>
      queryClient.invalidateQueries({
        queryKey: [queryKey]
      })
  });

  const updateMutation = useMutation({
    mutationFn: ({
      id,
      data
    }: {
      id: number;
      data: TSaveDto;
    }) => api.update(id, data),
    onSuccess: () =>
      queryClient.invalidateQueries({
        queryKey: [queryKey]
      })
  });

  const deleteMutation = useMutation({
    mutationFn: (id: number) => api.delete(id),
    onSuccess: () =>
      queryClient.invalidateQueries({
        queryKey: [queryKey]
      })
  });

  return {
    listQuery,
    createMutation,
    updateMutation,
    deleteMutation
  };
}