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
        public string MakerItems { get; set; } = string.Empty;

        [Required(ErrorMessage ="Catalog No. is required.")]
        [MaxLength(50)]
        public string CatalogNo { get; set; } = string.Empty;

        public List<MakerItemList> makerItemList = new();
    }

    public class MakerItemList
    {

    }
}
