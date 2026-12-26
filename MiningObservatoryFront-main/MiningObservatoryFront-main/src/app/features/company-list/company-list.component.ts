import { Component, input, Input, OnInit } from '@angular/core';
import { RouterModule } from '@angular/router';
import { CarouselModule } from 'primeng/carousel';
import { environment } from '../../../environments/environment.development';
import { TranslateModule } from '@ngx-translate/core';

@Component({
  selector: 'app-company-list',
  standalone: true,
  imports: [CarouselModule, RouterModule, TranslateModule],
  templateUrl: './company-list.component.html',
  styleUrl: './company-list.component.scss'
})
export class CompanyListComponent implements OnInit {
  apiUrl = environment.base_url;
  @Input() companyList = [] as any[]
  constructor() {


  }
  ngOnInit(): void {

    // this.companyService.GetPagedApprovedCompanyProfiles(1, 15).subscribe((res: any) => {
    //   this.companiesList = res.data;
    // })


    this.responsiveOptions = [
      {
        breakpoint: '1199px',
        numVisible: 4,
        numScroll: 4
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
  responsiveOptions: any[] | undefined;


}
