import { Component, inject, signal } from '@angular/core';
import { AppNavbar } from '../../shared/app-navbar/app-navbar';
import {MatProgressSpinnerModule} from '@angular/material/progress-spinner';
import { ProductService } from '../../services/product.service';
import {MatCardModule} from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { ProductCard } from './components/product-card/product-card';
import { FiltersSidebar } from './components/filters-sidebar/filters-sidebar';
import { ProductFilters } from '../../interfaces/product-filters.interface';
import { ProductSummary } from '../../interfaces/product.interface';
import { MatDialog } from '@angular/material/dialog';
import { UserService } from '../../services/user.service';
import { ProductEditDialog } from './components/product-edit-dialog/product-edit-dialog';

@Component({
  imports: [AppNavbar, MatProgressSpinnerModule, MatCardModule, MatButtonModule, ProductCard, FiltersSidebar],
  selector: 'dashboard-page',
  templateUrl: './dashboard-page.html',
})
export class DashboardPage {
  
  loadingProducts = signal<boolean>(true);
  products = signal<ProductSummary[]>([]);
  productService = inject(ProductService);
  dialog = inject(MatDialog);
  isAdmin = inject(UserService).isAdmin;

  appliedFilters = signal<ProductFilters>({
    categoryIds: [],
    minPrice: null,
    maxPrice: null,
  });

  constructor(){
    this.loadProducts();
  }

  loadProducts() {
    this.loadingProducts.set(true);
    this.productService.getAllProducts(this.appliedFilters()).subscribe({
      next: (products) => {
        this.products.set(products);
        this.loadingProducts.set(false);
      },
      error: () => this.loadingProducts.set(false),
    });
  }

  onFiltersApplied(filters: ProductFilters) {
    this.appliedFilters.set(filters);
    this.loadProducts();
  }

  onCreate() {
    this.onEdit(null);
  }

  onEdit(product: ProductSummary | null) {
    this.dialog.open(ProductEditDialog, { data: product, width: '32rem' })
      .afterClosed()
      .subscribe((saved) => {
        if (saved) this.loadProducts();
      });
  }

  onDelete(id: number) {
    this.productService.deleteProduct(id).subscribe(() => {
      this.products.update((products) => products.filter((p) => p.id !== id));
    });
  }
}
