import { Component, OnInit, ViewChild, Input, Output, EventEmitter } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { ImageUploaderComponent } from '../../../../shared/image-uploader/image-uploader.component';
import { ToastrService } from 'ngx-toastr';
import { StudyService } from '../../../../services/study.service';
import { TranslateModule } from '@ngx-translate/core';
import { environment } from '../../../../../environments/environment.development';
import { DialogModule } from 'primeng/dialog';
import { ButtonModule } from 'primeng/button';
@Component({
    selector: 'app-studies-category-modal',
    standalone: true,
    imports: [TranslateModule, ButtonModule, FormsModule, ImageUploaderComponent, DialogModule],
    templateUrl: './studies-category-modal.component.html',
    styleUrl: './studies-category-modal.component.scss'
})
export class StudiesCategoryModalComponent implements OnInit {
    @ViewChild('categoryForm') categoryForm: NgForm;
    @Input() isOpen: boolean = false;
    @Input() categoryId: number = 0;
    @Output() closeModal = new EventEmitter<void>();
    @Output() categorySaved = new EventEmitter<void>();

    apiUrl = environment.base_url;
    category = {
        name: "",
        nameEn: "",
        description: "",
        descriptionEn: "",
        image: ''
    }
    file!: File;
    isSubmitted = true;
    isFileUploaded = false;
    hasUnsavedChanges = false;

    constructor(
        private studiesService: StudyService,
        private toasterService: ToastrService
    ) { }

    ngOnInit(): void {
        if (this.categoryId) {
            this.studiesService.getCategoryById(this.categoryId).subscribe((res: any) => {
                this.category = res;
            });
        }
    }

    onFileChange(file: File) {
        this.file = file;
        this.isFileUploaded = true;
    }

    onFormChange() {
        this.hasUnsavedChanges = true;
    }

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
                this.categorySaved.emit();
                this.closeModal.emit();
                this.hasUnsavedChanges = false;
            });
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
                this.categorySaved.emit();
                this.closeModal.emit();
                this.hasUnsavedChanges = false;
            });
        }
    }

    deleteImage() {
        this.category = {
            ...this.category,
            image: ''
        }
    }

    onClose() {
        this.closeModal.emit();
    }
}