import { CurrencyPipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatChipsModule } from '@angular/material/chips';
import { MatDividerModule } from '@angular/material/divider';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { ProductSummary } from '../../interfaces/product.interface';
import { ProductService } from '../../services/product.service';
import { AppNavbar } from '../../shared/app-navbar/app-navbar';

@Component({
  imports: [AppNavbar, CurrencyPipe, MatButtonModule, MatCardModule, MatChipsModule, MatDividerModule, MatProgressSpinnerModule, RouterLink],
  selector: 'product-detail-page',
  templateUrl: './product-detail-page.html',
})
export class ProductDetailPage {
  productService = inject(ProductService);
  route = inject(ActivatedRoute);

  product = signal<ProductSummary | null>(null);
  loading = signal<boolean>(true);
  error = signal<boolean>(false);

  constructor() {
    const slug = this.route.snapshot.paramMap.get('slug') ?? '';

    this.productService.getProductBySlug(slug).subscribe({
      next: (product) => {
        this.product.set(product);
        this.loading.set(false);
      },
      error: () => {
        this.error.set(true);
        this.loading.set(false);
      },
    });
  }
}
