import { CommonModule } from '@angular/common';
import { Component, Input, input, OnInit } from '@angular/core';
import { RouterModule } from '@angular/router';
import { CarouselModule } from 'primeng/carousel'
import { environment } from '../../../environments/environment.development';
import { AuthService } from '../../services/auth.service';
import { SubstringPipe } from '../../pipes/substring.pipe';
import { TranslateModule } from '@ngx-translate/core';
import { DirectionService } from '../../services/direction.service';
@Component({
  selector: 'app-latest-news',
  standalone: true,
  imports: [RouterModule, TranslateModule, CarouselModule, CommonModule, SubstringPipe],
  templateUrl: './latest-news.component.html',
  styleUrl: './latest-news.component.scss'
})
export class LatestNewsComponent implements OnInit {
  apiUrl = environment.base_url;
  dir: 'ltr' | 'rtl' = 'ltr';
  isAllowedToEdit = false;
  responsiveOptions = {} as any
  @Input() news: any[] = [];

  constructor(private authService: AuthService, private directionService: DirectionService) {
    this.authService.hasRole(['Admin', 'DataEntry']).subscribe(isAllowed => {
      this.isAllowedToEdit = isAllowed;
    });
  }
  ngOnInit(): void {
    this.directionService.direction$.subscribe(dir => {
      this.dir = dir;
    });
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



}
