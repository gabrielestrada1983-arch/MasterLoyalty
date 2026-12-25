import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
interface LoginRequest {
  correo: string;
  password: string;
}

interface LoginResponse {
  mensaje: string;
  token: string;
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  private apiUrl = `${environment.apiUrl}/Auth`;

  constructor(private http: HttpClient) { }

  login(correo: string, password: string): Observable<LoginResponse> {
    const request: LoginRequest = {
      correo,
      password
    };

    return this.http.post<LoginResponse>(
      `${this.apiUrl}/login`,
      request
    );
  }

  guardarToken(token: string): void {
    localStorage.setItem('token', token);
  }

  obtenerToken(): string | null {
    return localStorage.getItem('token');
  }

  cerrarSesion(): void {
    localStorage.removeItem('token');
  }

  estaAutenticado(): boolean {
    return this.obtenerToken() !== null;
  }

   obtenerRol(): string | null {
      const token = this.obtenerToken();

      if (!token) {
         return null;
      }

      try {
         const payload = token.split('.')[1];
         const datos = JSON.parse(atob(payload));

         return datos['http://schemas.microsoft.com/ws/2008/06/identity/claims/role']
            || null;

      } catch {
         return null;
      }
  }
}
