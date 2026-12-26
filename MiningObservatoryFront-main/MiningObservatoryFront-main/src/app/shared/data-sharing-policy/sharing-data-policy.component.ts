import { Component } from '@angular/core';
import { FooterComponent } from '../footer/footer.component';
import { TranslateModule } from '@ngx-translate/core';
import { DirectionService } from '../../services/direction.service';

import { OnInit } from '@angular/core';

@Component({
  selector: 'app-sharing-data-policy',
  standalone: true,
  imports: [FooterComponent, TranslateModule],
  templateUrl: './sharing-data-policy.component.html',
  styleUrl: './sharing-data-policy.component.scss'
})
export class SharingDataPolicyComponent implements OnInit {
  constructor(private directionService: DirectionService) { }
  dir: 'rtl' | 'ltr' = 'rtl';
  ngOnInit(): void {
    this.directionService.direction$.subscribe(dir => {
      this.dir = dir;
    })
  }
}
