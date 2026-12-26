import { Component, OnInit } from '@angular/core';
import { FormArray, FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { ChartComponent } from '../../../../shared/chart/chart.component';
import { PageMappingService } from '../../../../services/page-mapping-service.service';
import { ToastrService } from 'ngx-toastr';
import { GraphicPublisherService } from '../../../../services/graphic-publisher.service';
import { SectionService } from '../../../../services/section.service';
import { Card, Graph } from '../../../../models/sections.model';
import { DynamicChartComponent } from '../../../../shared/dynamic-chart/dynamic-chart.component';
import { MetricGeneralMangmentComponent } from '../../../../shared/metric-general-mangment/metric-general-mangment.component';
import { TranslateModule } from '@ngx-translate/core';

@Component({
  selector: 'app-licensed-mining-establishments',
  standalone: true,
  imports: [RouterModule, MetricGeneralMangmentComponent, FormsModule, ChartComponent, ReactiveFormsModule, DynamicChartComponent, TranslateModule],
  templateUrl: './licensed-mining-establishments.component.html',
  styleUrl: './licensed-mining-establishments.component.scss'
})
export class LicensedMiningEstablishmentsComponent implements OnInit {
  sectionData: any = {
    title: "",
    description: "",
  } as any;
  graph = {} as any;

  staticPageId: string | null = null;
  MetricCardFormTable!: FormGroup;
  constructor(
    private pageMappingServiceService: PageMappingService,
    private fb: FormBuilder, private toasterService: ToastrService,
    private graphicPublisherService: GraphicPublisherService,
    private sectionService: SectionService



  ) {
    this.staticPageId = this.pageMappingServiceService.getStaticId("MiningFacilityData");
  }
  ngOnInit(): void {
    this.MetricCardFormTable = this.fb.group({
      rows: this.fb.array([]),
    });
    this.graphicPublisherService.graphObservable$.subscribe((graph: Graph) => {
      this.graph = graph;
    })
    this.graphicPublisherService.graphTitleSubObservable$.subscribe((title: any) => {
      this.graph.grapTitleConfig = title;
    })
    this.sectionService.getSectionData(this.staticPageId).subscribe((res) => {
      this.sectionData = res;
      this.remainingNameCharacters = this.sectionData.title.length;
      this.remainingDescCharacters = this.sectionData.description.length;
      this.sectionData.cards.forEach((card: any) => {
        const row = this.fb.group({
          mainTitle: [card.mainTitle, Validators.required],
          subTitle: [card.subtitle, Validators.required],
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
        subTitle: ['', Validators.required],
        value: [0, [Validators.required, Validators.min(1)]], // Must be at least 1
      });
      this.rows.push(row);
      this.selectRowIndex = this.rows.length - 1;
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
        description: this.sectionData.description,
        cards: [...this.MetricCardFormTable.value.rows] as Card[],
        graph: [{ ...this.graph, GrapRawData: JSON.stringify(this.graph.rows), }],
      }, this.staticPageId).subscribe((res) => {
        this.toasterService.success("تم حفظ البيانات بنجاح");
      })
    }
    else {
      this.sectionService.createSections({
        title: this.sectionData.title,
        description: this.sectionData.description,
        cards: [...this.MetricCardFormTable.value.rows] as Card[],
        graph: [{ ...this.graph, GrapRawData: JSON.stringify(this.graph.rows), }],


      } as any, this.staticPageId).subscribe((res) => {
        this.toasterService.success("تم حفظ البيانات بنجاح");
      })
    }

  }



  maxNameCharacters = 30;
  remainingNameCharacters = 0;

  updateRemainingNameCharacters() {

    this.remainingNameCharacters = this.sectionData.title.length;
  }


  maxDescCharacters = 400;
  remainingDescCharacters = 0;

  updateRemainingDescCharacters() {
    this.remainingDescCharacters = this.sectionData.description.length;
  }

}
