import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';

@Component({
  selector: 'app-mining-installations-management',
  standalone: true,
  imports: [RouterModule, FormsModule, TranslateModule],
  templateUrl: './mining-installations-management.component.html',
  styleUrl: './mining-installations-management.component.scss'
})
export class MiningInstallationsManagementComponent {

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
