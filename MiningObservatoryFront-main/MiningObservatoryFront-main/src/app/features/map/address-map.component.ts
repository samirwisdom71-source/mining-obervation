import { Component, OnDestroy, OnInit } from '@angular/core';
import * as L from 'leaflet';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-map',
  templateUrl: './address-map.component.html',
  styleUrls: ['./address-map.component.scss'],
  standalone: true,
  imports: [CommonModule]
})
export class AddressMapComponent implements OnInit, OnDestroy {
  Latitude = 25.121356;
  Longitude = 56.334467;
  map: L.Map;
  markers: L.Marker[] = [];

  ngOnInit(): void {
    this.initMap();
  }

  zoomIn(): void {
    this.map.zoomIn();
  }

  zoomOut(): void {
    this.map.zoomOut();
  }

  ngOnDestroy(): void {
    if (this.map) {
      this.map.remove();
      const element = document.getElementById('map');
      if (element) {
        element.remove();
      }
    }
  }

  initMap() {
    try {
      // Initialize the map
      this.map = L.map('map').setView([this.Latitude, this.Longitude], 15);

      // Add tile layer
      L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
        attribution: '&copy; OpenStreetMap contributors'
      }).addTo(this.map);

      // Create custom icon with Font Awesome pin
      const pinIcon = L.divIcon({
        className: 'custom-pin',
        html: '<i class="fas fa-map-marker-alt text-2xl text-red-500"></i>',
        iconSize: [24, 24],
        iconAnchor: [12, 24]
      });

      // Add marker with custom pin icon
      const marker = L.marker([this.Latitude, this.Longitude], { icon: pinIcon })
        .addTo(this.map);

      this.markers.push(marker);

    } catch (error) {
      console.error('Error initializing map:', error);
    }
  }
}
