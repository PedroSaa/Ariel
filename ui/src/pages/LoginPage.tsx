import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../contexts/AuthContext';
import { login, loginMfa } from '../lib/api/auth';

export default function LoginPage() {
  const { login: authLogin, state: authState, requireMfa, cancelMfa } = useAuth();
  const navigate = useNavigate();
  const [identifier, setIdentifier] = useState('');
  const [password, setPassword] = useState('');
  const [mfaCode, setMfaCode] = useState('');
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    setLoading(true);
    try {
      const response = await login(identifier, password);

      if (response.authState === 'mfa_setup_required') {
        if (!response.user) {
          throw new Error('Respuesta de login inválida');
        }

        authLogin({
          ...response.user,
          authState: response.authState,
          setupToken: response.setupToken ?? response.user.setupToken,
          canLogout: response.canLogout ?? response.user.canLogout ?? true,
          permissions: response.user.permissions ?? [],
        });
        navigate('/perfil?mfaRequired=true');
        return;
      }

      if (response.requiresMfa && response.mfaToken) {
        requireMfa(response.mfaToken);
        return;
      }

      if (!response.user) {
        throw new Error('Respuesta de login inválida');
      }

      // Authenticate with user only — access_token is in the HttpOnly cookie
      authLogin({ ...response.user, permissions: response.user.permissions ?? [] });
      navigate('/inbox');
    } catch (err: unknown) {
      if (err && typeof err === 'object' && 'response' in err) {
        const axiosErr = err as { response?: { data?: { mensaje?: string } } };
        setError(axiosErr.response?.data?.mensaje ?? 'Identificador o contraseña incorrectos.');
      } else {
        setError('Identificador o contraseña incorrectos.');
      }
    } finally {
      setLoading(false);
    }
  };

  const handleMfaSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    setLoading(true);
    try {
      const response = await loginMfa(authState.mfaToken!, mfaCode);

      if (!response.user) {
        throw new Error('Respuesta de login MFA inválida');
      }

      // Authenticate with user only — access_token is in the HttpOnly cookie
      authLogin({ ...response.user, permissions: response.user.permissions ?? [] });
      navigate('/inbox');
    } catch (err: unknown) {
      if (err && typeof err === 'object' && 'response' in err) {
        const axiosErr = err as { response?: { data?: { mensaje?: string } } };
        setError(axiosErr.response?.data?.mensaje ?? 'Código inválido. Intentá de nuevo.');
      } else {
        setError('Código inválido. Intentá de nuevo.');
      }
    } finally {
      setLoading(false);
    }
  };

  const handleCancelMfa = () => {
    cancelMfa();
    setMfaCode('');
    setError('');
    setIdentifier('');
    setPassword('');
    navigate('/login', { replace: true });
  };

  // If MFA is required, show the code step
  if (authState.requiresMfa) {
    return (
      <div className="flex min-h-screen items-center justify-center bg-gray-50">
        <div className="w-full max-w-sm rounded-lg border border-gray-200 bg-white p-8 shadow-sm">
          <h1 className="mb-1 text-2xl font-bold text-gray-900">Verificación MFA</h1>
          <p className="mb-6 text-sm text-gray-500">
            Ingresá el código de 6 dígitos de tu aplicación autenticadora
          </p>

          <form onSubmit={handleMfaSubmit} className="space-y-4">
            <div>
              <label className="mb-1 block text-xs font-medium text-gray-700">Código</label>
              <input
                type="text"
                inputMode="numeric"
                maxLength={6}
                value={mfaCode}
                onChange={(e) => setMfaCode(e.target.value.replace(/\D/g, '').slice(0, 6))}
                placeholder="000000"
                required
                className="block w-full rounded border border-gray-300 px-3 py-2 text-sm text-center text-lg tracking-widest focus:outline-none focus:ring-2 focus:ring-blue-500"
              />
            </div>

            {error && <p className="text-sm text-red-600">{error}</p>}

            <button
              type="submit"
              disabled={loading || mfaCode.length !== 6}
              className="w-full rounded bg-blue-600 px-4 py-2 text-sm font-medium text-white hover:bg-blue-700 disabled:opacity-50"
            >
              {loading ? 'Verificando...' : 'Verificar'}
            </button>

            <button
              type="button"
              onClick={handleCancelMfa}
              className="w-full rounded border border-gray-300 bg-white px-4 py-2 text-sm font-medium text-gray-700 hover:bg-gray-50"
            >
              Cancelar
            </button>
          </form>
        </div>
      </div>
    );
  }

  return (
    <div className="flex min-h-screen items-center justify-center bg-gray-50">
      <div className="w-full max-w-sm rounded-lg border border-gray-200 bg-white p-8 shadow-sm">
        <h1 className="mb-1 text-2xl font-bold text-gray-900">DocFlow Infinity</h1>
        <p className="mb-6 text-sm text-gray-500">Ingresá tus credenciales para continuar</p>

        <form onSubmit={handleSubmit} className="space-y-4">
          <div>
            <label className="mb-1 block text-xs font-medium text-gray-700">Email o código de usuario</label>
            <input
              type="text"
              autoComplete="username"
              value={identifier}
              onChange={(e) => setIdentifier(e.target.value)}
              placeholder="correo@docflow.cl o jperez"
              required
              className="block w-full rounded border border-gray-300 px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
            />
          </div>
          <div>
            <label className="mb-1 block text-xs font-medium text-gray-700">Contraseña</label>
            <input
              type="password"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              placeholder="••••••••"
              required
              className="block w-full rounded border border-gray-300 px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
            />
          </div>

          {error && <p className="text-sm text-red-600">{error}</p>}

          <button
            type="submit"
            disabled={loading}
            className="w-full rounded bg-blue-600 px-4 py-2 text-sm font-medium text-white hover:bg-blue-700 disabled:opacity-50"
          >
            {loading ? 'Ingresando...' : 'Ingresar'}
          </button>
        </form>

        {import.meta.env.DEV && (
          <div className="mt-4 rounded bg-gray-50 p-3 text-xs text-gray-500">
            <p className="font-medium">Usuarios de prueba (solo desarrollo):</p>
            <p>jperez@docflow.cl o jperez / admin123 (Usuario)</p>
            <p>admin@docflow.cl o admin / admin123 (Admin)</p>
            <p>rrhh@docflow.cl o rrhh / admin123 (RRHH)</p>
            <p>jefatura@docflow.cl o jefatura / admin123 (Jefatura)</p>
          </div>
        )}
      </div>
    </div>
  );
}
