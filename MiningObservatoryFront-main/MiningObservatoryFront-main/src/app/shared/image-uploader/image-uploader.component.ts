import { Component, ElementRef, EventEmitter, Input, Output, ViewChild } from '@angular/core';

@Component({
  selector: 'app-image-uploader',
  standalone: true,
  imports: [],
  templateUrl: './image-uploader.component.html',
  styleUrl: './image-uploader.component.scss'
})
export class ImageUploaderComponent {
  @ViewChild('fileInput') fileInput!: ElementRef<HTMLInputElement>;
  triggerFileInput() {
    this.fileInput.nativeElement.click();
  }
  isFileUploaded = false;
  uploadedImageUrl: string | ArrayBuffer | null = null;
  fileName = "";

  @Output() fileUploaded = new EventEmitter<File>();
  _status = false;
  @Input() set resetImage(status: boolean) {
    this.isFileUploaded = false;
    this.fileName = "";
    this.uploadedImageUrl = null;
    this.file = null;
    this._status = status;
  }

  get resetImage() {
    return this._status;
  }
  file!: File;
  onFileChange(event: Event) {
    console.log("onFileChange");
    const input = event.target as HTMLInputElement;
    if (input.files && input.files.length > 0) {
      this.isFileUploaded = true;
      this.fileName = input.files[0].name
      this.file = input.files[0];
      const reader = new FileReader();
      reader.onload = () => {
        this.uploadedImageUrl = reader.result; // Set the image URL
        this.isFileUploaded = true;
      };
      reader.readAsDataURL(input.files[0]);
      this.fileUploaded.emit(input.files[0]);
    } else {

      this.isFileUploaded = false;

    }
  };
}
