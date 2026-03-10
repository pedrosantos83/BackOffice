using Microsoft.EntityFrameworkCore;
using MyProjectAPI.Models.Dtos;
using System.Runtime.CompilerServices;

namespace MyProjectAPI.Services
{
    public static class PageExtensions
    {
        public static async Task<PagedResponse<T>> ToPagedListAsync<T>(this IQueryable<T> query, int pageNumber, int pageSize)where T : class
        {
            if (pageNumber <=0) pageNumber = 1;
            if (pageSize <=0) pageSize = 10;

            var count = await query.CountAsync();  
            var items= await query
                .Skip((pageNumber -1 ) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResponse<T>(items, count, pageNumber, pageSize);
        }
    }
}
