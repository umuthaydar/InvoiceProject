export interface UserListItem {
  readonly userId: string;
  readonly firstName: string;
  readonly lastName: string;
  readonly fullName: string;
  readonly userName: string;
  readonly email: string;
  readonly isActive: boolean;
  readonly roleId: string;
  readonly systemGenerated?: boolean;
}

export interface UpdateProfileRequest {
  userName: string;
  firstName: string;
  lastName: string;
  email: string;
}

export interface UserDetail {
  readonly userId: string;
  readonly userName: string;
  readonly firstName: string;
  readonly lastName: string;
  readonly fullName: string;
  readonly email: string;
  readonly isActive: boolean;
  readonly createdAt?: string;
}
