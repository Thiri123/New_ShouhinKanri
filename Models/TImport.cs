using System;
using System.Collections.Generic;

namespace New_ShouhinKanri.Models;

public partial class TImport
{
    public int ImportId { get; set; }

    public string CatalogNo { get; set; } = null!;

    public string BrandCd { get; set; } = null!;

    public byte CurrentStep { get; set; }

    public byte Status { get; set; }

    public int ItemCount { get; set; }

    public int SkuCount { get; set; }

    public string? CompletedBy { get; set; }

    public DateTime? CompletedDateTime { get; set; }

    public string? InsertOperator { get; set; }

    public DateTime? InsertDateTime { get; set; }

    public string? UpdateOperator { get; set; }

    public DateTime? UpdateDateTime { get; set; }

    public virtual ICollection<TImportItem> TImportItems { get; set; } = new List<TImportItem>();

    public virtual ICollection<TImportLog> TImportLogs { get; set; } = new List<TImportLog>();

    public virtual ICollection<TImportSku> TImportSkus { get; set; } = new List<TImportSku>();
}
