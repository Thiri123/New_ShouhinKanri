using System.ComponentModel.DataAnnotations;

namespace New_ShouhinKanri.Models.ItemImport
{
    public class ItemManagementViewModel
    {
        [Required(ErrorMessage = "Brand Code is required.")]
        [StringLength(6)]
        public string BrandCD { get; set; } = string.Empty;
        public string BrandName { get; set;} = string.Empty;
        [Required(ErrorMessage ="Maker Items is required.")]
        [StringLength(2000, ErrorMessage = "Maker items must be 2000 characters or less.")]
        public string MakerItems { get; set; } = string.Empty;

        [Required(ErrorMessage ="Catalog No. is required.")]
        [MaxLength(50)]
        public string CatalogNo { get; set; } = string.Empty;

        public List<MakerItemList> MakerItemList { get; set; } = new();
    }

    public class MakerItemList
    {
        public int No { get; set; }
        public string? LastCatalogPage { get; set; } = string.Empty;
        public string MakerItem { get; set; } = string.Empty;
        public string? MakerItemForSearch { get; set; } = string.Empty;
        public int ItemExistFLG { get; set; } = 0;
        public string? ItemCD { get; set; } = string.Empty;
        public string? ItemName { get; set; } = string.Empty;
        public decimal? PriceWithTax { get; set; }
        public string? BaseUnitCode { get; set; } = string.Empty;
        public string? SaleUnitCode { get; set; } = string.Empty;
        public int? TaxRateFLG { get; set; }
        public string? LastYearTerm { get; set; } = string.Empty;
        public string? LastSeason { get; set; } = string.Empty;
        [Required(ErrorMessage = "SportsCD is required.")]
        public string? SportsCD { get; set; } = string.Empty;
        public string? SportsName { get; set; } = string.Empty;
        public string? SegmentCD { get; set; } = string.Empty;
        public string? SegmentName { get; set; } = string.Empty;
        public string? ErrMsg { get; set; } = string.Empty;
    }
}
