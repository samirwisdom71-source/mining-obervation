using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MiningObservatory.BLL.DTOs.Email;
using MiningObservatory.BLL.Interfaces;
using MiningObservatory.BLL.Services;
using MiningObservatory.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.BLL
{
    public static class BLLServiceRegistration
    {
        public static IServiceCollection AddBLLServices(this IServiceCollection services, IConfiguration configuration)
        {

            services.AddScoped<INewsService, NewsService>();
            services.AddScoped<ISaveFileService, SaveFileService>();
            services.AddScoped<ISectionService, SectionService>();
            services.AddScoped<IMineralsService, MineralsService>();
            services.AddScoped<IStudyCategoryService, StudyCategoryService>();
            services.AddScoped<IStudyService, StudyService>();
            services.AddScoped<IStaticService, StaticService>();
            services.AddScoped<ICompanyProfileService, CompanyProfileService>();
            services.AddScoped<IRecommendationService, RecommendationService>();
            services.AddScoped<IInvestmentOpportunitiesService, InvestmentOpportunitiesService>();
            services.AddScoped<IMiningAreaMapService, MiningAreaMapService>();
            services.AddScoped<IMiningAreaMapService, MiningAreaMapService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<NotificationService>();




            services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
            return services;
        }
    }
}
