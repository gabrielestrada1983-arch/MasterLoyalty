import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../../environments/environment';

interface Venta {
  ventaId: number;
  clienteId: number;
  nombreCliente: string;
  correoCliente: string;
  articuloId: number;
  codigoArticulo: string;
  descripcionArticulo: string;
  fecha: string;
  cantidad: number;
  precioUnitario: number;
  total: number;
  tiendaId: number | null;
  sucursal: string | null;
}

@Component({
  selector: 'app-ventas',
  templateUrl: './ventas.component.html',
  styleUrls: ['./ventas.component.css']
})
export class VentasComponent implements OnInit {

  ventas: Venta[] = [];

  cargando = false;
  error = '';

  totalIngresos = 0;
  totalOperaciones = 0;
  totalArticulos = 0;

  private apiUrl = `${environment.apiUrl}/Venta`;

  constructor(private http: HttpClient) {}

  ngOnInit(): void {
    this.cargarVentas();
  }

  cargarVentas(): void {
    this.cargando = true;
    this.error = '';

    this.http.get<Venta[]>(this.apiUrl).subscribe(
      respuesta => {
        this.ventas = respuesta;

        this.totalOperaciones = respuesta.length;

        this.totalIngresos = respuesta.reduce(
          (total, venta) => total + venta.total, 0
        );

        this.totalArticulos = respuesta.reduce(
          (total, venta) => total + venta.cantidad, 0
        );

        this.cargando = false;
      },
      () => {
        this.error = 'No fue posible cargar el historial de ventas.';
        this.cargando = false;
      }
    );
  }
}
