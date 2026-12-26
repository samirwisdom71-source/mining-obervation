import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { PageHeaderComponent } from '../../../../shared/page-header/page-header.component';
import { environment } from '../../../../../environments/environment.development';
import { DomSanitizer, SafeHtml } from '@angular/platform-browser';
import { QuillViewComponent } from 'ngx-quill';
import { TranslateModule } from '@ngx-translate/core';

@Component({
  selector: 'app-investment-opportunitiy-details',
  standalone: true,
  imports: [PageHeaderComponent, TranslateModule, RouterModule, QuillViewComponent, QuillViewComponent],
  templateUrl: './investment-opportunitiy-details.component.html',
  styleUrl: './investment-opportunitiy-details.component.scss'
})
export class InvestmentOpportunitiyDetailsComponent implements OnInit {

  investmentOpportunitiy = {} as any;
  htmlContent!: SafeHtml;
  apiUrl = environment.base_url;
  constructor(private route: ActivatedRoute, private sanitizer: DomSanitizer) {


  }
  ngOnInit(): void {
    this.route.data.subscribe(data => {
      this.investmentOpportunitiy = data['viewbag'];
      this.htmlContent = this.investmentOpportunitiy.body;
    })
  }
  displayHtmlContent(rawHtml: string) {
    this.htmlContent = this.sanitizer.bypassSecurityTrustHtml(rawHtml) as any;
  }

}
