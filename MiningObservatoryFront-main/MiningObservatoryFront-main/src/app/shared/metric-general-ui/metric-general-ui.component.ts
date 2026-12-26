import { Component, Input, OnDestroy } from '@angular/core';
import jsPDF from 'jspdf';
import { SectionService } from '../../services/section.service';
import { CardNumbersComponent } from '../card-numbers/card-numbers.component';
import { RenderChartComponent } from '../render-chart/render-chart.component';
import { CommonModule } from '@angular/common';
import { TranslateModule } from '@ngx-translate/core';

@Component({
  selector: 'app-metric-general-ui',
  standalone: true,
  imports: [CardNumbersComponent, RenderChartComponent, TranslateModule, CommonModule],
  templateUrl: './metric-general-ui.component.html',
  styleUrl: './metric-general-ui.component.scss'
})
export class MetricGeneralUIComponent implements OnDestroy {
  @Input() sectionData: any = {} as any;
  _staticId: string | null = null;

  @Input() mainPageLink = ''
  @Input() showDetailsBtn = false;
  @Input() set staticId(staticId: string) {
    this._staticId = staticId;
  }
  get staticId(): string {
    return this._staticId;
  }
  constructor(private sectionService: SectionService) {
  }
  ngOnInit(): void {
    // Handle null/undefined sectionData
    if (!this.sectionData || !Object.keys(this.sectionData).length) {
      if (this.staticId) {
        this.sectionService.getSectionDataUI(this.staticId).subscribe((res) => {
          this.sectionData = res || {};
        })
      } else {
        this.sectionData = {};
      }
    }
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

  ngOnDestroy(): void {
    // Dispose of the chart instance when the component is destroyed
    if (this.chartInstance) {
      this.chartInstance.dispose();
    }
  }
}
