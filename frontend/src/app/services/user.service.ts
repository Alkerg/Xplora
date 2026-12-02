import { environment } from "../../environments/environment";
import { HttpClient } from "@angular/common/http";
import { computed, inject, Injectable, signal } from "@angular/core";
import { tap } from "rxjs";
import { UserRequest, UserResponse } from "../interfaces/user.interface";

@Injectable({
    providedIn: 'root'
})
export class UserService{
    http = inject(HttpClient);
    apiBaseUrl = environment.apiBaseUrl;

    currentUser = signal<UserResponse | null>(null);
    isAuthenticated = computed(() => !!this.currentUser());
    isAdmin = computed(() => this.currentUser()?.role === 'Admin');

    login(credentials: UserRequest){
        return this.http.post<UserResponse>(`${this.apiBaseUrl}/api/auth/login`, credentials)
            .pipe(tap((user) => this.currentUser.set(user)));
    }

    me(){
        return this.http.get<UserResponse>(`${this.apiBaseUrl}/api/auth/me`)
            .pipe(tap((user) => this.currentUser.set(user)));
    }

    logout(){
        return this.http.post<void>(`${this.apiBaseUrl}/api/auth/logout`, {})
            .pipe(tap(() => this.currentUser.set(null)));
    }
}
