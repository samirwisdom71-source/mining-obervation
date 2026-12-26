import { Injectable } from '@angular/core';
import { environment } from '../../environments/environment.development';
import { HttpClient } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class MineralsService {
  url = environment.base_url;
  constructor(private http: HttpClient) { }
  GetPagedMinerals(pageNumber: number, pageSize: number) {
    return this.http.get<any>(this.url + `Minerals?pageNumber=${pageNumber}&pageSize=${pageSize}`);
  }
  GetPagedMineralsLang(pageNumber: number, pageSize: number) {
    return this.http.get<any>(this.url + `Minerals/PagedMineralsUI?pageNumber=${pageNumber}&pageSize=${pageSize}`);
  }

  getMineralLocal(id: number) {
    return this.http.get<any>(this.url + `Minerals/LocalMineral/${id}`);
  }
  GetMineralsDetails(id: number) {
    return this.http.get<any>(this.url + `Minerals/${id}`);
  }
  CreateMinerals(data: any) {
    return this.http.post<any>(this.url + `Minerals`, data);
  }

  updateMinerals(data: any) {
    return this.http.put<any>(this.url + `Minerals`, data);
  }

  deleteMineral(id: number) {
    return this.http.delete(this.url + `Minerals/${id}`);
  }

}
