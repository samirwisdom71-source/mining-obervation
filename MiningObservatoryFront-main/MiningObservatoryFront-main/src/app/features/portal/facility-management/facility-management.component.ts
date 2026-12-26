import { Component, OnInit } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { PageMappingService } from '../../../services/page-mapping-service.service';
import { TranslateModule } from '@ngx-translate/core';

@Component({
  selector: 'app-facility-management',
  standalone: true,
  imports: [RouterModule, TranslateModule, RouterModule],
  templateUrl: './facility-management.component.html',
  styleUrl: './facility-management.component.scss'
})
export class FacilityManagementComponent implements OnInit {
  pageIdentifier = ""
  constructor(private pageMappingService: PageMappingService, private router: Router) {


  }

  ngOnInit(): void {
    this.pageIdentifier = this.pageMappingService.getPageStaticId("FacilityManagement");
  }
  gotoPageHederManagement() {
    this.router.navigate(['/portal', 'page-header-management', this.pageIdentifier]);
  }
}
