import { Component, OnInit } from '@angular/core';
import { PageHeaderComponent } from '../../../shared/page-header/page-header.component';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';
import { environment } from '../../../../environments/environment.development';
import { TooltipModule } from 'primeng/tooltip';
import { Drawer } from 'primeng/drawer';
import { QuillModule, QuillViewComponent } from 'ngx-quill';
import { DomSanitizer, SafeHtml } from '@angular/platform-browser';
import { TranslateModule } from '@ngx-translate/core';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-studies-and-research-detail',
  standalone: true,
  imports: [PageHeaderComponent, QuillModule, TranslateModule, QuillViewComponent, Drawer, RouterModule, CommonModule, TooltipModule],
  templateUrl: './studies-and-research-detail.component.html',
  styleUrl: './studies-and-research-detail.component.scss',
})
export class StudiesAndResearchDetailComponent implements OnInit {
  htmlContent!: SafeHtml;
  apiUrl = environment.base_url;
  studyDetails = {} as any
  constructor(private route: ActivatedRoute, private sanitizer: DomSanitizer, private http: HttpClient) {
  }
  ngOnInit(): void {
    this.route.data.subscribe((data) => {
      this.studyDetails = data['studyDetails'];
      this.displayHtmlContent(this.studyDetails.body);
    })
  }
  displayHtmlContent(rawHtml: string) {
    this.htmlContent = this.sanitizer.bypassSecurityTrustHtml(rawHtml) as any;
  }
  isSideBarOpen = false;
  openCategorySideBar() {
    this.isSideBarOpen = !this.isSideBarOpen;
  }


  downloadAttachment(fileName: string): void {
    const url = `${this.apiUrl}Static/attachments/download?fileName=${encodeURIComponent(fileName)}`;

    this.http.get(url, { responseType: 'blob' }).subscribe(blob => {
      const downloadLink = document.createElement('a');
      const objectUrl = URL.createObjectURL(blob);

      downloadLink.href = objectUrl;
      downloadLink.download = fileName;
      downloadLink.style.display = 'none';
      document.body.appendChild(downloadLink);
      downloadLink.click();

      document.body.removeChild(downloadLink);
      URL.revokeObjectURL(objectUrl); // Free memory
    }, error => {
      console.error('Download failed', error);
    });
  }
}
