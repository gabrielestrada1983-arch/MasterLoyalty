import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { LoginComponent } from './modules/auth/login/login.component';
import { DashboardComponent } from './modules/admin/dashboard/dashboard.component';
import { AuthGuard } from './core/guards/auth.guard';
import { CatalogoComponent } from './modules/catalogo/catalogo/catalogo.component';
import { CarritoComponent } from './modules/carrito/carrito/carrito.component';
import { ClienteGuard } from './core/guards/cliente.guard';
import { TiendasComponent } from './modules/admin/tiendas/tiendas.component';
import { ArticulosComponent } from './modules/admin/articulos/articulos.component';
import { ClientesComponent } from './modules/admin/clientes/clientes.component';
import { VentasComponent } from './modules/admin/ventas/ventas.component';

const routes: Routes = [
  {
    path: 'login',
    component: LoginComponent
  },
  {
    path: 'admin',
    component: DashboardComponent,
    canActivate: [AuthGuard]
  },
  {
    path: 'admin/tiendas',
    component: TiendasComponent,
    canActivate: [AuthGuard]
  },
  {
    path: 'admin/articulos',
    component: ArticulosComponent,
    canActivate: [AuthGuard]
  },
  {
   path: 'admin/clientes',
   component: ClientesComponent,
   canActivate: [AuthGuard]
  },
  {
   path: 'admin/ventas',
   component: VentasComponent,
   canActivate: [AuthGuard]
  },
  {
    path: 'catalogo',
    component: CatalogoComponent,
    canActivate: [ClienteGuard]
  },
  {
    path: 'carrito',
    component: CarritoComponent,
    canActivate: [ClienteGuard]
  },
  {
    path: '',
    redirectTo: 'login',
    pathMatch: 'full'
  },
  {
    path: '**',
    redirectTo: 'login'
  }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
