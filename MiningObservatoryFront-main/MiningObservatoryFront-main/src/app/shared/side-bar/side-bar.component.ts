import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { RouterModule } from '@angular/router';
import { authUser } from '../../models/auth.models';
import { AuthService } from '../../services/auth.service';
import { TranslateModule } from '@ngx-translate/core';
import { DirectionService } from '../../services/direction.service';

@Component({
  selector: 'app-side-bar',
  standalone: true,
  imports: [RouterModule, CommonModule, TranslateModule],
  templateUrl: './side-bar.component.html',
  styleUrl: './side-bar.component.scss'
})
export class SideBarComponent implements OnInit {
  user: authUser;
  direction: "ltr" | "rtl";
  constructor(private authSerive: AuthService, private directionService: DirectionService) {


  }
  ngOnInit(): void {
    this.authSerive.authBufferSub$.subscribe((user: authUser) => {
      this.user = user;
    });

    this.directionService.direction$.subscribe((direction) => {
      this.direction = direction;
    });
  }

}