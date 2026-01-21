
type ApiResponse<T> = {
  result: PaginatedResult<T>;
};

export type PaginatedResult<T> = {
    page: number;
    pageSize: number;
    totalCount: number;
    totalPages: number;
    items: T[];
}