import { HttpClientModule } from '@angular/common/http';
import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { NetzerMenu } from './pages/netzer/netzerMenu/netzerMenu.component';
import { NetzerIv } from './pages/netzer/netzerIv/netzerIv.component';
import { NetzIvList } from './components/netzer/netz-iv-list/netz-iv-list.component';
import { NetzIvFilter } from './components/netzer/netz-iv-filter/netz-iv-filter.component';
import { StagesDialogIvComponent } from './components/netzer/netz-stagesIv-dialog/netz-stagesIv-dialog.component';
import { NetzerCar } from './pages/netzer/netzerCar/netzerCar.component';
import { NetzCarList } from './components/netzer/netz-car-list/netz-car-list.component';
import { NetzCarFilter } from './components/netzer/netz-car-filter/netz-car-filter.component';
import { StagesDialogCarComponent } from './components/netzer/netz-stagesCar-dialog/netz-stagesCar-dialog.component'; 

import { Ramdor } from './pages/ramdor/ramdor.component';
import { providePrimeNG } from 'primeng/config';
import { ButtonModule } from 'primeng/button';
import { RamdorIv } from './pages/ramdorIv/ramdorIv.component';
import { RamIvList } from './components/ramdor/ram-iv-list/ram-iv-list.component';

import { StagesDialogComponent } from './components/ramdor/ram-stagesIv-dialog/ram-stagesIv-dialog.component';
import { MatDialogModule } from '@angular/material/dialog';
import { CommonModule } from '@angular/common';
import { RamIvFilter } from './components/ramdor/ram-iv-filter/ram-iv-filter.component';

import { FormsModule } from '@angular/forms';
import { NgxSpinnerModule } from "ngx-spinner";
import { RamdorOrd } from './pages/ramdorOrd/ramdorOrd.component';

import { MatSnackBarModule } from '@angular/material/snack-bar';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';


@NgModule({
  declarations: [
    AppComponent, NetzerMenu, NetzerIv, NetzIvList, NetzIvFilter,
    NetzerCar, NetzCarList, NetzCarFilter, 
    Ramdor, RamdorIv, RamIvList, RamIvFilter, RamdorOrd
  ],
  imports: [
    BrowserModule, BrowserAnimationsModule, HttpClientModule,
    AppRoutingModule, ButtonModule, MatDialogModule, CommonModule, FormsModule,
    NgxSpinnerModule,
    MatSnackBarModule
  ],
  providers: [
    providePrimeNG()
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
