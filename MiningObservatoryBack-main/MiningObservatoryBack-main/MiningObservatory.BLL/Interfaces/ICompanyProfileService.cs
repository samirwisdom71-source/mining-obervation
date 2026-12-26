using Microsoft.AspNetCore.Http;
using MiningObservatory.BLL.DTOs.Company;
using MiningObservatory.BLL.Response;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.BLL.Interfaces
{
    public interface ICompanyProfileService
    {
        /// <summary>
        /// Retrieves the details of a company profile by its ID.
        /// </summary>
        /// <param name="id">The ID of the company profile.</param>
        /// <returns>The company profile details.</returns>
        Task<ApiResponse<CompanyProfileDto>> GetCompanyProfileAsync(int id);
        /// <summary>
        /// Retrieves a list of all company profiles.
        /// </summary>
        /// <returns>A list of company profiles.</returns>
        Task<IEnumerable<CompanyProfileDto>> GetAllCompanyProfilesAsync();
        /// <summary>
        /// Creates a new company profile.
        /// </summary>
        /// <param name="createRequest">The data for creating a new company profile.</param>
        /// <returns>The ID of the newly created company profile.</returns>
        Task<ApiResponse<CompanyProfileDto>> CreateCompanyProfileAsync(CreateCompanyProfileRequest createRequest);
        /// <summary>
        /// Updates an existing company profile.
        /// </summary>
        /// <param name="id">The ID of the company profile to update.</param>
        /// <param name="updateRequest">The updated data for the company profile.</param>
        /// <returns>A boolean indicating whether the update was successful.</returns>
        Task UpdateCompanyProfileAsync(int id, UpdateCompanyProfileRequest updateRequest);
        /// <summary>
        /// Deletes a company profile by its ID.
        /// </summary>
        /// <param name="id">The ID of the company profile to delete.</param>
        /// <returns>A boolean indicating whether the deletion was successful.</returns>
        /// 

        Task DeleteCompanyProfileAsync(int id);
        Task<CompanyProfileDto> GetCompanyProfileByCompanyIdAsync(string CompanyId);
        Task<CompanyProfileDtoUI> GetCompanyProfileByCompanyIdAsyncUI(string CompanyId);
        Task<string> UpdateCompanyProfileImageAsync(IFormFile imagePath, int CompanyId);
        Task<PagedEntityResponseDto<CompanyProfile>> GetPagedCompanyProfileAsync(int pageNumber, int pageSize);
        Task<PagedEntityResponseDto<CompanyProfilePagedDto>> GetPagedApprovedCompanyProfileAsync(int pageNumber, int pageSize);
        Task<IReadOnlyList<CompanyProfilePagedDto>> GetApprovedMapMarkersAsync(int take = 150);
        Task SuperUpdateCompanyProfileAsync(int id, SuperUpdateCompanyProfileRequest updateRequest);
        Task<string> UpdateUserProfileImageAsync(IFormFile image, string userId);
        Task ToggleCompanyVisibility(string accountId, bool status);
    }
}
