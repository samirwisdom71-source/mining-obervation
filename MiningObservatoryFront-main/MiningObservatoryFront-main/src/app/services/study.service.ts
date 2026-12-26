import { Injectable } from '@angular/core';
import { environment } from '../../environments/environment.development';
import { HttpClient } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class StudyService {
  url = environment.base_url;
  constructor(private http: HttpClient) { }

  createCategory(data: FormData) {
    return this.http.post<any>(this.url + 'Study/StudyCategory', data);
  }
  updateCategory(data: FormData) {
    return this.http.put<any>(this.url + 'Study/StudyCategory', data);
  }
  getStudyCategories() {
    return this.http.get<any>(this.url + 'Study/StudyCategory',);
  }

  createStudy(data: FormData) {
    return this.http.post<any>(this.url + 'Study/AddStudy', data);
  }
  updateStudy(data: FormData) {
    return this.http.put<any>(this.url + 'Study/UpdateStudy', data);
  }

  GetPagedStudies(pageNumber: number, pageSize: number) {
    return this.http.get<any>(this.url + `Study/Studies?pageNumber=${pageNumber}&pageSize=${pageSize}`);
  }

  GetPagedApprovedStudies(pageNumber: number, pageSize: number) {
    return this.http.get<any>(this.url + `Study/ApprovedStudies?pageNumber=${pageNumber}&pageSize=${pageSize}`);
  }

  GetPagedForCategorieyStudies(categoryId: number, pageNumber: number, pageSize: number) {
    return this.http.get<any>(this.url + `Study/Studies/${categoryId}?pageNumber=${pageNumber}&pageSize=${pageSize}`);
  }
  getStudyDetails(id: number) {
    return this.http.get<any>(this.url + `Study/StudyDetails/${id}`);
  }
  getStudyDetailsUI(id: number) {
    return this.http.get<any>(this.url + `Study/StudyDetailsUi/${id}`);
  }
  deleteStudy(id: number) {
    return this.http.delete(this.url + `Study/DeleteStudy/${id}`);
  }
  deleteCategory(id: number) {
    return this.http.delete(this.url + `Study/DeleteCategory/${id}`);
  }
  getCategoryById(id: number) {
    return this.http.get(this.url + `Study/Category/${id}`);
  }
  ToggleStudyVisibility(id: number, status: boolean) {
    return this.http.put(this.url + `Study/ToggleStudyVisibility/${id}?status=${status}`, {});
  }
  downloadAttachment(fileName: string) {
    return this.http.get(this.url + `Study/DownloadAttachment/${fileName}`);
  }
}
