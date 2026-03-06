import { ListParams, PaginatedList } from "../models/pagination.model";

export function buildListParams(params?: ListParams): Record<string, any> {
  return {
    pageNumber: params?.pageNumber ?? 1,
    pageSize: params?.pageSize ?? 10,
    ...(params?.searchText && { searchText: params.searchText }),
    ...(params?.sortBy && { sortBy: params.sortBy }),
    ...(params?.sortDesc !== undefined && { sortDesc: params.sortDesc }),
  };
}

export function emptyPage<T>(): PaginatedList<T> {
  return {
    items: [],
    pageNumber: 1,
    pageSize: 0,
    totalCount: 0,
    totalPages: 0,
    hasPreviousPage: false,
    hasNextPage: false,
  };
}