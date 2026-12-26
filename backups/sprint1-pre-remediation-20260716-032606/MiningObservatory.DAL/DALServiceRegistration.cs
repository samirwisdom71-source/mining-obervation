using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MiningObservatory.BLL.DTOs.Email;
using MiningObservatory.DAL.Data;
using MiningObservatory.DAL.Identity.Models;
using MiningObservatory.DAL.Identity.Services;
using MiningObservatory.DAL.Interfaces;
using MiningObservatory.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.DAL
{
    public static  class DALServiceRegistration
    {
        public static IServiceCollection AddDALServices(this IServiceCollection services, IConfiguration configuration) 
        {
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<INewsRepository, NewsRepository>();
            services.AddScoped<ISectionRepository, SectionRepository>();
            services.AddScoped<IMineralsRepository, MineralsRepository>();
            services.AddScoped<IStudyRepository, StudyRepository>();
            services.AddScoped<IStaticRepository, StaticRepository>();
            services.AddScoped<ICompanyProfileRepository, CompanyProfileRepository>();
            services.AddScoped<IStudyCategoryRepository, StudyCategoryRepository>();
            services.AddScoped<ISectionNumberRepository, SectionNumberRepository>();
            services.AddScoped<IInvestmentOpportunitiesRepository, InvestmentOpportunitiesRepository>();
            services.AddScoped<IRecommendationRepository, RecommendationRepository>();
            services.AddScoped<IMiningAreaMapRepository, MiningAreaMapRepository>();
            services.AddScoped<IStudyAttachmentRepository, AttatchmentRepository>();
            
            return services;
        }
    }
}
