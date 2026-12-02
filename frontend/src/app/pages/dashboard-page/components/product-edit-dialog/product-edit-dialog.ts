import { Component, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { Observable } from 'rxjs';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { CreateProductRequest, ProductSummary } from '../../../../interfaces/product.interface';
import { ProductService } from '../../../../services/product.service';
import { CategoryService } from '../../../../services/category.service';
import { BrandService } from '../../../../services/brand.service';

@Component({
  imports: [ReactiveFormsModule, MatDialogModule, MatFormFieldModule, MatInputModule, MatSelectModule, MatButtonModule],
  selector: 'product-edit-dialog',
  templateUrl: './product-edit-dialog.html',
})
export class ProductEditDialog {
  product = inject<ProductSummary | null>(MAT_DIALOG_DATA);
  isEdit = !!this.product;
  dialogRef = inject<MatDialogRef<ProductEditDialog, boolean>>(MatDialogRef);

  productService = inject(ProductService);
  categoryService = inject(CategoryService);
  brandService = inject(BrandService);
  
  fb = inject(FormBuilder);

  categories = toSignal(this.categoryService.getAllCategories(), {initialValue: []});
  brands = toSignal(this.brandService.getAllBrands(), {initialValue: []});

  saving = signal(false);
  error = signal<string | null>(null);

  form = this.fb.group({
    name: [this.product?.name ?? '', [Validators.required, Validators.maxLength(150)]],
    description: [this.product?.description ?? '', [Validators.maxLength(1000)]],
    imageUrl: [this.product?.imageUrl ?? ''],
    price: [this.product?.price ?? null, [Validators.required, Validators.min(0.01)]],
    stock: [this.product?.stock ?? 0, [Validators.required, Validators.min(1)]],
    categoryId: [this.product?.categoryId ?? null, [Validators.required]],
    brandId: [this.product?.brandId ?? null],
  });

  save() {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();
    const body: CreateProductRequest = {
      name: value.name!.trim(),
      description: value.description ?? '',
      imageUrl: value.imageUrl?.trim() || null,
      price: Number(value.price),
      stock: Number(value.stock),
      categoryId: value.categoryId!,
      brandId: value.brandId ?? null,
    };

    this.saving.set(true);
    this.error.set(null);

    const request$: Observable<unknown> = this.product
      ? this.productService.updateProduct(this.product.id, body)
      : this.productService.createProduct(body);

    request$.subscribe({
      next: () => this.dialogRef.close(true),
      error: () => {
        this.error.set(this.isEdit ? 'No se pudo actualizar el producto' : 'No se pudo crear el producto');
        this.saving.set(false);
      },
    });
  }
}
