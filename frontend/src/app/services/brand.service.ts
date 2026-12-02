import { environment } from "../../environments/environment";
import { HttpClient } from "@angular/common/http";
import { inject, Injectable } from "@angular/core";
import { Brand } from "../interfaces/brand.interface";

@Injectable({
    providedIn: 'root'
})
export class BrandService{
    http = inject(HttpClient);
    apiBaseUrl = environment.apiBaseUrl;

    getAllBrands(){
        return this.http.get<Brand[]>(`${this.apiBaseUrl}/api/brands`)
    }

    getBrandById(id: number){
        return this.http.get<Brand>(`${this.apiBaseUrl}/api/brands/${id}`)
    }

    
}