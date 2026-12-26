import { Component, Input, OnDestroy, OnInit } from '@angular/core';
import { FormGroup, FormBuilder, FormArray, Validators, FormsModule, ReactiveFormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { Graph, Card } from '../../models/sections.model';
import { GraphicPublisherService } from '../../services/graphic-publisher.service';
import { SectionService } from '../../services/section.service';
import { RouterModule } from '@angular/router';
import { ChartComponent } from '../chart/chart.component';
import { DynamicChartComponent } from '../dynamic-chart/dynamic-chart.component';
import { CommonModule } from '@angular/common';
import { TooltipModule } from 'primeng/tooltip';
import { TranslateModule } from '@ngx-translate/core';
import { Subject, takeUntil } from 'rxjs';

@Component({
  selector: 'app-metric-general-mangment',
  standalone: true,
  imports: [RouterModule, TooltipModule, TranslateModule, CommonModule, FormsModule, ChartComponent, ReactiveFormsModule, DynamicChartComponent],
  templateUrl: './metric-general-mangment.component.html',
  styleUrl: './metric-general-mangment.component.scss'
})
export class MetricGeneralMangmentComponent implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();
  showChangeAlert = false;
  sectionData: any = {
    title: "",
    description: "",
  } as any;
  graph = {} as any;
  @Input() staticPageId: string | null = null;
  MetricCardFormTable!: FormGroup;
  constructor(
    private fb: FormBuilder, private toasterService: ToastrService,
    private graphicPublisherService: GraphicPublisherService,
    private sectionService: SectionService

  ) {

  }
  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
  ngOnInit(): void {
    this.MetricCardFormTable = this.fb.group({
      rows: this.fb.array([]),
    });
    this.graphicPublisherService.graphObservable$.pipe(takeUntil(this.destroy$)).subscribe((graph: Graph) => {
      this.graph = graph;
    })
    // this.graphicPublisherService.graphObservable$.pipe(takeUntil(this.destroy$), skip(3)).subscribe((graph: Graph) => {
    //   this.showChangeAlert = true;
    // })

    this.graphicPublisherService.graphTitleSubObservable$.pipe(takeUntil(this.destroy$)).subscribe((title: any) => {
      this.graph.grapTitleConfig = title;
    })
    this.graphicPublisherService.graphLegendSubObservable$.pipe(takeUntil(this.destroy$)).subscribe((legend: any) => {
      this.graph.legendConfig = legend;
    })
    this.sectionService.getSectionData(this.staticPageId).subscribe((res) => {
      this.sectionData = res;
      this.remainingTitleCharacters = this.sectionData.title.length;
      this.remainingDescCharacters = this.sectionData.description.length;
      this.sectionData.cards.forEach((card: any) => {
        const row = this.fb.group({
          mainTitle: [card.mainTitle, Validators.required],
          mainTitleEn: [card.mainTitleEn, Validators.required],
          subTitle: [card.subtitle, Validators.required],
          subTitleEn: [card.subtitleEn, Validators.required],
          value: [card.value, [Validators.required, Validators.min(1)]], // Must be at least 1
        });
        this.rows.push(row);
      });
    })

  }
  isEditMode = false;
  selectRowIndex = 0;
  hasUnsavedChanges = false;
  cardList = [{ mainTitel: "", subTitel: "", numbers: 0 }] as any[];
  get rows(): FormArray {
    return this.MetricCardFormTable.get('rows') as FormArray;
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

  addMetricCard() {
    if (this.rows.length >= 3) {
      this.toasterService.warning("لقد بلغت الحد الاقصي من البطاقات");
      return;
    }
    if (this.MetricCardFormTable.valid) {
      this.hasUnsavedChanges = true;
      const row = this.fb.group({
        mainTitle: ['', Validators.required],
        mainTitleEn: ['', Validators.required],
        subTitle: ['', Validators.required],
        subTitleEn: ['', Validators.required],
        value: [0, [Validators.required, Validators.min(1)]], // Must be at least 1
      });
      this.rows.push(row);
      this.selectRowIndex = Object.keys(row.controls).length - 1;
      this.isEditMode = true;
    } else {
      this.toasterService.warning("اكمل الصف الحالي قبل البدء في صف أخر");
    }
  }
  DeleteMetricCard(index: number) {
    this.hasUnsavedChanges = true;
    this.rows.removeAt(index);
  }
  saveChanges() {
    if (this.graph.chartType == "LabelBarChart" || this.graph.chartType == 'line-stack' || this.graph.chartType == 'SelfComparativeTimeBarChart' || this.graph.chartType == 'SelfComparativeTimeBarChartHorizontalType') {
      this.sectionService.createSectionsWithBarLabelChart({
        title: this.sectionData.title,
        titleEn: this.sectionData.titleEn,
        description: this.sectionData.description,
        descriptionEn: this.sectionData.descriptionEn,
        cards: [...this.MetricCardFormTable.value.rows] as Card[],
        graph: [{ ...this.graph, GrapRawData: JSON.stringify(this.graph.rows), }],
      }, this.staticPageId).subscribe((res) => {
        // this.showChangeAlert = false;
        this.toasterService.success("تم حفظ البيانات بنجاح");
      })
    }
    else {
      this.sectionService.createSections({
        title: this.sectionData.title,
        titleEn: this.sectionData.titleEn,
        description: this.sectionData.description,
        descriptionEn: this.sectionData.descriptionEn,
        cards: [...this.MetricCardFormTable.value.rows] as Card[],
        graph: [{ ...this.graph, GrapRawData: JSON.stringify(this.graph.rows), }],
      } as any, this.staticPageId).subscribe((res) => {
        // this.showChangeAlert = false;
        this.toasterService.success("تم حفظ البيانات بنجاح");
      })
    }

  }




  maxTitleCharacters = 60;
  remainingTitleCharacters = 0;

  updateRemainingNameCharacters() {
    this.remainingTitleCharacters = this.sectionData.title.length;
  }


  maxDescCharacters = 400;
  remainingDescCharacters = 0;
  updateRemainingDescCharacters() {
    this.remainingDescCharacters = this.sectionData.description.length;
  }

}
