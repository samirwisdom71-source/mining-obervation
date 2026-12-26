import { Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { MiningAreaMapsService } from '../../../services/MiningAreaMapsService';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { environment } from '../../../../environments/environment.development';
import { MessageService } from 'primeng/api';

interface ImageValidationResult {
    isValid: boolean;
    message: string;
}

@Component({
    selector: 'app-mining-area-maps-management',
    standalone: true,
    templateUrl: './mining-area-maps-management.component.html',
    styleUrls: ['./mining-area-maps-management.component.scss'],
    imports: [
        FormsModule,
        CommonModule,
        RouterModule,
        TranslateModule
    ],
    providers: [MessageService]
})
export class MiningAreaMapsManagementComponent implements OnInit {
    @ViewChild('fileInput') fileInput!: ElementRef<HTMLInputElement>;
    @ViewChild('mapForm') mapForm!: NgForm;

    apiUrl = environment.base_url;

    id: number | null = null;

    title: string = '';
    titleEn: string = '';
    subTitle: string = '';
    subTitleEn: string = '';
    descriptionAr: string = '';
    descriptionEn: string = '';
    image: string | null = null; // Base64 or existing image URL
    file: File | null = null;
    isSubmitted = false;
    selectedFile: File | null = null;

    constructor(
        private toastrService: ToastrService,
        private miningAreaMapsService: MiningAreaMapsService,
        private router: Router,
        private activatedRoute: ActivatedRoute,
        private messageService: MessageService,
        private translate: TranslateService
    ) { }

    ngOnInit(): void {
        this.id = this.activatedRoute.snapshot.params['id'] ? +this.activatedRoute.snapshot.params['id'] : null;

        if (this.id) {
            this.loadMap();
        }
    }

    loadMap(): void {
        this.miningAreaMapsService.getMapById(this.id!).subscribe({
            next: (data: any) => {
                this.title = data.title;
                this.titleEn = data.titleEn;
                this.subTitle = data.subTitle;
                this.subTitleEn = data.subTitleEn;
                this.descriptionAr = data.description;
                this.descriptionEn = data.descriptionEn;
                this.image = this.apiUrl + 'Static/maps?imageName=' + data.imageUrl;
            },
            error: () => {
                this.toastrService.error('حدث خطأ أثناء تحميل بيانات الخريطة.');
            }
        });
    }

    triggerFileInput(): void {
        this.fileInput.nativeElement.click();
    }

    private validateImage(file: File): ImageValidationResult {
        // Format validation
        const allowedFormats = ['image/jpeg', 'image/png', 'image/gif'];
        if (!allowedFormats.includes(file.type)) {
            return {
                isValid: false,
                message: this.translate.instant('mining_area_maps_guidelines.image_guidelines.format.description')
            };
        }

        // Size validation (max 5MB)
        const maxSizeInBytes = 5 * 1024 * 1024; // 5MB
        if (file.size > maxSizeInBytes) {
            return {
                isValid: false,
                message: this.translate.instant('mining_area_maps_guidelines.image_guidelines.size.description')
            };
        }

        return { isValid: true, message: '' };
    }

    async onFileSelected(event: Event): Promise<void> {
        const input = event.target as HTMLInputElement;
        if (!input.files?.length) return;

        const file = input.files[0];
        const validation = this.validateImage(file);

        if (!validation.isValid) {
            this.messageService.add({
                severity: 'error',
                summary: this.translate.instant('error'),
                detail: validation.message
            });
            input.value = ''; // Reset input
            return;
        }

        // Additional image dimension validation
        const dimensions = await this.getImageDimensions(file);
        const minWidth = 800;
        const minHeight = 600;

        if (dimensions.width < minWidth || dimensions.height < minHeight) {
            this.messageService.add({
                severity: 'error',
                summary: this.translate.instant('error'),
                detail: this.translate.instant('mining_area_maps_guidelines.image_guidelines.position.description')
            });
            input.value = '';
            return;
        }

        // If all validations pass, proceed with image upload
        this.image = URL.createObjectURL(file);
        this.selectedFile = file;
    }

    private getImageDimensions(file: File): Promise<{ width: number; height: number }> {
        return new Promise((resolve) => {
            const img = new Image();
            img.onload = () => {
                resolve({
                    width: img.width,
                    height: img.height
                });
            };
            img.src = URL.createObjectURL(file);
        });
    }

    removeImage(): void {
        this.image = null;
        this.file = null;
        this.fileInput.nativeElement.value = '';
    }

    submitMap(): void {
        this.isSubmitted = true;

        // 🟡 تحقق من جميع الحقول المطلوبة
        if (!this.title.trim()) {
            this.toastrService.error(this.translate.instant('pleaseEnterTitleAr'));
            return;
        }
        if (!this.titleEn.trim()) {
            this.toastrService.error(this.translate.instant('pleaseEnterTitleEn'));
            return;
        }
        if (!this.subTitle.trim()) {
            this.toastrService.error(this.translate.instant('pleaseEnterSubTitleAr'));
            return;
        }
        if (!this.subTitleEn.trim()) {
            this.toastrService.error(this.translate.instant('pleaseEnterSubTitleEn'));
            return;
        }
        if (!this.descriptionAr.trim()) {
            this.toastrService.error(this.translate.instant('pleaseEnterDescriptionAr'));
            return;
        }
        if (!this.descriptionEn.trim()) {
            this.toastrService.error(this.translate.instant('pleaseEnterDescriptionEn'));
            return;
        }

        const formData = new FormData();
        formData.append('Title', this.title);
        formData.append('TitleEn', this.titleEn);
        formData.append('SubTitle', this.subTitle);
        formData.append('SubTitleEn', this.subTitleEn);
        formData.append('Description', this.descriptionAr);
        formData.append('DescriptionEn', this.descriptionEn);

        if (this.id) {
            // 🟠 تحديث
            formData.append('Id', this.id.toString());

            if (this.selectedFile) {
                formData.append('Image', this.selectedFile);
            } else if (this.image) {
                const imageName = this.extractImageName(this.image);
                formData.append('ImageUrl', imageName);
            } else {
                this.toastrService.error(this.translate.instant('pleaseSelectMapImage'));
                return;
            }

            this.miningAreaMapsService.updateMiningAreaMap(this.id, formData).subscribe({
                next: () => {
                    this.toastrService.success(this.translate.instant('mapUpdatedSuccessfully'));
                },
                error: () => {
                    this.toastrService.error(this.translate.instant('errorUpdatingMap'));
                }
            });

        } else {
            // 🟢 إنشاء جديد
            if (!this.selectedFile) {
                this.toastrService.error(this.translate.instant('pleaseSelectMapImage'));
                return;
            }

            formData.append('Image', this.selectedFile);

            this.miningAreaMapsService.createMiningAreaMap(formData).subscribe({
                next: () => {
                    this.toastrService.success(this.translate.instant('mapSavedSuccessfully'));
                    this.resetForm();
                    this.router.navigate(['/portal/maps-management']);
                },
                error: () => {
                    this.toastrService.error(this.translate.instant('errorSavingMap'));
                }
            });
        }
    }

    private resetForm(): void {
        this.mapForm.resetForm();
        this.image = null;
        this.selectedFile = null;
    }

    private extractImageName(fullUrl: string): string {
        if (!fullUrl) return '';
        const parts = fullUrl.split('imageName=');
        return parts.length > 1 ? parts[1] : '';
    }
}
