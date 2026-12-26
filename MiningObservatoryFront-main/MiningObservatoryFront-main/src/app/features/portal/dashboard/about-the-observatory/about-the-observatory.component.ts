import { CommonModule } from '@angular/common';
import { Component, ElementRef, ViewChild } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';
import { Button } from 'primeng/button';
import { EditorModule } from 'primeng/editor';
@Component({
  selector: 'app-about-the-observatory',
  standalone: true,
  imports: [EditorModule, FormsModule, Button, RouterModule, CommonModule, TranslateModule],
  templateUrl: './about-the-observatory.component.html',
  styleUrl: './about-the-observatory.component.scss'
})
export class AboutTheObservatoryComponent {

  @ViewChild('fileInput') fileInput!: ElementRef<HTMLInputElement>;
  descriptionOne = ''
  descriptionTwo = ''

  triggerFileInput() {
    this.fileInput.nativeElement.click();
  }
  onFileChange(event: Event) {
    const input = event.target as HTMLInputElement;
    console.log("input.files", input.files);

  };
}
