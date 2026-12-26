using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using MiningObservatory.BLL.DTOs.Company;
using MiningObservatory.BLL.Interfaces;
using MiningObservatory.BLL.Response;
using MiningObservatory.BLL.Validators.Company;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Exceptions;
using MiningObservatory.DAL.Identity.Models;
using MiningObservatory.DAL.Identity.Services;
using MiningObservatory.DAL.Interfaces;
using MiningObservatory.DAL.Models;


namespace MiningObservatory.BLL.Services
{
    public class CompanyProfileService : ICompanyProfileService
    {
        public CompanyProfileService(
            ICompanyProfileRepository companyProfileRepository,
            IAuthService authService,
            ISaveFileService saveFileService,
             IHttpContextAccessor httpContextAccessor,
            UserManager<ApplicationUser> userManager,
            IMapper mapper

            )
        {
            _companyProfileRepository = companyProfileRepository;
            _authService = authService;
            _saveFileService = saveFileService;
            _httpContextAccessor = httpContextAccessor;
            _userManager = userManager;
            _mapper = mapper;
        }

        public ICompanyProfileRepository _companyProfileRepository { get; }
        public IAuthService _authService { get; }
        public ISaveFileService _saveFileService { get; }
        public IHttpContextAccessor _httpContextAccessor { get; }
        public UserManager<ApplicationUser> _userManager { get; }
        public IMapper _mapper { get; }

        public async Task<ApiResponse<CompanyProfileDto>> CreateCompanyProfileAsync(CreateCompanyProfileRequest createRequest)
        {
            if (createRequest == null)
                return new ApiResponse<CompanyProfileDto>(new BadRequestException("طلب إنشاء الحساب غير صالح."));

            var validator = new CreateCompanyProfileRequestValidator();
            var validationsResults = await validator.ValidateAsync(createRequest);
            var errorMessages = new List<string>();
            if (validationsResults.Errors.Count > 0)
            {
                foreach (var error in validationsResults.Errors)
                {
                    errorMessages.Add(error.ErrorMessage);
                }
                return new ApiResponse<CompanyProfileDto>(new BadRequestException(string.Join('|', errorMessages)));
            }
            var registerModel = new RegisterModel()
            {
                Name = createRequest.CompanyName,
                Username = (createRequest.Email ?? "").Split('@')[0],
                Email = createRequest.Email ?? "",
                Password = createRequest.Password ?? "",
            };
            var authResult = await _authService.RegisterAsync(registerModel, "Company");
            // Treat as error only real failures (e.g. duplicate email). When account is created but email confirmation is required, authResult.Email is set and we continue.
            if (authResult != null && !authResult.IsAuthenticated && string.IsNullOrEmpty(authResult.Email))
            {
                return new ApiResponse<CompanyProfileDto>(new BadRequestException(authResult.Message ?? "فشل تسجيل المستخدم."));
            }

            string logoPath = "";
            if (createRequest.CompanyLogo != null)
                logoPath = _saveFileService.SaveFile(createRequest.CompanyLogo, Enums.UploadFolder.company);

            var company = await _userManager.FindByEmailAsync(createRequest.Email);
            if (company == null)
                return new ApiResponse<CompanyProfileDto>(new BadRequestException("لم يتم العثور على المستخدم بعد التسجيل. يرجى المحاولة مرة أخرى."));

            var companyProfile = new CompanyProfile();
            companyProfile.CompanyName = createRequest.CompanyName;
            companyProfile.ProfileImage = logoPath;
            companyProfile.Company = company;
            company.ProfileImageUrl = logoPath;
            await _userManager.UpdateAsync(company);
            await _companyProfileRepository.AddAsync(companyProfile);
            return new ApiResponse<CompanyProfileDto>();
        }





  

        public Task<IEnumerable<CompanyProfileDto>> GetAllCompanyProfilesAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<ApiResponse<CompanyProfileDto>> GetCompanyProfileAsync(int id)
        {
            var rslt = _mapper.Map<CompanyProfileDto>(await _companyProfileRepository.GetByIdAsync(id));
            await _companyProfileRepository.UpdateCompanyViews(id);
            return new ApiResponse<CompanyProfileDto>(rslt);
        }

