import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';

@Component({
  selector: 'app-mining-facilities-map',
  standalone: true,
  imports: [RouterModule, FormsModule, TranslateModule],
  templateUrl: './mining-facilities-map.component.html',
  styleUrl: './mining-facilities-map.component.scss'
})
export class MiningFacilitiesMapComponent {
  cardList = [{ mainTitel: "", subTitel: "", numbers: 0 }] as any[];
  decrement(i: number) {
    this.cardList[i].numbers--;
  }
  increment(i: number) {
    this.cardList[i].numbers++
  }
  ediRow(i: number) {
  }
  saveNewRow(i: number) {
  }

  addMetricCard() {
    this.cardList.push({ mainTitel: "", subTitel: "", numbers: 0 });
  }
}
