import { Component, OnInit } from '@angular/core';
import { IndustrialActivitiesComponent } from '../../shared/industrial-activities/industrial-activities.component';
import { MiningWorkforceComponent } from './mining-workforce/mining-workforce.component';
import { MiningEstablishmentsBySectorComponent } from './mining-establishments-by-sector/mining-establishments-by-sector.component';
import { VectorMapComponent } from '../../shared/vector-map/vector-map.component';
import { PageHeaderComponent } from '../../shared/page-header/page-header.component';
import { PageHeaderDto } from '../../models/static.model';
import { MiningFacilitiesComponent } from '../../shared/mining-installations/mining-installations.component';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { GeographicalDistributionOfMiningFacilitiesComponent } from '../../geographical-distribution-of-mining-facilities/geographical-distribution-of-mining-facilities.component';
import { FooterComponent } from '../../shared/footer/footer.component';


@Component({
  selector: 'app-facilities',
  standalone: true,
  imports: [
    IndustrialActivitiesComponent,
    MiningWorkforceComponent,
    RouterModule,
    MiningEstablishmentsBySectorComponent,
    VectorMapComponent,
    PageHeaderComponent,
    MiningFacilitiesComponent,
    GeographicalDistributionOfMiningFacilitiesComponent,
    FooterComponent
  ],
  templateUrl: './facilities.component.html',
  styleUrl: './facilities.component.scss'
})
export class FacilitiesComponent implements OnInit {
  pageHeader = {} as PageHeaderDto;
  MiningfacilitiesByActivityData = {} as any;
  MiningFacilityData = {} as any;
  MiningSectorWorkforceSectionData = {} as any;
  constructor(private route: ActivatedRoute) {
  }
  ngOnInit(): void {
    this.route.data.subscribe((data) => {
      const viewbag = data['viewbag'] || {};
      this.pageHeader = viewbag.pageheader?.result || {} as PageHeaderDto;
      this.MiningFacilityData = viewbag.MiningFacilityData || {};
      this.MiningfacilitiesByActivityData = viewbag.MiningfacilitiesByActivityData || {};
      this.MiningSectorWorkforceSectionData = viewbag.MiningSectorWorkforceSectionData || {};
    })
  }

}
