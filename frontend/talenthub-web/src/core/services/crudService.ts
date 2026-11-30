import { apiClient } from "../api/apiClient";

export class CrudService<TDto, TSaveDto> {

  private endpoint: string;

  constructor(endpoint: string) {
    this.endpoint = endpoint;
  }

  getAll() {
    return apiClient.get<TDto[]>(this.endpoint);
  }

  getById(id: number) {
    return apiClient.get<TDto>(`${this.endpoint}/${id}`);
  }

  create(dto: TSaveDto) {
    return apiClient.post<TDto>(this.endpoint, dto);
  }

  update(id: number, dto: TSaveDto) {
    return apiClient.put<TDto>(
      `${this.endpoint}/${id}`,
      dto
    );
  }

  delete(id: number) {
    return apiClient.delete(
      `${this.endpoint}/${id}`
    );
  }
}