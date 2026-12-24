using System;
using System.Collections.Generic;

namespace New_ShouhinKanri.Models;

public partial class TImportSku
{
    public int ImportId { get; set; }

    public int RowNo { get; set; }

    public byte RowStatus { get; set; }

    public byte? Flag { get; set; }

    public int? AdminNo { get; set; }

    public DateOnly? ChangeDate { get; set; }

    public string? Skucd { get; set; }

    public byte? VariousFlg { get; set; }

    public string? Skuname { get; set; }

    public string? SkunameLong { get; set; }

    public string? SkushortName { get; set; }

    public string? ItemCd { get; set; }

    public int? SizeNo { get; set; }

    public int? ColorNo { get; set; }

    public string? JanCd { get; set; }

    public byte? SetKbn { get; set; }

    public byte? PresentKbn { get; set; }

    public byte? SampleKbn { get; set; }

    public byte? DiscountKbn { get; set; }

    public string? SizeName { get; set; }

    public string? ColorName { get; set; }

    public string? SizeNameLong { get; set; }

    public string? ColorNameLong { get; set; }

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

    public string? LastCatalogNolong { get; set; }

    public string? LastCatalogPageLong { get; set; }

    public string? LastCatalogText { get; set; }

    public int? SetAdminCd { get; set; }

    public string? SetItemCd { get; set; }

    public string? SetSkucd { get; set; }

    public int? SetSu { get; set; }

    public string? MakerItemForSearch { get; set; }

    public string? SkunameForSearch { get; set; }

    public DateOnly? ApprovalDate { get; set; }

    public byte? DeleteFlg { get; set; }

    public string? InsertOperator { get; set; }

    public DateTime? InsertDateTime { get; set; }

    public string? UpdateOperator { get; set; }

    public DateTime? UpdateDateTime { get; set; }

    public string? ErrorMessage { get; set; }

    public virtual TImport Import { get; set; } = null!;
}
