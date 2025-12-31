import { Component, EventEmitter, Output } from '@angular/core';

@Component({
  selector: 'netz-car-filter',
  templateUrl: './netz-car-filter.component.html',
  styleUrls: ['./netz-car-filter.component.css'],
  standalone: false
})
export class NetzCarFilter {
  searchCarNum: string = '';
  searchEmplNum: string = '';
  selectedDate: string = '';
  selectedStatus: string = '';

  statusOptions: string[] = ['בתהליך', 'שגיאה', 'הסתיים'];

  @Output() filterChanged = new EventEmitter<any>(); // אירוע שמעביר את החיפוש להורה

  applyFilter() {
    console.log("🔍 פילטר נשלח:", this.searchCarNum, this.searchEmplNum, this.selectedDate, this.selectedStatus);
    this.filterChanged.emit({
      searchCarNum: this.searchCarNum,
      searchEmplNum: this.searchEmplNum,
      selectedDate: this.selectedDate,
      selectedStatus: this.selectedStatus
    });
  }

  resetFilters() {
    this.searchCarNum = '';
    this.searchEmplNum = '';
    this.selectedDate = '';
    this.selectedStatus = '';
    this.applyFilter(); // שולח חזרה את כל הנתונים כדי להציג את כל החשבוניות
  }
}
