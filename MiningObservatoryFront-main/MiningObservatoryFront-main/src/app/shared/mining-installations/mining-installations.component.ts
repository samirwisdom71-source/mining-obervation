import { Component, Input, OnInit } from '@angular/core';
import { NgxEchartsDirective, provideEcharts } from 'ngx-echarts';
import jsPDF from 'jspdf';
import { CardNumbersComponent } from '../card-numbers/card-numbers.component';
import { PageMappingService } from '../../services/page-mapping-service.service';
import { SectionService } from '../../services/section.service';
import { CommonModule } from '@angular/common';
import { RenderChartComponent } from '../render-chart/render-chart.component';
import { RouterModule } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { MetricGeneralUIComponent } from '../metric-general-ui/metric-general-ui.component';
@Component({
  selector: 'app-mining-installations',
  standalone: true,
  imports: [
    NgxEchartsDirective,
    CardNumbersComponent,
    CommonModule,
    MetricGeneralUIComponent,
    RenderChartComponent,
    RouterModule

  ],
  templateUrl: './mining-installations.component.html',
  styleUrl: './mining-installations.component.scss',
  providers: [provideEcharts()]
})

export class MiningFacilitiesComponent implements OnInit {
  @Input() sectionData: any = {} as any;
  @Input() showDetailsBtn = false;
  staticId = 'MiningFacilityData';
  isAllowedToEdit = false;
  constructor(private pageMappingServiceService: PageMappingService, private sectionService: SectionService, private authService: AuthService) {
  }
  ngOnInit(): void {
    // Handle null/undefined sectionData
    if (!this.sectionData || !Object.keys(this.sectionData).length) {
      this.sectionService.getSectionDataUI(this.pageMappingServiceService.getStaticId('MiningFacilityData')).subscribe((res) => {
        this.sectionData = res || {};
      })
    }
    this.authService.hasRole(['Admin', 'DataEntry']).subscribe(isAllowed => {
      this.isAllowedToEdit = isAllowed;
    });
  }
  private chartInstance: echarts.ECharts | undefined;
  onChartInit(ec: echarts.ECharts) {
    this.chartInstance = ec;
  }
  exportAsImage() {
    if (this.chartInstance) {
      const imageURI = this.chartInstance.getDataURL({
        type: 'png',
        pixelRatio: 2,
        backgroundColor: '#fff'
      });

      // Create a link element to trigger the download
      const link = document.createElement('a');
      link.href = imageURI;
      link.download = 'chart.png';
      link.click();
    }
  }
  exportAsPDF() {
    if (this.chartInstance) {
      const imageURI = this.chartInstance.getDataURL({
        type: 'png',
        pixelRatio: 2,
        backgroundColor: '#fff'
      });

      // Create a PDF document
      const pdf = new jsPDF();
      pdf.addImage(imageURI, 'PNG', 10, 10, 180, 160); // Adjust positioning as needed

      // Save the PDF
      pdf.save('chart.pdf');
    }
  }
}



