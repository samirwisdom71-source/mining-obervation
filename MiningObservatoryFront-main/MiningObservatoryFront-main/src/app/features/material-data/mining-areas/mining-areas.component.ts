import { Component } from '@angular/core';
import { RouterModule } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';
import { Drawer } from 'primeng/drawer';
import { MiningAreaMapsService } from '../../../services/MiningAreaMapsService';
import { environment } from '../../../../environments/environment.development';
import { DirectionService } from '../../../services/direction.service';
import { CarouselModule } from 'primeng/carousel';
@Component({
  selector: 'app-mining-areas',
  standalone: true,
  imports: [RouterModule, TranslateModule, Drawer, CarouselModule],
  templateUrl: './mining-areas.component.html',
  styleUrl: './mining-areas.component.scss'
})
export class MiningAreasComponent {
  apiUrl = environment.base_url;
  selectedAreaId: number | null = null;
  visible = false;
  selectedMap = {} as any
  direction: 'rtl' | 'ltr';
  responsiveOptions = [] as any[];
  selectArea(id: number) {
    this.selectedAreaId = id;
    this.selectedMap = this.mapsList.find(map => map.id === id);
    this.visible = true;
  }
  mapsList: any[] = [];

  constructor(private miningAreaMapsService: MiningAreaMapsService, private directionService: DirectionService) {
    this.responsiveOptions = [
      {
        breakpoint: '1199px',
        numVisible: 1,
        numScroll: 1
      },
      {
        breakpoint: '991px',
        numVisible: 2,
        numScroll: 1
      },
      {
        breakpoint: '767px',
        numVisible: 1,
        numScroll: 1
      }
    ];
  }

  ngOnInit(): void {
    this.loadMaps();
    this.directionService.direction$.subscribe((direction) => {
      this.direction = direction;
    });
  }

  loadMaps(): void {
    this.miningAreaMapsService.getAllMaps().subscribe((maps) => {
      this.mapsList = maps;
    });
  }
}
