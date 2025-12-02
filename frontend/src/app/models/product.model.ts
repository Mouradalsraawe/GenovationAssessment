export interface Product {
  id: string;
  name: string;
  description: string | null;
  price: number;
  createdAt: Date;
}

export interface CreateProductDto {
  name: string;
  description: string | null;
  price: number;
}

export interface UpdateProductDto {
  name: string;
  description: string | null;
  price: number;
}

