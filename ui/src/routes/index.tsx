import { lazy, Suspense } from 'react';
import { createBrowserRouter, Navigate } from 'react-router-dom';
import AppLayout from '../components/templates/AppLayout';
import PortalLayout from '../components/templates/PortalLayout';
import AdminLayout from '../components/templates/AdminLayout';
import { getFirstAllowedAdminRoute, hasAnyAdminPermission, hasPermission } from '../types/auth';
import ProtectedRoute from '../components/templates/ProtectedRoute';
import { useAuth } from '../contexts/AuthContext';
import { RRHH_ACCESS_ROLES } from '../lib/rrhh';
import { APP_NAV_ITEMS, PERMISSIONS } from '../lib/generated/permissionCatalog';
import Spinner from '../components/atoms/Spinner';
import { MarcajesForbiddenState } from '../pages/marcajes/MarcajesView';

const PortalHomePage = lazy(() => import('../pages/portal/PortalHomePage'));
const PortalTramitesPage = lazy(() => import('../pages/portal/PortalTramitesPage'));
const PortalOirsPage = lazy(() => import('../pages/portal/PortalOirsPage'));
const PortalOirsSeguimientoPage = lazy(() => import('../pages/portal/PortalOirsSeguimientoPage'));
const PortalAccesoPage = lazy(() => import('../pages/portal/PortalAccesoPage'));
const ClaveUnicaCallbackPage = lazy(() => import('../pages/portal/ClaveUnicaCallbackPage'));
const LoginPage = lazy(() => import('../pages/LoginPage'));
const InboxPage = lazy(() => import('../pages/InboxPage'));
const RegisterDocPage = lazy(() => import('../pages/RegisterDocPage'));
const SearchDocPage = lazy(() => import('../pages/SearchDocPage'));
const DocDetailPage = lazy(() => import('../pages/DocDetailPage'));
const ArchiversPage = lazy(() => import('../pages/ArchiversPage'));
const ReportsPage = lazy(() => import('../pages/ReportsPage'));
const ProveedoresPage = lazy(() => import('../pages/ProveedoresPage'));
const DocDigitalPage = lazy(() => import('../pages/DocDigitalPage'));
const EmailPage = lazy(() => import('../pages/EmailPage'));
const FacturasPage = lazy(() => import('../pages/FacturasPage'));
const OirsPage = lazy(() => import('../pages/OirsPage'));
const OirsOficinaPage = lazy(() => import('../pages/OirsOficinaPage'));
const OirsDetailPage = lazy(() => import('../pages/OirsDetailPage'));
const RrhhLayout = lazy(() => import('../pages/rrhh/RrhhLayout'));
const RrhhDashboardPage = lazy(() => import('../pages/rrhh/RrhhDashboardPage'));
const RrhhSectionPage = lazy(() => import('../pages/rrhh/RrhhSectionPage'));
const PermisosPage = lazy(() => import('../pages/rrhh/permisos/PermisosPage'));
const HorasExtrasPage = lazy(() => import('../pages/rrhh/horas-extras/HorasExtrasPage'));
const JornadasPage = lazy(() => import('../pages/rrhh/jornadas/JornadasPage'));
const AsignacionesPage = lazy(() => import('../pages/rrhh/jornadas/AsignacionesPage'));
const CumplimientoPage = lazy(() => import('../pages/rrhh/jornadas/CumplimientoPage'));
const FirmasPage = lazy(() => import('../pages/firmas/FirmasPage'));
const FirmaDetailPage = lazy(() => import('../pages/firmas/FirmaDetailPage'));
const MarcajesPage = lazy(() => import('../pages/marcajes/MarcajesPage'));
const MarcajesHoyPage = lazy(() => import('../pages/marcajes/MarcajesHoyPage'));
const MarcajesEquipoPage = lazy(() => import('../pages/marcajes/MarcajesEquipoPage'));

