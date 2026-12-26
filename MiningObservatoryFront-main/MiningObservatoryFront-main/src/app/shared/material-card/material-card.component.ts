import { Component, Input } from '@angular/core';
import { environment } from '../../../environments/environment.development';
import { ImageModule } from 'primeng/image';
@Component({
  selector: 'app-material-card',
  standalone: true,
  imports: [ImageModule],
  templateUrl: './material-card.component.html',
  styleUrl: './material-card.component.scss'
})
export class MaterialCardComponent {
  @Input() img = ''
  @Input() titel = ''
  apiurl = environment.base_url;
}
