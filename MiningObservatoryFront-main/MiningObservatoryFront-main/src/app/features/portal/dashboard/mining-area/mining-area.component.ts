import { Component } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  selector: 'app-mining-area',
  standalone: true,
  imports: [],
  templateUrl: './mining-area.component.html',
  styleUrl: './mining-area.component.scss'
})
export class MiningAreaComponent {
  constructor(private router: Router) {
  }

  ediRow(id: number) {
    console.log(id);
  }
  addMiningArea() {
    this.router.navigate(['/portal', 'mining-area-details']);

  }
}
