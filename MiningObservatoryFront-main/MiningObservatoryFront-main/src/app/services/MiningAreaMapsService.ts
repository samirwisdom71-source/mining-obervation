import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment.development';
@Injectable({
  providedIn: 'root'
})
export class MiningAreaMapsService {
  apiUrl = environment.base_url;


  constructor(private http: HttpClient) { }

  // Create (Add new mining area map)
  createMiningAreaMap(formData: FormData): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}MiningAreaMaps`, formData);
  }

  // Update (Edit mining area map)
  updateMiningAreaMap(id: number, formData: FormData): Observable<any> {
    return this.http.put<any>(`${this.apiUrl}MiningAreaMaps/${id}`, formData);
  }

  // (اختياري) لو تريد تجيب كل الخرائط لاحقاً
  getAllMaps(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}MiningAreaMaps`);
  }

  // (اختياري) لو تريد تجيب خريطة واحدة بالتفصيل
  getMapById(id: number): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}MiningAreaMaps/${id}`);
  }

  // (اختياري) حذف خريطة
  deleteMap(id: number): Observable<any> {
    return this.http.delete<any>(`${this.apiUrl}MiningAreaMaps/${id}`);
  }
}
