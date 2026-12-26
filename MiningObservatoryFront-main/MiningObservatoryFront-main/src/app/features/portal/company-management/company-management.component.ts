import { Component } from '@angular/core';
import { RouterModule } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';

@Component({
  selector: 'app-company-management',
  standalone: true,
  imports: [RouterModule, TranslateModule],
  templateUrl: './company-management.component.html',
  styleUrl: './company-management.component.scss'
})
export class CompanyManagementComponent {
  sectionId = "BusinessSectorPageHeaderId"
}
