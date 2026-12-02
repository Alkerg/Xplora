import { Component, computed, inject, output, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { FormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatDividerModule } from '@angular/material/divider';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { ProductFilters } from '../../../../interfaces/product-filters.interface';
import { CategoryService } from '../../../../services/category.service';

@Component({
  imports: [FormsModule, MatButtonModule, MatCardModule, MatCheckboxModule, MatDividerModule, MatFormFieldModule, MatInputModule],
  selector: 'filters-sidebar',
  templateUrl: './filters-sidebar.html',
  host: { class: 'block' },
})
export class FiltersSidebar {
  categoryService = inject(CategoryService);
  categories = toSignal(this.categoryService.getAllCategories(), { initialValue: [] });

  filtersApplied = output<ProductFilters>();

  selectedCategoryIds = signal<number[]>([]);
  minPrice = signal<number|null>(null);
  maxPrice = signal<number|null>(null);

  invalidPriceRange = computed(() => {
    const min = this.minPrice();
    const max = this.maxPrice();

    if ((min !== null && min < 0) || (max !== null && max < 0)) return true;
    return min !== null && max !== null && min > max;
  });

  toggleCategory(id: number, checked: boolean) {
    this.selectedCategoryIds.update((ids) =>
      checked ? [...ids, id]: ids.filter((item) => item !== id),
    );
  }

  applyFilters() {
    if (this.invalidPriceRange()) return;

    this.filtersApplied.emit({
      categoryIds: this.selectedCategoryIds(),
      minPrice: this.minPrice(),
      maxPrice: this.maxPrice(),
    });
  }

  clearFilters() {
    this.selectedCategoryIds.set([]);
    this.minPrice.set(null);
    this.maxPrice.set(null);
    this.applyFilters();
  }
}
