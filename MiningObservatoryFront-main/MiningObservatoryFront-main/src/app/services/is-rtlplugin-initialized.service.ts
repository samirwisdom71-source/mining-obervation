import { Injectable } from '@angular/core';
import maplibregl from 'maplibre-gl';

@Injectable({
  providedIn: 'root'
})
export class IsRTLPluginInitializedService {

  private isRTLPluginInitialized = false;

  constructor() {

  }

  // private initializeRTLPlugin() {

  //   if (maplibregl.getRTLTextPluginStatus() === 'unavailable') {
  //     maplibregl.setRTLTextPlugin(
  //       'https://api.mapbox.com/mapbox-gl-js/plugins/mapbox-gl-rtl-text/v0.2.3/mapbox-gl-rtl-text.js',
  //       true // lazy load
  //     );
  //     this.isRTLPluginInitialized = true;
  //   }
  // }

  // createMap(container: string, longitude: number, latitude: number, zoom: number): maplibregl.Map {
  //   return new maplibregl.Map({
  //     container,
  //     style: 'https://api.maptiler.com/maps/streets/style.json?key=get_your_own_OpIi9ZULNHzrESv6T2vL',
  //     center: [longitude, latitude],
  //     zoom,
  //   });
  // }
}
