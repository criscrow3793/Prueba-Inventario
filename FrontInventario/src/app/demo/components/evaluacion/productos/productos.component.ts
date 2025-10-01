import { Component, ElementRef, ViewChild } from '@angular/core';
import { Message, MessageService } from 'primeng/api';
import { Table } from 'primeng/table';
import { CategoriaDto } from 'src/app/Dto/CategoriaDto';
import { ProductoDto } from 'src/app/Dto/ProductoDto';
import { CountryService } from 'src/app/demo/service/country.service';
import { ProductService } from 'src/app/demo/service/product.service';
import { CategoriasService } from 'src/app/servicios/categorias.service';
import { ProductosService } from 'src/app/servicios/productos.service';

@Component({
  selector: 'app-productos',
  templateUrl: './productos.component.html',
  providers: [MessageService]

})
export class ProductosComponent {
  productosLst: ProductoDto[] = [];
  categoriasLst: CategoriaDto[] = [];
  codigoProducto: string;
  nombreProducto: string;
  descripcionProducto: string;
  precioUnitarioProducto: number;
  idCategoria: number;
  descripcionCategoria: string;
  selectedProducto: ProductoDto[];
  selectedCategoria: CategoriaDto;
  messages: Message[] = [];

  @ViewChild('filter') filter!: ElementRef;

  constructor(private categoriaService: CategoriasService,
    private productosService: ProductosService,
    private messageService: MessageService) {
  }

  ngOnInit() {
    this.cargarCategorias();
    this.cargarProductos();
  }

  cargarCategorias() {
    this.categoriaService.getAll().subscribe((data) => {
      this.categoriasLst = data;
      console.log(this.categoriasLst);
    });
  }
  cargarProductos() {
    this.productosService.getAll().subscribe((data) => {
      this.productosLst = data;
      console.log(this.categoriasLst);
    });
  }

  cancelarProducto() {
    this.idProducto = null;
    this.codigoProducto = null;
    this.nombreProducto = null;
    this.descripcionProducto = null;
    this.precioUnitarioProducto = null;
    this.selectedCategoria = null;

  }
  guardarProducto() {
    let productoDto = new ProductoDto();
    if (this.idProducto != null) {
      productoDto.idProducto = this.idProducto;
      productoDto.codigoProducto = this.codigoProducto;
      productoDto.nombreProducto = this.nombreProducto;
      productoDto.descripcionProducto = this.descripcionProducto;
      productoDto.precioUnitarioProducto = this.precioUnitarioProducto;
      productoDto.imagenProducto = "imagen.jpg";
      productoDto.idCategoria = this.selectedCategoria.idCategoria;
      this.productosService.update(productoDto).subscribe({
        next: (res) => {
          this.messageService.add({
            severity: 'success',
            summary: 'Éxito',
            detail: 'Producto actualizado correctamente'
          });
          this.cancelarProducto();
          this.cargarProductos();
        }, error: (err) => {

          this.messageService.add({
            severity: 'error',
            summary: 'Error',
            detail: 'No se pudo actualizar el producto'
          });
        }
      });

    } else {
      productoDto.codigoProducto = this.codigoProducto;
      productoDto.nombreProducto = this.nombreProducto;
      productoDto.descripcionProducto = this.descripcionProducto;
      productoDto.precioUnitarioProducto = this.precioUnitarioProducto;
      productoDto.imagenProducto = "imagen.jpg";
      productoDto.idCategoria = this.selectedCategoria.idCategoria;
      this.productosService.save(productoDto).subscribe({
        next: (res) => {
          this.messageService.add({
            severity: 'success',
            summary: 'Éxito',
            detail: 'Producto guardado correctamente'
          });

          this.cancelarProducto();
          this.cargarProductos();
        },
        error: (err) => {

          this.messageService.add({
            severity: 'error',
            summary: 'Error',
            detail: 'No se pudo guardar el producto'
          });
        }
      });
    }

  }
  idProducto: number;
  seleccionarProducto(producto: ProductoDto): void {
    this.productosService.getById(producto.idProducto).subscribe((data) => {
      let productoDto = new ProductoDto();
      this.idProducto = producto.idProducto;
      this.codigoProducto = producto.codigoProducto;
      this.nombreProducto = producto.nombreProducto;
      this.descripcionProducto = producto.descripcionProducto;
      this.precioUnitarioProducto = producto.precioUnitarioProducto;
      productoDto.imagenProducto = "imagen.jpg";
      this.selectedCategoria = this.categoriasLst.find(c => c.idCategoria === producto.idCategoria);
    });

  }
  elimnarProducto(producto: ProductoDto): void {
    this.productosService.delete(producto.idProducto).subscribe({
      next: (res) => {
                  this.messageService.add({
            severity: 'warn',
            summary: 'Éxito',
            detail: 'Producto eliminado correctamente'
          });
      this.cargarProductos()

      },error: (err) => {

          this.messageService.add({
            severity: 'error',
            summary: 'Error',
            detail: 'No se pudo eliminar el producto'
          });
        }
    });
  }

  onGlobalFilter(table: Table, event: Event) {
    table.filterGlobal((event.target as HTMLInputElement).value, 'contains');
  }

  clear(table: Table) {

    table.clear();
    this.filter.nativeElement.value = '';

  }

  generateUniqueID(): number {
    const uniqueID = Math.floor(Math.random() * 1000000);
    return uniqueID;
  }

}
