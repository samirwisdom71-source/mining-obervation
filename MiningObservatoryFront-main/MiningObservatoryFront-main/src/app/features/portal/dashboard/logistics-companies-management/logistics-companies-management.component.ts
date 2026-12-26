import { Component, OnInit } from '@angular/core';
import { FormArray, FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { Card, Graph, sectionDto } from '../../../../models/sections.model';
import { ToastrService } from 'ngx-toastr';
import { GraphicPublisherService } from '../../../../services/graphic-publisher.service';
import { PageMappingService } from '../../../../services/page-mapping-service.service';
import { SectionService } from '../../../../services/section.service';
import { ChartComponent } from '../../../../shared/chart/chart.component';
import { DynamicChartComponent } from '../../../../shared/dynamic-chart/dynamic-chart.component';
import { MetricGeneralMangmentComponent } from '../../../../shared/metric-general-mangment/metric-general-mangment.component';
import { TranslateModule } from '@ngx-translate/core';

@Component({
  selector: 'app-logistics-companies-management',
  standalone: true,
  imports: [MetricGeneralMangmentComponent, RouterModule, DynamicChartComponent, TranslateModule],
  templateUrl: './logistics-companies-management.component.html',
  styleUrl: './logistics-companies-management.component.scss'
})
export class LogisticsCompaniesManagementComponent implements OnInit {

  sectionId = ''
  constructor(private pageMappingService: PageMappingService) {
  }
  ngOnInit(): void {
    this.sectionId = this.pageMappingService.getStaticId("LogisticsCompaniesDataSectionId");
  }
}
