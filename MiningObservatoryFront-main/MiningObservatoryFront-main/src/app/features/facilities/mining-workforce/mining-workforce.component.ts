import { Component, Input, OnInit } from '@angular/core';
import { SectionService } from '../../../services/section.service';
import { RouterModule } from '@angular/router';
import { AuthService } from '../../../services/auth.service';

@Component({
  selector: 'app-mining-workforce',
  standalone: true,
  imports: [RouterModule],
  templateUrl: './mining-workforce.component.html',
  styleUrl: './mining-workforce.component.scss'
})
export class MiningWorkforceComponent implements OnInit {
  staticId = "MiningSectorWorkforceSectionId";
  isAllowedToEdit = false;
  @Input() sectionData = {} as any;
  constructor(private sectionService: SectionService, private authService: AuthService) {


  }
  ngOnInit(): void {
    if (!Object.keys(this.sectionData).length) {
      this.sectionService.GetNumberSection(this.staticId).subscribe((res) => {
        this.sectionData = res;
      })
    }

    this.authService.hasRole(['Admin', 'DataEntry']).subscribe(isAllowed => {
      this.isAllowedToEdit = isAllowed;
    });
  }
}
