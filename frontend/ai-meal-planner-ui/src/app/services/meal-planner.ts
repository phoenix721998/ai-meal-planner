import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class MealPlannerService {
  private apiUrl = 'https://localhost:7025/api/MealPlan/generate';

  constructor(private http: HttpClient) {}

  generateMealPlan(request: any): Observable<any> {
    return this.http.post(this.apiUrl, request);
  }
}
