import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environment';  // ייבוא קובץ הסביבה
import { NetzInvoices } from '../models/netzer/NetzInvoices';
import { NetzStages } from '../models/netzer/NetzStages';
import { NetzStagesPerIv } from '../models/netzer/NetzStagesPerIv';

@Injectable({
  providedIn: 'root'
})
export class NetzerInvService {
  private apiUrl = `${environment.apiBaseUrl}/NetzIv`;  // השתמש ב-API מתוך קובץ הסביבה

  constructor(private http: HttpClient) { }

  // בקשה לקבלת חשבונית לפי מזהה
  getInvoiceById(invoiceId: number): Observable<any> {
    const params = new HttpParams().set('invoiceId', invoiceId.toString());

    return this.http.get<any>(`${this.apiUrl}/getInvoice`, { params });
  }

  /* getInvoices(page: number, pageSize: number = 30): Observable<RamInvoices[]> {
     return this.http.get<RamInvoices[]>(`${this.apiUrl}/getInvoices?page=${page}&pageSize=${pageSize}`);*/

  getInvoices(filters: any = {}, page: number, pageSize: number): Observable<NetzInvoices[]> {
    let params = new HttpParams()
      .set('skip', ((page - 1) * pageSize).toString())
      .set('take', pageSize.toString());

    if (filters.searchSupNum) {
      params = params.set('searchSupNum', filters.searchSupNum);
    }
    if (filters.searchIvNum) {
      params = params.set('searchIvNum', filters.searchIvNum);
    }
    if (filters.selectedDate) {
      params = params.set('selectedDate', filters.selectedDate);
    }
    if (filters.selectedStatus) {
      params = params.set('selectedStatus', filters.selectedStatus);
    }
    console.log("Sending request with params:", params.toString());
    return this.http.get<NetzInvoices[]>(`${this.apiUrl}/getInvoices`, { params });
  }

  getInvoice(): Observable<any> {
    return this.http.get<any>(this.apiUrl);
  }

  getInvoiceStages(invoiceId: number): Observable<NetzStagesPerIv[]> {
    return this.http.get<NetzStagesPerIv[]>(`${this.apiUrl}/getIvStages/${invoiceId}/stages`);
  }

  markInvoiceAsDone(body: { Id: number }) {
    return this.http.post(`${this.apiUrl}/markAsDone`, body);
  }
}
