import { Component } from '@angular/core';
import { CommonModule, SlicePipe } from '@angular/common';
import { PageHeaderComponent } from '../../shared/page-header/page-header.component';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { CompanyListComponent } from '../company-list/company-list.component';
import { PageHeaderDto } from '../../models/static.model';
import { environment } from '../../../environments/environment.development';
import { FooterComponent } from '../../shared/footer/footer.component';
import { SubstringPipe } from '../../pipes/substring.pipe';
import { TooltipModule } from 'primeng/tooltip';
import { AuthService } from '../../services/auth.service';
import { CarouselModule } from 'primeng/carousel';
import { AvailableInvestmentAreasComponent } from '../../../available-investment-areas/available-investment-areas.component';
import { TranslateModule } from '@ngx-translate/core';
import { DirectionService } from '../../services/direction.service';

@Component({
  selector: 'app-business-sector',
  standalone: true,
  imports: [CommonModule, PageHeaderComponent,
    RouterModule,
    CompanyListComponent,
    FooterComponent,
    SubstringPipe,
    SlicePipe,
    TooltipModule,
    CarouselModule,
    TranslateModule,
    AvailableInvestmentAreasComponent
  ],
  templateUrl: './business-sector.component.html',
  styleUrl: './business-sector.component.scss'
})
export class BusinessSectorComponent {
  sectionId = "BusinessSectorPageHeaderId"
  isAllowedToEdit = false;
  investmentOpportunitiesList = [] as any[]
  apiUrl = environment.base_url;
  pageHeader = {} as PageHeaderDto;
  responsiveOptions = [] as any[];
  companyList = [] as any[];
  constructor(private authService: AuthService, private route: ActivatedRoute, private dirService: DirectionService) {
  }
  dir: "rtl" | "ltr";
  ngOnInit(): void {

    this.dirService.direction$.subscribe((dir) => {
      this.dir = dir;
    })

    this.route.data.subscribe((data) => {
      const viewData = data['viewData'] || {};
      this.pageHeader = viewData.headerData?.result || {} as PageHeaderDto;
      this.investmentOpportunitiesList = viewData.investmentOpportunities?.data || [];
      this.companyList = viewData.companies?.data || [];
    })


    this.authService.hasRole(['Admin', 'DataEntry']).subscribe(isAllowed => {
      this.isAllowedToEdit = isAllowed;
    });

    this.responsiveOptions = [
      {
        breakpoint: '1199px',
        numVisible: 4,
        numScroll: 4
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



}
