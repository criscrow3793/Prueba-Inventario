import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from "rxjs";
import { environment } from 'src/environments/environment';
import { Producto } from '../Dto/Producto';
import { ProductoDto } from '../Dto/ProductoDto';
import { TransaccionDto } from '../Dto/TransaccionDto';

@Injectable({
    providedIn: 'root'
})
export class TransaccionesService {
    constructor(private http: HttpClient) {
    }

    url = `${environment.HOST_TRANSACCIONES}/`;
    endpoint: string = 'api/transacciones';

    getAll(): Observable<TransaccionDto[]> {
        return this.http.get<TransaccionDto[]>(this.url + this.endpoint);
    }
   getById(key): Observable<ProductoDto> {
        return this.http.get<ProductoDto>(this.url + this.endpoint+'/'+ key);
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