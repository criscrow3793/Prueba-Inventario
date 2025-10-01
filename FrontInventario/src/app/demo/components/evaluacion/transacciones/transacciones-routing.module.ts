import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { TransaccionesComponent } from './transacciones.component';

@NgModule({
  imports: [RouterModule.forChild([
		{ path: '', component: TransaccionesComponent }

	])],
  exports: [RouterModule]
})
export class TransaccionesRoutingModule { }
