import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { HttpClientModule } from '@angular/common/http';

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';

import { HTTP_INTERCEPTORS } from '@angular/common/http';
import { AuthInterceptor } from './core/services/auth.interceptor';
import { LoginComponent } from './modules/auth/login/login.component';

import { FormsModule } from '@angular/forms';
import { DashboardComponent } from './modules/admin/dashboard/dashboard.component';
import { CatalogoComponent } from './modules/catalogo/catalogo/catalogo.component';
import { CarritoComponent } from './modules/carrito/carrito/carrito.component';
import { TiendasComponent } from './modules/admin/tiendas/tiendas.component';
import { ArticulosComponent } from './modules/admin/articulos/articulos.component';
import { ClientesComponent } from './modules/admin/clientes/clientes.component';
import { VentasComponent } from './modules/admin/ventas/ventas.component';

@NgModule({
  declarations: [
    AppComponent,
    LoginComponent,
    DashboardComponent,
    CatalogoComponent,
    CarritoComponent,
    TiendasComponent,
    ArticulosComponent,
    ClientesComponent,
    VentasComponent
  ],
  imports: [
    BrowserModule,
    AppRoutingModule,
    HttpClientModule,
    FormsModule
  ],
  providers: [
   {
      provide: HTTP_INTERCEPTORS,
      useClass: AuthInterceptor,
      multi: true
   }
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
