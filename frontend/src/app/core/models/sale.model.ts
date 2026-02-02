export interface Sale {
  id: string;
  customerId: string;
  userId: string;
  saleDate: string;
  totalAmount: number;
  status: string;
  notes?: string;
  discountAmount?: number;
  taxAmount?: number;
  paymentMethod: string;
  customer?: {
    id: string;
    name: string;
  };
  user?: {
    id: string;
    fullName: string;
  };
  saleItems: SaleItem[];
}

export interface SaleItem {
  id: string;
  productId: string;
  quantity: number;
  unitPrice: number;
  totalPrice: number;
  discountAmount?: number;
  product?: {
    id: string;
    name: string;
  };
}

export interface CreateSaleDto {
  customerId: string;
  userId: string;
  notes?: string;
  discountAmount?: number;
  taxAmount?: number;
  paymentMethod: string;
  saleItems: CreateSaleItemDto[];
}

export interface CreateSaleItemDto {
  productId: string;
  quantity: number;
  discountAmount?: number;
}
