import { Component, Input, OnInit } from '@angular/core';
import { NgxEchartsDirective, provideEcharts } from 'ngx-echarts';
import { CardNumbersComponent } from '../card-numbers/card-numbers.component';
import { CommonModule } from '@angular/common';
import { RenderChartComponent } from '../render-chart/render-chart.component';
import { MetricGeneralUIComponent } from '../metric-general-ui/metric-general-ui.component';
import { RouterModule } from '@angular/router';
import { AuthService } from '../../services/auth.service';


@Component({
  selector: 'app-industrial-activities',
  standalone: true,
  imports: [
    RouterModule,
    NgxEchartsDirective,
    CardNumbersComponent,
    CommonModule,
    RenderChartComponent,
    MetricGeneralUIComponent

  ],
  templateUrl: './industrial-activities.component.html',
  styleUrl: './industrial-activities.component.scss',
  providers: [provideEcharts()]
})
export class IndustrialActivitiesComponent implements OnInit {
  ngOnInit(): void {
    this.authService.hasRole(['Admin', 'DataEntry']).subscribe((isAllowedToEdit) => {
      this.isAllowedToEdit = isAllowedToEdit;
    })
  }

  @Input() sectionData: any = {} as any;
  constructor(private authService: AuthService) {


  }
  isAllowedToEdit = false;
  staticId = 'MiningfacilitiesByActivityId';

}