        public async Task UpdateCompanyProfileAsync(int id, UpdateCompanyProfileRequest updateRequest)
        {


            var CompanyProfile = await _companyProfileRepository.GetByIdAsync(id);
            if (CompanyProfile is null)
            {
                throw new NotFoundException(nameof(CompanyProfile), id);
            }
            //CompanyProfile.CompanyName = updateRequest.CompanyName;
            CompanyProfile.CompanyDescription = updateRequest.CompanyDescription;
            CompanyProfile.ProjectProducDescription = updateRequest.ProjectProducDescription;
            CompanyProfile.NoProduct = updateRequest.NoProduct;
            CompanyProfile.NoProject = updateRequest.NoProject;

            var CompanyProjectsPathList = new List<string>();
            foreach (var item in updateRequest.CompanyProjects)
            {
                var filePath = _saveFileService.SaveFile(item, Enums.UploadFolder.company);
                CompanyProjectsPathList.Add(filePath);
            }
            CompanyProfile.CompanyProjects = CompanyProjectsPathList;

            var products = new List<CompanyProduct>();
            foreach (var item in updateRequest.Products)
            {
                var filePath = _saveFileService.SaveFile(item.ProjectImage, Enums.UploadFolder.company);
                products.Add(new CompanyProduct()
                {
                    ProjectImage = filePath,
                    Title = item.Title,
                });
            }
            CompanyProfile.Products = products;
            await _companyProfileRepository.UpdateAsync(CompanyProfile);
        }
        public async Task SuperUpdateCompanyProfileAsync(int id, SuperUpdateCompanyProfileRequest updateRequest)
        {
            var companyProfile = await _companyProfileRepository.GetCompanyProfileIdTreeAsync(id);
            if (companyProfile is null)
            {
                throw new NotFoundException(nameof(CompanyProfile), id);
            }

            // Update fields for company profile
            companyProfile.CompanyDescription = updateRequest.CompanyDescription;
            companyProfile.CompanyName = updateRequest.CompanyName;
            companyProfile.CompanyNameEn = updateRequest.CompanyNameEn;
            companyProfile.CompanyDescriptionEn = updateRequest.CompanyDescriptionEn;
            companyProfile.ProjectProducDescription = updateRequest.ProjectProducDescription;
            companyProfile.ProjectProducDescriptionEn = updateRequest.ProjectProducDescriptionEn;
            companyProfile.NoProduct = updateRequest.NoProduct;
            companyProfile.NoProject = updateRequest.NoProject;
            companyProfile.Latitude = updateRequest.Latitude;
            companyProfile.Longitude = updateRequest.Longitude;
            companyProfile.WebsiteUrl = updateRequest.WebsiteUrl;
            companyProfile.ContactEmail = updateRequest.ContactEmail;
            companyProfile.ContactPhone = updateRequest.ContactPhone;
            companyProfile.IndustryAr = updateRequest.IndustryAr;
            companyProfile.IndustryEn = updateRequest.IndustryEn;
            companyProfile.ActivityAr = updateRequest.ActivityAr;
            companyProfile.ActivityEn = updateRequest.ActivityEn;
            companyProfile.LicenseInfoAr = updateRequest.LicenseInfoAr;
            companyProfile.LicenseInfoEn = updateRequest.LicenseInfoEn;
            companyProfile.DisplayOrder = updateRequest.DisplayOrder;
            if (updateRequest.LayerType.HasValue)
                companyProfile.LayerType = (MiningObservatory.DAL.Enum.FacilityLayerType)updateRequest.LayerType.Value;

            // Handle company project files
            var companyProjectsPathList = new List<string>();
            if (updateRequest.CompanyProjects is not null)
            {
                foreach (var item in updateRequest.CompanyProjects)
                {
                    var filePath = _saveFileService.SaveFile(item, Enums.UploadFolder.company);
                    companyProjectsPathList.Add(filePath);
                }
            }
            companyProfile.CompanyProjects = companyProjectsPathList;

            companyProfile.CompanyProjects ??= new List<string>();
            companyProfile.CompanyProjects.AddRange(updateRequest.ProjectPathes ?? new List<string>());
            // Process product updates, additions, and deletions
            var productsToDelete = companyProfile.Products.ToList(); // Get a copy of existing products to track deletions

            foreach (var item in updateRequest.Products)
            {
                if (item.ProjectImage is not null)
                {
                    // Save file for new image and create or update product
                    var filePath = _saveFileService.SaveFile(item.ProjectImage, Enums.UploadFolder.company);

                    // Check if product exists, update it
                    var existingProduct = companyProfile.Products.FirstOrDefault(p => p.Id == item.Id);
                    if (existingProduct != null)
                    {
                        existingProduct.ProjectImage = filePath;
                        existingProduct.Title = item.Title;
                        existingProduct.TitleEn = item.TitleEn;
                        productsToDelete.Remove(existingProduct); // Mark this product as updated
                    }
                    else
                    {
                        // New product, add it
                        companyProfile.Products.Add(new CompanyProduct()
                        {
                            ProjectImage = filePath,
                            Title = item.Title,
                            TitleEn = item.TitleEn,
                            Id = item.Id // assuming Id is provided for the new product
                        });
                    }
                }
                else
                {
                    // Update existing product if image path exists
                    var existingProduct = companyProfile.Products.FirstOrDefault(p => p.Id == item.Id);
                    if (existingProduct != null)
                    {
                        existingProduct.ProjectImage = item.ImagePath;
                        existingProduct.Title = item.Title;
                        existingProduct.TitleEn = item.TitleEn;
                        productsToDelete.Remove(existingProduct); // Mark this product as updated
                    }
                    else
                    {
                        // New product without image, add it
                        companyProfile.Products.Add(new CompanyProduct()
                        {
                            Id = item.Id,
                            ProjectImage = item.ImagePath,
                            Title = item.Title,
                            TitleEn = item.TitleEn,
                        });
                    }
                }
            }

            // Delete removed products
            foreach (var productToDelete in productsToDelete)
            {
                companyProfile.Products.Remove(productToDelete);
            }

            companyProfile.IsApproved = false;
            // Save the updated profile
            await _companyProfileRepository.UpdateAsync(companyProfile);
        }









