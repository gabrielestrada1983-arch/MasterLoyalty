import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css']
})
export class LoginComponent {

  correo = '';
  password = '';
  error = '';
  cargando = false;

  constructor(
    private authService: AuthService,
    private router: Router
  ) { }

  iniciarSesion(): void {

    this.error = '';

    if (!this.correo.trim() || !this.password) {
      this.error = 'Ingresa tu correo y contraseña.';
      return;
    }

    this.cargando = true;

    this.authService.login(this.correo, this.password)
      .subscribe(
        respuesta => {
          this.authService.guardarToken(respuesta.token);

          const rol = this.authService.obtenerRol();

          this.cargando = false;

          if (rol === 'Administrador') {
            this.router.navigate(['/admin']);
          } else if (rol === 'Cliente') {
            this.router.navigate(['/catalogo']);
          } else {
            this.authService.cerrarSesion();
            this.error = 'El usuario no tiene un rol válido.';
          }
        },
        error => {
          this.cargando = false;

          if (error.status === 401) {
            this.error = 'Correo o contraseña incorrectos.';
          } else {
            this.error = 'No fue posible conectar con el servidor.';
          }
        }
      );
  }
}
