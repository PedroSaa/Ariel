import { useEffect, useMemo, useState } from 'react';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { useMutation, useQuery } from '@tanstack/react-query';
import { useNavigate } from 'react-router-dom';
import axios from 'axios';
import { z } from 'zod';
import Button from '../components/atoms/Button';
import Input from '../components/atoms/Input';
import Select from '../components/atoms/Select';
import Stepper from '../components/organisms/Stepper';
import FormTemplate from '../components/templates/FormTemplate';
import { getDepartamentosCatalogo, getUsuariosCatalogo } from '../lib/api/catalogos';
import { createDocumento } from '../lib/api/documentos';
import type { FlowType } from '../types/documento';
import type { TipoFormato } from '../types/bandeja';

const flowOptions = [
  { value: 'LLEGAN', label: 'Llegan', description: 'Documentos externos recibidos por la institución.' },
  { value: 'CIRCULAN', label: 'Circulan', description: 'Documentos internos que se derivan entre usuarios.' },
  { value: 'SALEN', label: 'Salen', description: 'Documentos emitidos hacia destinatarios externos.' },
] as const;

const formatosPorFlujo: Record<FlowType, TipoFormato[]> = {
  LLEGAN: ['REC', 'PAR'],
  CIRCULAN: ['MEM', 'DES', 'CIR', 'INF'],
  SALEN: ['OFI', 'RES', 'ORD', 'CAR'],
};

const stepsPorFlujo: Record<FlowType, { label: string; description?: string }[]> = {
  LLEGAN: [
    { label: 'Tipo', description: 'Flujo y formato' },
    { label: 'Datos', description: 'Campos del documento' },
    { label: 'Adjuntos', description: 'Archivos y referencias' },
  ],
  CIRCULAN: [
    { label: 'Tipo', description: 'Flujo y formato' },
    { label: 'Datos', description: 'Campos del documento' },
  ],
  SALEN: [
    { label: 'Tipo', description: 'Flujo y formato' },
    { label: 'Datos', description: 'Campos del documento' },
  ],
};

const schema = z.object({
  flowType: z.enum(['LLEGAN', 'CIRCULAN', 'SALEN']),
  formato: z.enum(['REC', 'PAR', 'MEM', 'DES', 'CIR', 'INF', 'OFI', 'RES', 'ORD', 'CAR']),
  fechaDocumento: z.string().min(1, 'La fecha del documento es obligatoria'),
  remitente: z.string().trim().min(1, 'El remitente es obligatorio').max(200, 'Máximo 200 caracteres'),
  materia: z.string().trim().min(1, 'La materia es obligatoria').max(500, 'Máximo 500 caracteres'),
  destinatarioId: z.string().optional(),
  departamentoDestinoId: z.string().optional(),
}).superRefine((data, ctx) => {
  const formatosPermitidos = formatosPorFlujo[data.flowType];
  if (!formatosPermitidos.includes(data.formato)) {
    ctx.addIssue({
      code: z.ZodIssueCode.custom,
      path: ['formato'],
      message: 'El formato no corresponde al flujo seleccionado.',
    });
  }
  if (data.flowType === 'CIRCULAN' && !data.destinatarioId) {
    ctx.addIssue({
      code: z.ZodIssueCode.custom,
      path: ['destinatarioId'],
      message: 'Debés seleccionar un destinatario interno para documentos CIRCULAN.',
    });
  }
});

type RegisterDocFormData = z.infer<typeof schema>;

function today() {
  return new Date().toISOString().slice(0, 10);
}

function fieldError(message?: string) {
  return message ? <p className="mt-1 text-xs text-red-600">{message}</p> : null;
}

function extractErrorMessage(error: unknown) {
  if (axios.isAxiosError(error)) {
    const data = error.response?.data as { mensaje?: string; message?: string; title?: string } | undefined;
    return data?.mensaje || data?.message || data?.title || 'No se pudo registrar el documento.';
  }
  if (error instanceof Error) return error.message;
  return 'No se pudo registrar el documento.';
}

