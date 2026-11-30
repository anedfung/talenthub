import { apiClient } from "./apiClient";

export class CrudApi<TDto, TSaveDto> {

  private readonly endpoint: string;

  constructor(endpoint: string) {
    this.endpoint = endpoint;
  }

  getAll() {
    return apiClient.get<TDto[]>(this.endpoint);
  }

  getById(id: number) {
    return apiClient.get<TDto>(`${this.endpoint}/${id}`);
  }

  create(data: TSaveDto) {
    return apiClient.post<TDto>(this.endpoint, data);
  }

  update(id: number, data: TSaveDto) {
    return apiClient.put<TDto>(
      `${this.endpoint}/${id}`,
      data
    );
  }

  delete(id: number) {
    return apiClient.delete(
      `${this.endpoint}/${id}`
    );
  }
}