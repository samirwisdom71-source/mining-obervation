import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { MetricGeneralMangmentComponent } from '../../../../shared/metric-general-mangment/metric-general-mangment.component';
import { TranslateModule } from '@ngx-translate/core';

@Component({
  selector: 'app-mining-facilities-by-activity-component',
  standalone: true,
  imports: [RouterModule, TranslateModule, FormsModule, MetricGeneralMangmentComponent],
  templateUrl: './mining-facilities-by-activity-component.component.html',
  styleUrl: './mining-facilities-by-activity-component.component.scss'
})
export class MiningFacilitiesByActivityComponentComponent {
  staticId = 'MiningfacilitiesByActivityId'
}
