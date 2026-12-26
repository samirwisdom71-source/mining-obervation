import { Component, ElementRef, ViewChild } from '@angular/core';
import jsPDF from 'jspdf';
import { EChartsOption } from 'echarts';
import { NgxEchartsDirective, provideEcharts } from 'ngx-echarts';
@Component({
  selector: 'app-mining-establishments-by-sector',
  standalone: true,
  imports: [NgxEchartsDirective],
  templateUrl: './mining-establishments-by-sector.component.html',
  styleUrl: './mining-establishments-by-sector.component.scss',
  providers: [provideEcharts()]
})
export class MiningEstablishmentsBySectorComponent {

  posList = [
    'left', 'right', 'top', 'bottom', 'inside', 'insideTop', 'insideLeft', 'insideRight', 'insideBottom', 'insideTopLeft', 'insideTopRight', 'insideBottomLeft', 'insideBottomRight'
  ];

  option: any;
  app: any = {};

  ngOnInit(): void {
    this.app.configParameters = {
      rotate: { min: -90, max: 90 },
      align: { options: { left: 'left', center: 'center', right: 'right' } },
      verticalAlign: { options: { top: 'top', middle: 'middle', bottom: 'bottom' } },
      position: { options: this.posList.reduce((map: any, pos) => { map[pos] = pos; return map; }, {}) },
      distance: { min: 0, max: 100 }
    };

    this.app.config = {
      rotate: 90,
      align: 'left',
      verticalAlign: 'middle',
      position: 'insideBottom',
      distance: 15,
      onChange: this.onConfigChange.bind(this)
    };

    this.createChartOptions();
  }

  createChartOptions(): void {
    const labelOption = {
      show: true,
      position: this.app.config.position,
      distance: this.app.config.distance,
      align: this.app.config.align,
      verticalAlign: this.app.config.verticalAlign,
      rotate: this.app.config.rotate,
      formatter: '-{c} {name|{a}}',
      fontSize: 16,
      rich: { name: {} }
    };

    this.option = {
      tooltip: { trigger: 'axis', axisPointer: { type: 'shadow' } },
      legend: { data: ['الحبل قطاع 1', 'السيجي قطاع 2', 'الطويين قطاع 3'] },
      toolbox: {
        show: true,
        orient: 'vertical',
        left: 'right',
        top: 'center',
        feature: {
          mark: { show: true },
          dataView: { show: true, readOnly: false },
          magicType: { show: true, type: ['line', 'bar', 'stack'] },
          restore: { show: true },
          saveAsImage: { show: true }
        }
      },
      xAxis: [{
        type: 'category',
        axisTick: { show: false },
        data: [2022, 2023, 2024, 2025]
      }],
      yAxis: [{
        type: 'value'
      }],
      series: [
        { name: 'الطويين قطاع 3', type: 'bar', barGap: 0, label: labelOption, emphasis: { focus: 'series' }, data: [5, 6, 6, 8, 9] },
        { name: 'السيجي قطاع 2', type: 'bar', label: labelOption, emphasis: { focus: 'series' }, data: [10, 9, 8, 7, 6] },
        { name: 'الحبل قطاع 1', type: 'bar', label: labelOption, emphasis: { focus: 'series' }, data: [15, 14, 8, 9, 20] },

      ],
    } as EChartsOption;
  }

  onConfigChange(): void {
    const labelOption = {
      rotate: this.app.config.rotate,
      align: this.app.config.align,
      verticalAlign: this.app.config.verticalAlign,
      position: this.app.config.position,
      distance: this.app.config.distance
    };

    // Update the chart with the new label settings
    this.option = {
      ...this.option,
      series: [
        { label: labelOption },
        { label: labelOption },
        { label: labelOption },
        { label: labelOption }
      ]
    };
  }

}
