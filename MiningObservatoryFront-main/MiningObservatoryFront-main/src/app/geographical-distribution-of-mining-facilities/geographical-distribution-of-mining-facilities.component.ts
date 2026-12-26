import { Component, OnDestroy, OnInit, inject } from '@angular/core';
import * as L from 'leaflet';
import { Drawer } from 'primeng/drawer';
import { CompanyService } from '../services/company.service';
import { environment } from '../../environments/environment.development';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';
@Component({
  selector: 'app-geographical-distribution-of-mining-facilities',
  standalone: true,
  imports: [Drawer, CommonModule, TranslateModule, RouterModule],
  templateUrl: './geographical-distribution-of-mining-facilities.component.html',
  styleUrl: './geographical-distribution-of-mining-facilities.component.scss'
})
export class GeographicalDistributionOfMiningFacilitiesComponent implements OnInit, OnDestroy {
  companies = [] as any[]
  apiUrl = environment.base_url;
  map: L.Map;
  markers: L.Marker[] = [];
  constructor(private companyService: CompanyService) {


  }


  ngOnInit(): void {
    this.companyService.GetPagedApprovedCompanyProfiles(1, 10).subscribe((res: any) => {
      this.companies = res.data;
      this.initializeMap(res.data);
    })
  }
  zoomIn(): void {
    this.map.zoomIn();
  }

  // Method to zoom out
  zoomOut(): void {
    this.map.zoomOut();
  }
  ngAfterViewInit(): void {

  }

  initializeMap(companies: any) {
    try {
      // Initialize the map
      this.map = L.map('map').setView([25.276987, 56.341150], 9);

      // Add tile layer
      L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
        attribution: '&copy; OpenStreetMap contributors'
      }).addTo(this.map);

      // Add markers for each company
      companies.forEach((company: any) => {
        const customIcon = L.divIcon({
          className: 'custom-marker',
          html: `
            <div style="width: 50px; height: 50px; border-radius: 50%; border: 5px white solid; overflow: hidden; cursor: pointer;">
              <img style="width: 100%; height: 100%;" src='${this.apiUrl}Static/company?imageName=${company.profileImage}' alt="${company.companyName}">
            </div>
          `,
          iconSize: [50, 50],
          iconAnchor: [25, 25]
        });

        const marker = L.marker([company.latitude, company.longitude], { icon: customIcon })
          .addTo(this.map);

        marker.on('click', () => {
          this.onMarkerClick(company.id);
        });

        this.markers.push(marker);
      });

    } catch (error) {
      console.error('Error initializing map:', error);
    }
  }
  ngOnDestroy(): void {

    if (this.map) {
      this.map.remove();
      const element = document.getElementById('map');
      if (element) {
        element.remove(); // Removes the entire element from the DOM
      }
    }
  }
  selectedCompany: any;
  onMarkerClick(id: string) {
    this.isSidebarVisiable = !this.isSidebarVisiable;
    this.selectedCompany = this.companies.find(x => x.id == id)

  }
  isSidebarVisiable = false;

}
