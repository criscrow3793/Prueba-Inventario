import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from "rxjs";
import { environment } from 'src/environments/environment';

@Injectable({
    providedIn: 'root'
})
export class CategoriasService {
    constructor(private http: HttpClient) {
    }

    url = `${environment.HOST_CATEGORIAS}/`;
    endpoint: string = 'api/categorias';

    getAll(): Observable<any> {
        return this.http.get(this.url + this.endpoint);
    }

    // save(obj): Observable<any> {
    //     return this.http.post(this.url + this.endpoint + '/save', obj);
    // }

    // update(obj): Observable<any> {
    //     return this.http.put(this.url + this.endpoint + '/update/', obj);
    // }

    // delete(key): Observable<any> {
    //     return this.http.delete(this.url + this.endpoint + '/delete/' + key);
    // }
}