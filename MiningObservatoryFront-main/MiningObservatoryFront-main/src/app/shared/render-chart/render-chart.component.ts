import { Component, Input, OnDestroy, OnInit } from '@angular/core';
import { Graph } from '../../models/sections.model';
import { NgxEchartsDirective, provideEcharts } from 'ngx-echarts';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';

/** Type for ECharts instance from (chartInit) - avoids depending on echarts namespace */
interface EChartsInstance {
  getDataURL(opts?: { type?: string; pixelRatio?: number; backgroundColor?: string }): string;
}
import { CommonModule } from '@angular/common';
import jsPDF from 'jspdf';
import { RouterModule } from '@angular/router';
import { DirectionService } from '../../services/direction.service';
import { TranslateModule } from '@ngx-translate/core';
import { clearStorage } from 'mapbox-gl';
const labelSettings = {
  rotate: 90,
  align: 'left',
  verticalAlign: 'middle',
  position: 'insideBottom',
  distance: 15
};

const labelOption = {
  show: true,
  position: labelSettings.position,
  distance: labelSettings.distance,
  align: labelSettings.align,
  verticalAlign: labelSettings.verticalAlign,
  rotate: labelSettings.rotate,
  formatter: '{c}  {name|{a}}',
  fontSize: 16,
  fontWeight: 'bold',
  fontFamily: 'Cairo',
  color: '#000',
  rich: {
    name: {}
  }
};


