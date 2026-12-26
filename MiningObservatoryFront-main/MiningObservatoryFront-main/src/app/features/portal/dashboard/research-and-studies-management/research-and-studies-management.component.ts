import { Component, ElementRef, ViewChild } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';
@Component({
  selector: 'app-research-and-studies-management',
  standalone: true,
  imports: [RouterLink, FormsModule, TranslateModule],
  templateUrl: './research-and-studies-management.component.html',
  styleUrl: './research-and-studies-management.component.scss'
})
export class ResearchAndStudiesManagementComponent {
  @ViewChild('fileInput') fileInput!: ElementRef<HTMLInputElement>;
  researchAndStudiesDesc = ""
  triggerFileInput() {
    this.fileInput.nativeElement.click();
  }
  onFileChange(event: Event) {
    const input = event.target as HTMLInputElement;
    console.log("input.files", input.files);

  };
}
