export interface InvoiceLine {
  readonly id: string;
  readonly itemName: string;
  readonly description: string;
  readonly quantity: number;
  readonly unitPrice: number;
  readonly total: number;
  readonly unitTypeId: string;
  readonly unitTypeName: string;
  readonly currencyId: string;
  readonly currencyCode: string;
}

export interface Invoice {
  readonly id: string;
  readonly invoiceNumber: string;
  readonly invoiceDate: string;
  readonly customerId: string;
  readonly customerTitle?: string;
  readonly totalAmount: number;
  readonly currencyCode: string;
  readonly lines: InvoiceLine[];
}


export interface InvoiceDetail {
  readonly id: string;
  readonly invoiceNumber: string;
  readonly invoiceDate: string;
  readonly totalAmount: number;
  readonly customerId: string;
  readonly customerTitle: string;
  readonly customerTax?: string;
  readonly customerAddress: string;
  readonly createdByName: string;
  readonly createdAt: string;
  readonly invoiceLines: InvoiceLine[];
}

export interface CreateInvoiceLineRequest {
  itemName: string;
  description: string;
  quantity: number;
  unitPrice: number;
}

export interface CreateInvoiceRequest {
  invoiceNumber: string;
  invoiceDate: string;
  customerId: string;
  invoiceLines: Omit<InvoiceLine, 'id' | 'total'>[];
}

export interface UpdateInvoiceRequest {
  invoiceNumber: string;
  invoiceDate: string;
  customerId: string;
}
