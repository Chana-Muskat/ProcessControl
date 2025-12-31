import { ChangeDetectorRef, Component, Input, SimpleChanges, ViewContainerRef } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { NetzInvoices } from '../../../models/netzer/NetzInvoices'; 
import { StagesDialogIvComponent } from '../netz-stagesIv-dialog/netz-stagesIv-dialog.component';
import { NetzerInvService } from '../../../services/netzerInv.service'; 

@Component({
  selector: 'netz-iv-list',
  templateUrl: './netz-iv-list.component.html',
  styleUrls: ['./netz-iv-list.component.css'],
  standalone: false
})
export class NetzIvList {

  @Input() invoices: NetzInvoices[] = [];

  constructor(

    private dialog: MatDialog,
    private NetzInvService: NetzerInvService,
    private viewContainerRef: ViewContainerRef
  ) { }


  // 🔹 lifecycle
  ngOnChanges(changes: SimpleChanges): void {
    if (changes['invoices'] && Array.isArray(this.invoices)) {
      this.invoices.forEach(iv => {
        iv.rowClass = this.mapStatusToRowClass(iv.statusIvIdf);
      });
    }
  }


  // 🔹 פונקציות שנקראות מה-HTML
  showStages(invoiceId: number) {
    this.NetzInvService.getInvoiceStages(invoiceId).subscribe(stages => {
      this.dialog.open(StagesDialogIvComponent, {
        width: '800px',
        height: '380px',
        viewContainerRef: this.viewContainerRef,
        data: {
          stages,
          title: 'שלבי קליטת החשבונית'
        }
      });
    });
  }

  //getRowClass(statusId: number): string {
  //  if (statusId === 3) return 'error-row';
  //  //if (statusId === 1) return 'in-process-row';
  //  //if (statusId === 2) return 'done-row';
  //  return '';
  //}


  markAsCompleted(invoice: NetzInvoices, event: MouseEvent) {
    event.stopPropagation();
    this.NetzInvService.markInvoiceAsDone({ Id: invoice.invoiceId }).subscribe({
      next: () => {
        invoice.statusIvIdf = 2;
        invoice.statusDescription = 'הסתיים';
        invoice.rowClass = this.mapStatusToRowClass(invoice.statusIvIdf);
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
