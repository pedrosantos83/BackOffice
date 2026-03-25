using Microsoft.EntityFrameworkCore;
using MyProjectAPI.Models.Dtos;
using System.Runtime.CompilerServices;

namespace MyProjectAPI.Services
{
    public static class PaginationExtensions
    {
        public static async Task<PagedResult<T>> ToPagedListAsync<T>(this IQueryable<T> query, PaginationParams parameters)
        {
            var count = await Task.FromResult(query.Count()); 
            var items = query.Skip((parameters.PageNumber - 1) * parameters.PageSize)
                             .Take(parameters.PageSize)
                             .ToList(); 

            return new PagedResult<T>
            {
                Items = items,
                PageNumber = parameters.PageNumber,
                PageSize = parameters.PageSize,
                TotalCount = count
            };
        }
    }
}
