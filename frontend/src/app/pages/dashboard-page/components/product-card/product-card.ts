import { Component, inject, input, output } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import {MatCardModule} from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { ProductSummary } from '../../../../interfaces/product.interface';
import { UserService } from '../../../../services/user.service';

@Component({
  imports: [MatCardModule, MatButtonModule, RouterLink, CurrencyPipe],
  selector: 'product-card',
  templateUrl: './product-card.html',
})
export class ProductCard {
  userService = inject(UserService);
  product = input.required<ProductSummary>();
  edit = output<ProductSummary>();
  delete = output<number>();

  isAdmin = this.userService.isAdmin;
}
