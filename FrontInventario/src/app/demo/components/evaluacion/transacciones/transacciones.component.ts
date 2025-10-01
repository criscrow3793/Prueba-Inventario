import { Component, ElementRef, ViewChild } from '@angular/core';
import { MessageService } from 'primeng/api';
import { Table } from 'primeng/table';
import { ProductoDto } from 'src/app/Dto/ProductoDto';
import { StockProductoDto } from 'src/app/Dto/StockProductoDto';
import { Transaccion } from 'src/app/Dto/Transaccion';
import { TransaccionDto } from 'src/app/Dto/TransaccionDto';
import { CategoriasService } from 'src/app/servicios/categorias.service';
import { ProductosService } from 'src/app/servicios/productos.service';
import { StockProductoService } from 'src/app/servicios/stockproducto.service';
import { TransaccionesService } from 'src/app/servicios/transacciones.service';

@Component({
  selector: 'app-transacciones',
  templateUrl: './transacciones.component.html',
  providers: [MessageService]

})
export class TransaccionesComponent {

  @ViewChild('filter') filter!: ElementRef;

  cliente: string;
  tipoTransaccionLst = [
    { idTransaccion: 1, descripcion: 'VENTA' },
    { idTransaccion: 2, descripcion: 'COMPRA' }
  ];
  selectedTipoTransaccion: any;
  productosLst: StockProductoDto[] = [];
  transaccionesLst: TransaccionDto[] = [];
  cantidad: number;
  selectedTransaccion: TransaccionDto;
  selectedProducto: StockProductoDto // Array aunque sea 1 elemento
  preciounitario: number;
  total: number
  constructor(
    private messageService: MessageService,
    private transaccionesService: TransaccionesService,
    private stockService: StockProductoService,) {
  }
  cargarProductos() {
    this.stockService.getAll().subscribe((data) => {
      this.productosLst = data;
    });
  }
  onProductoSeleccionado(event: any) {
    if (this.selectedProducto) {
      this.preciounitario = this.selectedProducto.precioUnitarioProducto;
    } else {
      this.preciounitario = 0;
    }
    this.calcularTotal();
  }
  calcularTotal() {
    this.total = this.cantidad * this.preciounitario;
  }
  cargarTransacciones() {
    this.transaccionesService.getAll().subscribe((data) => {
      this.transaccionesLst = data;
    });
  }

  ngOnInit() {
    this.cargarProductos();
    this.cargarTransacciones();
  }


  cancel() {
    this.selectedTipoTransaccion = null;
    this.selectedProducto = null;
    this.cliente = null;
    this.cantidad = null;
    this.preciounitario = null;
    this.total = null;
  }
  guardar() {
    let transaccion = new Transaccion();
    // Validación para VENTA: que la cantidad solicitada no supere el stock
    if (this.selectedTipoTransaccion.descripcion === 'VENTA') {
        if (this.selectedProducto.cantidadActual <= 0) {
            this.messageService.add({
                severity: 'error',
                summary: 'Error',
                detail: 'No existe stock del producto'
            });
            return;
        }

        if (this.cantidad > this.selectedProducto.cantidadActual) {
            this.messageService.add({
                severity: 'error',
                summary: 'Error',
                detail: `Stock insuficiente. Solo quedan ${this.selectedProducto.cantidadActual} unidades disponibles`
            });
            return;
        }
    }

    // Armar transacción
    transaccion.idProducto = this.selectedProducto.idProducto;
    transaccion.cantidad = this.cantidad;
    transaccion.clienteId = this.cliente;
    transaccion.tipoTransaccion = this.selectedTipoTransaccion.descripcion;
    transaccion.precioTotal = this.total;

    this.transaccionesService.save(transaccion).subscribe({
        next: (res) => {
            this.messageService.add({
                severity: 'success',
                summary: 'Éxito',
                detail: 'Transacción guardada correctamente'
            });

            this.cancel();
            this.cargarProductos();
            this.cargarTransacciones();
        },
        error: (err) => {
            this.messageService.add({
                severity: 'error',
                summary: 'Error',
                detail: 'No se pudo guardar la transacción'
            });
        }
    });
  }


  onGlobalFilter(table: Table, event: Event) {
    table.filterGlobal((event.target as HTMLInputElement).value, 'contains');
  }

}