const ProfilePage = lazy(() => import('../pages/ProfilePage'));

const DespachoPage = lazy(() => import('../pages/DespachoPage'));
const ExpedientesPage = lazy(() => import('../pages/ExpedientesPage'));
const ExpedienteDetailPage = lazy(() => import('../pages/ExpedienteDetailPage'));

const AdminUsuariosPage = lazy(() => import('../pages/admin/AdminUsuariosPage'));
const AdminDepartamentosPage = lazy(() => import('../pages/admin/AdminDepartamentosPage'));
const AdminConfiguracionPage = lazy(() => import('../pages/admin/AdminConfiguracionPage'));
const AdminIntegracionesPage = lazy(() => import('../pages/admin/AdminIntegracionesPage'));
const AdminAuditoriaPage = lazy(() => import('../pages/admin/AdminAuditoriaPage'));
const AdminRespaldosPage = lazy(() => import('../pages/admin/AdminRespaldosPage'));
const AdminRolesPage = lazy(() => import('../pages/admin/AdminRolesPage'));
const AdminMantenedorCategoriasPage = lazy(() => import('../pages/admin/AdminMantenedorCategoriasPage'));
const AdminMantenedorClasificacionesPage = lazy(() => import('../pages/admin/AdminMantenedorClasificacionesPage'));
const AdminMantenedorFormasEnvioPage = lazy(() => import('../pages/admin/AdminMantenedorFormasEnvioPage'));
const AdminMantenedorTareasPage = lazy(() => import('../pages/admin/AdminMantenedorTareasPage'));
const AdminMantenedorFormatosDocumentoPage = lazy(() => import('../pages/admin/AdminMantenedorFormatosDocumentoPage'));
const AdminMantenedorPlantillasPage = lazy(() => import('../pages/admin/AdminMantenedorPlantillasPage'));
const AdminMantenedorPlantillasNumeracionPage = lazy(() => import('../pages/admin/AdminMantenedorPlantillasNumeracionPage'));
const AdminContadoresNumeracionPage = lazy(() => import('../pages/admin/AdminContadoresNumeracionPage'));
const AdminMantenedorCorrelativosPage = lazy(() => import('../pages/admin/AdminMantenedorCorrelativosPage'));
const AdminMantenedorTiposRemitentePage = lazy(() => import('../pages/admin/AdminMantenedorTiposRemitentePage'));
const AdminMantenedorRemitentesPage = lazy(() => import('../pages/admin/AdminMantenedorRemitentesPage'));

function AdminIndexRedirect() {
  const { state } = useAuth();

  if (!state.user) {
    return <Navigate to="/" replace />;
  }

  const permissions = state.user?.permissions;

  if (!hasAnyAdminPermission(permissions)) {
    return <Navigate to="/" replace />;
  }

  return <Navigate to={getFirstAllowedAdminRoute(permissions) ?? '/'} replace />;
}

const Loading = () => (
  <div className="flex h-full items-center justify-center">
    <Spinner size="lg" />
  </div>
);

const ADMIN_ACCESS_PERMISSIONS = [
  PERMISSIONS.ADMIN_USUARIOS_VER,
  PERMISSIONS.ADMIN_DEPARTAMENTOS_VER,
  PERMISSIONS.ADMIN_ROLES_VER,
  PERMISSIONS.ADMIN_CATALOGOS_VER,
  PERMISSIONS.ADMIN_CATALOGOS_EDITAR,
  PERMISSIONS.ADMIN_CONFIG_VER,
  PERMISSIONS.ADMIN_INTEGRACIONES_VER,
  PERMISSIONS.ADMIN_AUDITORIA_VER,
  PERMISSIONS.ADMIN_RESPALDOS_VER,
] as const;

function AppIndexRedirect() {
  const { state } = useAuth();
  const permissions = state.user?.permissions;
  const firstAllowedItem = APP_NAV_ITEMS.find((item) => hasPermission(permissions, item.requiredPermission));
  return <Navigate to={firstAllowedItem?.to ?? '/perfil'} replace />;
}

