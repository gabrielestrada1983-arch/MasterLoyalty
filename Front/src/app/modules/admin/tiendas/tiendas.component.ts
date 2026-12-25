import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../../environments/environment';

interface Tienda {
  tiendaId: number;
  sucursal: string;
  direccion: string;
}

@Component({
  selector: 'app-tiendas',
  templateUrl: './tiendas.component.html',
  styleUrls: ['./tiendas.component.css']
})
export class TiendasComponent implements OnInit {

  tiendas: Tienda[] = [];

  tienda: Tienda = {
    tiendaId: 0,
    sucursal: '',
    direccion: ''
  };

  modoEdicion = false;
  cargando = false;
  guardando = false;
  error = '';
  mensaje = '';

  private apiUrl = `${environment.apiUrl}/Tienda`;

  constructor(private http: HttpClient) {}

  ngOnInit(): void {
    this.cargarTiendas();
  }

  cargarTiendas(): void {
    this.cargando = true;
    this.error = '';

    this.http.get<Tienda[]>(this.apiUrl).subscribe(
      respuesta => {
        this.tiendas = respuesta;
        this.cargando = false;
      },
      error => {
        this.error = 'No fue posible cargar las tiendas.';
        this.cargando = false;
      }
    );
  }

  guardarTienda(): void {
    if (!this.tienda.sucursal.trim() ||
        !this.tienda.direccion.trim()) {
      this.error = 'Completa todos los campos.';
      return;
    }

    this.guardando = true;
    this.error = '';
    this.mensaje = '';

    const operacion = this.modoEdicion
      ? this.http.put(
          `${this.apiUrl}/${this.tienda.tiendaId}`,
          this.tienda
        )
      : this.http.post(this.apiUrl, this.tienda);

    operacion.subscribe(
      () => {
        this.mensaje = this.modoEdicion
          ? 'Sucursal actualizada correctamente.'
          : 'Sucursal creada correctamente.';

        this.guardando = false;
        this.cancelarEdicion();
        this.cargarTiendas();
      },
      error => {
        this.error = error.error?.mensaje ||
          'No fue posible guardar la sucursal.';
        this.guardando = false;
      }
    );
  }

  editarTienda(tienda: Tienda): void {
    this.tienda = { ...tienda };
    this.modoEdicion = true;
    this.error = '';
    this.mensaje = '';
  }

  eliminarTienda(tienda: Tienda): void {
    if (!confirm(
      `¿Deseas eliminar la sucursal "${tienda.sucursal}"?`
    )) {
      return;
    }

    this.http.delete(
      `${this.apiUrl}/${tienda.tiendaId}`
    ).subscribe(
      () => {
        this.mensaje = 'Sucursal eliminada correctamente.';
        this.cargarTiendas();
      },
      error => {
        this.error = error.error?.mensaje ||
          'No fue posible eliminar la sucursal.';
      }
    );
  }

  cancelarEdicion(): void {
    this.tienda = {
      tiendaId: 0,
      sucursal: '',
      direccion: ''
    };

    this.modoEdicion = false;
  }
}