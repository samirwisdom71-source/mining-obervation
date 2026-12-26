import { Component, OnInit } from '@angular/core';
import { NewsService } from '../../../services/news.service';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';
import { environment } from '../../../../environments/environment.development';
import { DomSanitizer, SafeHtml } from '@angular/platform-browser';
import { QuillViewComponent } from 'ngx-quill';
import { TranslateModule } from '@ngx-translate/core';

@Component({
  selector: 'app-new-detail',
  standalone: true,
  imports: [CommonModule, RouterModule, TranslateModule, QuillViewComponent],
  templateUrl: './new-detail.component.html',
  styleUrl: './new-detail.component.scss'
})
export class NewDetailComponent implements OnInit {
  apiUrl = environment.base_url;
  cnew = {} as any
  htmlContent!: SafeHtml;
  constructor(private newsService: NewsService, private route: ActivatedRoute, private sanitizer: DomSanitizer) {

  }
  ngOnInit(): void {
    this.route.data.subscribe(data => {
      this.cnew = data['viewBag'];
      this.displayHtmlContent(this.cnew.content);
    });
  }
  displayHtmlContent(rawHtml: string) {
    this.htmlContent = this.sanitizer.bypassSecurityTrustHtml(rawHtml) as any;
  }
}