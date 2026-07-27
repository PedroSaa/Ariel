import { Link, useSearchParams } from 'react-router-dom';

const START_ENDPOINT = '/api/auth/claveunica';

export default function PortalAccesoPage() {
  const [searchParams] = useSearchParams();
  const requestedReturnUrl = searchParams.get('returnUrl') ?? '/portal';
  const returnUrl = requestedReturnUrl.startsWith('/') ? requestedReturnUrl : '/portal';
  const startHref = `${START_ENDPOINT}?returnUrl=${encodeURIComponent(returnUrl)}`;

  return (
    <section className="space-y-6">
      <div>
        <p className="text-sm font-semibold uppercase tracking-[0.2em] text-blue-700">Acceso</p>
        <h2 className="mt-2 text-2xl font-bold text-slate-900">Entrada pública con ClaveÚnica</h2>
        <p className="mt-3 max-w-2xl text-slate-600">
          Ingresá con tu ClaveÚnica para acceder a todos los trámites disponibles. La autenticación se realiza de forma
          segura a través del portal del Registro Civil.
        </p>
      </div>

      <div className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
        <p className="text-sm font-medium text-slate-900">¿Cómo funciona?</p>
        <p className="mt-2 text-sm text-slate-600">
          Al hacer clic en <strong>Ingresar con ClaveÚnica</strong> serás redirigido al portal del Registro Civil para
          autenticarte. Una vez verificada tu identidad, volverás automáticamente a{' '}
          <span className="font-medium text-slate-900">{returnUrl}</span>.
        </p>

        <div className="mt-4 flex flex-wrap gap-3">
          <a
            href={startHref}
            className="rounded-full bg-blue-600 px-4 py-2 text-sm font-medium text-white transition-colors hover:bg-blue-700"
          >
            Ingresar con ClaveÚnica
          </a>
          <Link
            to={returnUrl}
            className="rounded-full border border-slate-300 px-4 py-2 text-sm font-medium text-slate-700 transition-colors hover:bg-slate-100"
          >
            Volver al portal
          </Link>
        </div>
      </div>
    </section>
  );
}
