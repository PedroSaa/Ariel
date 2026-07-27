import { Link } from 'react-router-dom';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import Button from '../../components/atoms/Button';
import Input from '../../components/atoms/Input';
import Label from '../../components/atoms/Label';
import { useCrearPortalOirs } from '../../hooks/usePortal';

const steps = [
  'Ingresar la solicitud ciudadana',
  'Derivar al área responsable',
  'Dar seguimiento desde el portal',
];

const schema = z.object({
  nombre: z.string().trim().min(1, 'El nombre es obligatorio.').max(200, 'Máximo 200 caracteres.'),
  email: z
    .string()
    .trim()
    .email('Ingresá un email válido.')
    .max(200, 'Máximo 200 caracteres.')
    .or(z.literal('')),
  telefono: z.string().trim().max(50, 'Máximo 50 caracteres.'),
  materia: z.string().trim().min(1, 'La materia es obligatoria.').max(200, 'Máximo 200 caracteres.'),
  descripcion: z.string().trim().max(2000, 'Máximo 2000 caracteres.'),
});

type FormValues = z.infer<typeof schema>;

const textareaClassName = [
  'block w-full rounded border px-3 py-2 text-sm text-text-base placeholder:text-text-base/45 transition-colors',
  'focus:outline-none focus:ring-2 focus:ring-primary-500 focus:border-primary-500',
  'border-border-base bg-surface hover:border-primary-300',
].join(' ');

export default function PortalOirsPage() {
  const mutation = useCrearPortalOirs();

  const {
    register,
    handleSubmit,
    reset,
    formState: { errors },
  } = useForm<FormValues>({
    resolver: zodResolver(schema),
    defaultValues: { nombre: '', email: '', telefono: '', materia: '', descripcion: '' },
  });

  const onSubmit = handleSubmit((values) => {
    mutation.mutate({
      nombre: values.nombre,
      materia: values.materia,
      email: values.email || undefined,
      telefono: values.telefono || undefined,
      descripcion: values.descripcion || undefined,
    });
  });

  const handleNuevaSolicitud = () => {
    reset();
    mutation.reset();
  };

  return (
    <section className="space-y-6">
      <div>
        <p className="text-sm font-semibold uppercase tracking-[0.2em] text-primary-700">OIRS</p>
        <h2 className="mt-2 text-2xl font-bold text-text-base">Ingreso de solicitud ciudadana</h2>
        <p className="mt-3 max-w-2xl text-text-base/65">
          Ingresá un reclamo, sugerencia o consulta sin iniciar sesión. Al enviar recibirás un código de
          seguimiento para consultar el avance más adelante.
        </p>
        <p className="mt-2 text-sm text-text-base/65">
          ¿Ya tenés un código?{' '}
          <Link to="/portal/oirs/seguimiento" className="font-medium text-primary-700 hover:underline">
            Consultá el estado de tu solicitud
          </Link>
          .
        </p>
      </div>

      <div className="grid gap-4 lg:grid-cols-[1.4fr_0.6fr]">
        {mutation.isSuccess && mutation.data ? (
          <div className="rounded-2xl border border-green-200 bg-green-50 p-6 shadow-sm">
            <p className="text-sm font-semibold uppercase tracking-[0.18em] text-green-700">Solicitud recibida</p>
            <h3 className="mt-2 text-xl font-semibold text-text-base">Guardá tu código de seguimiento</h3>
            <p className="mt-1 text-sm text-text-base/65">
              Vas a necesitarlo para consultar el estado de tu solicitud.
            </p>
            <p className="mt-4 rounded-xl border border-green-300 bg-surface px-4 py-3 text-center text-3xl font-bold tracking-widest text-text-base">
              {mutation.data.codigoSeguimiento}
            </p>
            <div className="mt-6 flex flex-wrap gap-3">
              <Button type="button" variant="primary" onClick={handleNuevaSolicitud}>
                Ingresar otra solicitud
              </Button>
              <Link
                to={`/portal/oirs/seguimiento?codigo=${encodeURIComponent(mutation.data.codigoSeguimiento)}`}
                className="inline-flex items-center rounded-md border border-border-base px-4 py-2 text-sm font-medium text-primary-700 hover:bg-primary-50"
              >
                Ver seguimiento
              </Link>
            </div>
          </div>
        ) : (
          <form
            onSubmit={onSubmit}
            noValidate
            className="space-y-4 rounded-2xl border border-border-base bg-surface p-5 shadow-sm"
          >
            {mutation.isError && (
              <div className="rounded-xl border border-red-200 bg-red-50 p-4 text-sm text-red-700">
                No se pudo ingresar la solicitud. Revisá los datos e intentá nuevamente.
              </div>
            )}

            <div>
              <Label htmlFor="oirs-nombre" required>
                Nombre
              </Label>
              <Input id="oirs-nombre" error={Boolean(errors.nombre)} {...register('nombre')} />
              {errors.nombre && <p className="mt-1 text-sm text-red-700">{errors.nombre.message}</p>}
            </div>

            <div className="grid gap-4 md:grid-cols-2">
              <div>
                <Label htmlFor="oirs-email">Email</Label>
                <Input id="oirs-email" type="email" error={Boolean(errors.email)} {...register('email')} />
                {errors.email && <p className="mt-1 text-sm text-red-700">{errors.email.message}</p>}
              </div>
              <div>
                <Label htmlFor="oirs-telefono">Teléfono</Label>
                <Input id="oirs-telefono" error={Boolean(errors.telefono)} {...register('telefono')} />
                {errors.telefono && <p className="mt-1 text-sm text-red-700">{errors.telefono.message}</p>}
              </div>
            </div>

            <div>
              <Label htmlFor="oirs-materia" required>
                Materia
              </Label>
              <Input id="oirs-materia" error={Boolean(errors.materia)} {...register('materia')} />
              {errors.materia && <p className="mt-1 text-sm text-red-700">{errors.materia.message}</p>}
            </div>

            <div>
              <Label htmlFor="oirs-descripcion">Descripción</Label>
              <textarea
                id="oirs-descripcion"
                rows={5}
                className={textareaClassName}
                {...register('descripcion')}
              />
              {errors.descripcion && <p className="mt-1 text-sm text-red-700">{errors.descripcion.message}</p>}
            </div>

            <div className="flex justify-end">
              <Button type="submit" variant="primary" loading={mutation.isPending} disabled={mutation.isPending}>
                Enviar solicitud
              </Button>
            </div>
          </form>
        )}

        <aside className="rounded-2xl border border-border-base bg-surface p-5 shadow-sm">
          <p className="text-sm font-semibold text-text-base">Flujo base</p>
          <ol className="mt-4 space-y-3 text-sm text-text-base/65">
            {steps.map((step, index) => (
              <li key={step} className="flex gap-3">
                <span className="flex h-6 w-6 items-center justify-center rounded-full bg-primary-100 text-xs font-semibold text-primary-700">
                  {index + 1}
                </span>
                <span>{step}</span>
              </li>
            ))}
          </ol>
        </aside>
      </div>
    </section>
  );
}
