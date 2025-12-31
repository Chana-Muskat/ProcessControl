import { HttpClient } from "@angular/common/http";
import { Component, OnDestroy, OnInit } from "@angular/core";
import { NetzerInvService } from "../../../services/netzerInv.service";
import { NetzInvoices } from "../../../models/netzer/NetzInvoices";
import { publish, Subscription } from "rxjs";
import { debounceTime, Subject, switchMap } from 'rxjs';
import { NgxSpinnerService } from "ngx-spinner";


@Component({
  selector: 'NetzerIv',
  templateUrl: './netzerIv.component.html',
  standalone: false,
  styleUrl: './netzerIv.component.css'
})
export class NetzerIv implements OnInit, OnDestroy {

  private subscription!: Subscription;
  invoices: NetzInvoices[] = [];
  public res: string[] = [];
  page: number = 1;
  pageSize: number = 5;
  filters = { searchSupNum: '', searchIvNum : '', selectedDate: '', selectedStatus: '' };
  filteredInvoices: NetzInvoices[] = [];
  private searchSubject = new Subject<any>();
  isLoading: boolean = false; // משתנה לניהול מצב טעינה
  constructor(private NetzInvService: NetzerInvService, private spinner: NgxSpinnerService) { }
  ngOnInit(): void {
    this.searchSubject.pipe(
      debounceTime(500), // עיכוב קטן לפני שליחת בקשה למניעת שליחת בקשות מרובות
      switchMap(filters => this.NetzInvService.getInvoices(filters, this.page, this.pageSize))
    ).subscribe(data => {
      this.invoices = data; // טוען נתונים מהשרת
      this.filteredInvoices = this.invoices;
    });
    // this.getIv();
    this.getAllIv();

  }
  getIv() {
    this.subscription = this.NetzInvService.getInvoice().subscribe(
      (result) => {
        this.res = result;
      },
      (error) => {
        console.error('There was an error', error);
      }
    );
  }


  getAllIv() {
    this.isLoading = true;
    this.spinner.show(); // הצגת האנימציה
    console.log("Fetching invoices with page:", this.page, "pageSize:", this.pageSize);
    this.subscription = this.NetzInvService.getInvoices(this.filters, this.page, this.pageSize).subscribe(data => {
      console.log("Received invoices:", data); // בדיקת דיבאג
      if (this.page === 1) {
        this.invoices = data; // טעינה ראשונית
      } else {
        this.invoices = [...this.invoices, ...data]; // טעינת עוד נתונים
      }
      this.filteredInvoices = this.invoices;
      this.isLoading = false;
      this.spinner.hide(); // הסתרת האנימציה
      // this.page++;
    },
      error => {
        console.error("Error loading invoices", error);
        this.isLoading = false;
        this.spinner.hide(); // הסתרת האנימציה// סיום טעינה גם במקרה של שגיאה
      });
  }
  loadMore() {
    this.page++; // מגדילים את מספר העמודים
    console.log("Loading more data, page:", this.page); // בדיקת דיבאג
    this.getAllIv();
  }
  onFilterChange(filters: any) {
    this.filters = filters; // שומר את המסנן לכל טעינה מחדש
    console.log("Filter applied and sent to server:", filters);
    this.page = 1; // איפוס הדף כדי שהחיפוש יתחיל מההתחלה
    this.invoices = []; // איפוס הרשימה כדי לא להציג תוצאות ישנות
    this.searchSubject.next(filters); // שליחת חיפוש עם עיכוב קטן
  }

  ngOnDestroy(): void {
    if (this.subscription) {
      this.subscription.unsubscribe();
    }
  }
}






