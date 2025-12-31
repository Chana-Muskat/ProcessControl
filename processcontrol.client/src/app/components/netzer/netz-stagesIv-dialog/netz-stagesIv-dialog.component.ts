import { Component, OnInit, Inject } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { NetzStages } from '../../../models/netzer/NetzStages';
import { NetzerInvService } from '../../../services/netzerInv.service'; 
import { NetzStagesPerIv } from '../../../models/netzer/NetzStagesPerIv';
import { CommonModule } from '@angular/common';


@Component({
  selector: 'app-netz-stages-iv-dialog',
  templateUrl: './netz-stagesIv-dialog.component.html',
  styleUrls: ['./netz-stagesIv-dialog.component.css'],
  imports: [CommonModule]

})
export class StagesDialogIvComponent {
  ivStages: NetzStagesPerIv[] = [];

  constructor(
    private NetzInvService: NetzerInvService,
    public dialogRef: MatDialogRef<StagesDialogIvComponent>,
    @Inject(MAT_DIALOG_DATA) public data:
      { stages: NetzStagesPerIv[],
        title: string,
      },
  ) {
    console.log("Received data in modal:", this.data);
    this.ivStages = this.data.stages || [];
    console.log("stages c:", this.ivStages);
  }


  close(): void {
    this.dialogRef.close();
  }
}

