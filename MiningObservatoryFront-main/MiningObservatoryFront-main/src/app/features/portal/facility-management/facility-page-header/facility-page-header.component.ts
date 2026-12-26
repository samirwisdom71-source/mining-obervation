import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';

@Component({
  selector: 'app-facility-page-header',
  standalone: true,
  imports: [FormsModule, RouterModule, TranslateModule],
  templateUrl: './facility-page-header.component.html',
  styleUrl: './facility-page-header.component.scss'
})
export class FacilityPageHeaderComponent {

}
