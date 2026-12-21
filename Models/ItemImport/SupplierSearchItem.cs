namespace New_ShouhinKanri.Models.ItemImport
{
    // One row of the supplier search popup (M_Supplier_C or M_Supplier_T)
    public class SupplierSearchItem
    {
        public string SupplierCd { get; set; } = "";
        public string? SupplierName { get; set; }
    }
}
