import { Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import { ImageCroppedEvent, ImageCropperComponent, LoadedImage } from 'ngx-image-cropper';
import { CarouselModule } from 'primeng/carousel';
import { AccordionModule } from 'primeng/accordion';
import { DialogModule } from 'primeng/dialog';
import { ButtonModule } from 'primeng/button';
import { ToastrService } from 'ngx-toastr';
import { FormArray, FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { CompanyService } from '../../services/company.service';
import { CompanyProfile } from '../../models/companyProfile.model';
import { EditorModule } from 'primeng/editor';
import { FileUploadModule } from 'primeng/fileupload';
import { BadgeModule } from 'primeng/badge';
import { AuthService } from '../../services/auth.service';
import { switchMap } from 'rxjs';
import { authUser } from '../../models/auth.models';
import { environment } from '../../../environments/environment.development';
import { CommonModule } from '@angular/common';
import { SubstringPipe } from '../../pipes/substring.pipe';
import { QuillModule } from 'ngx-quill'
import { ActivatedRoute, RouterModule } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';
import { LocationPickerComponent } from '../portal/locationPicker/LocationPickerComponent';
import { clearStorage } from 'mapbox-gl';
@Component({
  selector: 'app-company-profile-management',
  standalone: true,
  imports: [
    EditorModule,
    CarouselModule,
    FormsModule,
    AccordionModule,
    ButtonModule,
    ImageCropperComponent,
    DialogModule,
    FileUploadModule,
    BadgeModule,
    ReactiveFormsModule,
    CommonModule,
    SubstringPipe,
    TranslateModule,
    QuillModule,
    RouterModule,
    LocationPickerComponent
  ],
  templateUrl: './company-profile-management.component.html',
  styleUrl: './company-profile-management.component.scss'
})


export class CompanyProfileManagementComponent implements OnInit {
  apiUrl = environment.base_url;
  AccountId = '';
  isreadOnly = false;
  responsiveOptions = {} as any
  CompanyProfile = {

  } as CompanyProfile;

  companyProjects = [] as any[];
  user: authUser;
  isCompany = false;
  ngOnInit(): void {

    this.companyProductsFormTable = this.fb.group({
      companyProductsRows: this.fb.array([]),
    });
    this.responsiveOptions = [
      {
        breakpoint: '1199px',
        numVisible: 1,
        numScroll: 1
      },
      {
        breakpoint: '991px',
        numVisible: 2,
        numScroll: 1
      },
      {
        breakpoint: '767px',
        numVisible: 1,
        numScroll: 1
      }
    ];

    this.authService.authBufferSub$.subscribe((user: authUser) => {
      this.user = user;
      this.isCompany = user.roles.includes('Company');

    })

    if (this.route.snapshot.paramMap.has('id')) {
      this.isreadOnly = false;
      this.companyService.getCompanyProfileByUserId(this.route.snapshot.params['id'])
        .subscribe((res: any) => {
          this.companyId = res.id;
          this.CompanyProfile = { ...res, ProjectProducDescription: res.projectProducDescription };
          this.CompanyProfile.products.forEach((product: any) => {
            const row = this.fb.group({
              title: [product.title, Validators.required],
              titleEn: [product.titleEn, Validators.required],
              ProjectImage: [null],
              preview: [product.projectImage],
              id: [product.id]
            });
            this.companyProductsRows.push(row);
          });
          this.imagesPathes = res.companyProjects
            ;
        })
    } else {


      this.authService.authBufferSub$.pipe(switchMap((authUser: authUser) => {
        this.AccountId = authUser.userId;
        return this.companyService.getCompanyProfileByUserId(authUser.userId);
      })).subscribe((res: any) => {
        this.companyId = res.id;
        this.CompanyProfile = { ...res, ProjectProducDescription: res.projectProducDescription };
        this.CompanyProfile.products.forEach((product: any) => {
          const row = this.fb.group({
            title: [product.title, Validators.required],
            titleEn: [product.titleEn, Validators.required],
            ProjectImage: [null],
            preview: [product.projectImage],
            id: [product.id]
          });
          this.companyProductsRows.push(row);
        });
        this.imagesPathes = res.companyProjects
          ;
      })
    }
  }
  // ===================================view data ======================================
  uploadedFiles: any[] = [];
  constructor(
    private fb: FormBuilder,
    private el: ElementRef,
    private toasterService: ToastrService,
    private companyService: CompanyService,
    private authService: AuthService,
    private route: ActivatedRoute
  ) { }
  onUpload(event: any) {
    for (let file of event.files) {
      this.uploadedFiles.push(file);
    }
    this.toasterService.info("تم رفع الصور بنجاح");
  }

  companyProductsFormTable: FormGroup;

  get companyProductsRows(): FormArray {
    return this.companyProductsFormTable.get('companyProductsRows') as FormArray;
  }
  HasUnsavedChanges = false;
  selectedProjectProductRowIndex = 0;
  isEditMode = false;
  addcompanyProductsIndustry() {

    if (this.companyProductsFormTable.valid) {
      this.HasUnsavedChanges = true;
      const row = this.fb.group({
        title: ['', Validators.required],
        titleEn: ['', Validators.required],
        ProjectImage: [null],
        preview: [null],
        id: [0]
      });

      this.companyProductsRows.push(row);
      this.selectedProjectProductRowIndex = this.companyProductsRows.length - 1;
      this.isEditMode = true;

    } else {

      this.toasterService.warning("اكمل الصف الحالي قبل البدء في صف أخر");
    }
  }
  DeleteProjectProductndustry(index: number) {
    this.HasUnsavedChanges = true;
    this.companyProductsRows.removeAt(index);
  }
  onDynamicFileChange(event: Event, rowIndex: number) {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files.length > 0) {
      const file = input.files[0];
      // Update the image field for the specific row
      const rowsArray = this.companyProductsRows;
      // rowsArray.at(rowIndex).patchValue({ industryImage: file });
      const reader = new FileReader();
      reader.onload = () => {
        rowsArray.at(rowIndex).patchValue({ preview: reader.result, ProjectImage: file });
      };
      reader.readAsDataURL(file); // Convert file to base64
    }
  }
  saveProjectProductNewRow() {
    this.selectedProjectProductRowIndex = 0;
    this.isEditMode = false;
  }
  editProjectProductRow(i: number) {
    // this.HasUnsavedChanges = true;
    this.selectedProjectProductRowIndex = i;
    this.isEditMode = true;
  }
  isSubmitted = false;
  companyId = 0;
  onSubmit() {
    this.isSubmitted = true;

    const ProjectProducDescription = this.el.nativeElement.querySelector('#project_description_ar');
    const ProjectProducDescriptionText = ProjectProducDescription?.querySelector('.ql-editor')?.innerHTML?.trim() ?? "";

    const ProjectProducDescriptionEn = this.el.nativeElement.querySelector('#project_description_en');
    const ProjectProducDescriptionTextEn = ProjectProducDescriptionEn?.querySelector('.ql-editor')?.innerHTML?.trim() ?? "";

    // 🔍 التحقق من الحقول الأساسية
    if (!this.CompanyProfile.companyName || !this.CompanyProfile.companyName.trim()) {
      this.toasterService.warning("يرجى إدخال اسم الشركة");
      return;
    }

    if (!this.CompanyProfile.companyDescription || !this.CompanyProfile.companyDescription.trim()) {
      this.toasterService.warning("يرجى إدخال وصف الشركة باللغة العربية");
      return;
    }

    if (!this.CompanyProfile.companyDescriptionEn || !this.CompanyProfile.companyDescriptionEn.trim()) {
      this.toasterService.warning("يرجى إدخال وصف الشركة باللغة الإنجليزية");
      return;
    }

    if (!ProjectProducDescriptionText || ProjectProducDescriptionText === '<p><br></p>') {
      this.toasterService.warning("يرجى إدخال وصف المشاريع باللغة العربية");
      return;
    }

    if (!ProjectProducDescriptionTextEn || ProjectProducDescriptionTextEn === '<p><br></p>') {
      this.toasterService.warning("يرجى إدخال وصف المشاريع باللغة الإنجليزية");
      return;
    }

    if (!this.images.length && !this.imagesPathes.length) {
      this.toasterService.warning('يرجى إدخال صور المشاريع');
      return;
    }

    const products = this.companyProductsFormTable.value.companyProductsRows;

    // 🔸 تحقق من وجود منتج واحد على الأقل
    if (!products || products.length === 0) {
      this.toasterService.warning("يرجى إدخال منتج واحد على الأقل ضمن منتجات الشركة");
      return;
    }

    // 🔸 تحقق من أن كل منتج يحتوي على صورة
    const hasMissingImage = products.some((product: any) => {
      return !product.preview || product.preview.trim() === '';
    });

    if (hasMissingImage) {
      this.toasterService.warning("يرجى إدخال صورة لكل منتج  ");
      return;
    }


    // ✅ تجهيز البيانات
    const formData = new FormData();

    this.companyProductsFormTable.value.companyProductsRows.forEach((companyProduct: any, index: number) => {
      formData.append(`Products[${index}].Title`, companyProduct.title);
      formData.append(`Products[${index}].TitleEn`, companyProduct.titleEn);
      formData.append(`Products[${index}].Id`, companyProduct.id);
      if (companyProduct.preview.length > 255) {
        formData.append(`Products[${index}].ProjectImage`, companyProduct.ProjectImage);
      } else {
        formData.append(`Products[${index}].ImagePath`, companyProduct.preview);
      }
    });

    this.images.forEach((file) => {
      formData.append('CompanyProjects', file);
    });

    this.imagesPathes.forEach((path, index) => {
      formData.append(`projectPathes[${index}]`, path);
    });

    formData.append('CompanyDescription', this.CompanyProfile.companyDescription);
    formData.append('companyName', this.CompanyProfile.companyName);
    formData.append('CompanyDescriptionEn', this.CompanyProfile.companyDescriptionEn);
    formData.append('ProjectProducDescription', ProjectProducDescriptionText);
    formData.append('ProjectProducDescriptionEn', ProjectProducDescriptionTextEn);
    formData.append('NoProject', this.CompanyProfile.noProject || '0');
    formData.append('latitude', this.CompanyProfile.latitude || '0');
    formData.append('longitude', this.CompanyProfile.longitude || '0');
    formData.append('NoProduct', this.CompanyProfile.noProduct || '0');

    // ✅ إرسال الطلب
    this.companyService.updateCompanyProfile(formData, this.companyId).subscribe(
      (res) => {
        this.toasterService.success("تم التحديث بنجاح");
      },
      (error) => {
        console.error("Backend Error:", error);
        const message = error?.error?.message || "حدث خطأ أثناء التحديث الرجاء المحاولة مرة أخرى";
        this.toasterService.error(message);
      }
    );
  }

  images: File[] = [];
  imagesPathes: string[] = [];


  // ==================
  @ViewChild('fileInput') fileInput!: ElementRef<HTMLInputElement>;
  triggerFileInput() {
    this.fileInput.nativeElement.click();
  }
  onSelect(event: any): void {

  }

  maxFiles: number = 10; // Maximum file upload limit

  onFileChange(event: Event): void {
    const input = event.target as HTMLInputElement;

    if (input.files && input.files.length > 0) {
      const selectedFiles = Array.from(input.files);

      // Check if the total number of files exceeds the maximum limit
      if (this.uploadedFiles.length + selectedFiles.length > this.maxFiles) {
        const excess = this.uploadedFiles.length + selectedFiles.length - this.maxFiles;
        this.toasterService.warning(`يمكنك رفع ${this.maxFiles} صور كحد أقصى. يرجى إزالة ${excess} ملف/ملفات.`);
        return;
      }

      // Process each selected file
      selectedFiles.forEach((file) => {
        this.images.push(file);
        const reader = new FileReader();
        reader.onload = () => {
          this.uploadedFiles.push({
            name: file.name,
            size: file.size, // Add file size in bytes
            url: reader.result as string, // Set the image URL
          });
        };
        reader.readAsDataURL(file); // Read the file as data URL
      });
    }
  }

  formatFileSize(size: number): string {
    if (size < 1024) {
      return `${size} bytes`;
    } else if (size < 1048576) {
      return `${(size / 1024).toFixed(1)} KB`;
    } else {
      return `${(size / 1048576).toFixed(1)} MB`;
    }
  }

  removeFile(index: number): void {
    this.uploadedFiles.splice(index, 1); // Remove file by index
  }



  // =======================
  deleteProductImage(index: number) {
    const rowsArray = this.companyProductsRows;
    rowsArray.at(index).patchValue({ industryImage: null, preview: '' });
  }


  isProfileMoadalVisible: boolean = false;

  position: any = 'center';
  onProfileImageUpdate(position: any) {
    this.position = position;
    this.isProfileMoadalVisible = !this.isreadOnly;

  }



  // ================================================
  imageChangedEvent: Event | null = null;
  croppedImage: any;



  fileChangeEvent(event: Event): void {
    this.imageChangedEvent = event;
  }
  croppedImageForPerview: any;
  imageCropped(event: ImageCroppedEvent) {
    this.croppedImage = event.blob;
    this.blobToBase64(this.croppedImage).then(base64 => {
      this.croppedImageForPerview = base64; // Now you can use this in your <img [src]>
    });
  }

  blobToBase64(blob: any): Promise<string> {
    return new Promise((resolve, reject) => {
      const reader = new FileReader();
      reader.readAsDataURL(blob); // This will convert it to base64
      reader.onloadend = () => {
        resolve(reader.result as string);
      };
      reader.onerror = (err) => reject(err);
    });
  }

  imageLoaded(image: LoadedImage) {
    // show cropper
  }
  cropperReady() {
    // cropper ready
  }
  loadImageFailed() {
    // show message
  }



  onUpdateProfileImage() {

    var formData = new FormData();
    // if (!this.images.length) {
    //   this.toasterService.warning("الرجاء إخال صور المشاريع");
    // }
    formData.append('CompanyProfileImage', this.croppedImage);
    this.companyService.updateCompanyProfileImage(formData, this.companyId).subscribe((res) => {
      this.toasterService.success("تم التحديث بنجاح");
      this.isProfileMoadalVisible = false;
    }, (err) => {
      this.toasterService.error("حدث خطأ أثناء التحديث الرجاء المحاولة مرة أخرى");
    })
  }


  removeProjectImagesPathe(index: number) {
    this.imagesPathes.splice(index, 1);
  }

  ToggleStudyVisibility() {
    this.companyService.toggleCompanysVisibility(this.CompanyProfile.companyId, !this.CompanyProfile.isApproved).subscribe(res => {
      if (this.CompanyProfile.isApproved) {
        this.toasterService.success("تمت الموافقة على المحتوى وهو الآن متاح للجمهور.");
      } else {
        this.toasterService.success("تم إخفاء المحتوى بنجاح ولم يعد متاحًا للجمهور.");
      }
    }, (err) => {
      this.toasterService.error("");
    })
  }
  onLocationSelected(location: { lat: number, lng: number }) {
    this.CompanyProfile.latitude = location.lat.toString();
    this.CompanyProfile.longitude = location.lng.toString();
  }
}
