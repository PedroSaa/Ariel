import { useState, useEffect } from 'react';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import {
  getUsuarios,
  getUsuario,
  activarUsuario,
  desactivarUsuario,
  crearUsuario,
  actualizarUsuario,
  resetPassword,
  bloquearUsuario,
  type UsuarioAdminDto,
  type ActualizarUsuarioData,
} from '../../lib/api/admin/adminUsuariosApi';
import { getDepartamentosCatalogo } from '../../lib/api/catalogos';
import { getRoles } from '../../lib/api/admin/adminRolesApi';
import Spinner from '../../components/atoms/Spinner';
import Toggle from '../../components/atoms/Toggle';
import Tooltip from '../../components/atoms/Tooltip';
import Button from '../../components/atoms/Button';
import IconButton from '../../components/atoms/IconButton';
import FormField from '../../components/molecules/FormField';
import SearchableSelect from '../../components/molecules/SearchableSelect';
import ModalDialog from '../../components/organisms/ModalDialog';
import { useHasPermission } from '../../hooks/usePermissions';
import { PERMISSIONS } from '../../lib/generated/permissionCatalog';

type ModalMode = 'crear' | 'editar' | 'reset' | 'bloquear' | null;

const usuarioSchema = z.object({
  nombres: z.string().min(1, 'Los nombres son obligatorios').max(150, 'Máximo 150 caracteres'),
  apellidoPaterno: z.string().max(100, 'Máximo 100 caracteres').or(z.literal('')),
  apellidoMaterno: z.string().max(100, 'Máximo 100 caracteres').or(z.literal('')),
  telefono: z.string().max(30, 'Máximo 30 caracteres').or(z.literal('')),
  direccion: z.string().max(250, 'Máximo 250 caracteres').or(z.literal('')),
  email: z.string().email('Email inválido').or(z.literal('')),
  rut: z.string().max(30, 'Máximo 30 caracteres').or(z.literal('')),
  rol: z.string().min(1, 'El rol es obligatorio'),
  departamentoId: z.string().nullable().optional(),
  usucod: z.string().max(25, 'Máximo 25 caracteres').or(z.literal('')),
  password: z.string().min(8, 'La contraseña debe tener al menos 8 caracteres').or(z.literal('')),
});

type UsuarioFormData = z.infer<typeof usuarioSchema>;

function getErrorMessage(error: unknown, fallback: string): string {
  if (error && typeof error === 'object') {
    const err = error as { userMessage?: string; message?: string };
    return err.userMessage || err.message || fallback;
  }

  return fallback;
}

const emptyUserForm: UsuarioFormData = {
  nombres: '',
  apellidoPaterno: '',
  apellidoMaterno: '',
  telefono: '',
  direccion: '',
  email: '',
  rut: '',
  rol: '',
  departamentoId: null,
  usucod: '',
  password: '',
};

