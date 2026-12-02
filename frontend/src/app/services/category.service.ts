import { environment } from "../../environments/environment";
import { HttpClient } from "@angular/common/http";
import { inject, Injectable } from "@angular/core";
import { Category } from "../interfaces/category.interface";


@Injectable({
    providedIn: 'root'
})
export class CategoryService{
    http = inject(HttpClient);
    apiBaseUrl = environment.apiBaseUrl;

    getAllCategories(){
        return this.http.get<Category[]>(`${this.apiBaseUrl}/api/categories`)
    }

    getCategoryById(id: number){
        return this.http.get<Category>(`${this.apiBaseUrl}/api/categories/${id}`)
    }

    
}