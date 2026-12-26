import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '../../environments/environment.development';

@Injectable({
  providedIn: 'root'
})
export class CommonService {
  apiUrl = environment.base_url;
  constructor(private http: HttpClient) {

  }

  updatePageHeader(pageIdentifier: string) {
    this.http.put(this.apiUrl + 'Common/UpdatePageHeader', { pageIdentifier: pageIdentifier });
  }
  deleteInquiry(id: number) {
    return this.http.delete(this.apiUrl + `Recommendation/${id}`);
  }
  GetPagedInquiry(pageNumber: number, pageSize: number) {
    return this.http.get<any>(this.apiUrl + `Recommendation?pageNumber=${pageNumber}&pageSize=${pageSize}`);
  }


  sendRecommendation(data: any) {
    return this.http.post(this.apiUrl + 'Recommendation', data);
  }
}
