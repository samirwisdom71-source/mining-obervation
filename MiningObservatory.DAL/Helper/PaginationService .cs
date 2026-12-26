

using MiningObservatory.DAL.Interfaces;
using MiningObservatory.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.BLL.Services
{
    public static class PaginationService
    {
        public static Paginator GetPaginationMetadata(int page, int pageSize, int totalRecords)
        {
            var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            var noRecords = Math.Min(pageSize, totalRecords - (page - 1) * pageSize);
            return new Paginator
            {
                Page = page,
                PageSize = pageSize,
                NoRecords = noRecords,
                TotalRecords = totalRecords,
                TotalPages = totalPages
            };
        }
    }
}
