import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { ProductosComponent } from './productos.component';



@NgModule({
  imports: [RouterModule.forChild([
		{ path: '', component: ProductosComponent }
	])],
  exports: [RouterModule]
})
export class ProductosRoutingModule { }
