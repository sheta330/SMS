export type TenantRoleName = 'Admin' | 'Teacher' | 'Student' | 'Parent';

export const LinkingCodeRole = {
  Teacher: 1,
  Student: 2,
  Parent: 3,
} as const;

export type LinkingCodeRole = (typeof LinkingCodeRole)[keyof typeof LinkingCodeRole];

export interface User {
  id: string;
  email: string;
  fullName: string;
}

export interface TenantOption {
  tenantId: string;
  tenantName: string;
  role: string;
}

export interface AuthResponse {
  accessToken: string;
  refreshToken: string;
  userId: string;
  tenantId: string | null;
  role: string | null;
}

export interface TenantSelectionResponse {
  requiresTenantSelection: true;
  tenants: TenantOption[];
  selectionToken: string;
}

export type LoginResponse = AuthResponse | TenantSelectionResponse;

export interface SelectTenantRequest {
  selectionToken: string;
  tenantId: string;
}

export interface SwitchTenantRequest {
  tenantId: string;
}

export interface SelfRegisterRequest {
  email: string;
  password: string;
  fullName: string;
  phoneNumber?: string;
  role: LinkingCodeRole;
}

export interface InstitutionRegisterRequest {
  institutionName: string;
  slug: string;
  adminEmail: string;
  adminPassword: string;
  adminFullName: string;
}

export interface InstitutionUser {
  id: string;
  email: string;
  fullName: string;
}

export interface InstitutionTenant {
  id: string;
  name: string;
  slug: string;
  role: string;
}

export interface InstitutionRegisterResponse {
  accessToken: string;
  refreshToken: string;
  user: InstitutionUser;
  tenant: InstitutionTenant;
}

/**
 * Maps BE InstitutionRegisterResponseDto (PascalCase/snake_case JSON) -> FE view model (camelCase).
 * Never mutate API response; map at service boundary.
 */
export function mapInstitutionRegisterResponse(api: {
  accessToken: string;
  refreshToken: string;
  user: { id: string; email: string; fullName: string };
  tenant: { id: string; name: string; slug: string; role: string };
}): InstitutionRegisterResponse {
  return {
    accessToken: api.accessToken,
    refreshToken: api.refreshToken,
    user: {
      id: api.user.id,
      email: api.user.email,
      fullName: api.user.fullName,
    },
    tenant: {
      id: api.tenant.id,
      name: api.tenant.name,
      slug: api.tenant.slug,
      role: api.tenant.role,
    },
  };
}

/**
 * Maps FE view model (camelCase) -> BE InstitutionRegisterRequestDto payload.
 */
export function mapInstitutionRegisterRequest(form: InstitutionRegisterRequest): {
  InstitutionName: string;
  Slug: string;
  AdminEmail: string;
  AdminPassword: string;
  AdminFullName: string;
} {
  return {
    InstitutionName: form.institutionName,
    Slug: form.slug,
    AdminEmail: form.adminEmail,
    AdminPassword: form.adminPassword,
    AdminFullName: form.adminFullName,
  };
}

export function isTenantSelectionResponse(value: LoginResponse): value is TenantSelectionResponse {
  return (value as TenantSelectionResponse).requiresTenantSelection === true;
}