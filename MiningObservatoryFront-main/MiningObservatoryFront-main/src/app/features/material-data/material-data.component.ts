import { Component, OnInit } from '@angular/core';
import { CardNumbersComponent } from '../../shared/card-numbers/card-numbers.component';
import { MaterialCardComponent } from '../../shared/material-card/material-card.component';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { MiningAreasComponent } from './mining-areas/mining-areas.component';
import { PageHeaderComponent } from '../../shared/page-header/page-header.component';
import { IPaginator } from '../../models/paginator.model';
import { mineral } from '../../models/minerals.model';
import { MineralsService } from '../../services/minerals.service';
import { environment } from '../../../environments/environment.development';
import { PageHeaderDto } from '../../models/static.model';
import { PageMappingService } from '../../services/page-mapping-service.service';
import { SectionService } from '../../services/section.service';
import { MetricGeneralUIComponent } from '../../shared/metric-general-ui/metric-general-ui.component';
import { AuthService } from '../../services/auth.service';
import { FooterComponent } from '../../shared/footer/footer.component';
import { CarouselModule } from 'primeng/carousel';
import { TranslateModule } from '@ngx-translate/core';
@Component({
  selector: 'app-material-data',
  standalone: true,
  imports: [
    CardNumbersComponent,
    MaterialCardComponent,
    RouterModule,
    MiningAreasComponent,
    PageHeaderComponent,
    MetricGeneralUIComponent,
    FooterComponent,
    CarouselModule,
    TranslateModule
  ],
  templateUrl: './material-data.component.html',
  styleUrl: './material-data.component.scss'
})
export class MaterialDataComponent implements OnInit {
  apiurl = environment.base_url;
  pageHeader = {} as PageHeaderDto;
  responsiveOptions = {} as any
  goToAllMatrials() {
    this.router.navigate(['/all-materials']);
  }


  mineralsList = [] as mineral[]
  constructor(
    private router: Router,
    private route: ActivatedRoute,
    private authService: AuthService,
  ) {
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
  staticId = "RawMaterialsId"
  pageNumber = 1;
  page_size = 5;
  paginator = {} as IPaginator;
  isAllowedToEdit = false;
  RawMaterialsData = {} as any;

  ngOnInit(): void {
    this.route.data.subscribe((data) => {
      const viewbag = data['viewbag'] || {};
      const { RawMaterialsData, MineralsData, pageheader } = viewbag;
      this.pageHeader = pageheader?.result || {} as PageHeaderDto;
      this.mineralsList = MineralsData?.data || [];
      this.RawMaterialsData = RawMaterialsData || {};
    })
    this.authService.hasRole(['Admin', 'DataEntry']).subscribe(isAllowed => {
      this.isAllowedToEdit = isAllowed;
    });
  }
}
