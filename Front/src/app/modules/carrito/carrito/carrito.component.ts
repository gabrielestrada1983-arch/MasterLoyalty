import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import {
  CarritoService,
  CarritoResponse,
  CarritoDetalle
} from '../../../core/services/carrito.service';

@Component({
  selector: 'app-carrito',
  templateUrl: './carrito.component.html',
  styleUrls: ['./carrito.component.css']
})
export class CarritoComponent implements OnInit {

  carrito: CarritoResponse | null = null;

  tiendaId = 0;
  cargando = false;
  error = '';
  mensaje = '';
  procesando = false;

  constructor(
    private carritoService: CarritoService,
    private router: Router
  ) {}

  ngOnInit(): void {
    const tiendaGuardada = localStorage.getItem('tiendaId');

    if (!tiendaGuardada) {
      this.router.navigate(['/catalogo']);
      return;
    }

    this.tiendaId = Number(tiendaGuardada);
    this.cargarCarrito();
  }

  cargarCarrito(): void {
    this.cargando = true;
    this.error = '';

    this.carritoService.obtener(this.tiendaId).subscribe(
      respuesta => {
        this.carrito = respuesta;
        this.cargando = false;
      },
      error => {
        this.carrito = null;
        this.cargando = false;

        if (error.status !== 404) {
          this.error = error.error?.mensaje ||
            'No fue posible consultar el carrito.';
        }
      }
    );
  }

  eliminarArticulo(detalle: CarritoDetalle): void {
    if (!confirm('¿Deseas eliminar este artículo del carrito?')) {
      return;
    }

    this.carritoService.eliminarArticulo(
      detalle.articuloId,
      this.tiendaId
    ).subscribe(
      () => {
        this.mensaje = 'Artículo eliminado correctamente.';
        this.cargarCarrito();
      },
      error => {
        this.error = error.error?.mensaje ||
          'No fue posible eliminar el artículo.';
      }
    );
  }

  obtenerTotal(): number {
    if (!this.carrito) {
      return 0;
    }

    return this.carrito.detalles.reduce(
      (total, detalle) => total + detalle.subtotal,
      0
    );
  }

  finalizarCompra(): void {
    if (!this.carrito || this.carrito.detalles.length === 0) {
      return;
    }

    if (!confirm('¿Confirmas que deseas realizar esta compra?')) {
      return;
    }

    this.procesando = true;
    this.error = '';

    this.carritoService.finalizarCompra(this.tiendaId).subscribe(
      respuesta => {
        this.procesando = false;
        this.mensaje = respuesta.mensaje;

        this.carrito = null;

        alert('¡Compra realizada correctamente!');

        this.router.navigate(['/catalogo']);
      },
      error => {
        this.procesando = false;
        this.error = error.error?.mensaje ||
          'No fue posible finalizar la compra.';
      }
    );
  }

  volverCatalogo(): void {
    this.router.navigate(['/catalogo']);
  }
}