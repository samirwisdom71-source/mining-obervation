import { Injectable } from '@angular/core';
import { AddNewsDto } from '../models/news.model';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment.development';

@Injectable({
  providedIn: 'root'
})
export class NewsService {
  url = environment.base_url;
  constructor(private http: HttpClient) { }
  addNews(model: FormData) {
    return this.http.post<any>(this.url + 'News', model);
  }
  updateNews(model: any) {
    return this.http.put<any>(this.url + 'News', model);
  }
  getById(id: number) {
    return this.http.get<any>(this.url + `News/${id}`);
  }
  getByIdForLang(id: number) {
    return this.http.get<any>(this.url + `News/NewByIdUI/${id}`);
  }
  getLatestNews() {
    return this.http.get<any>(this.url + "News/GetLatestNews");
  }
  DeleteNews(id: number) {
    return this.http.delete<any>(this.url + `News/DeleteNews/${id}`);
  }

  ToggleNewsVisibility(id: number, status: boolean) {
    return this.http.put<any>(this.url + `News/ToggleNewsVisibility/${id}?status=${status}`, {});
  }
  GetPagedNews(pageNumber: number, pageSize: number) {
    return this.http.get<any>(this.url + `News?pageNumber=${pageNumber}&pageSize=${pageSize}`);
  }
  GetPagedApprovedNews(pageNumber: number, pageSize: number) {
    return this.http.get<any>(this.url + `News/ApprovedNews?pageNumber=${pageNumber}&pageSize=${pageSize}`);
  }


}
