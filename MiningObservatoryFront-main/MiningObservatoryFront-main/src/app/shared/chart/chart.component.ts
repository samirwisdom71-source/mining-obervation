import { CommonModule } from '@angular/common';
import { Component, Input, OnInit, ViewChild } from '@angular/core';
import { FormsModule, NgForm, ReactiveFormsModule } from '@angular/forms';
import { NgxEchartsDirective, provideEcharts } from 'ngx-echarts';
import { FormArray, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { GraphicPublisherService } from '../../services/graphic-publisher.service';
import { Graph, Row } from '../../models/sections.model';
import { DynamicChartComponent } from '../dynamic-chart/dynamic-chart.component';
import { Tabs } from 'primeng/tabs';
import { TranslateModule } from '@ngx-translate/core';
import { ButtonModule } from 'primeng/button';
import { SliderModule } from 'primeng/slider';
import { InputTextModule } from 'primeng/inputtext';
import { InputNumberModule } from 'primeng/inputnumber';
import { clearStorage } from 'mapbox-gl';

@Component({
  selector: 'app-chart',
  standalone: true,
  imports: [
    NgxEchartsDirective,
    TranslateModule,
    SliderModule,
    FormsModule,
    CommonModule,
    ReactiveFormsModule,
    DynamicChartComponent,
    Tabs,
    InputTextModule,
    ButtonModule,
    InputNumberModule
  ],
  templateUrl: './chart.component.html',
  styleUrl: './chart.component.scss',
  providers: [provideEcharts()]
})
export class ChartComponent implements OnInit {
  @ViewChild('configTitleForm') configTitleForm!: NgForm;
  fontsize = 18;
  lineStackChartOpthions: any;
  labelBarChartOpthions: any;
  SelfComparativeTimeBarChartOpthions: any;
  SelfComparativeTimeBarChartHorizontalOpthions: any;
  labelBarChartData: any;
  lineStackChartData: any;
  SelfComparativeTimeBarChartData = {} as any;
  SelfComparativeTimeBarChartHorizontalData = {} as any;
  app: any = {};
  ngOnInit(): void {
    this.dataSetForm = this.fb.group({
      rows: this.fb.array([]),
    });
    this.dataSetForm.statusChanges.subscribe((status) => {
      if (status === 'VALID') {
        this.graphicPublisherService.graphSub.next({
          grapTitleConfig: JSON.stringify(this.titleConfig),
          title: this.titleConfig.title,
          titleEn: this.titleConfig.titleEn,
          chartType: this.chartType,
          rows: [...this.dataSetForm.value.rows] as Row[],
        } as any);
        this.chartData = this.dataSetForm.value.rows;
      }
    });
    this.graphicPublisherService.graphObservable$.subscribe((graph: Graph) => {
      if (this.chartType == 'SelfComparativeTimeBarChartHorizontalType') {
        this.SelfComparativeTimeBarChartHorizontalData = graph;
      }
      if (this.chartType == 'line-stack') {
        this.lineStackChartData = graph;
      }
      if (this.chartType == 'LabelBarChart') {
        this.labelBarChartData = graph;
      }
      if (this.chartType == 'SelfComparativeTimeBarChart') {
        this.SelfComparativeTimeBarChartData = graph;
      }
      if (this.chartType == 'line-stack') {
        this.createLineStackChartOption();
      } else if (this.chartType == 'LabelBarChart') {
        this.createLabelBarChartOption();
      } else if (this.chartType == 'SelfComparativeTimeBarChart') {
        this.createTestBarChartOption();
      } else if (this.chartType == 'SelfComparativeTimeBarChartHorizontalType') {
        this.createSelfComparativeTimeBarChartHorizontalOption();
      }
    });

    if (this.chartType != 'LabelBarChart' && this.chartType != 'line-stack' && this.chartType != 'SelfComparativeTimeBarChart' && this.chartType != 'SelfComparativeTimeBarChartHorizontalType') {
      this.chartData.forEach((x: any) => {
        const row = this.fb.group({
          name: [x.name, Validators.required],
          value: [x.value, Validators.required],
        });
        this.rows.push(row);
      });
    }
  }

  dataSetForm!: FormGroup;
  @Input() chartType = 'bar'
  _graph: any;
  @Input() set graph(data: any) {
    this._graph = data;
    this.titleConfig = { ...JSON.parse(data?.grapTitleConfig || '{}') }
    this.legend = { ...JSON.parse(data?.legendConfig || '{}') }

    // Handle legend positioning conflicts
    const titleTop = this.titleConfig.top;
    const legendTop = this.legend.top;
    const titleLeft = this.titleConfig.left;
    const legendLeft = this.legend.left;

    // Check if both are set to top
    const bothAtTop = titleTop === 'top' && legendTop === 'top' && titleLeft === legendLeft;

    // Check if both are set to bottom
    const bothAtBottom = titleTop === 'bottom' && legendTop === 'bottom' && titleLeft === legendLeft;

    if (bothAtTop) {
      // Adjust legend lower
      this.legend.top = '30px';
    }

    if (bothAtBottom) {
      // Adjust legend position
      this.legend.top = '240px';
    }



  }
  get graph() {
    return this._graph;
  }
  get rowsFormArray(): FormArray {
    return this.dataSetForm.get('rows') as FormArray;
  }
  @Input() set chartData(data: any) {
    this._chartData = data;
  }
  _chartData = [] as any[];
  get chartData() {
    return this._chartData;
  }
  legend = {
    top: 'top',
    left: 'left',
    orient: 'horizontal',
    show: true
  };

  chartMeta = {} as any
  hasUnsavedChanges = false;
  selectRowIndex = 0;
  isEditMode = false;
  @Input() pageStaticId: string | null = null;

  constructor(private fb: FormBuilder, private toasterService: ToastrService, private graphicPublisherService: GraphicPublisherService) {
  }















  createLabelBarChartOption(): any {
    this.labelBarChartOpthions = {
      title: {
        text: this.titleConfig.title,
        left: this.titleConfig.left,
        top: this.titleConfig.top,
        textStyle: {
          fontSize: this.titleConfig.fontSize,
          fontWeight: 'bold',
          color: this.titleConfig.color
        }
      },
      tooltip: {
        trigger: 'axis',
        axisPointer: {
          type: 'shadow'
        }
      },
      legend: this.legend.show ? {
        top: this.legend.top,
        left: this.legend.left,
        orient: this.legend.orient
      } : undefined,
      toolbox: {
        show: true,
        orient: 'vertical',
        left: 'right',
        top: 'center',
        feature: {
          mark: { show: true },
          dataView: { show: true, readOnly: false },
          magicType: { show: true, type: ['bar'] },
          restore: { show: true },
          saveAsImage: { show: true }
        }
      },
      xAxis: [
        {
          type: 'category',
          axisTick: { show: false },
          data: this.labelBarChartData?.rows[0].data
        }
      ],
      yAxis: [
        {
          type: 'value'
        }
      ],
      series: [
        ...this.labelBarChartData?.rows.slice(1).map((d: any) => {
          return {
            name: d['name'],
            type: 'bar',
            barGap: 0,
            emphasis: {
              focus: 'series'
            },
            data: d['data']
          }
        }),

      ],

    };
  }
  createTestBarChartOption(): any {

    const { dataset, dimensions } = this.restructureData() as any;

    this.SelfComparativeTimeBarChartOpthions = {
      title: {
        text: this.titleConfig.title,
        left: this.titleConfig.left,
        top: this.titleConfig.top,
        textStyle: {
          fontSize: this.titleConfig.fontSize,
          fontWeight: 'bold',
          color: this.titleConfig.color
        }
      },
      legend: this.legend.show ? {
        top: this.legend.top,
        left: this.legend.left,
        orient: this.legend.orient
      } : undefined,
      dataset: {
        dimensions: dimensions,
        source: [
          ...dataset
        ]
      },
      xAxis: { type: 'category' },
      yAxis: {},
      series: [
        ...Array(dimensions.length - 1).fill({ type: 'bar' })
      ],
    };
  }
  createLineStackChartOption(): any {
    this.lineStackChartData = {
      title: {
        text: this.titleConfig.title,
        left: this.titleConfig.left,
        top: this.titleConfig.top,
        textStyle: {
          fontSize: this.titleConfig.fontSize,
          fontWeight: 'bold',
          color: this.titleConfig.color      // Title color
        }
      },
      legend: this.legend.show ? {
        top: this.legend.top,
        left: this.legend.left,
        orient: this.legend.orient
      } : undefined,
      tooltip: {
        trigger: 'axis'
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
        data: this.lineStackChartData?.rows[0].data
      },
      yAxis: {
        type: 'value'
      },
      series: [
        ...this.lineStackChartData?.rows.slice(1).map((d: any) => {
          return {
            name: d['name'],
            type: 'line',
            stack: 'Total',
            data: d['data']
          }

        })
      ]
    };
  }
  createSelfComparativeTimeBarChartHorizontalOption() {
    // Extract the names and data
    const years = this.SelfComparativeTimeBarChartHorizontalData.rows.filter((item: any) => item.name !== 'name').map((item: any) => item.name);
    const categoryNames = this.SelfComparativeTimeBarChartHorizontalData.rows.find((item: any) => item.name === 'name').data;
    const dataSets = this.SelfComparativeTimeBarChartHorizontalData.rows.filter((item: any) => item.name !== 'name');

    // Prepare the yAxis and series data
    const yAxisData = [...categoryNames].reverse(); // Reverse for proper ordering
    const series = dataSets.map((dataset: any, index: number) => ({
      name: dataset.name,
      type: 'bar',
      data: dataset.data.map(Number).reverse() // Reverse to match yAxis order
    }));

    // Create the ECharts option object
    this.SelfComparativeTimeBarChartHorizontalOpthions = {

      tooltip: {
        trigger: 'axis',
        axisPointer: {
          type: 'shadow'
        }
      },
      legend: this.legend.show ? {
        top: this.legend.top,
        left: this.legend.left,
        orient: this.legend.orient
      } : undefined,
      label: {
        show: true,
        position: 'top', // or 'inside' or 'right' depending on the chart
        fontSize: 14,
        color: '#000', // black color for visibility
        formatter: '{c}' // this means show the value (you can also customize it)
      },
      title: {
        text: this.titleConfig.title,
        left: this.titleConfig.left,
        top: this.titleConfig.top,
        textStyle: {
          fontSize: this.titleConfig.fontSize,
          fontWeight: 'bold',
          color: this.titleConfig.color      // Title color
        }
      },
      grid: {
        left: '3%',
        right: '4%',
        bottom: '3%',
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



















  restructureData() {

    if (!this.SelfComparativeTimeBarChartData || Object.keys(this.SelfComparativeTimeBarChartData).length === 0) {
      return { dimensions: [], dataset: [] };  // Return empty data if chart data is empty
    }

    const names = this.SelfComparativeTimeBarChartData.rows?.find((item: any) => item.name === 'name')?.data || [];
    const years = this.SelfComparativeTimeBarChartData.rows?.filter((item: any) => item.name !== 'name') || [];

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
  deepEqual = (obj1: any, obj2: any): boolean => {
    return JSON.stringify(obj1) === JSON.stringify(obj2);
  };
























  // =========================graph config==================
  titleConfig = {
    top: "",
    left: "",
    color: "",
    title: "",
    titleEn: "",
    fontSize: 0
  }
  // =========================tabType==================
  _tabType = "setValues";
  set tabType(type: string) {
    this._tabType = type;
  }
  get tabType() {
    return this._tabType;
  }

  setTabType(tabpType: string) {
    this.tabType = tabpType;
  }
  // =========================tabType==================
  // =========================config==================
  submitTitleConfig() {

    if (this.configTitleForm.valid) {
      this.configTitleForm.reset(this.configTitleForm.value);
      // Handle legend positioning conflicts
      const titleTop = this.titleConfig.top;
      const legendTop = this.legend.top;
      const titleLeft = this.titleConfig.left;
      const legendLeft = this.legend.left;

      // Check if both are set to top
      const bothAtTop = titleTop === 'top' && legendTop === 'top' && titleLeft === legendLeft;

      // Check if both are set to bottom
      const bothAtBottom = titleTop === 'bottom' && legendTop === 'bottom' && titleLeft === legendLeft;

      if (bothAtTop) {
        // Adjust legend lower
        this.legend.top = '50px';
      }

      if (bothAtBottom) {
        // Adjust legend position
        this.legend.top = '250px';
      }
      this.graphicPublisherService.graphLegendSub.next(JSON.stringify(this.legend))
      this.graphicPublisherService.graphTitleSub.next(JSON.stringify(this.titleConfig))

    }
  }


  submitLegendConfig(form: NgForm) {
    if (form.valid) {
      const formValue = form.value;
      this.legend = {
        left: formValue.legendLeft,
        top: formValue.legendTop,
        orient: formValue.legendOrient,
        show: formValue.legendShow
      };

      // Handle legend positioning conflicts
      const titleTop = this.titleConfig.top;
      const legendTop = this.legend.top;
      const titleLeft = this.titleConfig.left;
      const legendLeft = this.legend.left;

      // Check if both are set to top
      const bothAtTop = titleTop === 'top' && legendTop === 'top' && titleLeft === legendLeft;

      // Check if both are set to bottom
      const bothAtBottom = titleTop === 'bottom' && legendTop === 'bottom' && titleLeft === legendLeft;

      if (bothAtTop) {
        console.log('bothAtTop');
        // Adjust legend lower
        this.legend.top = '50px';
      }

      if (bothAtBottom) {
        // Adjust legend position
        this.legend.top = '250px';
      }

      this.graphicPublisherService.graphLegendSub.next(JSON.stringify(this.legend))
      form.reset(form.value);

    }
  }

  // =========================config==================
  //================simple chart preview create================
  get rows(): FormArray {
    return this.dataSetForm.get('rows') as FormArray;
  }
  ediRow(i: number) {
    this.hasUnsavedChanges = true;
    this.selectRowIndex = i;
    this.isEditMode = true;
  }
  saveNewRow(i: number) {
    this.selectRowIndex = 0;
    this.isEditMode = false;
  }
  addRow() {
    if (this.dataSetForm.valid) {
      this.hasUnsavedChanges = true;
      const row = this.fb.group({
        name: ['', Validators.required],
        value: ['', Validators.required],
      });
      this.rows.push(row);
      this.selectRowIndex = this.rows.length - 1;
      this.isEditMode = true;
    } else {
      this.toasterService.warning("اكمل الصف الحالي قبل البدء في صف أخر");
    }
  }
  DeleteDataSet(index: number) {
    this.hasUnsavedChanges = true;
    this.rows.removeAt(index);
  }
  getChartOption(chartType: string, chartData: any, legend: any): any {
    switch (chartType) {
      case 'pie':
        return {
          title: {
            text: this.titleConfig.title,
            left: this.titleConfig.left,
            top: this.titleConfig.top,
            textStyle: {
              fontSize: this.titleConfig.fontSize,
              fontWeight: 'bold',
              color: this.titleConfig.color      // Title color
            }
          },
          legend: this.legend.show ? {
            top: this.legend.top,
            left: this.legend.left,
            orient: this.legend.orient
          } : undefined,
          tooltip: {
            trigger: 'item'
          },
          series: [
            {
              name: this.titleConfig.title,
              type: 'pie',
              radius: '50%',
              data: this.chartData?.length ? [
                ...this.chartData
              ] : [],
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
      case 'pie-borderRadius':
        return {
          title: {
            text: this.titleConfig.title, // Title text
            // Optional subtitle
            left: this.titleConfig.left,
            top: this.titleConfig.top,       // Position the title (e.g., 'left', 'center', 'right')
            textStyle: {
              fontSize: this.titleConfig.fontSize,
              fontWeight: 'bold',
              color: this.titleConfig.color      // Title color
            }
          },
          legend: this.legend.show ? {
            top: this.legend.top,
            left: this.legend.left,
            orient: this.legend.orient
          } : undefined,
          tooltip: {
            trigger: 'item'
          },
          series: [
            {
              name: this.titleConfig.title,
              type: 'pie',
              radius: ['40%', '70%'],
              avoidLabelOverlap: false,
              itemStyle: {
                borderRadius: 10,
                borderColor: '#fff',
                borderWidth: 2
              },
              label: {
                show: false,
                position: 'center'
              },
              emphasis: {
                label: {
                  show: true,
                  fontSize: this.fontsize,
                  fontWeight: 'bold'
                }
              },
              labelLine: {
                show: false
              },
              data: this.chartData?.length ? [
                ...this.chartData
              ] : []
            }
          ]
        };
      case 'bar':

        return {
          title: {
            text: this.titleConfig.title, // Title text  
            left: this.titleConfig.left,
            top: this.titleConfig.top,          // Position the title (e.g., 'left', 'center', 'right')
            textStyle: {
              fontSize: this.titleConfig.fontSize,
              fontWeight: 'bold',
              color: this.titleConfig.color         // Title color
            }
          },
          xAxis: {
            type: 'category',
            data: this.chartData?.length ? [...this.chartData].map((d: any) => d.name) : []
          },
          tooltip: {
            trigger: 'axis',
            axisPointer: {
              type: 'shadow'
            }
          },

          yAxis: {
            type: 'value'
          },
          series: [
            {
              data: this.chartData?.length ? [...this.chartData].map((d: any) => d.value) : [],
              type: 'bar',
              itemStyle: {
                color: '#5470c6', // Bar color
                borderRadius: [15, 15, 0, 0] // Top-left, top-right, bottom-right, bottom-left
              },
            }
          ]
        }
      default:
        return null;
    }
  }
  selectChartType(type: string) {
    this.chartType = type;
    this.graphicPublisherService.graphSub.next({
      grapTitleConfig: JSON.stringify(this.titleConfig),
      title: this.titleConfig.title,
      titleEn: this.titleConfig.titleEn,
      chartType: this.chartType,
      rows: [...this.dataSetForm.value.rows] as Row[],
    } as any);
    this.chartData = this.dataSetForm.value.rows;
  }
  //===================simple chart preview and create===============

}
