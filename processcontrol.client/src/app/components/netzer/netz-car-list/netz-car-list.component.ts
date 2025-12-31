import { ChangeDetectorRef, Component, Input, SimpleChanges, ViewContainerRef } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { NetzCars } from '../../../models/netzer/NetzCars';
import { StagesDialogCarComponent } from '../netz-stagesCar-dialog/netz-stagesCar-dialog.component'; 
import { NetzerCarService } from '../../../services/netzerCar.service';
import { MatSnackBar } from '@angular/material/snack-bar';

@Component({
  selector: 'netz-car-list',
  templateUrl: './netz-car-list.component.html',
  styleUrls: ['./netz-car-list.component.css'],
  standalone: false
})
export class NetzCarList {

  @Input() cars: NetzCars[] = [];

  constructor(

    private dialog: MatDialog,
    private NetzCarService: NetzerCarService,
    private viewContainerRef: ViewContainerRef,
    //private snackBar: MatSnackBar

  ) { }


  // 🔹 lifecycle
  ngOnChanges(changes: SimpleChanges): void {
    if (changes['cars'] && Array.isArray(this.cars)) {
      this.cars.forEach(car => {
        car.rowClass = this.mapStatusToRowClass(car.statusIvIdf);
      });
    }
  }

  // 🔹 פונקציות שנקראות מה-HTML
  showStages(carId: number) {
    this.NetzCarService.getCarStages(carId).subscribe(stages => {
      this.dialog.open(StagesDialogCarComponent, {
        width: '800px',
        height: '380px',
        viewContainerRef: this.viewContainerRef,
        data: {
          stages,
          title: 'שלבי קליטת הרכב'
        }
      });
    });
  }

  //getRowClass(statusId: number): string {
  //  console.log("Determining row class for status ID:", statusId);
  //  if (statusId === 3) return 'error-row';
  //  //if (statusId === 1) return 'in-process-row';
  //  //if (statusId === 2) return 'done-row';
  //  return '';
  //}

  markAsCompleted(car: NetzCars, event: MouseEvent) {
    event.stopPropagation();
    this.NetzCarService.markCarAsDone({ Id: car.carId }).subscribe({
      next: () => {
        car.statusIvIdf = 2;
        car.statusDescription = 'הסתיים';
        car.rowClass = this.mapStatusToRowClass(car.statusIvIdf);
        alert('הסטטוס עודכן בהצלחה');
      },
      error: (err) => {
        console.log('נכנס ל-error', err);
        alert('שגיאה בעדכון הסטטוס');
      }
    });
  }


  // 🔹 פונקציית עזר פנימית
  private mapStatusToRowClass(statusId: number): string {
    if (statusId === 3) return 'error-row';
    return '';
  }




}
