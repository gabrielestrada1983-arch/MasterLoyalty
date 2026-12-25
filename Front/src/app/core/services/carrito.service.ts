import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface CarritoTiendaRequest {
  tiendaId: number;
}

export interface CarritoArticuloRequest {
  tiendaId: number;
  articuloId: number;
  cantidad: number;
}

export interface CarritoDetalle {
  carritoDetalleId: number;
  articuloId: number;
  codigo: string;
  descripcion: string;
  imagen: string | null;
  cantidad: number;
  precioUnitario: number;
  subtotal: number;
}

export interface CarritoResponse {
  carritoId: number;
  clienteId: number;
  tiendaId: number;
  fechaCreacion: string;
  estado: string;
  detalles: CarritoDetalle[];
}

@Injectable({
  providedIn: 'root'
})
export class CarritoService {

  private apiUrl = `${environment.apiUrl}/Carrito`;

  constructor(private http: HttpClient) {}

  obtenerOCrear(tiendaId: number): Observable<any> {
    return this.http.post(
      this.apiUrl,
      { tiendaId: tiendaId }
    );
  }

  obtener(tiendaId: number): Observable<CarritoResponse> {
    const params = new HttpParams()
      .set('tiendaId', tiendaId.toString());

    return this.http.get<CarritoResponse>(
      this.apiUrl,
      { params: params }
    );
  }

  agregarArticulo(
    tiendaId: number,
    articuloId: number,
    cantidad: number
  ): Observable<any> {

    const request: CarritoArticuloRequest = {
      tiendaId: tiendaId,
      articuloId: articuloId,
      cantidad: cantidad
    };

    return this.http.post(
      `${this.apiUrl}/articulos`,
      request
    );
  }

  eliminarArticulo(
    articuloId: number,
    tiendaId: number
  ): Observable<any> {

    const params = new HttpParams()
      .set('tiendaId', tiendaId.toString());

    return this.http.delete(
      `${this.apiUrl}/articulos/${articuloId}`,
      { params: params }
    );
  }

  finalizarCompra(tiendaId: number): Observable<any> {
    return this.http.post(
      `${this.apiUrl}/finalizar`,
      { tiendaId: tiendaId }
    );
  }
}