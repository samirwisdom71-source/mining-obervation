import { Component, input, Input, OnInit } from '@angular/core';
import { AuthService } from '../../services/auth.service';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-page-header',
  standalone: true,
  imports: [RouterModule],
  templateUrl: './page-header.component.html',
  styleUrl: './page-header.component.scss'
})
export class PageHeaderComponent implements OnInit {
  @Input() mainTitel = ''
  @Input() breadCrumb = [] as string[]
  isAllowedToEdit = false
  @Input() staticId = ""
  constructor(private authService: AuthService) {

  }
  ngOnInit(): void {
    this.authService.hasRole(['Admin', "DataEntry"]).subscribe((data: any) => {
      this.isAllowedToEdit = data;
    })
  }

}


