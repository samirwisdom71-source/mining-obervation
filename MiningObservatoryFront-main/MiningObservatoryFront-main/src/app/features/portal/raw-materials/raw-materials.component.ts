import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { MetricGeneralMangmentComponent } from '../../../shared/metric-general-mangment/metric-general-mangment.component';

@Component({
  selector: 'app-raw-materials',
  standalone: true,
  imports: [RouterModule, FormsModule, MetricGeneralMangmentComponent],
  templateUrl: './raw-materials.component.html',
  styleUrl: './raw-materials.component.scss'
})
export class RawMaterialsComponent {
  staticId = 'RawMaterialsId'
}
