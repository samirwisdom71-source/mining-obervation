import { Component } from '@angular/core';
import { FooterComponent } from '../footer/footer.component';
import { TranslateModule } from '@ngx-translate/core';

@Component({
  selector: 'app-open-data-policy',
  standalone: true,
  imports: [FooterComponent, TranslateModule],
  templateUrl: './open-data-policy.component.html',
  styleUrl: './open-data-policy.component.scss'
})
export class OpenDataPolicyComponent {

}
