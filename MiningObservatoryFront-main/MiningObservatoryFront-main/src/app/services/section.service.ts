import { Injectable } from '@angular/core';
import { environment } from '../../environments/environment.development';
import { HttpClient } from '@angular/common/http';
import { sectionDto } from '../models/sections.model';
import { PageHeaderDto } from '../models/static.model';

@Injectable({
  providedIn: 'root'
})
export class SectionService {
  url = environment.base_url;

  constructor(private http: HttpClient) { }
  getSections() {
    return this.http.get<any>(this.url + 'Sections');
  }
  getSectionData(sectionStaticId: string) {
    return this.http.get<sectionDto>(this.url + `Section/section-data/${sectionStaticId}`);
  }

  getSectionDataUI(sectionStaticId: string) {
    return this.http.get<sectionDto>(this.url + `Section/section-data-ui/${sectionStaticId}`);
  }
  createSections(data: sectionDto, staticId: string) {
    return this.http.post(this.url + `Section/section-data/${staticId}`, data);
  }
  createSectionsWithBarLabelChart(data: any, staticId: string) {
    return this.http.post(this.url + `Section/section-data/${staticId}/LabelBarChart`, data);
  }

  createPageHeader(data: PageHeaderDto) {
    return this.http.put(this.url + `Static/UpdatePageHeader`, data);
  }

  getPageHeader(pageId: string) {
    return this.http.get(this.url + `Static/pageHeader/${pageId}`);
  }

  getPageHeaderUI(pageId: string) {
    return this.http.get(this.url + `Static/pageHeaderUI/${pageId}`);
  }

  createNumberSection(data: any) {
    return this.http.post(this.url + `Section/NumberSection/${data.staticIdentifier}`, data);
  }

  GetNumberSection(staticId: string) {
    return this.http.get(this.url + `Section/GetNumberSection/${staticId}`);
  }
  GetNumberSectionUI(staticId: string) {
    return this.http.get(this.url + `Section/GetNumberSectionUI/${staticId}`);
  }
  DeleteSectionNumber(id: string) {
    return this.http.delete(this.url + `Section/SectionNumber/${id}`);
  }

}
