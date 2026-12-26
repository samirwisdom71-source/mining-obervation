import { Component, AfterViewInit, Output, EventEmitter } from '@angular/core';
import * as L from 'leaflet';

@Component({
    selector: 'app-location-picker',
    standalone: true,
    templateUrl: './location-picker.component.html',
    styleUrls: ['./location-picker.component.scss']
})
export class LocationPickerComponent implements AfterViewInit {
    private map!: L.Map;
    private marker!: L.Marker;

    @Output() locationSelected = new EventEmitter<{ lat: number, lng: number }>();

    ngAfterViewInit(): void {
        // Fix marker icon issue
        const iconRetinaUrl = 'images/location-icon.png';
        const iconDefault = L.icon({
            iconRetinaUrl,
            iconUrl: iconRetinaUrl,
            iconSize: [50, 82],
            iconAnchor: [25, 82],
            popupAnchor: [1, -40],
            tooltipAnchor: [16, -40],
        });
        L.Marker.prototype.options.icon = iconDefault;

        this.map = L.map('map').setView([25.1288, 56.3265], 13); // Fujairah

        L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
            attribution: '&copy; OpenStreetMap contributors'
        }).addTo(this.map);

        this.map.on('click', (e: L.LeafletMouseEvent) => {
            const { lat, lng } = e.latlng;
            this.setMarker(lat, lng);
            this.locationSelected.emit({ lat, lng }); // 🔵 Emit the location to parent
        });
    }

    private setMarker(lat: number, lng: number) {
        if (this.marker) {
            this.marker.setLatLng([lat, lng]);
        } else {
            this.marker = L.marker([lat, lng], { draggable: true }).addTo(this.map);
        }
    }
}
