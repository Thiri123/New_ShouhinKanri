using System;
using System.Collections.Generic;

namespace New_ShouhinKanri.Models;

public partial class TImportItem
{
    public int ImportId { get; set; }

    public int RowNo { get; set; }

    public string? ItemCd { get; set; }

    public DateOnly? ChangeDate { get; set; }

    public byte? VariousFlg { get; set; }

    public string? ItemName { get; set; }

    public string? ItemNameLong { get; set; }

    public string? ItemshortName { get; set; }

    public byte? SetKbn { get; set; }

    public byte? PresentKbn { get; set; }

    public byte? SampleKbn { get; set; }

    public byte? DiscountKbn { get; set; }

    public byte? SizeCount { get; set; }

    public byte? ColorCount { get; set; }

    public string? BrandCd { get; set; }

    public string? MakerItem { get; set; }

    public string? TaniCd { get; set; }

    public string? SportsCd { get; set; }

    public string? SegmentCd { get; set; }

    public byte? VirtualFlg { get; set; }

    public byte? TaxRateFlg { get; set; }

    public decimal? PriceWithTax { get; set; }

    public decimal? PriceOutTax { get; set; }

    public DateOnly? MakerSaleStartDate { get; set; }

    public string? CommentInStore { get; set; }

    public string? CommentOutStore { get; set; }

    public string? LastYearTerm { get; set; }

    public string? LastSeason { get; set; }

    public string? LastCatalogNo { get; set; }

    public string? LastCatalogPage { get; set; }

    public string? LastCatalogText { get; set; }

    public string? LastInstructionsNo { get; set; }

    public DateOnly? LastInstructionsDate { get; set; }

    public DateOnly? ApprovalDate { get; set; }

    public DateTime? ApprovalDateTime { get; set; }

    public string? TagName01 { get; set; }

    public string? TagName02 { get; set; }

    public string? TagName03 { get; set; }

    public string? TagName04 { get; set; }

    public string? TagName05 { get; set; }

    public string? TagName06 { get; set; }

    public string? TagName07 { get; set; }

    public string? TagName08 { get; set; }

    public string? TagName09 { get; set; }

    public string? TagName10 { get; set; }

    public string? MakerItemForSearch { get; set; }

    public string? SkunameForSearch { get; set; }

    public int? BaseUnitCode { get; set; }

    public int? SaleUnitCode { get; set; }

    public string? SupplierC { get; set; }

    public string? SupplierT { get; set; }

    public byte DeleteFlg { get; set; }

    public string? InsertOperator { get; set; }

    public DateTime? InsertDateTime { get; set; }

    public string? UpdateOperator { get; set; }

    public DateTime? UpdateDateTime { get; set; }

    public virtual TImport Import { get; set; } = null!;
}
