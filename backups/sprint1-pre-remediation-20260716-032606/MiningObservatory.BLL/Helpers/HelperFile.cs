using MiningObservatory.BLL.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.BLL.Helpers
{
    public static class HelperFile
    {
        public static string GetFolderPath(UploadFolder folder)
        {
            return folder switch
            {
                UploadFolder.news => "uploads/news",
                UploadFolder.minerals => "uploads/minerals",
                UploadFolder.HeroSection => "uploads/HeroSection",
                UploadFolder.study => "uploads/study",
                UploadFolder.company => "uploads/company",
                UploadFolder.Maps => "uploads/maps",
                UploadFolder.investmentOpportunities => "uploads/investmentOpportunities",
                UploadFolder.studyFiles => "uploads/studyFiles",
                UploadFolder.user => "uploads/user",
                _ => throw new ArgumentOutOfRangeException(nameof(folder), folder, null)
            };
        }
    }
}
