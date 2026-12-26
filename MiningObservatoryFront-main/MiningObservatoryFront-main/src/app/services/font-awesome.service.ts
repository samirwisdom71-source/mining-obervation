import { Injectable } from '@angular/core';
import { environment } from '../../environments/environment';
import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})

export class FontAwesomeService {
  private domain = environment.domain;
  constructor(private http: HttpClient) { }
  getIconByQuery(term: string) {
    let params = new HttpParams()
      .set('query', term)
      .set('limit', 200);

    return this.http.get(this.domain + 'icons', {
      params: params,
      withCredentials: true
    });
  }
}
export interface AutoCompleteCompleteEvent {
  originalEvent: Event;
  query: string;
}