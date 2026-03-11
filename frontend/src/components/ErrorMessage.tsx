interface ErrorMessageProps {
  message: string | null;
  correlationId?: string | null;
  onDismiss?: () => void;
}

export function ErrorMessage({
  message,
  correlationId,
  onDismiss,
}: ErrorMessageProps) {
  if (!message) return null;

  return (
    <div className="error-message" role="alert">
      <div className="error-message__content">
        <strong>Erro:</strong> {message}
        {correlationId && (
          <small className="error-message__correlation">
            Correlation ID: {correlationId}
          </small>
        )}
      </div>
      {onDismiss && (
        <button
          className="error-message__dismiss"
          onClick={onDismiss}
          aria-label="Fechar erro"
        >
          x
        </button>
      )}
    </div>
  );
}
