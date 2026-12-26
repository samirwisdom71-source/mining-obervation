import { Component, OnInit } from '@angular/core';
import { PageHeaderComponent } from '../../../shared/page-header/page-header.component';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { environment } from '../../../../environments/environment.development';
import { TranslateModule } from '@ngx-translate/core';
import { QuillModule } from 'ngx-quill';

@Component({
  selector: 'app-material-details',
  standalone: true,
  imports: [PageHeaderComponent, QuillModule, TranslateModule, RouterModule],
  templateUrl: './material-details.component.html',
  styleUrl: './material-details.component.scss'
})
export class MaterialDetailsComponent implements OnInit {
  apiurl = environment.base_url;
  mineral: any;
  constructor(private route: ActivatedRoute) {
  }

  ngOnInit(): void {
    this.route.data.subscribe((data) => {

      this.mineral = data['viewData'].result
    })
  }

}
