import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environment';  // ייבוא קובץ הסביבה
import { NetzCars } from '../models/netzer/NetzCars'; 
import { NetzStages } from '../models/netzer/NetzStages';
import { NetzStagesPerCar } from '../models/netzer/NetzStagesPerCar';

@Injectable({
  providedIn: 'root'
})
export class NetzerCarService {
  private apiUrl = `${environment.apiBaseUrl}/NetzCar`;  // השתמש ב-API מתוך קובץ הסביבה

  constructor(private http: HttpClient) { }

  // בקשה לקבלת רכב לפי מזהה
  getCarById(CarId: number): Observable<any> {
    const params = new HttpParams().set('CarId', CarId.toString());

    return this.http.get<any>(`${this.apiUrl}/getCar`, { params });
  }

 
  getCars(filters: any = {}, page: number, pageSize: number): Observable<NetzCars[]> {
    let params = new HttpParams()
      .set('skip', ((page - 1) * pageSize).toString())
      .set('take', pageSize.toString());

    if (filters.searchCarNum) {
      params = params.set('searchCarNum', filters.searchCarNum);
    }
    if (filters.searchEmplNum) {
      params = params.set('searchEmplNum', filters.searchEmplNum);
    }
    if (filters.selectedDate) {
      params = params.set('selectedDate', filters.selectedDate);
    }
    if (filters.selectedStatus) {
      params = params.set('selectedStatus', filters.selectedStatus);
    }
    console.log("Sending request with params:", params.toString());
    return this.http.get<NetzCars[]>(`${this.apiUrl}/getCars`, { params });
  }

  getCar(): Observable<any> {
    return this.http.get<any>(this.apiUrl);
  }

  getCarStages(carId: number): Observable<NetzStagesPerCar[]> {
    return this.http.get<NetzStagesPerCar[]>(`${this.apiUrl}/getCarStages/${carId}/stages`);
  }

  markCarAsDone(body: { Id: number }) {
    return this.http.post(`${this.apiUrl}/markAsDone`, body);
  }
}
