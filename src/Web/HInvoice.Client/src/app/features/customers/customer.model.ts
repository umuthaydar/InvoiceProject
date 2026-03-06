export interface Customer {
  readonly id: string;
  readonly taxNumber: string;
  readonly title: string;
  readonly address?: string;
  readonly email: string;
}

export interface CreateCustomerRequest {
  taxNumber: string;
  title: string;
  address?: string;
  email: string;
}

export interface UpdateCustomerRequest {
  taxNumber: string;
  title: string;
  address?: string;
  email: string;
}
