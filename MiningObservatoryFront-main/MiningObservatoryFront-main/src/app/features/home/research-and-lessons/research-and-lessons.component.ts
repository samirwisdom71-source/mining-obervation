import { Component } from '@angular/core';
import { RouterModule } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';

@Component({
  selector: 'app-research-and-lessons',
  standalone: true,
  imports: [RouterModule, TranslateModule],
  templateUrl: './research-and-lessons.component.html',
  styleUrl: './research-and-lessons.component.scss'
})
export class ResearchAndLessonsComponent {

}
