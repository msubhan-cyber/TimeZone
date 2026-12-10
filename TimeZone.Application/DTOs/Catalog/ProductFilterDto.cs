using System;
using System.Collections.Generic;
using System.Text;
using TimeZone.Domain.Enums;

namespace TimeZone.Application.DTOs.Catalog
{
    public class ProductFilterDto
    {
        public string? Search { get; set; }
        public int? CategoryId { get; set; }
        public int? BrandId { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public Gender? Gender { get; set; }
        public string? SortBy { get; set; }          // "price_asc", "price_desc", "newest"
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 12;
    }
}
