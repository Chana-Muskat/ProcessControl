import { HttpClient } from "@angular/common/http";
import { Component } from '@angular/core';

@Component({
  selector: 'netzerMenu',
  templateUrl: './netzerMenu.component.html',
  standalone: false,
  styleUrls: ['./netzerMenu.component.css']
})
export class NetzerMenu {

  title = 'ממשקי נצר מול הפריוריטי';
  selectedButton = '';
  constructor(private http: HttpClient) { }
  // selectedButton: string = 'חשבוניות'; // אפשר להתחיל עם כפתור נבחר

  selectButton(button: string) {
    this.selectedButton = button;
  }

}





