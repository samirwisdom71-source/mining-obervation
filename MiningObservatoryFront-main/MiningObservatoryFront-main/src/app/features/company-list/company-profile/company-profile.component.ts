import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { PageHeaderComponent } from '../../../shared/page-header/page-header.component';
import { CarouselModule } from 'primeng/carousel';
import { environment } from '../../../../environments/environment.development';
import { DomSanitizer, SafeHtml } from '@angular/platform-browser';
import { QuillViewComponent } from 'ngx-quill';
import { TranslateModule } from '@ngx-translate/core';
import { DirectionService } from '../../../services/direction.service';
import { ImageModule } from 'primeng/image';
import { LocationPickerComponent } from '../../portal/locationPicker/LocationPickerComponent';

@Component({
  selector: 'app-company-profile',
  standalone: true,
  imports: [CommonModule, RouterModule, LocationPickerComponent, ImageModule, TranslateModule, QuillViewComponent, PageHeaderComponent, CarouselModule],
  templateUrl: './company-profile.component.html',
  styleUrl: './company-profile.component.scss'
})
export class CompanyProfileComponent implements OnInit {
  apiUrl = environment.base_url;
  htmlContent!: SafeHtml;
  responsiveOptions = {} as any
  companyProfile = {} as any;
  dir: 'rtl' | 'ltr';

  constructor(private dirService: DirectionService, private route: ActivatedRoute, private sanitizer: DomSanitizer) {

  }
  ngOnInit(): void {
    this.dirService.direction$.subscribe((dir) => {
      this.dir = dir;
    });
    this.route.data.subscribe((res) => {
      this.companyProfile = res['viewData']
      this.displayHtmlContent(this.companyProfile.projectProducDescription);
    })
    this.responsiveOptions = [
      {
        breakpoint: '1199px',
        numVisible: 1,
        numScroll: 1
      },
      {
        breakpoint: '991px',
        numVisible: 2,
        numScroll: 1
      },
      {
        breakpoint: '767px',
        numVisible: 1,
        numScroll: 1
      }
    ];


  }

  displayHtmlContent(rawHtml: string) {
    this.htmlContent = this.sanitizer.bypassSecurityTrustHtml(rawHtml) as any;
  }


}
