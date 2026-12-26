import { Component, OnInit } from '@angular/core';
import { RouterModule } from '@angular/router';
import { PageMappingService } from '../../../services/page-mapping-service.service';
import { TranslateModule } from '@ngx-translate/core';

@Component({
  selector: 'app-minerals-management',
  standalone: true,
  imports: [RouterModule, TranslateModule],
  templateUrl: './minerals-management.component.html',
  styleUrl: './minerals-management.component.scss'
})
export class MineralsManagementComponent implements OnInit {
  pageId = ''

  constructor(private pageMappingService: PageMappingService) {


  }
  ngOnInit(): void {
    this.pageId = this.pageMappingService.getPageStaticId("Mineralsmanagement")

  }
}