        public async Task SuperEdiCompanyProfileAsync(int id, UpdateCompanyProfileRequest updateRequest)
        {


            var CompanyProfile = await _companyProfileRepository.GetByIdAsync(id);
            if (CompanyProfile is null)
            {
                throw new NotFoundException(nameof(CompanyProfile), id);
            }
            //CompanyProfile.CompanyName = updateRequest.CompanyName;
            CompanyProfile.CompanyDescription = updateRequest.CompanyDescription;
            CompanyProfile.ProjectProducDescription = updateRequest.ProjectProducDescription;
            CompanyProfile.NoProduct = updateRequest.NoProduct;
            CompanyProfile.NoProject = updateRequest.NoProject;

            var CompanyProjectsPathList = new List<string>();
            foreach (var item in updateRequest.CompanyProjects)
            {
                var filePath = _saveFileService.SaveFile(item, Enums.UploadFolder.company);
                CompanyProjectsPathList.Add(filePath);
            }
            CompanyProfile.CompanyProjects = CompanyProjectsPathList;

            var products = new List<CompanyProduct>();
            foreach (var item in updateRequest.Products)
            {
                var filePath = _saveFileService.SaveFile(item.ProjectImage, Enums.UploadFolder.company);
                products.Add(new CompanyProduct()
                {
                    ProjectImage = filePath,
                    Title = item.Title,
                });
            }
            CompanyProfile.Products = products;
            //CompanyProfile.IsApproved = true;
            await _companyProfileRepository.UpdateAsync(CompanyProfile);
        }




        public async Task<CompanyProfileDto> GetCompanyProfileByCompanyIdAsync(string CompanyId)
        {
            var rslt = await _companyProfileRepository.GetCompanyProfileByCompanyIdAsync(CompanyId);
            await _companyProfileRepository.UpdateCompanyViews(rslt.Id);
            var toBeReturne = _mapper.Map<CompanyProfileDto>(rslt);
            toBeReturne.ProjectProducDescriptionEn = rslt.ProjectProducDescriptionEn;
            return toBeReturne;
        }

