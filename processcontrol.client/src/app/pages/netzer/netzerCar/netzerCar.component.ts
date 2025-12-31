import { HttpClient } from "@angular/common/http";
import { Component, OnDestroy, OnInit } from "@angular/core";
import { NetzerCarService } from "../../../services/netzerCar.service";
import { NetzCars } from "../../../models/netzer/NetzCars";
import { publish, Subscription } from "rxjs";
import { debounceTime, Subject, switchMap } from 'rxjs';
import { NgxSpinnerService } from "ngx-spinner";


@Component({
  selector: 'NetzerCar',
  templateUrl: './netzerCar.component.html',
  standalone: false,
  styleUrl: './netzerCar.component.css'
})
export class NetzerCar implements OnInit, OnDestroy {

  private subscription!: Subscription;
  cars: NetzCars[] = [];
  public res: string[] = [];
  page: number = 1;
  pageSize: number = 5;
  filters = { searchCar: '', searchEmplNum: '', selectedDate: '', selectedStatus: '' };
  filteredCars: NetzCars[] = [];
  private searchSubject = new Subject<any>();
  isLoading: boolean = false; // משתנה לניהול מצב טעינה
  constructor(private NetzCarService: NetzerCarService, private spinner: NgxSpinnerService) { }
  ngOnInit(): void {
    this.searchSubject.pipe(
      debounceTime(500), // עיכוב קטן לפני שליחת בקשה למניעת שליחת בקשות מרובות
      switchMap(filters => this.NetzCarService.getCars(filters, this.page, this.pageSize))
    ).subscribe(data => {
      this.cars = data; // טוען נתונים מהשרת
      this.filteredCars = this.cars;
    });
    // this.getIv();
    this.getAllCars();

  }
  getCar() {
    this.subscription = this.NetzCarService.getCar().subscribe(
      (result) => {
        this.res = result;
      },
      (error) => {
        console.error('There was an error', error);
      }
    );
  }


  getAllCars() {
    this.isLoading = true;
    this.spinner.show(); // הצגת האנימציה
    console.log("Fetching cars with page:", this.page, "pageSize:", this.pageSize);
    this.subscription = this.NetzCarService.getCars(this.filters, this.page, this.pageSize).subscribe(data => {

      if (this.page === 1) {
        this.cars = data; // טעינה ראשונית
      } else {
        this.cars = [...this.cars, ...data]; // טעינת עוד נתונים
      }
      this.filteredCars = this.cars;
      this.isLoading = false;
      this.spinner.hide(); // הסתרת האנימציה
      // this.page++;
    },
      error => {
        console.error("Error loading cars", error);
        this.isLoading = false;
        this.spinner.hide(); // הסתרת האנימציה// סיום טעינה גם במקרה של שגיאה
      });
  }
  loadMore() {
    this.page++; // מגדילים את מספר העמודים
    console.log("Loading more data, page:", this.page); // בדיקת דיבאג
    this.getAllCars();
  }
  onFilterChange(filters: any) {
    this.filters = filters; // שומר את המסנן לכל טעינה מחדש
    console.log("Filter applied and sent to server:", filters);
    this.page = 1; // איפוס הדף כדי שהחיפוש יתחיל מההתחלה
    this.cars = []; // איפוס הרשימה כדי לא להציג תוצאות ישנות
    this.searchSubject.next(filters); // שליחת חיפוש עם עיכוב קטן
  }

  ngOnDestroy(): void {
    if (this.subscription) {
      this.subscription.unsubscribe();
    }
  }
}






