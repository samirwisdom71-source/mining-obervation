import { Component } from '@angular/core';
import { PageMappingService } from '../../../services/page-mapping-service.service';
import { RouterModule } from '@angular/router';
import { MetricGeneralMangmentComponent } from '../../../shared/metric-general-mangment/metric-general-mangment.component';

@Component({
  selector: 'app-minerals-section-two',
  standalone: true,
  imports: [RouterModule, MetricGeneralMangmentComponent],
  templateUrl: './minerals-section-two.component.html',
  styleUrl: './minerals-section-two.component.scss'
})
export class MineralsSectionTwoComponent {
  sectionId = ''

  constructor(private pageMappingService: PageMappingService) {

  }
  ngOnInit(): void {
    this.sectionId = this.pageMappingService.getStaticId("MineralsSectionTwo")

  }
}
