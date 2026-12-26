import { Component } from '@angular/core';
import { RouterModule } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';

@Component({
  selector: 'app-minerals-header-management',
  standalone: true,
  imports: [RouterModule, TranslateModule],
  templateUrl: './minerals-header-management.component.html',
  styleUrl: './minerals-header-management.component.scss'
})
export class MineralsHeaderManagementComponent {

}
