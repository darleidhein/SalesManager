export interface Product {
  id: string;
  name: string;
  description: string;
  price: number;
  stockQuantity: number;
  category?: string;
  brand?: string;
  sku?: string;
  minStockLevel?: number;
  isActive: boolean;
  createdAt: string;
}

export interface CreateProductDto {
  name: string;
  description: string;
  price: number;
  stockQuantity: number;
  category?: string;
  brand?: string;
  sku?: string;
  minStockLevel?: number;
}

export interface UpdateProductDto {
  name: string;
  description: string;
  price: number;
  stockQuantity: number;
  category?: string;
  brand?: string;
  sku?: string;
  isActive: boolean;
  minStockLevel?: number;
}
