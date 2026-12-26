import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, EventEmitter, Input, OnInit } from '@angular/core';
import { FormArray, FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { NgxEchartsDirective, provideEcharts } from 'ngx-echarts';
import { ToastrService } from 'ngx-toastr';
import { GraphicPublisherService } from '../../services/graphic-publisher.service';
import { Graph, Row } from '../../models/sections.model';
import { debounceTime, Subject } from 'rxjs';
import { TooltipModule } from 'primeng/tooltip';
import { TranslateModule } from '@ngx-translate/core';
interface TableRow {
  label: string;
  [key: string]: any;
}
@Component({
  selector: 'app-dynamic-chart',
  standalone: true,
  imports: [NgxEchartsDirective, FormsModule, TranslateModule, CommonModule, TooltipModule, ReactiveFormsModule],
  templateUrl: './dynamic-chart.component.html',
  styleUrl: './dynamic-chart.component.scss',
  providers: [provideEcharts()]
})
export class DynamicChartComponent implements OnInit {
  // private columnNameInput$: Subject<{ index: number; event: any }> = new Subject();
  _graph = {} as any;
  @Input() set graph(data: any) {
    this._graph = data;
    this.dataSetForm = this.fb.group({
      rows: this.fb.array([]),
    });
    // Parse RawData if it's a JSON string
    const parsedData = JSON.parse(this._graph.grapRawData);
    this.dataToFillTheTable = this.reverseTransformData(parsedData) as any;
  }
  dataSetForm!: FormGroup;

  @Input() chartType = 'LabelBarChart'
  titel = ""

  _chartData = [] as any[];
  @Input() set chartData(data: any) {

    this._chartData = data;
  }
  get chartData() {
    return this._chartData;
  }

  get graph() {

    return this._graph;
  }
  dataToFillTheTable = [] as any[];
  ngOnInit(): void {
    this.dataSetForm = this.fb.group({
      rows: this.fb.array([]),
    });
    this.dataSetForm.statusChanges.subscribe((status) => {
      if (status === 'VALID') {
        this.graphicPublisherService.graphSub.next({
          title: this.titel,
          chartType: this.chartType,
          rows: this.transformData(this.getTableData())
        } as Graph);
      }
    });
    // this.columnNameInput$
    //   .pipe(debounceTime(2500)) // Adjust debounce time as needed
    //   .subscribe(({ index, event }) => {
    //     this.updateColumnName(index, event);
    //   });

    if (this.dataToFillTheTable.length > 0) {
      this.populateTable(this.dataToFillTheTable);
    }

  }
  get rowsFormArray(): FormArray {
    return this.dataSetForm.get('rows') as FormArray;
  }
  legend = {} as any
  chartMeta = {} as any
  hasUnsavedChanges = false;
  selectRowIndex = 0;
  isEditMode = false;
  @Input() pageStaticId: string | null = null;




  constructor(private fb: FormBuilder, private cdr: ChangeDetectorRef, private toasterService: ToastrService, private graphicPublisherService: GraphicPublisherService) {

  }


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



  columns: string[] = ['value_1']; // Dynamic columns
  columnNames: string[] = ['Value 1']; // Editable column display names

  DeleteDataSet(index: number) {
    this.hasUnsavedChanges = true;
    this.rows.removeAt(index);
  }


  addRow() {
    if (this.dataSetForm.valid) {
      const rowGroup: { [key: string]: any } = {
        name: ['', Validators.required], // Static 'name' field
      };
      // Add controls for each dynamic column
      this.columns?.forEach(column => {
        rowGroup[column] = ['', Validators.required];
      });
      // Push the new row to the FormArray
      this.rows.push(this.fb.group(rowGroup));
    } else {
      this.toasterService.warning("اكمل الصف الحالي قبل البدء في صف أخر");
    }
  }

  addColumn() {
    const newColumn = `value_${this.columns.length + 1}`;
    const newColumnName = `Value ${this.columns.length + 1}`;
    this.columns.push(newColumn);
    this.columnNames.push(newColumnName);

    // Add the new column to all existing rows
    this.rows.controls.forEach(row => {
      (row as FormGroup).addControl(newColumn, this.fb.control('', Validators.required));
    });
  }

  removeColumn(column: string) {
    if (this.columns.length > 1) { // Prevent removal if only one dynamic column remains
      const index = this.columns.indexOf(column);
      if (index > -1) {
        this.columns.splice(index, 1);
        this.columnNames.splice(index, 1);

        // Remove the column control from all rows
        this.rows.controls.forEach(row => {
          (row as FormGroup).removeControl(column);
        });
      }
    } else {
      alert("You must have at least one dynamic column.");
    }
  }
  onColumnNameInput(index: number, event: any): void {
    // this.columnNameInput$.next({ index, event });
    this.updateColumnName(index, event);
  }
  updateColumnName(index: number, event: any): void {
    const newName = event.target.value.trim();
    // Update the display name
    this.columnNames[index] = newName;
    // Update the form controls for the affected column
    const oldColumnName = this.columns[index];
    // Update the form controls of each row
    this.rows.controls.forEach((row: any) => {
      if (row.contains(oldColumnName)) {
        const control = row.get(oldColumnName);
        row.removeControl(oldColumnName);
        row.addControl(newName, control);
      }
    });
    // Update the columns array to reflect the change in form controls
    this.columns[index] = newName;

  }

  getTableData(): any[] {
    return this.rows.value; // Returns raw row data, including 'name' and dynamic columns
  }


  saveChanges() {
    if (this.dataSetForm.valid) {
      this.transformData(this.getTableData());
    } else {
      console.error('Form is invalid');
    }
  }

  transformData(data: { [key: string]: string }[]): any {
    const result: { name: string, data: string[] }[] = [];

    // Get the keys from the first item in data (assuming all items have the same structure)
    const keys = Object.keys(data[0]);

    // Loop through each key and transform data
    keys.forEach(key => {
      const transformedItem = {
        name: key,
        data: data.map(item => item[key])
      };
      result.push(transformedItem);
    });
    return result;
  }


  reverseTransformData(data: { name: string, data: string[] }[]): { [key: string]: string }[] {
    const result: { [key: string]: string }[] = [];

    if (data && data.length > 0) {
      // Get the names of all keys from the input
      const keys = data.map(item => item.name);

      // Assume that all data arrays are of the same length
      const rowCount = data[0].data.length;

      // Loop through each index of the data arrays to reconstruct rows
      for (let i = 0; i < rowCount; i++) {
        const row: { [key: string]: string } = {};
        keys.forEach((key, index) => {
          row[key] = data[index].data[i]; // Assign the value from the corresponding data array
        });
        result.push(row);
      }
    }

    return result;
  }
  populateTable(data: { [key: string]: string }[]): void {
    if (data && data.length > 0) {
      // Extract dynamic column names from the keys of the first row, excluding the static 'name' field
      const dynamicColumns = Object.keys(data[0]).filter(key => key !== 'name');

      // Update the columns array with the extracted column names (retain user-defined names)
      this.columns = [...dynamicColumns];

      // Update columnNames for display (retain user-defined names for dynamic columns)
      this.columnNames = [...dynamicColumns];

      // Clear existing rows in the FormArray to prevent duplication
      this.rows.clear();

      // Add each data object as a FormGroup to the FormArray
      data.forEach(rowData => {
        const rowGroup: { [key: string]: any } = {};

        // Assign values to the static 'name' field
        rowGroup['name'] = [rowData['name'], Validators.required];

        // Assign values to the dynamic columns (retain user-defined column names)
        dynamicColumns?.forEach(column => {
          rowGroup[column] = [rowData[column], Validators.required];
        });
        // Push the new FormGroup to the FormArray
        this.rows.push(this.fb.group(rowGroup));

      });



    } else {
      console.warn('No data provided to populate the table.');
    }
  }



}


