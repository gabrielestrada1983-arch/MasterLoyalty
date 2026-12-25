import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { CarritoService } from '../../../core/services/carrito.service';
import { switchMap } from 'rxjs/operators';
import { Router } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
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

@Component({
  selector: 'app-catalogo',
  templateUrl: './catalogo.component.html',
  styleUrls: ['./catalogo.component.css']
})
export class CatalogoComponent implements OnInit {

  articulos: Articulo[] = [];
  tiendas: Tienda[] = [];

  tiendaIdSeleccionada = 0;

  cargando = false;
  cargandoTiendas = false;
  error = '';
  mensaje = '';
  articuloAgregando = 0;

  private apiUrl = environment.apiUrl;

  constructor(
    private http: HttpClient,
    private carritoService: CarritoService,
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.cargarTiendas();
    this.cargarArticulos();
  }

  cargarTiendas(): void {
    this.cargandoTiendas = true;

    this.http.get<Tienda[]>(`${this.apiUrl}/Tienda`).subscribe(
      respuesta => {
        this.tiendas = respuesta;

        if (this.tiendas.length > 0) {
         const tiendaGuardada = Number(localStorage.getItem('tiendaId'));

         const tiendaExiste = this.tiendas.some(
            tienda => tienda.tiendaId === tiendaGuardada
         );

         this.tiendaIdSeleccionada = tiendaExiste
            ? tiendaGuardada
            : this.tiendas[0].tiendaId;

         localStorage.setItem(
            'tiendaId',
            this.tiendaIdSeleccionada.toString()
         );
       }

        this.cargandoTiendas = false;
      },
      error => {
        this.error = 'No fue posible cargar las sucursales.';
        this.cargandoTiendas = false;
        console.error(error);
      }
    );
  }

  cargarArticulos(): void {
    this.cargando = true;
    this.error = '';

    this.http.get<Articulo[]>(`${this.apiUrl}/Articulo`).subscribe(
      respuesta => {
        this.articulos = respuesta;
        this.cargando = false;
      },
      error => {
        this.error = 'No fue posible cargar los artículos.';
        this.cargando = false;
        console.error(error);
      }
    );
  }

  agregarAlCarrito(articulo: Articulo): void {

    if (this.tiendaIdSeleccionada <= 0) {
      this.error = 'Selecciona una sucursal.';
      return;
    }

    this.error = '';
    this.mensaje = '';
    this.articuloAgregando = articulo.articuloId;

    this.carritoService.obtenerOCrear(this.tiendaIdSeleccionada)
      .pipe(
        switchMap(() =>
          this.carritoService.agregarArticulo(
            this.tiendaIdSeleccionada,
            articulo.articuloId,
            1
          )
        )
      )
      .subscribe(
        respuesta => {
          this.mensaje = 'Artículo agregado al carrito.';
          this.articuloAgregando = 0;
        },
        error => {
          this.error = error.error?.mensaje ||
            'No fue posible agregar el artículo al carrito.';
          this.articuloAgregando = 0;
        }
      );
  }
  guardarTienda(tiendaId: number): void {
   this.tiendaIdSeleccionada = Number(tiendaId);

   localStorage.setItem(
      'tiendaId',
      this.tiendaIdSeleccionada.toString()
   );
  }
  cerrarSesion(): void {
   this.authService.cerrarSesion();
   localStorage.removeItem('tiendaId');
   this.router.navigate(['/login']);
  }
}