export const router = createBrowserRouter([
  {
    path: '/portal',
    element: <PortalLayout />,
    children: [
      {
        index: true,
        element: (
          <Suspense fallback={<Loading />}>
            <PortalHomePage />
          </Suspense>
        ),
      },
      {
        path: 'tramites',
        element: (
          <Suspense fallback={<Loading />}>
            <PortalTramitesPage />
          </Suspense>
        ),
      },
      {
        path: 'oirs',
        element: (
          <Suspense fallback={<Loading />}>
            <PortalOirsPage />
          </Suspense>
        ),
      },
      {
        path: 'oirs/seguimiento',
        element: (
          <Suspense fallback={<Loading />}>
            <PortalOirsSeguimientoPage />
          </Suspense>
        ),
      },
      {
        path: 'acceso',
        element: (
          <Suspense fallback={<Loading />}>
            <PortalAccesoPage />
          </Suspense>
        ),
      },
      {
        path: 'claveunica/callback',
        element: (
          <Suspense fallback={<Loading />}>
            <ClaveUnicaCallbackPage />
          </Suspense>
        ),
      },
      { path: '*', element: <Navigate to="/portal" replace /> },
    ],
  },
  {
    path: '/login',
    element: (
      <Suspense fallback={<Loading />}>
        <LoginPage />
      </Suspense>
    ),
  },
  {
    element: <ProtectedRoute />,
    children: [
      {
        element: <AppLayout />,
        children: [
          { index: true, element: <AppIndexRedirect /> },
          {
            path: 'inbox',
            element: <ProtectedRoute requiredPermissions={[PERMISSIONS.BANDEJA_VER]} />,
            children: [{
              index: true,
              element: (
                <Suspense fallback={<Loading />}>
                  <InboxPage />
                </Suspense>
              ),
            }],
          },
          {
            path: 'documentos',
            children: [
              {
                element: <ProtectedRoute requiredPermissions={[PERMISSIONS.DOCUMENTOS_VER]} />,
                children: [{
                  index: true,
                  element: (
                    <Suspense fallback={<Loading />}>
                      <SearchDocPage />
                    </Suspense>
                  ),
                }],
              },
              {
                path: 'nuevo',
                element: <ProtectedRoute requiredPermissions={[PERMISSIONS.DOCUMENTOS_CREAR]} />,
                children: [{
                  index: true,
                  element: (
                    <Suspense fallback={<Loading />}>
                      <RegisterDocPage />
                    </Suspense>
                  ),
                }],
              },
              {
                path: ':id',
                element: <ProtectedRoute requiredPermissions={[PERMISSIONS.DOCUMENTOS_VER]} />,
                children: [{
                  index: true,
                  element: (
                    <Suspense fallback={<Loading />}>
                      <DocDetailPage />
                    </Suspense>
                  ),
                }],
              },
            ],
          },
          {
            path: 'despacho',
            element: <ProtectedRoute requiredPermissions={[PERMISSIONS.DESPACHO_VER]} />,
            children: [{
              index: true,
              element: (
                <Suspense fallback={<Loading />}>
                  <DespachoPage />
                </Suspense>
              ),
            }],
          },
          {
            path: 'expedientes',
            element: <ProtectedRoute requiredPermissions={[PERMISSIONS.EXPEDIENTES_VER]} />,
            children: [
              {
                index: true,
                element: (
                  <Suspense fallback={<Loading />}>
                    <ExpedientesPage />
                  </Suspense>
                ),
              },
              {
                path: ':id',
                element: (
                  <Suspense fallback={<Loading />}>
                    <ExpedienteDetailPage />
                  </Suspense>
                ),
              },
            ],
          },
          {
            path: 'archivadores',
            element: <ProtectedRoute requiredPermissions={[PERMISSIONS.ARCHIVADORES_VER]} />,
            children: [{
              index: true,
              element: (
                <Suspense fallback={<Loading />}>
                  <ArchiversPage />
                </Suspense>
              ),
            }],
          },
          {
            path: 'reportes',
            element: <ProtectedRoute requiredPermissions={[PERMISSIONS.REPORTES_GENERAR]} />,
            children: [{
              index: true,
              element: (
                <Suspense fallback={<Loading />}>
                  <ReportsPage />
                </Suspense>
              ),
            }],
          },
          {
            path: 'perfil',
            element: (
              <Suspense fallback={<Loading />}>
                <ProfilePage />
              </Suspense>
            ),
          },
          {
            path: 'proveedores',
            element: <ProtectedRoute requiredPermissions={[PERMISSIONS.PROVEEDORES_VER]} />,
            children: [{
              index: true,
              element: (
                <Suspense fallback={<Loading />}>
                  <ProveedoresPage />
                </Suspense>
              ),
            }],
          },
          {
            path: 'docdigital',
            element: (
              <Suspense fallback={<Loading />}>
                <DocDigitalPage />
              </Suspense>
            ),
          },
          {
            path: 'email',
            element: (
              <Suspense fallback={<Loading />}>
                <EmailPage />
              </Suspense>
            ),
          },
          {
            path: 'facturas',
            element: <ProtectedRoute requiredPermissions={[PERMISSIONS.FACTURAS_VER]} />,
            children: [{
              index: true,
              element: (
                <Suspense fallback={<Loading />}>
                  <FacturasPage />
                </Suspense>
              ),
            }],
          },
          {
            path: 'oirs',
            element: <ProtectedRoute requiredPermissions={[PERMISSIONS.OIRS_VER]} />,
            children: [
              {
                index: true,
                element: (
                  <Suspense fallback={<Loading />}>
                    <OirsPage />
                  </Suspense>
                ),
              },
              {
                path: 'oficina',
                element: (
                  <Suspense fallback={<Loading />}>
                    <OirsOficinaPage />
                  </Suspense>
                ),
              },
              {
                path: ':id',
                element: (
                  <Suspense fallback={<Loading />}>
                    <OirsDetailPage />
                  </Suspense>
                ),
              },
            ],
          },
          {
            path: 'firmas',
            element: <ProtectedRoute requiredPermissions={[PERMISSIONS.FIRMAS_VER]} />,
            children: [
              {
                index: true,
                element: (
                  <Suspense fallback={<Loading />}>
                    <FirmasPage />
                  </Suspense>
                ),
              },
              {
                path: 'historial',
                element: (
                  <Suspense fallback={<Loading />}>
                    <FirmasPage />
                  </Suspense>
                ),
              },
              {
                path: ':id',
                element: (
                  <Suspense fallback={<Loading />}>
                    <FirmaDetailPage />
                  </Suspense>
                ),
              },
            ],
          },
          {
            path: 'marcajes',
            element: (
              <Suspense fallback={<Loading />}>
                <MarcajesPage />
              </Suspense>
            ),
          },
          {
            path: 'marcajes/hoy',
            element: (
              <Suspense fallback={<Loading />}>
                <MarcajesHoyPage />
              </Suspense>
            ),
          },
          {
            element: (
              <ProtectedRoute
                allowedRoles={['Administrador']}
                unauthorizedElement={<MarcajesForbiddenState />}
              />
            ),
            children: [
              {
                path: 'marcajes/equipo',
                element: (
                  <Suspense fallback={<Loading />}>
                    <MarcajesEquipoPage />
                  </Suspense>
                ),
              },
            ],
          },
          {
            element: <ProtectedRoute allowedRoles={RRHH_ACCESS_ROLES} />,
            children: [
              {
                path: 'rrhh',
                element: (
                  <Suspense fallback={<Loading />}>
                    <RrhhLayout />
                  </Suspense>
                ),
                children: [
                  {
                    index: true,
                    element: (
                      <Suspense fallback={<Loading />}>
                        <RrhhDashboardPage />
                      </Suspense>
                    ),
                  },
                  {
                    path: 'permisos',
                    element: (
                      <Suspense fallback={<Loading />}>
                        <PermisosPage />
                      </Suspense>
                    ),
                  },
                  {
                    path: 'ausencias',
                    element: (
                      <Suspense fallback={<Loading />}>
                        <RrhhSectionPage
                          title="Ausencias"
                          description="Espacio reservado para el flujo de ausencias y su consulta básica."
                          emptyMessage="Las ausencias aún no forman parte del MVP funcional de esta cadena."
                        />
                      </Suspense>
                    ),
                  },
                  {
                    path: 'horas-extras',
                    element: (
                      <Suspense fallback={<Loading />}>
                        <HorasExtrasPage />
                      </Suspense>
                    ),
                  },
                  {
                    path: 'licencias',
                    element: (
                      <Suspense fallback={<Loading />}>
                        <RrhhSectionPage
                          title="Licencias"
                          description="Acceso inicial al módulo de licencias sin reglas de negocio todavía."
                          emptyMessage="Las licencias se implementarán en la siguiente cadena RRHH."
                        />
                      </Suspense>
                    ),
                  },
                  {
                    path: 'liquidaciones',
                    element: (
                      <Suspense fallback={<Loading />}>
                        <RrhhSectionPage
                          title="Liquidaciones"
                          description="Frame vacío para la futura consulta y registro de liquidaciones."
                          emptyMessage="No hay integración de nómina ni automatizaciones en este slice."
                        />
                      </Suspense>
                    ),
                  },
                  {
                    path: 'jornadas',
                    element: (
                      <Suspense fallback={<Loading />}>
                        <JornadasPage />
                      </Suspense>
                    ),
                  },
                  {
                    path: 'jornadas/asignaciones',
                    element: (
                      <Suspense fallback={<Loading />}>
                        <AsignacionesPage />
                      </Suspense>
                    ),
                  },
                  {
                    path: 'jornadas/cumplimiento',
                    element: (
                      <Suspense fallback={<Loading />}>
                        <CumplimientoPage />
                      </Suspense>
                    ),
                  },
                ],
              },
            ],
          },
          {
            element: <ProtectedRoute requiredPermissions={ADMIN_ACCESS_PERMISSIONS} permissionMode="any" />,
            children: [
              {
                path: 'admin',
                element: <AdminLayout />,
                children: [
                  { index: true, element: <AdminIndexRedirect /> },
                  {
                    path: 'usuarios',
                    element: <ProtectedRoute requiredPermissions={[PERMISSIONS.ADMIN_USUARIOS_VER]} />,
                    children: [{
                      index: true,
                      element: (
                        <Suspense fallback={<Loading />}>
                          <AdminUsuariosPage />
                        </Suspense>
                      ),
                    }],
                  },
                  {
                    path: 'departamentos',
                    element: <ProtectedRoute requiredPermissions={[PERMISSIONS.ADMIN_DEPARTAMENTOS_VER]} />,
                    children: [{
                      index: true,
                      element: (
                        <Suspense fallback={<Loading />}>
                          <AdminDepartamentosPage />
                        </Suspense>
                      ),
                    }],
                  },
                  {
                    path: 'roles',
                    element: <ProtectedRoute requiredPermissions={[PERMISSIONS.ADMIN_ROLES_VER]} />,
                    children: [{
                      index: true,
                      element: (
                        <Suspense fallback={<Loading />}>
                          <AdminRolesPage />
                        </Suspense>
                      ),
                    }],
                  },
                  {
                    path: 'mantenedores',
                    element: <ProtectedRoute requiredPermissions={[PERMISSIONS.ADMIN_CATALOGOS_VER]} />,
                    children: [
                      {
                        index: true,
                        element: <Navigate to="categorias" replace />,
                      },
                      {
                        path: 'categorias',
                        element: (
                          <Suspense fallback={<Loading />}>
                            <AdminMantenedorCategoriasPage />
                          </Suspense>
                        ),
                      },
                      {
                        path: 'clasificaciones',
                        element: (
                          <Suspense fallback={<Loading />}>
                            <AdminMantenedorClasificacionesPage />
                          </Suspense>
                        ),
                      },
                      {
                        path: 'formas-envio',
                        element: (
                          <Suspense fallback={<Loading />}>
                            <AdminMantenedorFormasEnvioPage />
                          </Suspense>
                        ),
                      },
                      {
                        path: 'tareas',
                        element: (
                          <Suspense fallback={<Loading />}>
                            <AdminMantenedorTareasPage />
                          </Suspense>
                        ),
                      },
                      {
                        path: 'formatos-documento',
                        element: (
                          <Suspense fallback={<Loading />}>
                            <AdminMantenedorFormatosDocumentoPage />
                          </Suspense>
                        ),
                      },
                      {
                        path: 'plantillas',
                        element: (
                          <Suspense fallback={<Loading />}>
                            <AdminMantenedorPlantillasPage />
                          </Suspense>
                        ),
                      },
                      {
                        path: 'plantillas-numeracion',
                        element: (
                          <Suspense fallback={<Loading />}>
                            <AdminMantenedorPlantillasNumeracionPage />
                          </Suspense>
                        ),
                      },
                      {
                        path: 'contadores-numeracion',
                        element: (
                          <Suspense fallback={<Loading />}>
                            <AdminContadoresNumeracionPage />
                          </Suspense>
                        ),
                      },
                      {
                        path: 'correlativos',
                        element: (
                          <Suspense fallback={<Loading />}>
                            <AdminMantenedorCorrelativosPage />
                          </Suspense>
                        ),
                      },
                      {
                        path: 'tipos-remitente',
                        element: (
                          <Suspense fallback={<Loading />}>
                            <AdminMantenedorTiposRemitentePage />
                          </Suspense>
                        ),
                      },
                      {
                        path: 'remitentes',
                        element: (
                          <Suspense fallback={<Loading />}>
                            <AdminMantenedorRemitentesPage />
                          </Suspense>
                        ),
                      },
                    ],
                  },
                  {
                    path: 'configuracion',
                    element: <ProtectedRoute requiredPermissions={[PERMISSIONS.ADMIN_CONFIG_VER]} />,
                    children: [{
                      index: true,
                      element: (
                        <Suspense fallback={<Loading />}>
                          <AdminConfiguracionPage />
                        </Suspense>
                      ),
                    }],
                  },
                  {
                    path: 'integraciones',
                    element: <ProtectedRoute requiredPermissions={[PERMISSIONS.ADMIN_INTEGRACIONES_VER]} />,
                    children: [{
                      index: true,
                      element: (
                        <Suspense fallback={<Loading />}>
                          <AdminIntegracionesPage />
                        </Suspense>
                      ),
                    }],
                  },
                  {
                    path: 'auditoria',
                    element: <ProtectedRoute requiredPermissions={[PERMISSIONS.ADMIN_AUDITORIA_VER]} />,
                    children: [{
                      index: true,
                      element: (
                        <Suspense fallback={<Loading />}>
                          <AdminAuditoriaPage />
                        </Suspense>
                      ),
                    }],
                  },
                  {
                    path: 'respaldos',
                    element: <ProtectedRoute requiredPermissions={[PERMISSIONS.ADMIN_RESPALDOS_VER]} />,
                    children: [{
                      index: true,
                      element: (
                        <Suspense fallback={<Loading />}>
                          <AdminRespaldosPage />
                        </Suspense>
                      ),
                    }],
                  },
                ],
              },
            ],
          },
        ],
      },
    ],
  },
]);
