import { Component, OnInit } from '@angular/core';
import { FooterComponent } from '../footer/footer.component';
import { TranslateModule } from '@ngx-translate/core';
import { DirectionService } from '../../services/direction.service';

@Component({
  selector: 'app-privacy',
  standalone: true,
  imports: [FooterComponent, TranslateModule],
  templateUrl: './privacy.component.html',
  styleUrl: './privacy.component.scss'
})
export class PrivacyComponent implements OnInit {
  constructor(private directionService: DirectionService) { }
  dir: 'rtl' | 'ltr' = 'rtl';
  ngOnInit(): void {
    this.directionService.direction$.subscribe(dir => {
      this.dir = dir;
    })
  }

}
