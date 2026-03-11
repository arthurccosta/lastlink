interface PaginationProps {
  page: number;
  totalPages: number;
  hasNextPage: boolean;
  hasPreviousPage: boolean;
  onPageChange: (page: number) => void;
}

export function Pagination({
  page,
  totalPages,
  hasNextPage,
  hasPreviousPage,
  onPageChange,
}: PaginationProps) {
  if (totalPages <= 1) return null;

  return (
    <div className="pagination">
      <button
        disabled={!hasPreviousPage}
        onClick={() => onPageChange(page - 1)}
        aria-label="Pagina anterior"
      >
        Anterior
      </button>
      <span className="pagination__info">
        Pagina {page} de {totalPages}
      </span>
      <button
        disabled={!hasNextPage}
        onClick={() => onPageChange(page + 1)}
        aria-label="Proxima pagina"
      >
        Proxima
      </button>
    </div>
  );
}
