export class TransaccionDto {
    idTransaccion: number;
    idProducto: number;
    cantidad: number;
    fechaTransaccion: Date;
    clienteId: string;
    tipoTransaccion: string;
    precioTotal: number;
    codigoProducto: string;
    nombreProducto: string;
    descripcionProducto?: string;
    precioUnitarioProducto: number;
    idCategoria: number;
    descripcionCategoria: string;
}