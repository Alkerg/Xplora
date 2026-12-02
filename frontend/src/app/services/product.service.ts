import { environment } from "../../environments/environment";
import { HttpClient, HttpParams } from "@angular/common/http";
import { ProductFilters } from "../interfaces/product-filters.interface";
import { inject, Injectable } from "@angular/core";
import { CreateProductRequest, ProductResponse, ProductSummary } from "../interfaces/product.interface";

@Injectable({
    providedIn: 'root'
})
export class ProductService{
    http = inject(HttpClient);
    apiBaseUrl = environment.apiBaseUrl;

    getAllProducts(filters?: ProductFilters){
        let params = new HttpParams();

        if (filters) {
            for (const id of filters.categoryIds) {
                params = params.append('categoryIds', id);
            }
            if (filters.minPrice !== null) params = params.set('minPrice', filters.minPrice);
            if (filters.maxPrice !== null) params = params.set('maxPrice', filters.maxPrice);
        }

        return this.http.get<ProductSummary[]>(`${this.apiBaseUrl}/api/products`, { params })
    }

    getProductById(id: number){
        return this.http.get<ProductResponse>(`${this.apiBaseUrl}/api/products/${id}`)
    }

    getProductBySlug(slug: string){
        return this.http.get<ProductSummary>(`${this.apiBaseUrl}/api/products/slug/${slug}`)
    }

    createProduct(product: CreateProductRequest){
        return this.http.post<ProductResponse>(`${this.apiBaseUrl}/api/products`, product)
    }

    updateProduct(id: number, product: CreateProductRequest){
        return this.http.put<void>(`${this.apiBaseUrl}/api/products/${id}`, product)
    }

    deleteProduct(id: number){
        return this.http.delete<void>(`${this.apiBaseUrl}/api/products/${id}`)
    }
}
