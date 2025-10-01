import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';

@NgModule({
  imports: [RouterModule.forChild([
      { path: 'productos', data: { breadcrumb: 'productos' }, loadChildren: () => import('./productos/productos.module').then(m => m.ProductosModule) },
      { path: 'transacciones', data: { breadcrumb: 'transacciones' }, loadChildren: () => import('./transacciones/transacciones.module').then(m => m.TransaccionesModule) },

  ])],
  exports: [RouterModule]
})
export class EvaluacionRoutingModule { }
