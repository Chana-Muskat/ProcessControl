import { Component, EventEmitter, Output } from '@angular/core';

@Component({
  selector: 'netz-iv-filter',
  templateUrl: './netz-iv-filter.component.html',
  styleUrls: ['./netz-iv-filter.component.css'],
  standalone: false
})
export class NetzIvFilter {
  searchSupNum: string = '';
  searchIvNum: string = '';
  selectedDate: string = '';
  selectedStatus: string = '';

  statusOptions: string[] = ['בתהליך', 'שגיאה', 'הסתיים'];

  @Output() filterChanged = new EventEmitter<any>(); // אירוע שמעביר את החיפוש להורה

  applyFilter() {
    console.log("🔍 פילטר נשלח:", this.searchSupNum, this.searchIvNum, this.selectedDate, this.selectedStatus);
    this.filterChanged.emit({
      searchSupNum: this.searchSupNum,
      searchIvNum: this.searchIvNum,
      selectedDate: this.selectedDate,
      selectedStatus: this.selectedStatus
    });
  }

  resetFilters() {
    this.searchSupNum = '';
    this.searchIvNum = '';
    this.selectedDate = '';
    this.selectedStatus = '';
    this.applyFilter(); // שולח חזרה את כל הנתונים כדי להציג את כל החשבוניות
  }
}
