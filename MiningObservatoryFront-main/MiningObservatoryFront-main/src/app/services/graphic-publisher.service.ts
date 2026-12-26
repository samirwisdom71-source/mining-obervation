import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { Graph } from '../models/sections.model';

@Injectable({
  providedIn: 'root'
})
export class GraphicPublisherService {
  graphSub = new BehaviorSubject<Graph>({} as Graph)
  complexGraphSub = new BehaviorSubject<Graph>({} as Graph)
  graphTitleSub = new BehaviorSubject<any>({} as Graph)
  graphLegendSub = new BehaviorSubject<any>({} as Graph)
  graphObservable$ = this.graphSub.asObservable();
  graphTitleSubObservable$ = this.graphTitleSub.asObservable();
  graphLegendSubObservable$ = this.graphLegendSub.asObservable();
  complexGraphObservable$ = this.graphSub.asObservable();
  constructor() { }
}
