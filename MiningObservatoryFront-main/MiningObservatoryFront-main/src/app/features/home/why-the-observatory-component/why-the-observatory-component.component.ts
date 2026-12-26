import { Component } from '@angular/core';
import { TranslateModule } from '@ngx-translate/core';
import { DirectionService } from '../../../services/direction.service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-why-the-observatory-component',
  standalone: true,
  imports: [TranslateModule, CommonModule],
  templateUrl: './why-the-observatory-component.component.html',
  styleUrl: './why-the-observatory-component.component.scss'
})
export class WhyTheObservatoryComponentComponent {
  dir: string = 'ltr';
  constructor(private directionService: DirectionService) {
    this.directionService.direction$.subscribe((direction) => {
      this.dir = direction;
    })

  }
}
