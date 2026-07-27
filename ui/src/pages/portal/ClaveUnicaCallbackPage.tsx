import { useEffect, useState } from 'react';
import { useNavigate, useSearchParams } from 'react-router-dom';
import { useAuth } from '../../contexts/AuthContext';
import { getProfile } from '../../lib/api/auth';
import Spinner from '../../components/atoms/Spinner';

// ---------------------------------------------------------------------------
// Component
// ---------------------------------------------------------------------------

export default function ClaveUnicaCallbackPage() {
  const [searchParams] = useSearchParams();
  const navigate = useNavigate();
  const { requireMfa } = useAuth();
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const requiresMfa = searchParams.get('requiresMfa');
    const mfaToken = searchParams.get('mfaToken');
    const returnUrl = searchParams.get('returnUrl') || '/portal';

    if (requiresMfa === 'true' && mfaToken) {
      requireMfa(mfaToken);
      navigate('/login', { replace: true });
      return;
    }

    // Session is established via HttpOnly cookie — verify by calling /me
    getProfile()
      .then(() => {
        navigate(returnUrl, { replace: true });
      })
      .catch(() => {
        setError('Error de autenticación: no se pudo verificar la sesión.');
      });
  }, []); // eslint-disable-line react-hooks/exhaustive-deps

  if (error) {
    return (
      <div className="flex min-h-screen items-center justify-center bg-gray-50">
        <div className="max-w-sm rounded-lg border border-red-200 bg-white p-8 shadow-sm">
          <h1 className="text-lg font-bold text-red-700">Error de autenticación</h1>
          <p className="mt-2 text-sm text-gray-600">{error}</p>
          <a
            href="/portal/acceso"
            className="mt-4 inline-block rounded bg-blue-600 px-4 py-2 text-sm text-white hover:bg-blue-700"
          >
            Volver a intentar
          </a>
        </div>
      </div>
    );
  }

  return (
    <div className="flex min-h-screen items-center justify-center bg-gray-50">
      <Spinner size="lg" />
      <p className="ml-3 text-sm text-gray-500">Iniciando sesión...</p>
    </div>
  );
}
