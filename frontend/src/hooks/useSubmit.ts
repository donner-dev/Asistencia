import { useCallback, useRef, useState } from 'react';

type SubmitError = {
  message: string;
  errors?: Record<string, string | string[]>;
};

type SubmitResult = {
  ok?: boolean;
  error?: string;
};

export function useSubmit() {
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [error, setError] = useState<SubmitError | null>(null);
  const [success, setSuccess] = useState(false);
  const submittingRef = useRef(false);

  const run = useCallback(async (fn: () => Promise<SubmitResult | void>) => {
    if (submittingRef.current) return false;

    submittingRef.current = true;
    setIsSubmitting(true);
    setError(null);
    setSuccess(false);

    try {
      const result = await fn();
      if (result && result.ok === false) {
        setError({ message: result.error || 'No se pudo completar el envío.' });
        return false;
      }
      setSuccess(true);
      return true;
    } catch (cause) {
      const apiError = cause as { message?: string; errors?: Record<string, string | string[]> };
      setError({
        message: apiError?.message || 'Ocurrió un error al enviar el formulario.',
        errors: apiError?.errors,
      });
      return false;
    } finally {
      submittingRef.current = false;
      setIsSubmitting(false);
    }
  }, []);

  return { isSubmitting, error, success, run };
}
