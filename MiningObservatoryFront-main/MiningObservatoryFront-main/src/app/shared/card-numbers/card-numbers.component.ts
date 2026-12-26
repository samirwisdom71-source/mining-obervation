import { CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-card-numbers',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './card-numbers.component.html',
  styleUrl: './card-numbers.component.scss'
})
export class CardNumbersComponent {
  @Input() mainTitel = ''
  @Input() subTitel = ''
  @Input() number = 0
}
