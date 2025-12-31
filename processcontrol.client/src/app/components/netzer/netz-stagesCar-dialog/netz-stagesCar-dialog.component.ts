import { Component, OnInit, Inject } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { NetzStages } from '../../../models/netzer/NetzStages';
import { NetzerCarService } from '../../../services/netzerCar.service';
import { NetzStagesPerCar } from '../../../models/netzer/NetzStagesPerCar';
import { CommonModule } from '@angular/common';


@Component({
  selector: 'app-netz-stages-car-dialog',
  templateUrl: './netz-stagesCar-dialog.component.html',
  styleUrls: ['./netz-stagesCar-dialog.component.css'],
  imports: [CommonModule]

})
export class StagesDialogCarComponent {
  carStages: NetzStagesPerCar[] = [];

  constructor(
    private NetzCarService: NetzerCarService,
    public dialogRef: MatDialogRef<StagesDialogCarComponent>,
    @Inject(MAT_DIALOG_DATA) public data:
      { stages: NetzStagesPerCar[] ,
        title: string,
      }
  ) {
    console.log("Received data in modal:", this.data);
    this.carStages = this.data.stages || [];
    console.log("stages c:", this.carStages);
  }


  close(): void {
    this.dialogRef.close();
  }
}

