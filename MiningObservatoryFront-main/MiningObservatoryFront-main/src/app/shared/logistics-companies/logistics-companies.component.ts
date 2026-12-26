import { Component, Input, OnInit } from '@angular/core';
import { NgxEchartsDirective, provideEcharts } from 'ngx-echarts';
import { CardNumbersComponent } from '../card-numbers/card-numbers.component';
import { RenderChartComponent } from '../render-chart/render-chart.component';
import { CommonModule } from '@angular/common';
import { MetricGeneralUIComponent } from '../metric-general-ui/metric-general-ui.component';
import { RouterModule } from '@angular/router';
import { AuthService } from '../../services/auth.service';
@Component({
  selector: 'app-logistics-companies',
  standalone: true,
  imports: [
    NgxEchartsDirective,
    CardNumbersComponent,
    CommonModule,
    RenderChartComponent,
    MetricGeneralUIComponent,
    RouterModule
  ],
  templateUrl: './logistics-companies.component.html',
  styleUrl: './logistics-companies.component.scss',
  providers: [provideEcharts()]

})
export class LogisticsCompaniesComponent implements OnInit {
  isAllowedToEdit = false;
  @Input() showDetailsBtn = false;
  constructor(private authService: AuthService) {


  }
  ngOnInit(): void {
    this.authService.hasRole(['Admin', 'DataEntry']).subscribe(isAllowed => {
      this.isAllowedToEdit = isAllowed;
    });
  }
}
