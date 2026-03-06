export interface RolePermission {
  readonly claimType: string;
  readonly claimValue: string;
}

export interface Role {
  readonly id: string;
  readonly name: string;
  readonly description?: string;
  readonly permissions: RolePermission[];
}

export interface CreateRoleRequest {
  name: string;
  description?: string;
}

export interface UpdateRoleRequest {
  name: string;
  description?: string;
}

export interface AssignPermissionsRequest {
  permissions: { claimType: string; claimValue: string }[];
}