@Component({
  selector: 'app-render-chart',
  standalone: true,
  imports: [NgxEchartsDirective, FormsModule, TranslateModule, CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './render-chart.component.html',
  styleUrl: './render-chart.component.scss',
  providers: [provideEcharts()]
})
export class RenderChartComponent implements OnInit {
  option: any;
  pieChart: any;

  posList = [
    'left', 'right', 'top', 'bottom', 'inside', 'insideTop', 'insideLeft', 'insideRight', 'insideBottom', 'insideTopLeft', 'insideTopRight', 'insideBottomLeft', 'insideBottomRight'
  ];
  app: any = {};
  dir!: "rtl" | "ltr";

  @Input() mainPageLink = ''
  @Input() showDetailsBtn = false;
  labelBarChartData = {} as any;
  barChart = {} as any;
  pieBorderRadius = {} as any;
  testBarChartOptions = {} as any;
  lineStackOptions = {} as any;
  LabelBarChartOptions = {} as any
  SelfComparativeTimeBarChartHorizontalOpthions = {} as any;

  constructor(private dirService: DirectionService) {


  }
  ngOnInit(): void {

    //==================config to be deleted==================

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


    //==================config==================
  }

  legend = {} as any
  chartMeta = {} as any
  _graphs = [] as Graph[]
  _rawGraph: any;

  @Input() set graphs(graphs: Graph[]) {
    this._graphs = graphs;
    this.getChartOption(graphs[0]?.chartType, JSON.parse(graphs[0]?.grapRawData), {}, graphs[0])
  }
  @Input() set RawGraph(rawGraph: any) {
    this._rawGraph = JSON.parse(rawGraph);;
  }
  get RawGraph() {
    return this._rawGraph;
  }
  get graphs() {
    return this._graphs;
  }
  onConfigChange(): void {
    const labelOption = {
      rotate: this.app.config.rotate,
      align: this.app.config.align,
      verticalAlign: this.app.config.verticalAlign,
      position: this.app.config.position,
      distance: this.app.config.distance
    };
  }
  getChartOption(chartType: string, chartData: any, legend: any, graph: any = {}): any {

    this.dirService.direction$.subscribe((dir: any) => {
      this.dir = dir;
      const grapTitleConfig = JSON.parse(graph.grapTitleConfig ?? '{}');
      const legendConfig = JSON.parse(graph.legendConfig ?? '{}');
      // console.log("grapTitleConfiggrapTitleConfig######", grapTitleConfig);
      // console.log("legendConfiglegendConfig##########", legendConfig);


      const normalize = (val: any) => typeof val === 'string' ? val.trim().toLowerCase() : val;

      const titleLeft = normalize(grapTitleConfig?.left ?? 'center');
      const legendLeft = normalize(legendConfig?.left ?? 'center');

      const titleTop = normalize(grapTitleConfig?.top);
      const legendTop = normalize(legendConfig?.top);

      // ✅ Check if both are set to top
      const bothAtTop = titleTop === 'top' && legendTop === 'top' && titleLeft === legendLeft;

      // ✅ Check if both are set to bottom
      const bothAtBottom = titleTop === 'bottom' && legendTop === 'bottom' && titleLeft === legendLeft;

      if (bothAtTop) {
        // Adjust legend lower
        legendConfig.top = 50;

      }

      if (bothAtBottom) {
        // Fully switch to bottom positioning — no top allowed
        legendConfig.top = 340;

      }







      switch (chartType) {
        case 'pie':
          this.pieChart = {
            title: {
              text: (this.dir == 'rtl' ? grapTitleConfig?.['title'] : grapTitleConfig?.['titleEn']) || grapTitleConfig?.['title'],
              left: grapTitleConfig?.left,
              top: grapTitleConfig?.top,
              textStyle: {
                fontSize: grapTitleConfig?.fontSize,
                fontWeight: 'bold',
                fontFamily: 'Cairo',
                color: grapTitleConfig?.color
              }
            },
            legend: {
              left: legendConfig?.left,
              top: legendConfig?.top,
              orient: legendConfig?.orient,
              show: legendConfig?.show
            },
            tooltip: {
              trigger: 'item'
            },

            series: [
              {
                name: this.dir == 'rtl' ? grapTitleConfig?.['title'] : grapTitleConfig?.['titleEn'],
                type: 'pie',
                radius: ['20%', '50%'],  // 👈 smaller radius = smaller pie chart
                data: [...chartData],
                label: {
                  show: true,          // ✅ Show labels on pie slices
                  position: 'outside', // 'inside' or 'center' also work
                  formatter: '{b}: {c}', // {b} = name, {c} = value, {d}% = percent
                  fontSize: 14,
                  fontFamily: 'Cairo',
                  fontWeight: 'bold',
                  color: '#000',
                  backgroundColor: 'rgba(255,255,255,0.6)',
                  borderRadius: 4,
                  padding: [4, 6]
                },
                emphasis: {
                  itemStyle: {
                    shadowBlur: 10,
                    shadowOffsetX: 0,
                    shadowColor: 'rgba(0, 0, 0, 0.5)'
                  }
                }
              }
            ]
          };
          break;

        case 'pie-borderRadius':
          this.pieBorderRadius = {
            title: {
              text: (this.dir == 'rtl' ? grapTitleConfig?.['title'] : grapTitleConfig?.['titleEn']) || grapTitleConfig?.['title'],
              left: grapTitleConfig?.left,
              top: grapTitleConfig?.top,
              textStyle: {
                fontSize: grapTitleConfig?.fontSize,
                fontWeight: 'bold',
                fontFamily: 'Cairo',
                color: grapTitleConfig?.color
              }
            },
            tooltip: {
              trigger: 'item'
            },
            legend: {
              left: legendConfig?.left,
              top: legendConfig?.top,
              orient: legendConfig?.orient,
              show: legendConfig?.show
            },
            series: [
              {
                name: (this.dir == 'rtl' ? grapTitleConfig['title'] : grapTitleConfig['titleEn']) || grapTitleConfig['title'],
                type: 'pie',
                radius: ['20%', '50%'],
                avoidLabelOverlap: false,
                itemStyle: {
                  borderRadius: 10,
                  borderColor: '#fff',
                  borderWidth: 2
                },
                label: {
                  show: true, // ✅ show label!
                  position: 'outside', // 'inside' or 'center' also possible
                  formatter: '{b}: {c}', // {b} = name, {c} = value, {d}% = percentage
                  fontSize: 14,
                  fontWeight: 'bold',
                  fontFamily: 'Cairo',
                  color: '#000',
                  backgroundColor: 'rgba(255,255,255,0.7)',
                  borderRadius: 4,
                  padding: [4, 6]
                },
                emphasis: {
                  label: {
                    show: true,
                    fontSize: 20,
                    fontWeight: 'bold',
                    color: '#000'
                  }
                },
                labelLine: {
                  show: true // ✅ enable lines to connect labels
                },
                data: [...chartData]
              }
            ]
          };
          break;

        case 'bar':
          this.barChart = {

            title: {
              text: (this.dir == 'rtl' ? grapTitleConfig?.['title'] : grapTitleConfig?.['titleEn']) || grapTitleConfig?.['title'],
              left: grapTitleConfig?.left,
              top: grapTitleConfig?.top,
              textStyle: {
                fontSize: grapTitleConfig?.fontSize,
                fontWeight: 'bold',
                fontFamily: 'Cairo',
                color: grapTitleConfig?.color
              }
            },
            // legend: {
            //   data: graph.rows.map((row: any) => row.name),
            //   left: legendConfig?.left,
            //   top: legendConfig?.top,
            //   orient: legendConfig?.orient,
            //   show: legendConfig?.show
            // },
            tooltip: {
              trigger: 'axis',
              axisPointer: {
                type: 'shadow'
              }
            },
            xAxis: {
              type: 'category',
              data: chartData.length > 0 ? [...chartData].map((d: any) => d.name) : []
            },
            yAxis: {
              type: 'value'
            },
            series: [
              {
                data: chartData.length > 0 ? [...chartData].map((d: any) => d.value) : [],
                type: 'bar',
                itemStyle: {
                  color: '#5470c6',
                  borderRadius: [15, 15, 0, 0]
                },
                label: {
                  show: true,
                  position: 'top', // you can also try 'inside', 'insideTop', etc.
                  formatter: '{c} ', // add suffix or use {b}, {c}, {d}% as needed
                  fontSize: 16,
                  fontWeight: 'bold',
                  fontFamily: 'Cairo',
                  color: '#333', // any HEX or RGB value or even 'white'
                  backgroundColor: 'rgba(255, 255, 255, 0.7)', // optional background
                  borderRadius: 4,
                  padding: [4, 6], // top/bottom, left/right padding
                }
              }
            ]
          };
          break;

        case 'LabelBarChart':

          this.LabelBarChartOptions = {
            tooltip: {
              trigger: 'axis',
              axisPointer: {
                type: 'shadow'
              }
            },
            title: {
              text: 'dddd',
              left: grapTitleConfig?.left,
              top: grapTitleConfig?.top,
              textStyle: {
                fontSize: grapTitleConfig?.fontSize,
                fontWeight: 'bold',
                fontFamily: 'Cairo',
                color: grapTitleConfig?.color
              }
            },
            grid: {
              left: '3%',
              right: '4%',
              bottom: '20%',
              top: '20%',
              containLabel: true
            },
            legend: {
              left: legendConfig?.left,
              top: legendConfig?.top,
              orient: legendConfig?.orient,
              show: legendConfig?.show
            },
            toolbox: {
              show: true,
              orient: 'vertical',
              left: 'right',
              top: 'center',
              feature: {
                mark: { show: true },
                dataView: { show: true, readOnly: false },
                // magicType: { show: true, type: ['bar'] },
                // restore: { show: true },
                saveAsImage: { show: true }
              }
            },
            xAxis: [
              {
                type: 'category',
                axisTick: { show: false },
                data: graph.xCategory
              }
            ],
            yAxis: [
              {
                type: 'value'
              }
            ],
            series: graph.dataSetDtos.map((d: any) => ({
              name: d['name'],
              type: 'bar',
              barGap: 0,
              label: labelOption,
              emphasis: {
                focus: 'series'
              },
              data: d['data'].map((v: any) => Number(v)) // تأكد من أن القيم أرقام
            }))
          };
          break;


        case 'line-stack':
          this.lineStackOptions = {
            tooltip: {
              trigger: 'axis'
            },
            title: {
              text: (this.dir == 'rtl' ? grapTitleConfig?.['title'] : grapTitleConfig?.['titleEn']) || grapTitleConfig?.['title'],
              left: grapTitleConfig?.left,
              top: grapTitleConfig?.top,
              textStyle: {
                fontSize: grapTitleConfig?.fontSize,
                fontWeight: 'bold',
                fontFamily: 'Cairo',
                color: grapTitleConfig?.color
              }
            },
            legend: {
              left: legendConfig?.left,
              top: legendConfig?.top,
              orient: legendConfig?.orient,
              show: legendConfig?.show
            },
            grid: {
              left: '3%',
              right: '4%',
              bottom: '3%',
              containLabel: true
            },
            toolbox: {
              feature: {
                saveAsImage: {}
              }
            },
            xAxis: {
              type: 'category',
              boundaryGap: false,
              data: graph?.xCategory || []
            },
            yAxis: {
              type: 'value'
            },
            series: [
              ...graph.dataSetDtos.map((d: any) => {
                return {
                  name: d['name'],
                  type: 'line',
                  stack: 'Total',
                  data: d['data']
                }
              })
            ]
          };
          break;

        case 'SelfComparativeTimeBarChartHorizontalType':
          this.SelfComparativeTimeBarChartHorizontalOpthions = this.createSelfComparativeTimeBarChartHorizontalOption(graph)
          break;
        case 'SelfComparativeTimeBarChart':
          this.testBarChartOptions = this.createTTBarChartOption(graph);
          break;
        default:
          return null;
      }
    })
  }

  restructureData() {
    const names = this.RawGraph?.find((item: any) => item.name === 'name')?.data || [];
    const years = this.RawGraph?.filter((item: any) => item.name !== 'name') || [];
    // Extract dimensions
    const dimensions = ['data', ...years.map((year: any) => year.name)];
    // Transform data
    const dataset = names.map((name: any, index: number) => {
      const result: any = { data: name };
      years.forEach((year: any) => {
        result[year.name] = parseInt(year.data[index], 10) || 0;  // Add fallback if parseInt returns NaN
      });
      return result;  // Ensure you return the result for each name
    });
    return { dimensions, dataset };  // Return the final result
  }

  //============done============
  createTTBarChartOption(graph: any): any {
    const { dataset, dimensions } = this.restructureData() as any;

    const legendConfig = JSON.parse(graph.legendConfig ?? '{}');
    const grapTitleConfig = JSON.parse(graph.grapTitleConfig ?? '{}');
    console.log("grapTitleConfig@@@@@@@@@@@@@@@@@@@@@@@@@@", legendConfig);
    console.log("grapTitleConfig@@@@@@@@@@@@@@@@@@@@@@@@@@", grapTitleConfig);

    const normalize = (val: any) => typeof val === 'string' ? val.trim().toLowerCase() : val;
    const titleLeft = normalize(grapTitleConfig?.left ?? 'center');
    const legendLeft = normalize(legendConfig?.left ?? 'center');

    const titleTop = normalize(grapTitleConfig?.top);
    const legendTop = normalize(legendConfig?.top);


    // ✅ Check if both are set to top
    const bothAtTop = titleTop === 'top' && legendTop === 'top' && titleLeft === legendLeft;

    // ✅ Check if both are set to bottom
    const bothAtBottom = titleTop === 'bottom' && legendTop === 'bottom' && titleLeft === legendLeft;

    if (bothAtTop) {
      // Adjust legend lower
      legendConfig.top = 50;

    }

    if (bothAtBottom || legendConfig.top === '250px') {
      // Fully switch to bottom positioning — no top allowed
      legendConfig.top = 330;

    }


    const labelSettings = {
      rotate: 90,
      align: 'left',
      verticalAlign: 'middle',
      position: 'insideBottom',
      distance: 15
    };
    const labelOption = {
      show: true,
      position: labelSettings.position,
      distance: labelSettings.distance,
      align: labelSettings.align,
      verticalAlign: labelSettings.verticalAlign,
      rotate: labelSettings.rotate,
      formatter: function (params: any) {
        return `${params.value[params.seriesName]} - ${params.seriesName}`;
      },
      fontSize: 14,
      fontWeight: 'bold',
      fontFamily: 'Cairo',
      color: '#000',
      rich: {
        name: {}
      }
    };

    return {
      title: {
        text: (this.dir == 'rtl' ? grapTitleConfig?.['title'] : grapTitleConfig?.['titleEn']) || grapTitleConfig?.['title'],
        left: grapTitleConfig?.left,
        top: grapTitleConfig?.top,
        textStyle: {
          fontSize: grapTitleConfig?.fontSize,
          fontWeight: 'bold',
          fontFamily: 'Cairo',
          color: grapTitleConfig?.color
        }
      },
      legend: {
        left: legendConfig?.left,
        top: legendConfig?.top,
        orient: legendConfig?.orient,
        show: legendConfig?.show
      },
      grid: {
        top: 80,
        bottom: 80,
        left: 60,
        right: 60,
        containLabel: true
      },
      dataset: {
        dimensions: dimensions,
        source: [...dataset]
      },
      xAxis: { type: 'category' },
      yAxis: {},
      series: dimensions.slice(1).map(() => ({
        type: 'bar',
        label: labelOption,
        emphasis: { focus: 'series' },
        barWidth: 30               // ✅ add this to reduce bar size
      }))
    };

  }

  //=================done===============
  createSelfComparativeTimeBarChartHorizontalOption(graph: any) {
    const grapTitleConfig = JSON.parse(graph.grapTitleConfig ?? '{}');
    const legendConfig = JSON.parse(graph.legendConfig ?? '{}');


    const categoryNames = this.RawGraph.find((item: any) => item.name === 'name').data;
    const dataSets = this.RawGraph.filter((item: any) => item.name !== 'name');
    const yAxisData = [...categoryNames].reverse();

    const normalize = (val: any) => typeof val === 'string' ? val.trim().toLowerCase() : val;

    const titleLeft = normalize(grapTitleConfig?.left ?? 'center');
    const legendLeft = normalize(legendConfig?.left ?? 'center');

    const titleTop = normalize(grapTitleConfig?.top);
    const legendTop = normalize(legendConfig?.top);

    // ✅ Check if both are set to top
    const bothAtTop = titleTop === 'top' && legendTop === 'top' && titleLeft === legendLeft;

    // ✅ Check if both are set to bottom
    const bothAtBottom = titleTop === 'bottom' && legendTop === 'bottom' && titleLeft === legendLeft;

    if (bothAtTop) {
      // Adjust legend lower
      legendConfig.top = 50;

    }

    if (bothAtBottom || legendConfig.top === '250px') {
      // Fully switch to bottom positioning — no top allowed
      legendConfig.top = 370;

    }


    const labelOption = {
      show: true,
      position: 'right',
      distance: 10,
      align: 'left',
      verticalAlign: 'middle',
      rotate: 0,
      formatter: function (params: any) {
        return `${params.value} `;
      },
      title: {
        text: (this.dir == 'rtl' ? grapTitleConfig?.['title'] : grapTitleConfig?.['titleEn']) || grapTitleConfig?.['title'],
        left: grapTitleConfig?.left,
        top: grapTitleConfig?.top,
        textStyle: {
          fontSize: grapTitleConfig?.fontSize,
          fontWeight: 'bold',
          fontFamily: 'Cairo',
          color: grapTitleConfig?.color
        }
      },
      legend: {
        left: legendConfig?.left,
        top: legendConfig?.top,
        orient: legendConfig?.orient,
        show: legendConfig?.show
      },
      grid: {
        top: "30%",
        bottom: '30%',
        left: 100,
        right: 100,
        containLabel: true
      }
      ,
      fontSize: 14,
      fontWeight: 'bold',
      fontFamily: 'Cairo',
      color: '#000',
      rich: {
        name: {}
      }
    };

    const series = dataSets.map((dataset: any) => ({
      name: dataset.name,
      type: 'bar',
      data: dataset.data.map(Number).reverse(),
      label: labelOption,
      emphasis: {
        focus: 'series'
      }
    }));

    return {
      tooltip: {
        trigger: 'axis',
        axisPointer: {
          type: 'shadow'
        }
      },
      title: {
        text: (this.dir == 'rtl' ? grapTitleConfig?.['title'] : grapTitleConfig?.['titleEn']) || grapTitleConfig?.['title'],
        left: grapTitleConfig?.left,
        top: grapTitleConfig?.top,
        textStyle: {
          fontSize: grapTitleConfig?.fontSize,
          fontWeight: 'bold',
          fontFamily: 'Cairo',
          color: grapTitleConfig?.color
        }
      },
      legend: {
        left: legendConfig?.left,
        top: legendConfig?.top,
        orient: legendConfig?.orient,
        show: legendConfig?.show
      },
      grid: {
        top: 100,
        bottom: 40,
        left: 40,
        right: 40,
        containLabel: true
      },
      xAxis: {
        type: 'value',
        boundaryGap: [0, 0.01]
      },
      yAxis: {
        type: 'category',
        data: yAxisData
      },
      series: series
    };
  }











  private chartInstance: EChartsInstance | undefined;
  onChartInit(ec: EChartsInstance) {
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
