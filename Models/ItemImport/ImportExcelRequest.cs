namespace New_ShouhinKanri.Models.ItemImport
{
    public class ImportExcelRequest
    {
        public IFormFile File { get; set; } = default!;
        public string? BrandCd { get; set; }
        public string? CatalogNo { get; set; }
        public string? SupplierCCd { get; set; }
        public string? SupplierTCd { get; set; }

    }
}
