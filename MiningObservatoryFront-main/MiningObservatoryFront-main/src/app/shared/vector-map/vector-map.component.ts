import { Component } from '@angular/core';
import { GeographicalDistributionOfMiningFacilitiesComponent } from '../../geographical-distribution-of-mining-facilities/geographical-distribution-of-mining-facilities.component';
import { TranslateModule } from '@ngx-translate/core';

@Component({
  selector: 'app-vector-map',
  standalone: true,
  imports: [GeographicalDistributionOfMiningFacilitiesComponent, TranslateModule],
  templateUrl: './vector-map.component.html',
  styleUrl: './vector-map.component.scss'
})
export class VectorMapComponent {

}
