export interface ProductSummary{
    id: number;
    name: string;
    slug: string;
    description: string;
    imageUrl: string | null;
    price: number;
    stock: number;
    categoryId: number;
    categoryName: string;
    brandId: number | null;
    brandName: string | null;
}

export interface CreateProductRequest{
    name: string;
    description: string;
    imageUrl: string | null;
    price: number;
    stock: number;
    categoryId: number;
    brandId: number | null;
}

export interface ProductResponse{
    id: number;
    name: string;
    description: string;
    slug: string;
    imageUrl: string;
    price: number;
    stock: number;
    categoryId: number;
    brandId: number | null;
    createdAt: string;
    updatedAt: string;
}