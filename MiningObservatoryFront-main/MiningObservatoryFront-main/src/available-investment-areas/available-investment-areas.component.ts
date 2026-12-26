import { Component, OnDestroy, OnInit } from '@angular/core';
import maplibregl from 'maplibre-gl';
import { FooterComponent } from '../app/shared/footer/footer.component';
import { TranslateModule } from '@ngx-translate/core';


@Component({
  selector: 'app-available-investment-areas',
  standalone: true,
  imports: [FooterComponent, TranslateModule],
  templateUrl: './available-investment-areas.component.html',
  styleUrl: './available-investment-areas.component.scss',

})
export class AvailableInvestmentAreasComponent implements OnInit, OnDestroy {
  map: maplibregl.Map;

  constructor() {


  }
  ngOnInit(): void {
    this.initializeMap();
  }
  zoomIn(): void {
    const currentZoom = this.map.getZoom();
    this.map.zoomTo(currentZoom + 1); // Zoom in by 1 level
  }
  // Method to zoom out
  zoomOut(): void {
    const currentZoom = this.map.getZoom();
    this.map.zoomTo(currentZoom - 1); // Zoom out by 1 level
  }

  initializeMap() {
    try {
      this.map = new maplibregl.Map({
        container: 'map',
        style: 'https://api.maptiler.com/maps/streets/style.json?key=get_your_own_OpIi9ZULNHzrESv6T2vL', // Map style URL
        center: [56.341150, 25.276987], // Fujairah coordinates
        zoom: 11,
        locale: 'ar',
      });
      // Custom marker
      const markerElement = document.createElement('div');
      markerElement.innerHTML = `
     <div style="width: 50px; height: 50px; border-radius: 50%;border:5px white solid; overflow: hidden; cursor: pointer;">
       <img style="width: 100%; height: 100%;" src="/images/news4.jpg" alt="Fujairah">
     </div>`;

      const marker = new maplibregl.Marker({ element: markerElement })
        .setLngLat([56.341150, 25.276987]) // Fujairah coordinates
        .addTo(this.map);

      // Popup
      const popup = new maplibregl.Popup({
        closeButton: false,
        closeOnClick: false,
      }).setHTML(`
     <div>
       <h3 class="text-lg font-bold text-center">منشأة رقم 1</h3>
       <br>
       <p>
         Lorem ipsum dolor sit amet consectetur adipisicing elit. Aperiam eaque nemo atque
         itaque debitis ipsa aut nihil. Nemo facilis sed nam omnis amet, doloremque incidunt! Iure eos perferendis ipsum
         id.
       </p>
     </div>`);
      marker.setPopup(popup);
    } catch (error) {
      console.warn('RTL plugin initialization skipped: ', error);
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

}