import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from "rxjs";
import { environment } from 'src/environments/environment';
import { Producto } from '../Dto/Producto';
import { ProductoDto } from '../Dto/ProductoDto';
import { TransaccionDto } from '../Dto/TransaccionDto';
import { StockProductoDto } from '../Dto/StockProductoDto';

@Injectable({
    providedIn: 'root'
})
export class StockProductoService {
    constructor(private http: HttpClient) {
    }

    url = `${environment.HOST_STOCK}/`;
    endpoint: string = 'api/StockProductos';

    getAll(): Observable<StockProductoDto[]> {
        return this.http.get<StockProductoDto[]>(this.url + this.endpoint);
    }
   getById(key): Observable<StockProductoDto> {
        return this.http.get<StockProductoDto>(this.url + this.endpoint+'/'+ key);
    }
    save(obj): Observable<Producto> {
        return this.http.post<Producto>(this.url + this.endpoint , obj);
    }

    update(obj:Producto): Observable<Producto> {
        return this.http.put<Producto>(this.url + this.endpoint +'/'+obj.idProducto, obj);
    }

    delete(key): Observable<Producto> {
        return this.http.delete<Producto>(this.url + this.endpoint +'/'+ key);
    }
}