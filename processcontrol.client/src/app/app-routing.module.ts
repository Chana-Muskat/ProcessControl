import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { Ramdor } from './pages/ramdor/ramdor.component';
import { RamdorIv } from './pages/ramdorIv/ramdorIv.component';
import { NetzerMenu } from './pages/netzer/netzerMenu/netzerMenu.component'; 
import { NetzerIv } from './pages/netzer/netzerIv/netzerIv.component';
import { NetzerCar } from './pages/netzer/netzerCar/netzerCar.component';

import { AppComponent } from './app.component';
import { RamdorOrd } from './pages/ramdorOrd/ramdorOrd.component';

const routes: Routes = [
  {
    path: 'netzer', component: NetzerMenu,
    children: [
      //{ path: '', redirectTo: 'netzerIv', pathMatch: 'full' },
      { path: 'netzerIv', component: NetzerIv },
      { path: 'netzerCar', component: NetzerCar },
      //{ path: 'netzerSup', component: NetzerIv }
    ]
  },
  {
    path: 'ramdor', component: Ramdor,
    children: [
      { path: 'ramdorIv', component: RamdorIv },
      { path: 'ramdorOrd', component: RamdorOrd }
    ]
  },
  
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
