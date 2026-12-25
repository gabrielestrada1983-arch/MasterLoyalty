import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../../environments/environment';

interface Cliente {
  clienteId: number;
  nombre: string;
  apellidos: string;
  direccion: string;
  correo: string;
  fechaRegistro: string;
}

@Component({
  selector: 'app-clientes',
  templateUrl: './clientes.component.html',
  styleUrls: ['./clientes.component.css']
})
export class ClientesComponent implements OnInit {

  clientes: Cliente[] = [];

  cliente = this.nuevoCliente();

  modoEdicion = false;
  cargando = false;
  guardando = false;

  error = '';
  mensaje = '';

private apiUrl = `${environment.apiUrl}/Cliente`;

  constructor(private http: HttpClient) {}

  ngOnInit(): void {
    this.cargarClientes();
  }

  nuevoCliente(): any {
    return {
      clienteId: 0,
      nombre: '',
      apellidos: '',
      direccion: '',
      correo: '',
      password: ''
    };
  }

  cargarClientes(): void {
    this.cargando = true;
    this.error = '';

    this.http.get<Cliente[]>(this.apiUrl).subscribe(
      respuesta => {
        this.clientes = respuesta;
        this.cargando = false;
      },
      () => {
        this.error = 'No fue posible cargar los clientes.';
        this.cargando = false;
      }
    );
  }

  guardarCliente(): void {
    this.error = '';
    this.mensaje = '';

    if (
      !this.cliente.nombre.trim() ||
      !this.cliente.apellidos.trim() ||
      !this.cliente.correo.trim()
    ) {
      this.error = 'Completa los campos obligatorios.';
      return;
    }

    this.guardando = true;

    if (this.modoEdicion) {

      this.http.put(
        `${this.apiUrl}/${this.cliente.clienteId}`,
        this.cliente
      ).subscribe(
        () => {
          this.mensaje = 'Cliente actualizado correctamente.';
          this.cancelarEdicion();
          this.cargarClientes();
          this.guardando = false;
        },
        error => {
          this.error = error.error?.mensaje ||
            'No fue posible actualizar el cliente.';
          this.guardando = false;
        }
      );

    } else {

      this.http.post(this.apiUrl, this.cliente).subscribe(
        () => {
          this.mensaje = 'Cliente creado correctamente.';
          this.cancelarEdicion();
          this.cargarClientes();
          this.guardando = false;
        },
        error => {
          this.error = error.error?.mensaje ||
            'No fue posible registrar el cliente.';
          this.guardando = false;
        }
      );
    }
  }

  editarCliente(item: Cliente): void {
    this.cliente = {
      ...item,
      password: ''
    };

    this.modoEdicion = true;
    this.error = '';
    this.mensaje = '';
  }

  eliminarCliente(item: Cliente): void {
    const confirmar = confirm(
      `¿Deseas eliminar al cliente ${item.nombre} ${item.apellidos}?`
    );

    if (!confirmar) {
      return;
    }

    this.error = '';
    this.mensaje = '';

    this.http.delete(`${this.apiUrl}/${item.clienteId}`).subscribe(
      () => {
        this.mensaje = 'Cliente eliminado correctamente.';
        this.cargarClientes();
      },
      error => {
        this.error = error.error?.mensaje ||
          'No fue posible eliminar el cliente. Puede tener compras o carritos relacionados.';
      }
    );
  }

  cancelarEdicion(): void {
    this.cliente = this.nuevoCliente();
    this.modoEdicion = false;
  }
}
