type FormMessageProps = {
  error?: { message?: string; errors?: Record<string, string | string[]> } | null;
  success?: string | boolean;
};

export function FormMessage({ error, success }: FormMessageProps) {
  if (error) {
    const fieldErrors = Object.entries(error.errors || {});
    return (
      <div role="alert" className="form-message form-message-error">
        <p>{error.message}</p>
        {fieldErrors.length > 0 && (
          <ul>
            {fieldErrors.map(([field, messages]) => (
              <li key={field}>
                {field}: {Array.isArray(messages) ? messages.join(', ') : messages}
              </li>
            ))}
          </ul>
        )}
      </div>
    );
  }

  if (success) {
    return (
      <p role="status" className="form-message form-message-success">
        {typeof success === 'string' ? success : 'Guardado correctamente.'}
      </p>
    );
  }

  return null;
}
