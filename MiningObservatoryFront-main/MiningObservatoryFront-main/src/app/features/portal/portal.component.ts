import { Component, OnInit } from '@angular/core';
import { SideBarComponent } from '../../shared/side-bar/side-bar.component';
import { RouterModule } from '@angular/router';
import { DirectionService } from '../../services/direction.service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-portal',
  standalone: true,
  imports: [SideBarComponent, CommonModule, RouterModule],
  templateUrl: './portal.component.html',
  styleUrl: './portal.component.scss'
})
export class PortalComponent implements OnInit {
  direction: "ltr" | "rtl";

  constructor(private directionService: DirectionService) {


  }
  ngOnInit(): void {
    this.directionService.direction$.subscribe((direction) => {
      this.direction = direction;
    });
  }

}