        public async Task<CompanyProfileDtoUI> GetCompanyProfileByCompanyIdAsyncUI(string CompanyId)
        {
            var lang = _httpContextAccessor.HttpContext?.Request.Headers["Accept-Language"].ToString();
            var preferAr = string.Equals(lang, "ar", StringComparison.OrdinalIgnoreCase);
            var rslt = await _companyProfileRepository.GetCompanyProfileByCompanyIdAsync(CompanyId);
            
            // Handle case where company profile doesn't exist yet
            if (rslt == null)
            {
                return new CompanyProfileDtoUI()
                {
                    CompanyId = CompanyId,
                    CompanyName = null,
                    CompanyDescription = null,
                    ProjectProducDescription = null,
                    ProfileImage = null,
                    NoProduct = null,
                    NoProject = null,
                    Views = 0,
                    CompanyProjects = null,
                    Longitude = 0.0,
                    Latitude = 0.0,
                    Products = new List<CompanyProductDTOUI>()
                };
            }
            
            // Update views only if company profile exists
            await _companyProfileRepository.UpdateCompanyViews(rslt.Id);

            static string Pick(bool ar, string? primary, string? secondary) =>
                !string.IsNullOrWhiteSpace(ar ? primary : secondary)
                    ? (ar ? primary! : secondary!)
                    : (ar ? secondary : primary) ?? string.Empty;
            
            var toBeReturned = new CompanyProfileDtoUI()
            {
                Id = rslt.Id,
                CompanyId = CompanyId,
                CompanyName = Pick(preferAr, rslt.CompanyName, rslt.CompanyNameEn),
                CompanyDescription = Pick(preferAr, rslt.CompanyDescription, rslt.CompanyDescriptionEn),
                ProjectProducDescription = Pick(preferAr, rslt.ProjectProducDescription, rslt.ProjectProducDescriptionEn),
                ProfileImage = rslt.ProfileImage,
                NoProduct = rslt.NoProduct,
                NoProject = rslt.NoProject,
                Views = rslt.Views ?? 0,
                CompanyProjects = rslt.CompanyProjects,
                Longitude = rslt.Longitude ?? 0.0,
                Latitude = rslt.Latitude ?? 0.0,
                WebsiteUrl = rslt.WebsiteUrl,
                ContactEmail = rslt.ContactEmail,
                ContactPhone = rslt.ContactPhone,
                Industry = Pick(preferAr, rslt.IndustryAr, rslt.IndustryEn),
                Activity = Pick(preferAr, rslt.ActivityAr, rslt.ActivityEn),
                LicenseInfo = Pick(preferAr, rslt.LicenseInfoAr, rslt.LicenseInfoEn),
                Products = rslt.Products?.Select(p => new CompanyProductDTOUI()
                {
                    Title = Pick(preferAr, p.Title, p.TitleEn),
                    ProjectImage = p.ProjectImage,
                    Id = p.Id,
                }).ToList() ?? new List<CompanyProductDTOUI>()
            };

            return toBeReturned;
        }

        public async Task<PagedEntityResponseDto<CompanyProfile>> GetPagedCompanyProfileAsync(int pageNumber, int pageSize)
        {
            return await _companyProfileRepository.GetPagedCompanyProfileReponseAsync(pageNumber, pageSize);
        }

        public async Task<string> UpdateCompanyProfileImageAsync(IFormFile image, int CompanyId)
        {
            var imagepath = _saveFileService.SaveFile(image, Enums.UploadFolder.company);
            var companyTobUpdated = await _companyProfileRepository.GetByIdAsync(CompanyId);
             var user= await _userManager.FindByIdAsync(companyTobUpdated.CompanyId);
           
            if (companyTobUpdated is null)
            {
                throw new NotFoundException(nameof(companyTobUpdated), CompanyId);
            }
            user.ProfileImageUrl = imagepath;
            companyTobUpdated.ProfileImage = imagepath;
            await _userManager.UpdateAsync(user);
            await _companyProfileRepository.UpdateAsync(companyTobUpdated);
            return imagepath;
        }
        public async Task<PagedEntityResponseDto<CompanyProfilePagedDto>> GetPagedApprovedCompanyProfileAsync(int pageNumber, int pageSize)
        {
            return await _companyProfileRepository.GetPagedApprovedCompanyProfileReponseAsync(pageNumber, pageSize);
        }

        public Task<IReadOnlyList<CompanyProfilePagedDto>> GetApprovedMapMarkersAsync(int take = 150) =>
            _companyProfileRepository.GetApprovedMapMarkersAsync(take);

        public async Task ToggleCompanyVisibility(string accountId, bool status)
        {
            await _companyProfileRepository.ToggleCompanyVisiability(accountId, status);
        }

        public async  Task DeleteCompanyProfileAsync(int id)
        {
           var companToBeDeleted= await _companyProfileRepository.GetByIdAsync(id);
            if (companToBeDeleted is null)
            {
                throw new NotFoundException(nameof(companToBeDeleted),id);
            }
            await _companyProfileRepository.DeleteAsync(companToBeDeleted);
        }

        public async Task<string> UpdateUserProfileImageAsync(IFormFile image, string userId)
        {
            if (image == null || image.Length == 0)
                throw new BadRequestException("الرجاء رفع صورة صالحة.");

            // 1. Save the image using your file service
            var imagePath = await _saveFileService.SaveFileAsync(image, Enums.UploadFolder.user);

            // 2. Get the user
            var userToUpdate = await _userManager.FindByIdAsync(userId);
            if (userToUpdate == null)
                throw new NotFoundException(nameof(ApplicationUser), userId);

            // 3. Update image path
            userToUpdate.ProfileImageUrl = imagePath;

            // 4. Save changes
            var result = await _userManager.UpdateAsync(userToUpdate);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new BadRequestException(errors);
            }

            return imagePath;
        }



    }
}
