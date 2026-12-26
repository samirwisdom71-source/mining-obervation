import { Component, OnInit, ViewChild } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { ImageUploaderComponent } from '../../../../shared/image-uploader/image-uploader.component';
import { ToastrService } from 'ngx-toastr';
import { StudyService } from '../../../../services/study.service';
import { TranslateModule } from '@ngx-translate/core';
import { switchMap } from 'rxjs';
import { environment } from '../../../../../environments/environment.development';

@Component({
  selector: 'app-studies-category',
  standalone: true,
  imports: [RouterModule, TranslateModule, FormsModule, ImageUploaderComponent],
  templateUrl: './studies-category.component.html',
  styleUrl: './studies-category.component.scss'
})
export class StudiesCategoryComponent implements OnInit {
  @ViewChild('categoryForm') categoryForm: NgForm;
  apiUrl = environment.base_url;

  categoryId = 0;

  constructor(private studiesService: StudyService, private toasterService: ToastrService, private route: ActivatedRoute) {

  }
  ngOnInit(): void {
    this.route.params.pipe(switchMap(({ id }) => {
      this.categoryId = id;
      return this.studiesService.getCategoryById(id);
    })).subscribe((res: any) => {
      this.category = res;
    })
  }
  category = {
    name: "",
    nameEn: "",
    description: "",
    descriptionEn: "",
    image: ''
  }
  file!: File;
  isSubmitted = true;
  onFileChange(file: File) {
    this.file = file;
    this.isFileUploaded = true;
  }
  isFileUploaded = false
  submitCategory() {
    this.isSubmitted = true;
    if (!this.categoryId && this.categoryForm.valid) {
      const formData = new FormData();
      formData.append('image', this.file);
      formData.append('name', this.category.name);
      formData.append('nameEn', this.category.nameEn);
      formData.append('description', this.category.description);
      formData.append('descriptionEn', this.category.descriptionEn);
      this.studiesService.createCategory(formData).subscribe((res) => {
        this.toasterService.success("تم إضافة الفئة بنجاح");
        this.categoryForm.reset();
        this.isFileUploaded = false;
        this.isSubmitted = false;
      })
    } else {

      const formData = new FormData();
      if (this.file) {
        formData.append('image', this.file);
      }
      formData.append('name', this.category.name);
      formData.append('nameEn', this.category.nameEn);
      formData.append('id', this.categoryId.toString());
      formData.append('description', this.category.description);
      formData.append('descriptionEn', this.category.descriptionEn);
      this.studiesService.updateCategory(formData).subscribe((res) => {
        this.toasterService.success();
        this.isFileUploaded = false;
        this.isSubmitted = false;
      })
    }
  }

  deleteInamge() {
    this.category = {
      ...this.category,
      image: ''
    }
  }

}