export default function AdminUsuariosPage() {
  const canCreateUsuario = useHasPermission(PERMISSIONS.ADMIN_USUARIOS_CREAR);
  const canEditUsuario = useHasPermission(PERMISSIONS.ADMIN_USUARIOS_EDITAR);
  const canActivateUsuario = useHasPermission(PERMISSIONS.ADMIN_USUARIOS_ACTIVAR);
  const canDeactivateUsuario = useHasPermission(PERMISSIONS.ADMIN_USUARIOS_DESACTIVAR);
  const canResetPassword = useHasPermission(PERMISSIONS.ADMIN_USUARIOS_RESET_PASSWORD);
  const canBloquearUsuario = useHasPermission(PERMISSIONS.ADMIN_USUARIOS_BLOQUEAR);

  const qc = useQueryClient();
  const [page, setPage] = useState(1);
  const [modal, setModal] = useState<ModalMode>(null);
  const [selected, setSelected] = useState<UsuarioAdminDto | null>(null);
  const [newPassword, setNewPassword] = useState('');
  const [searchTerm, setSearchTerm] = useState('');
  const [actionError, setActionError] = useState<string | null>(null);
  const [actionMessage, setActionMessage] = useState<string | null>(null);

  const [filters, setFilters] = useState<{ rol: string; departamentoId: string; activo: boolean | undefined }>({
    rol: '',
    departamentoId: '',
    activo: undefined,
  });

  const form = useForm<UsuarioFormData>({
    resolver: zodResolver(usuarioSchema),
    defaultValues: emptyUserForm,
  });

  const { data, isLoading, isError } = useQuery({
    queryKey: ['admin', 'usuarios', page, filters, searchTerm],
    queryFn: () => getUsuarios(page, 20, { ...filters, search: searchTerm.trim() || undefined }),
  });

  const { data: departamentos } = useQuery({
    queryKey: ['catalogos', 'departamentos'],
    queryFn: getDepartamentosCatalogo,
    staleTime: 30_000,
  });

  const { data: roles } = useQuery({
    queryKey: ['admin', 'roles-catalog'],
    queryFn: getRoles,
    staleTime: 30_000,
  });

  const editUserQuery = useQuery({
    queryKey: ['admin', 'usuarios', 'detail', selected?.id],
    queryFn: () => getUsuario(selected!.id),
    enabled: modal === 'editar' && selected !== null,
    staleTime: 0,
  });
  const isEditDetailLoading = modal === 'editar' && editUserQuery.isFetching && !editUserQuery.data;

  useEffect(() => {
    if (modal !== 'editar') return;
    if (!selected) return;

    form.reset({
      nombres: selected.nombres ?? '',
      apellidoPaterno: selected.apellidoPaterno ?? '',
      apellidoMaterno: selected.apellidoMaterno ?? '',
      telefono: selected.telefono ?? '',
      direccion: selected.direccion ?? '',
      email: selected.email,
      rut: selected.rut ?? '',
      rol: selected.rol,
      departamentoId: selected.departamentoId,
      password: '',
    });
  }, [modal, selected, form]);

  useEffect(() => {
    if (modal !== 'editar') return;
    if (!editUserQuery.data || !selected) return;
    if (editUserQuery.data.id !== selected.id) return;

    form.reset({
      nombres: editUserQuery.data.nombres ?? '',
      apellidoPaterno: editUserQuery.data.apellidoPaterno ?? '',
      apellidoMaterno: editUserQuery.data.apellidoMaterno ?? '',
      telefono: editUserQuery.data.telefono ?? '',
      direccion: editUserQuery.data.direccion ?? '',
      email: editUserQuery.data.email,
      rut: editUserQuery.data.rut ?? '',
      rol: editUserQuery.data.rol,
      departamentoId: editUserQuery.data.departamentoId,
      password: '',
    });
  }, [editUserQuery.data, modal, selected, form]);

  const visibleUsers = data?.items ?? [];

  const crearMut = useMutation({
    mutationFn: crearUsuario,
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['admin', 'usuarios'] });
      closeModal();
      setActionError(null);
      setActionMessage('Usuario creado correctamente.');
    },
    onError: (error) => setActionError(getErrorMessage(error, 'No se pudo crear el usuario.')),
  });

  const actualizarMut = useMutation({
    mutationFn: ({ id, body }: { id: string; body: ActualizarUsuarioData }) =>
      actualizarUsuario(id, body),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['admin', 'usuarios'] });
      closeModal();
      setActionError(null);
      setActionMessage('Usuario actualizado correctamente.');
    },
    onError: (error) => setActionError(getErrorMessage(error, 'No se pudo actualizar el usuario.')),
  });

  const activarMut = useMutation({
    mutationFn: activarUsuario,
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['admin', 'usuarios'] });
      setActionError(null);
      setActionMessage('Usuario activado correctamente.');
    },
    onError: (error) => setActionError(getErrorMessage(error, 'No se pudo activar el usuario.')),
  });

  const desactivarMut = useMutation({
    mutationFn: desactivarUsuario,
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['admin', 'usuarios'] });
      setActionError(null);
      setActionMessage('Usuario desactivado correctamente.');
    },
    onError: (error) => setActionError(getErrorMessage(error, 'No se pudo desactivar el usuario.')),
  });

  const bloquearMut = useMutation({
    mutationFn: bloquearUsuario,
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['admin', 'usuarios'] });
      closeModal();
      setActionError(null);
      setActionMessage('Usuario bloqueado correctamente.');
    },
    onError: (error) => setActionError(getErrorMessage(error, 'No se pudo bloquear el usuario.')),
  });

  const resetMut = useMutation({
    mutationFn: ({ id, password }: { id: string; password: string }) => resetPassword(id, { nuevaPassword: password }),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['admin', 'usuarios'] });
      closeModal();
      setActionError(null);
      setActionMessage('Contraseña restablecida correctamente.');
    },
    onError: (error) => setActionError(getErrorMessage(error, 'No se pudo restablecer la contraseña.')),
  });

  function closeModal() {
    setModal(null);
    setSelected(null);
    setNewPassword('');
    setActionError(null);
    setActionMessage(null);
    form.reset(emptyUserForm);
  }

  function openCrear() {
    form.reset(emptyUserForm);
    setSelected(null);
    setActionError(null);
    setActionMessage(null);
    setModal('crear');
  }

  function openEditar(user: UsuarioAdminDto) {
    setSelected(user);
    setActionError(null);
    setActionMessage(null);
    setModal('editar');
  }

  function openReset(user: UsuarioAdminDto) {
    setSelected(user);
    setNewPassword('');
    setActionError(null);
    setActionMessage(null);
    setModal('reset');
  }

  function openBloquear(user: UsuarioAdminDto) {
    setSelected(user);
    setActionError(null);
    setActionMessage(null);
    setModal('bloquear');
  }

  function onSubmit(values: UsuarioFormData) {
    setActionError(null);

    if (modal === 'crear') {
      if (!values.email) {
        form.setError('email', { message: 'El email es obligatorio.' });
        return;
      }
      if (!values.password) {
        form.setError('password', { message: 'La contraseña inicial es obligatoria.' });
        return;
      }

      crearMut.mutate({
        nombres: values.nombres,
        apellidoPaterno: values.apellidoPaterno?.trim() || '',
        apellidoMaterno: values.apellidoMaterno?.trim() || '',
        telefono: values.telefono?.trim() || null,
        direccion: values.direccion?.trim() || null,
        email: values.email,
        rut: values.rut?.trim() || null,
        rol: values.rol,
        departamentoId: values.departamentoId ?? null,
        password: values.password,
        usucod: values.usucod?.trim() || null,
      });
      return;
    }

    if (modal === 'editar' && selected) {
      actualizarMut.mutate({
        id: selected.id,
        body: {
          nombres: values.nombres,
          apellidoPaterno: values.apellidoPaterno?.trim() || '',
          apellidoMaterno: values.apellidoMaterno?.trim() || '',
          telefono: values.telefono?.trim() || null,
          direccion: values.direccion?.trim() || null,
          email: values.email,
          rut: values.rut?.trim() || null,
          rol: values.rol,
          departamentoId: values.departamentoId ?? null,
        },
      });
    }
  }

  async function saveUser() {
    if (modal === 'crear') {
      const valid = await form.trigger();
      if (!valid) return;
    }
    onSubmit(form.getValues());
  }

  const isSavingForm = crearMut.isPending || actualizarMut.isPending;

  return (
    <div>
      <div className="mb-4 flex items-center justify-between gap-3">
        <h2 className="text-lg font-semibold text-gray-800">Usuarios del Sistema</h2>
        {canCreateUsuario && <Button onClick={openCrear}>Crear usuario</Button>}
      </div>

      {!modal && (actionMessage || actionError) && (
        <div className={`mb-4 rounded border px-3 py-2 text-sm ${actionError ? 'border-red-200 bg-red-50 text-red-700' : 'border-green-200 bg-green-50 text-green-700'}`}>
          {actionError ?? actionMessage}
        </div>
      )}

      <div className="mb-4 flex flex-wrap items-end gap-3">
        <div>
          <label className="mb-0.5 block text-xs text-gray-500">Buscar</label>
          <input
            type="text"
            value={searchTerm}
            onChange={(e) => { setSearchTerm(e.target.value); setPage(1); }}
            placeholder="Nombre, email, RUT o código"
            className="rounded border border-gray-300 px-3 py-1.5 text-sm"
          />
        </div>
        <div>
          <label className="mb-0.5 block text-xs text-gray-500">Rol</label>
          {roles ? (
            <SearchableSelect
              options={roles}
              value={filters.rol}
              onChange={(v) => { setFilters((f) => ({ ...f, rol: v })); setPage(1); }}
              getOptionLabel={(r: { id: string; nombre: string }) => r.nombre}
              getOptionValue={(r: { id: string; nombre: string }) => r.nombre}
              placeholder="Todos los roles"
              allLabel="Todos los roles"
            />
          ) : (
            <Tooltip content="El catálogo de roles no está disponible. Intente más tarde.">
              <span className="inline-block cursor-help rounded border border-gray-300 px-3 py-1.5 text-sm italic text-gray-400">
                Roles no disponibles
              </span>
            </Tooltip>
          )}
        </div>
        <div>
          <label className="mb-0.5 block text-xs text-gray-500">Departamento</label>
          {departamentos ? (
            <SearchableSelect
              options={departamentos}
              value={filters.departamentoId}
              onChange={(v) => { setFilters((f) => ({ ...f, departamentoId: v })); setPage(1); }}
              getOptionLabel={(d: { id: string; nombre: string }) => d.nombre}
              getOptionValue={(d: { id: string; nombre: string }) => d.id}
              placeholder="Todos los departamentos"
              allLabel="Todos los departamentos"
            />
          ) : (
            <Tooltip content="El catálogo de departamentos no está disponible. Intente más tarde.">
              <span className="inline-block cursor-help rounded border border-gray-300 px-3 py-1.5 text-sm italic text-gray-400">
                Departamento no disponible
              </span>
            </Tooltip>
          )}
        </div>
        <div>
          <label className="mb-0.5 block text-xs text-gray-500">Estado</label>
          <Toggle
            label="Solo activos"
            checked={filters.activo === true}
            onChange={(e) => setFilters((f) => ({ ...f, activo: e.target.checked ? true : undefined }))}
          />
        </div>
      </div>

      {isLoading && (
        <div className="flex justify-center py-12"><Spinner size="lg" /></div>
      )}

      {isError && (
        <p className="text-sm text-red-600">No se pudieron cargar los usuarios.</p>
      )}

      {data && (
        <>
          <div className="overflow-x-auto rounded border border-gray-200">
            <table className="min-w-full text-sm">
              <thead className="bg-gray-50 text-xs uppercase text-gray-600">
                <tr>
                  <th className="px-4 py-2 text-left">Nombre</th>
                  <th className="px-4 py-2 text-left">Email</th>
                  <th className="px-4 py-2 text-left">Usucod</th>
                  <th className="px-4 py-2 text-left">RUT</th>
                  <th className="px-4 py-2 text-left">Rol</th>
                  <th className="px-4 py-2 text-left">Departamento</th>
                  <th className="px-4 py-2 text-left">Estado</th>
                  <th className="px-4 py-2 text-left">Acciones</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-gray-100">
                {visibleUsers.map((user) => (
                  <tr key={user.id} className="hover:bg-gray-50">
                    <td className="px-4 py-2 font-medium text-gray-800">{user.nombreCompleto}</td>
                    <td className="px-4 py-2 text-gray-600">{user.email}</td>
                    <td className="px-4 py-2 font-mono text-xs text-gray-600">{user.usucod ?? '—'}</td>
                    <td className="px-4 py-2 font-mono text-xs text-gray-600">{user.rut ?? '—'}</td>
                    <td className="px-4 py-2">{user.rol}</td>
                    <td className="px-4 py-2 text-gray-500">{user.departamentoNombre ?? '—'}</td>
                    <td className="px-4 py-2">
                      <span className={`inline-block rounded-full px-2 py-0.5 text-xs font-medium ${user.activo ? 'bg-green-100 text-green-700' : 'bg-gray-100 text-gray-500'}`}>
                        {user.activo ? 'Activo' : 'Inactivo'}
                      </span>
                    </td>
                    <td className="px-4 py-2">
                      <div className="flex flex-wrap gap-1">
                        {canEditUsuario && (
                          <IconButton
                            name="edit"
                            tooltip="Editar"
                            onClick={() => openEditar(user)}
                          />
                        )}
                        {(() => {
                          const protectedReason = user.esCuentaPropia
                            ? 'No puedes desactivar tu propia cuenta.'
                            : user.esUltimoAdminActivo
                              ? 'No puedes desactivar al último administrador activo.'
                              : undefined;

                          if (user.activo && canDeactivateUsuario) {
                            return (
                            <IconButton
                              name="x"
                              tooltip="Desactivar"
                              variant="secondary"
                              disabled={protectedReason != null}
                              disabledTooltip={protectedReason}
                              onClick={() => {
                                setActionError(null);
                                desactivarMut.mutate(user.id);
                              }}
                            />
                            );
                          }

                          if (!user.activo && canActivateUsuario) {
                            return (
                            <IconButton
                              name="check"
                              tooltip="Activar"
                              onClick={() => {
                                setActionError(null);
                                activarMut.mutate(user.id);
                              }}
                            />
                            );
                          }

                          return null;
                        })()}
                        {canBloquearUsuario && (
                          <IconButton
                            name="alert-circle"
                            tooltip="Bloquear"
                            variant="danger"
                            disabled={user.esCuentaPropia || user.esUltimoAdminActivo}
                            disabledTooltip={user.esCuentaPropia
                              ? 'No puedes bloquear tu propia cuenta.'
                              : user.esUltimoAdminActivo
                                ? 'No puedes bloquear al último administrador activo.'
                                : undefined}
                            onClick={() => openBloquear(user)}
                          />
                        )}
                        {canResetPassword && (
                          <IconButton
                            name="refresh-cw"
                            tooltip="Restablecer contraseña"
                            onClick={() => openReset(user)}
                          />
                        )}
                      </div>
                    </td>
                  </tr>
                ))}
                {visibleUsers.length === 0 && (
                  <tr>
                    <td colSpan={8} className="px-4 py-8 text-center text-sm text-gray-500">
                      No hay usuarios para los filtros o búsqueda aplicados.
                    </td>
                  </tr>
                )}
              </tbody>
            </table>
          </div>

          <div className="mt-4 flex items-center justify-between text-sm text-gray-500">
            <span>{data.total} usuarios totales</span>
            <div className="flex gap-2">
              <button
                disabled={data.page <= 1}
                onClick={() => setPage((current) => current - 1)}
                className="rounded border px-2 py-1 disabled:opacity-40"
              >
                Anterior
              </button>
              <span className="px-2 py-1">Página {data.page} de {data.totalPaginas}</span>
              <button
                disabled={data.page >= data.totalPaginas}
                onClick={() => setPage((current) => current + 1)}
                className="rounded border px-2 py-1 disabled:opacity-40"
              >
                Siguiente
              </button>
            </div>
          </div>
        </>
      )}

      <ModalDialog
        open={modal === 'crear' || modal === 'editar'}
        title={modal === 'crear' ? 'Crear usuario' : 'Editar usuario'}
        onClose={closeModal}
        size="md"
        footer={(
          <>
            <Button variant="secondary" onClick={closeModal}>Cancelar</Button>
            <Button type="button" onClick={saveUser} loading={isSavingForm || isEditDetailLoading}>Guardar</Button>
          </>
        )}
      >
        <form className="space-y-3">
          {actionError && (
            <div className="rounded border border-red-200 bg-red-50 px-3 py-2 text-sm text-red-700">
              {actionError}
            </div>
          )}

          <div className="grid grid-cols-1 gap-3 md:grid-cols-3">
            <FormField label="Nombres" required error={form.formState.errors.nombres?.message}>
              <input {...form.register('nombres')} className="w-full rounded border border-gray-300 px-3 py-2 text-sm" />
            </FormField>
            <FormField label="Apellido paterno" error={form.formState.errors.apellidoPaterno?.message}>
              <input {...form.register('apellidoPaterno')} className="w-full rounded border border-gray-300 px-3 py-2 text-sm" />
            </FormField>
            <FormField label="Apellido materno" error={form.formState.errors.apellidoMaterno?.message}>
              <input {...form.register('apellidoMaterno')} className="w-full rounded border border-gray-300 px-3 py-2 text-sm" />
            </FormField>
          </div>

          <div className="grid grid-cols-1 gap-3 md:grid-cols-2">
            <FormField label="Teléfono" error={form.formState.errors.telefono?.message}>
              <input {...form.register('telefono')} className="w-full rounded border border-gray-300 px-3 py-2 text-sm" placeholder="+56 9 1234 5678" />
            </FormField>
            <FormField label="Dirección" error={form.formState.errors.direccion?.message}>
              <input {...form.register('direccion')} className="w-full rounded border border-gray-300 px-3 py-2 text-sm" placeholder="Calle, número, comuna" />
            </FormField>
          </div>

          {modal === 'crear' && (
            <>
              <FormField label="Email" required error={form.formState.errors.email?.message}>
                <input {...form.register('email')} type="email" className="w-full rounded border border-gray-300 px-3 py-2 text-sm" />
              </FormField>
              <FormField label="RUT" error={form.formState.errors.rut?.message}>
                <input {...form.register('rut')} className="w-full rounded border border-gray-300 px-3 py-2 text-sm" placeholder="12.345.678-9" />
              </FormField>
              <FormField label="Usucod" error={form.formState.errors.usucod?.message}>
                <input {...form.register('usucod')} className="w-full rounded border border-gray-300 px-3 py-2 text-sm" placeholder="jperez" />
              </FormField>
              <FormField label="Contraseña inicial" required error={form.formState.errors.password?.message}>
                <input {...form.register('password')} type="password" className="w-full rounded border border-gray-300 px-3 py-2 text-sm" />
              </FormField>
            </>
          )}

          {modal === 'editar' && (
            <>
              {isEditDetailLoading && (
                <div className="rounded border border-blue-200 bg-blue-50 px-3 py-2 text-sm text-blue-700">
                  Cargando datos del usuario...
                </div>
              )}

              <FormField label="Email" error={form.formState.errors.email?.message}>
                <input {...form.register('email')} type="email" className="w-full rounded border border-gray-300 px-3 py-2 text-sm" />
              </FormField>
              <FormField label="RUT" error={form.formState.errors.rut?.message}>
                <input {...form.register('rut')} className="w-full rounded border border-gray-300 px-3 py-2 text-sm" placeholder="12.345.678-9" />
              </FormField>
              <div className="rounded border border-gray-200 bg-gray-50 px-3 py-2 text-sm text-gray-600">
                <span className="font-medium text-gray-700">Usucod:</span> {selected?.usucod ?? '—'}
              </div>
            </>
          )}

          <FormField label="Rol" required error={form.formState.errors.rol?.message}>
            {roles ? (
              <SearchableSelect
                options={roles}
                value={form.watch('rol')}
                onChange={(v) => form.setValue('rol', v, { shouldValidate: true })}
                getOptionLabel={(r: { id: string; nombre: string }) => r.nombre}
                getOptionValue={(r: { id: string; nombre: string }) => r.nombre}
                placeholder="— Seleccionar rol —"
              />
            ) : (
              <Tooltip content="El catálogo de roles no está disponible. Intente más tarde.">
                <span className="block cursor-help rounded border border-gray-300 px-3 py-2 text-sm italic text-gray-400">
                  Roles no disponibles
                </span>
              </Tooltip>
            )}
          </FormField>

          <FormField label="Departamento">
            {departamentos ? (
              <SearchableSelect
                options={departamentos}
                value={form.watch('departamentoId') ?? ''}
                onChange={(v) => form.setValue('departamentoId', v || null)}
                getOptionLabel={(d: { id: string; nombre: string }) => d.nombre}
                getOptionValue={(d: { id: string; nombre: string }) => d.id}
                placeholder="— Sin departamento —"
              />
            ) : (
              <Tooltip content="El catálogo de departamentos no está disponible. Intente más tarde.">
                <span className="block cursor-help rounded border border-gray-300 px-3 py-2 text-sm italic text-gray-400">
                  Departamento no disponible
                </span>
              </Tooltip>
            )}
          </FormField>
        </form>
      </ModalDialog>

      <ModalDialog
        open={modal === 'reset'}
        title="Restablecer contraseña"
        onClose={closeModal}
        footer={(
          <>
            <Button variant="secondary" onClick={closeModal}>Cancelar</Button>
            <Button
              loading={resetMut.isPending}
              onClick={() => {
                if (!selected) return;
                if (!newPassword || newPassword.length < 8) {
                  setActionError('La nueva contraseña debe tener al menos 8 caracteres.');
                  return;
                }
                setActionError(null);
                resetMut.mutate({ id: selected.id, password: newPassword });
              }}
            >
              Restablecer
            </Button>
          </>
        )}
      >
        <div className="space-y-3">
          {actionError && (
            <div className="rounded border border-red-200 bg-red-50 px-3 py-2 text-sm text-red-700">
              {actionError}
            </div>
          )}

          <p className="text-sm text-gray-600">Usuario: <strong>{selected?.nombreCompleto}</strong></p>
          <FormField label="Nueva contraseña">
            <input
              type="password"
              value={newPassword}
              onChange={(e) => setNewPassword(e.target.value)}
              className="w-full rounded border border-gray-300 px-3 py-2 text-sm"
            />
          </FormField>
        </div>
      </ModalDialog>

      <ModalDialog
        open={modal === 'bloquear'}
        title="Bloquear usuario"
        onClose={closeModal}
        footer={(
          <>
            <Button variant="secondary" onClick={closeModal}>Cancelar</Button>
            <Button
              variant="danger"
              loading={bloquearMut.isPending}
              onClick={() => {
                if (!selected) return;
                setActionError(null);
                bloquearMut.mutate(selected.id);
              }}
            >
              Bloquear usuario
            </Button>
          </>
        )}
      >
        <div className="space-y-2 text-sm text-gray-600">
          {actionError && (
            <div className="rounded border border-red-200 bg-red-50 px-3 py-2 text-sm text-red-700">
              {actionError}
            </div>
          )}

          <p>
            Estás por <strong>suspender temporalmente</strong> a <strong>{selected?.nombreCompleto}</strong>.
          </p>
          <ul className="list-disc pl-5 space-y-1">
            <li>El bloqueo dura <strong>30 minutos</strong> y se desactiva solo.</li>
            <li>No puede iniciar sesión durante ese período.</li>
            <li>Utilice <em>Desactivar</em> si desea revocar el acceso hasta que otro administrador lo reactive.</li>
          </ul>
        </div>
      </ModalDialog>
    </div>
  );
}
