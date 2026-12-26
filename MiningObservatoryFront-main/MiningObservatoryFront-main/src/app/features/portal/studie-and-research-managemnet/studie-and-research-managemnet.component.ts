import { Component, OnInit } from '@angular/core';
import { RouterModule } from '@angular/router';
import { PageMappingService } from '../../../services/page-mapping-service.service';
import { TranslateModule } from '@ngx-translate/core';

@Component({
  selector: 'app-studie-and-research-managemnet',
  standalone: true,
  imports: [RouterModule, TranslateModule],
  templateUrl: './studie-and-research-managemnet.component.html',
  styleUrl: './studie-and-research-managemnet.component.scss'
})
export class StudieAndResearchManagemnetComponent implements OnInit {
  pageId = ''
  constructor(private pageMappingService: PageMappingService) {
  }
  ngOnInit(): void {
    this.pageId = this.pageMappingService.getPageStaticId("studiesAndResearch")
  }


}
