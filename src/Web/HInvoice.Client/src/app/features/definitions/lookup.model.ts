export interface UnitType {
  readonly id: string;
  readonly code: string;
  readonly name: string;
}

export interface Currency {
  readonly id: string;
  readonly code: string;
  readonly name: string;
}

export interface CreateUnitTypeRequest {
  code: string;
  name: string;
}

export interface CreateCurrencyRequest {
  code: string;
  name: string;
}