export default function RegisterDocPage() {
  const navigate = useNavigate();
  const [step, setStep] = useState(0);
  const [submitError, setSubmitError] = useState<string | null>(null);

  const form = useForm<RegisterDocFormData>({
    resolver: zodResolver(schema),
    defaultValues: {
      flowType: 'LLEGAN',
      formato: 'REC',
      fechaDocumento: today(),
      remitente: '',
      materia: '',
      destinatarioId: '',
      departamentoDestinoId: '',
    },
  });

  const flowType = form.watch('flowType');
  const steps = stepsPorFlujo[flowType];
  const isLastStep = step === steps.length - 1;

  useEffect(() => {
    setStep(0);
  }, [flowType]);

  const formatosDisponibles = useMemo(
    () => formatosPorFlujo[flowType].map((value) => ({ value, label: value })),
    [flowType],
  );

  useEffect(() => {
    const currentFormato = form.getValues('formato');
    if (!formatosPorFlujo[flowType].includes(currentFormato)) {
      form.setValue('formato', formatosPorFlujo[flowType][0], { shouldValidate: true });
    }
    if (flowType !== 'CIRCULAN') {
      form.setValue('destinatarioId', '');
      form.clearErrors('destinatarioId');
    }
  }, [flowType, form]);

  const usuariosQuery = useQuery({
    queryKey: ['catalogos', 'usuarios'],
    queryFn: getUsuariosCatalogo,
  });

  const departamentosQuery = useQuery({
    queryKey: ['catalogos', 'departamentos'],
    queryFn: getDepartamentosCatalogo,
  });

  const mutation = useMutation({
    mutationFn: createDocumento,
    onSuccess: () => navigate('/inbox'),
    onError: (error) => setSubmitError(extractErrorMessage(error)),
  });

  const nextStep = async () => {
    const fields = step === 0
      ? ['flowType']
      : ['formato', 'fechaDocumento', 'remitente', 'materia', 'destinatarioId', 'departamentoDestinoId'];

    const valid = await form.trigger(fields as any);
    if (valid) setStep((s) => Math.min(s + 1, steps.length - 1));
  };

  const prevStep = () => setStep((s) => Math.max(s - 1, 0));

  const onSubmit = form.handleSubmit(async (values) => {
    setSubmitError(null);
    await mutation.mutateAsync({
      flowType: values.flowType,
      formato: values.formato,
      fechaDocumento: values.fechaDocumento,
      remitente: values.remitente.trim(),
      materia: values.materia.trim(),
      destinatarioId: values.destinatarioId || undefined,
      departamentoDestinoId: values.departamentoDestinoId || undefined,
    });
  });

  return (
    <FormTemplate
      title="Registro de Documentos"
      description="Seguí los pasos para registrar un nuevo documento."
      header={<div className="text-right text-xs text-text-base/55">Flujo: {flowType}</div>}
      sidebar={<Stepper steps={steps} currentStep={step} className="rounded-lg border border-border-base bg-surface p-4" />}
    >

      {/* Step 1: Tipo */}
      {step === 0 && (
        <section className="rounded-lg border border-border-base bg-surface-secondary p-5">
          <h3 className="text-sm font-semibold uppercase tracking-wide text-text-base/55">Seleccioná el flujo</h3>
          <div className="mt-4 grid gap-3 md:grid-cols-3">
            {flowOptions.map((option) => {
              const selected = flowType === option.value;
              return (
                <button
                  key={option.value}
                  type="button"
                  onClick={() => {
                    form.setValue('flowType', option.value, { shouldValidate: true, shouldDirty: true });
                    setSubmitError(null);
                  }}
                  className={[
                    'rounded-lg border p-4 text-left transition-colors',
                    selected
                      ? 'border-primary-600 bg-primary-50 ring-1 ring-primary-200'
                      : 'border-border-base bg-surface hover:border-primary-300',
                  ].join(' ')}
                >
                  <div className="flex items-center justify-between gap-3">
                    <span className="text-sm font-semibold text-text-base">{option.label}</span>
                    <span
                      className={[
                        'inline-flex h-4 w-4 rounded-full border',
                        selected ? 'border-primary-600 bg-primary-600' : 'border-border-base bg-surface',
                      ].join(' ')}
                    />
                  </div>
                  <p className="mt-2 text-sm text-text-base/65">{option.description}</p>
                  <p className="mt-3 text-xs font-medium text-text-base/55">
                    Formatos: {formatosPorFlujo[option.value].join(', ')}
                  </p>
                </button>
              );
            })}
          </div>
        </section>
      )}

      {/* Step 2: Datos */}
      {step === 1 && (
        <div className="rounded-lg border border-border-base bg-surface-secondary p-5">
          <h3 className="text-sm font-semibold uppercase tracking-wide text-text-base/55">Completá los datos</h3>
          <div className="mt-6 grid gap-5 md:grid-cols-2">
            <div>
              <label className="block text-sm font-medium text-text-base/70">Formato</label>
              <Select
                {...form.register('formato')}
                options={formatosDisponibles}
                error={!!form.formState.errors.formato}
                className="mt-1"
              />
              {fieldError(form.formState.errors.formato?.message)}
            </div>
            <div>
              <label className="block text-sm font-medium text-text-base/70">Fecha del documento</label>
              <Input
                type="date"
                {...form.register('fechaDocumento')}
                error={!!form.formState.errors.fechaDocumento}
                className="mt-1"
              />
              {fieldError(form.formState.errors.fechaDocumento?.message)}
            </div>
            <div className="md:col-span-2">
              <label className="block text-sm font-medium text-text-base/70">Remitente</label>
              <Input
                placeholder={flowType === 'SALEN' ? 'Ej: Secretaría Regional Ministerial' : 'Ej: Oficina de Partes'}
                {...form.register('remitente')}
                error={!!form.formState.errors.remitente}
                className="mt-1"
              />
              {fieldError(form.formState.errors.remitente?.message)}
            </div>
            <div className="md:col-span-2">
              <label className="block text-sm font-medium text-text-base/70">Materia</label>
              <textarea
                rows={4}
                {...form.register('materia')}
                className={[
                  'mt-1 block w-full rounded border px-3 py-2 text-sm text-text-base transition-colors',
                  'focus:border-primary-500 focus:outline-none focus:ring-2 focus:ring-primary-500',
                  form.formState.errors.materia ? 'border-red-400 bg-red-50' : 'border-border-base bg-surface hover:border-primary-300',
                ].join(' ')}
                placeholder="Describí el asunto principal del documento"
              />
              {fieldError(form.formState.errors.materia?.message)}
            </div>
            <div>
              <label className="block text-sm font-medium text-text-base/70">
                Departamento destino <span className="text-text-base/45">(opcional)</span>
              </label>
              <Select
                {...form.register('departamentoDestinoId')}
                options={(departamentosQuery.data ?? []).map((d) => ({
                  value: d.id,
                  label: `${d.nombre} (${d.codigo})`,
                }))}
                placeholder={departamentosQuery.isLoading ? 'Cargando...' : 'Seleccionar departamento'}
                disabled={departamentosQuery.isLoading || departamentosQuery.isError}
                className="mt-1"
              />
              {departamentosQuery.isError && (
                <p className="mt-1 text-xs text-amber-700">No se pudieron cargar los departamentos.</p>
              )}
            </div>
            <div>
              <label className="block text-sm font-medium text-text-base/70">
                Destinatario interno{flowType === 'CIRCULAN' ? ' *' : ' (opcional)'}
              </label>
              <Select
                {...form.register('destinatarioId')}
                options={(usuariosQuery.data ?? []).map((u) => ({
                  value: u.id,
                  label: `${u.nombreCompleto} — ${u.rol}`,
                }))}
                placeholder={usuariosQuery.isLoading ? 'Cargando...' : 'Seleccionar destinatario'}
                disabled={usuariosQuery.isLoading || usuariosQuery.isError}
                error={!!form.formState.errors.destinatarioId}
                className="mt-1"
              />
              {fieldError(form.formState.errors.destinatarioId?.message)}
              {usuariosQuery.isError && (
                <p className="mt-1 text-xs text-amber-700">No se pudieron cargar los usuarios.</p>
              )}
            </div>
          </div>
        </div>
      )}

      {/* Step 3: Adjuntos (solo LLEGAN) */}
      {step === 2 && (
        <div className="rounded-lg border border-border-base bg-surface-secondary p-5">
          <h3 className="text-sm font-semibold uppercase tracking-wide text-text-base/55">Adjuntos y referencias</h3>
          <p className="mt-2 text-sm text-text-base/55">
            La funcionalidad de carga de archivos estará disponible próximamente.
          </p>
        </div>
      )}

      {submitError && (
        <div className="rounded border border-red-300 bg-red-50 px-4 py-3 text-sm text-red-700">
          {submitError}
        </div>
      )}

      <div className="flex items-center justify-between gap-3 rounded-lg border border-border-base bg-surface-secondary p-4">
        <Button type="button" variant="ghost" onClick={() => navigate('/inbox')}>
          Cancelar
        </Button>
        <div className="flex gap-3">
          {step > 0 && (
            <Button type="button" variant="secondary" onClick={prevStep}>
              Anterior
            </Button>
          )}
          {isLastStep ? (
            <Button onClick={onSubmit} loading={mutation.isPending}>
              Registrar documento
            </Button>
          ) : (
            <Button type="button" onClick={nextStep}>
              Siguiente
            </Button>
          )}
        </div>
      </div>
    </FormTemplate>
  );
}
