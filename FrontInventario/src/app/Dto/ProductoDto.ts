export class ProductoDto {
    idProducto: number;
    codigoProducto: string;
    nombreProducto: string;
    descripcionProducto?: string;
    precioUnitarioProducto: number;
    imagenProducto?: string;
    idCategoria: number;
    descripcionCategoria: string;
}