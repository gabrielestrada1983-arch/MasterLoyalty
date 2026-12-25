import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../../environments/environment';

interface Articulo {
  articuloId: number;
  codigo: string;
  descripcion: string;
  precio: number;
  imagen: string | null;
  stock: number;
}

interface Tienda {
  tiendaId: number;
  sucursal: string;
  direccion: string;
}

interface Inventario {
  articuloId: number;
  tiendaId: number;
  sucursal: string;
  stock: number;
  fecha: string;
}

@Component({
  selector: 'app-articulos',
  templateUrl: './articulos.component.html',
  styleUrls: ['./articulos.component.css']
})
export class ArticulosComponent implements OnInit {

  articulos: Articulo[] = [];
  tiendas: Tienda[] = [];
  inventario: Inventario[] = [];

  articulo: Articulo = this.nuevoArticulo();

  articuloSeleccionado: number | null = null;
  tiendaSeleccionada = 0;
  stockAsignado = 0;

  modoEdicion = false;
  cargando = false;
  guardando = false;

  error = '';
  mensaje = '';

  private apiArticulos = `${environment.apiUrl}/Articulo`;
  private apiTiendas = `${environment.apiUrl}/Tienda`;

  constructor(private http: HttpClient) {}

  ngOnInit(): void {
    this.cargarArticulos();
    this.cargarTiendas();
  }

  nuevoArticulo(): Articulo {
    return {
      articuloId: 0,
      codigo: '',
      descripcion: '',
      precio: 0,
      imagen: null,
      stock: 0
    };
  }

  cargarArticulos(): void {
    this.cargando = true;

    this.http.get<Articulo[]>(this.apiArticulos).subscribe(
      respuesta => {
        this.articulos = respuesta;
        this.cargando = false;
      },
      () => {
        this.error = 'No fue posible cargar los artículos.';
        this.cargando = false;
      }
    );
  }

  cargarTiendas(): void {
    this.http.get<Tienda[]>(this.apiTiendas).subscribe(
      respuesta => {
        this.tiendas = respuesta;
      },
      () => {
        this.error = 'No fue posible cargar las sucursales.';
      }
    );
  }

  guardarArticulo(): void {

    if (
      !this.articulo.codigo.trim() ||
      !this.articulo.descripcion.trim() ||
      this.articulo.precio <= 0 ||
      this.articulo.stock < 0
    ) {
      this.error = 'Verifica los datos del artículo.';
      return;
    }

    this.guardando = true;
    this.error = '';
    this.mensaje = '';

    const operacion = this.modoEdicion
      ? this.http.put(
          `${this.apiArticulos}/${this.articulo.articuloId}`,
          this.articulo
        )
      : this.http.post(
          this.apiArticulos,
          this.articulo
        );

    operacion.subscribe(
      () => {
        this.mensaje = this.modoEdicion
          ? 'Artículo actualizado correctamente.'
          : 'Artículo creado correctamente.';

        this.guardando = false;
        this.cancelarEdicion();
        this.cargarArticulos();
      },
      error => {
        this.error = error.error?.mensaje ||
          'No fue posible guardar el artículo.';
        this.guardando = false;
      }
    );
  }

  editarArticulo(item: Articulo): void {
    this.articulo = { ...item };
    this.modoEdicion = true;
    this.error = '';
    this.mensaje = '';
  }

  eliminarArticulo(item: Articulo): void {

    if (!confirm(
      `¿Deseas eliminar el artículo "${item.descripcion}"?`
    )) {
      return;
    }

    this.http.delete(
      `${this.apiArticulos}/${item.articuloId}`
    ).subscribe(
      () => {
        this.mensaje = 'Artículo eliminado correctamente.';
        this.cargarArticulos();
      },
      error => {
        this.error = error.error?.mensaje ||
          'No fue posible eliminar el artículo. Puede tener compras o carritos relacionados.';
      }
    );
  }

  cancelarEdicion(): void {
    this.articulo = this.nuevoArticulo();
    this.modoEdicion = false;
  }

  consultarInventario(item: Articulo): void {

    this.articuloSeleccionado = item.articuloId;
    this.inventario = [];
    this.error = '';

    this.http.get<Inventario[]>(
      `${this.apiArticulos}/${item.articuloId}/inventario`
    ).subscribe(
      respuesta => {
        this.inventario = respuesta;
      },
      () => {
        this.error = 'No fue posible consultar el inventario.';
      }
    );
  }

  asignarInventario(): void {

    if (
      !this.articuloSeleccionado ||
      this.tiendaSeleccionada <= 0 ||
      this.stockAsignado < 0
    ) {
      this.error = 'Verifica los datos del inventario.';
      return;
    }

    this.http.put(
      `${this.apiArticulos}/${this.articuloSeleccionado}/inventario`,
      {
        tiendaId: this.tiendaSeleccionada,
        stock: this.stockAsignado
      }
    ).subscribe(
      () => {
        this.mensaje = 'Inventario actualizado correctamente.';
        this.consultarInventarioPorId();
      },
      error => {
        this.error = error.error?.mensaje ||
          'No fue posible actualizar el inventario.';
      }
    );
  }

  consultarInventarioPorId(): void {
   if (!this.articuloSeleccionado) {
      return;
   }

   this.http.get<Inventario[]>(
      `${this.apiArticulos}/${this.articuloSeleccionado}/inventario`
   ).subscribe(
      respuesta => {
         this.inventario = respuesta;

         const inventarioSucursal = this.inventario.find(
         item => item.tiendaId === this.tiendaSeleccionada
         );

         this.stockAsignado = inventarioSucursal
         ? inventarioSucursal.stock
         : 0;
      },
      () => {
         this.error = 'No fue posible consultar el inventario.';
      }
   );
  }

}