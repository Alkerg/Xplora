import { Routes } from '@angular/router';
import { LoginPage } from './pages/login-page/login-page';
import { RegisterPage } from './pages/register-page/register-page';
import { DashboardPage } from './pages/dashboard-page/dashboard-page';
import { ProductDetailPage } from './pages/product-detail-page/product-detail-page';
import { authGuard, guestGuard } from './guards/auth.guard';

export const routes: Routes = [
    {
        path: '',
        redirectTo: 'login',
        pathMatch: 'full'
    },
    {
        path: 'login',
        canActivate: [guestGuard],
        component: LoginPage
    },
    {
        path: 'register',
        component: RegisterPage
    },
    {
        path: 'dashboard',
        canActivate: [authGuard],
        children: [
            { path: '', component: DashboardPage },
            { path: ':slug', component: ProductDetailPage }
        ]
    },
    {
        path: '**',
        redirectTo: 'login'
    }
];
