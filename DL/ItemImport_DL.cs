using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using New_ShouhinKanri.Data;
using New_ShouhinKanri.Models;
using New_ShouhinKanri.Models.ItemImport;
using System.Data;
using System.Data.SqlTypes;

namespace New_ShouhinKanri.DL
{
    public interface IItemImportRepository
    {
        Task<MCommonBrand> GetBrandNameByBrandCD(string BrandCD);
        Task<List<MCommonBrand>> SearchBrands(string? keyword, int maxRows);
        Task<List<MMaker>> SearchMakers(string? keyword, int maxRows);
        Task<List<SupplierSearchItem>> SearchSuppliers(bool tennic, string? keyword, int maxRows);
        Task<List<MakerItemList>> GetItemListByMakerItem(string BrandPrefix, string MakerItem);
        Task<List<MYear>> GetYearList();
        Task<List<MSeason>> GetSeasonList();
        Task<List<LookupItem>> SearchLookup(string type, string? keyword, int maxRows);
        Task<MSport> GetSportsNameBySportCD(string SportCD);
        Task<MSegment> GetSegmentNameBySegmentCD(string SegmentCD);
        Task<ConfirmationViewModel?> GetConfirmation(int importId);
        Task<bool> IsExistImportItem(string BrandCd, string CatalogNo);
        Task<List<MakerItemList>> SaveImportExcelData(string dtimportdata, string BrandCd, string CatalogNo);
        Task<ProductSkuDetailsViewModel> GetProductSkuDetailsData(int importId);

    }

    public class ItemImport_DL : IItemImportRepository
    {
        private readonly IConfiguration _configuration;
        private readonly ShouhinKanriDbContext _context;

        public ItemImport_DL(IConfiguration configuration, ShouhinKanriDbContext context)
        {
            _configuration = configuration;
            _context = context;
        }

        public async Task<MCommonBrand> GetBrandNameByBrandCD(string BrandCD)
        {
            var result = await _context.MCommonBrands.Where(b => b.BrandCd == BrandCD).FirstOrDefaultAsync();
            return result;
        }

        // Brand search popup: partial match on code or name, sorted by code
        public async Task<List<MCommonBrand>> SearchBrands(string? keyword, int maxRows)
        {
            var query = _context.MCommonBrands.AsNoTracking();

            var k = keyword?.Trim();
            if (!string.IsNullOrEmpty(k))
            {
                query = query.Where(b => b.BrandCd.Contains(k) ||
                                         (b.BrandName != null && b.BrandName.Contains(k)));
            }

            return await query.OrderBy(b => b.BrandCd)
                              .Take(maxRows)
                              .ToListAsync();
        }

        // Supplier search popup: M_Supplier_C (Capital) or M_Supplier_T (Tennic).
        // Partial match on code or name, deleted suppliers hidden, sorted by code
        public async Task<List<SupplierSearchItem>> SearchSuppliers(bool tennic, string? keyword, int maxRows)
        {
            var query = tennic
                ? _context.MSupplierTs.AsNoTracking().Where(s => s.DeletedDateTime == null)
                    .Select(s => new SupplierSearchItem { SupplierCd = s.SupplierCd, SupplierName = s.SupplierName })
                : _context.MSupplierCs.AsNoTracking().Where(s => s.DeletedDateTime == null)
                    .Select(s => new SupplierSearchItem { SupplierCd = s.SupplierCd, SupplierName = s.SupplierName });

            var k = keyword?.Trim();
            if (!string.IsNullOrEmpty(k))
            {
                query = query.Where(s => s.SupplierCd.Contains(k) ||
                                         (s.SupplierName != null && s.SupplierName.Contains(k)));
            }

            return await query.OrderBy(s => s.SupplierCd)
                              .Take(maxRows)
                              .ToListAsync();
        }

        // Maker search popup: partial match on code or name, deleted makers hidden, sorted by code
        public async Task<List<MMaker>> SearchMakers(string? keyword, int maxRows)
        {
            var query = _context.MMakers.AsNoTracking().Where(m => m.DeletedDateTime == null);

            var k = keyword?.Trim();
            if (!string.IsNullOrEmpty(k))
            {
                query = query.Where(m => m.MakerCd.Contains(k) ||
                                         (m.MakerName != null && m.MakerName.Contains(k)));
            }

            return await query.OrderBy(m => m.MakerCd)
                              .Take(maxRows)
                              .ToListAsync();
        }

        public async Task<List<MakerItemList>> GetItemListByMakerItem(string BrandPrefix, string MakerItem)
        {
            List<MakerItemList> makeritemlist = await _context.Database.SqlQuery<MakerItemList>($"EXEC M_CommonITEM_SelectByMakerItem @BrandPrefix={BrandPrefix},@MakerItem={MakerItem}").ToListAsync();
            return makeritemlist;
        }

        public async Task<List<MYear>> GetYearList()
        {
            List<MYear> yearlist = await _context.MYears.OrderBy(m=>m.Id).ToListAsync();
            return yearlist;
        }

        public async Task<List<MSeason>> GetSeasonList()
        {
            // Deleted seasons are not offered
            List<MSeason> seasonlist = await _context.MSeasons
                .Where(x => x.DeletedDateTime == null)
                .OrderBy(x => x.SeasonId).ToListAsync();
            return seasonlist;
        }


        // Lookup popup (年度 / シーズン / 競技 / 分類): code + name of one master.
        // Partial match on code or name, deleted rows hidden, sorted by code.
        // type: year (M_Year), season (M_Season), sport (M_Sport), segment (M_Segment)
        public async Task<List<LookupItem>> SearchLookup(string type, string? keyword, int maxRows)
        {
            IQueryable<LookupItem> query = type switch
            {
                "year" => _context.MYears.AsNoTracking().Where(x => x.DeletedDateTime == null)
                    .Select(x => new LookupItem { Code = x.Id, Name = x.Year }),
                "season" => _context.MSeasons.AsNoTracking().Where(x => x.DeletedDateTime == null)
                    .Select(x => new LookupItem { Code = x.SeasonId, Name = x.SeasonName }),
                "sport" => _context.MSports.AsNoTracking().Where(x => x.DeletedDateTime == null)
                    .Select(x => new LookupItem { Code = x.SportCd, Name = x.SportName }),
                "segment" => _context.MSegments.AsNoTracking().Where(x => x.DeletedDateTime == null)
                    .Select(x => new LookupItem { Code = x.SegmentCd, Name = x.SegmentName }),
                _ => throw new ArgumentException("Unknown lookup type: " + type, nameof(type))
            };

            var k = keyword?.Trim();
            if (!string.IsNullOrEmpty(k))
            {
                query = query.Where(x => x.Code.Contains(k) || (x.Name != null && x.Name.Contains(k)));
            }

            return await query.OrderBy(x => x.Code)
                              .Take(maxRows)
                              .ToListAsync();
        }

        public async Task<MSport> GetSportsNameBySportCD(string SportCD)
        {
            return await _context.MSports.Where(x => x.SportCd == SportCD).SingleOrDefaultAsync();
        }

        public async Task<MSegment> GetSegmentNameBySegmentCD(string SegmentCD)
        {
            return await _context.MSegments.Where(x => x.SegmentCd == SegmentCD).SingleOrDefaultAsync();
        }

        public async Task<bool> IsExistImportItem(string BrandCd, string CatalogNo)
        {
            TImport importitem = await _context.TImports.Where(x => x.BrandCd == BrandCd && x.CatalogNo == CatalogNo).SingleOrDefaultAsync();
            if (importitem == null)
                return false;
            else
                return true;
        }

        public async Task<List<MakerItemList>> SaveImportExcelData(string importxml, string BrandCd, string CatalogNo)
        {
            var xmlParam = new SqlParameter("@XmlData", SqlDbType.Xml)
            {
                Value = importxml
            };
            var BCD = new SqlParameter("@BrandCD", SqlDbType.VarChar)
            {
                Value = BrandCd
            };
            var CNO = new SqlParameter("@CatalogNo", SqlDbType.VarChar)
            {
                Value = CatalogNo
            };

            List<MakerItemList> makeritemlist= await _context.Database.SqlQueryRaw<MakerItemList>(
                $"EXEC Import_MakerItem_Save @XmlData,@BrandCD,@CatalogNo",
                xmlParam,
                BCD,
                CNO).ToListAsync();

            return makeritemlist;
        }

        // ==================================
        // Step 4 (確認): one import job from T_Import / T_ImportItem / T_ImportSku.
        // null when the job does not exist.
        // SKUs belong to an item by ItemCD (or MakerItem while the item has no ItemCD yet).
        // ==================================
        public async Task<ConfirmationViewModel?> GetConfirmation(int importId)
        {
            var job = await _context.TImports.AsNoTracking()
                .Where(i => i.ImportId == importId)
                .Select(i => new { i.ImportId, i.CatalogNo, i.BrandCd })
                .FirstOrDefaultAsync();
            if (job == null) return null;

            var items = await _context.TImportItems.AsNoTracking()
                .Where(i => i.ImportId == importId)
                .OrderBy(i => i.RowNo)
                .ToListAsync();
            var skus = await _context.TImportSkus.AsNoTracking()
                .Where(s => s.ImportId == importId)
                .OrderBy(s => s.RowNo)
                .ToListAsync();

            // Names from the masters (one query each, only the codes used)
            var brandCds = items.Select(i => i.BrandCd).Append(job.BrandCd).Where(c => !string.IsNullOrEmpty(c)).Distinct().ToList();
            var yearIds = items.Select(i => i.LastYearTerm).Where(c => !string.IsNullOrEmpty(c)).Distinct().ToList();
            var seasonIds = items.Select(i => i.LastSeason).Where(c => !string.IsNullOrEmpty(c)).Distinct().ToList();
            var sportCds = items.Select(i => i.SportsCd).Where(c => !string.IsNullOrEmpty(c)).Distinct().ToList();
            var segmentCds = items.Select(i => i.SegmentCd).Where(c => !string.IsNullOrEmpty(c)).Distinct().ToList();

            var brands = await _context.MCommonBrands.AsNoTracking().Where(b => brandCds.Contains(b.BrandCd))
                .ToDictionaryAsync(b => b.BrandCd, b => b.BrandName);
            var years = await _context.MYears.AsNoTracking().Where(y => yearIds.Contains(y.Id))
                .ToDictionaryAsync(y => y.Id, y => (string?)y.Year);
            var seasons = await _context.MSeasons.AsNoTracking().Where(s => seasonIds.Contains(s.SeasonId))
                .ToDictionaryAsync(s => s.SeasonId, s => s.SeasonName);
            var sports = await _context.MSports.AsNoTracking().Where(s => sportCds.Contains(s.SportCd))
                .ToDictionaryAsync(s => s.SportCd, s => s.SportName);
            var segments = await _context.MSegments.AsNoTracking().Where(s => segmentCds.Contains(s.SegmentCd))
                .ToDictionaryAsync(s => s.SegmentCd, s => s.SegmentName);

            // Code -> name; the code itself when the master has no name for it
            static string Name(Dictionary<string, string?> names, string? code) =>
                string.IsNullOrEmpty(code) ? "" : names.TryGetValue(code, out var name) && !string.IsNullOrEmpty(name) ? name : code;

            // Key that links an item and its SKUs
            static string ItemKey(string? itemCd, string? makerItem) =>
                !string.IsNullOrEmpty(itemCd) ? "I:" + itemCd : "M:" + (makerItem ?? "");

            var skusByItem = skus.GroupBy(s => ItemKey(s.ItemCd, s.MakerItem)).ToDictionary(g => g.Key, g => g.ToList());

            var model = new ConfirmationViewModel
            {
                ImportId = job.ImportId,
                CatalogNo = job.CatalogNo,
                BrandCd = job.BrandCd,
                BrandName = Name(brands, job.BrandCd),
            };

            // One block per item, in catalog page order (then row order)
            foreach (var item in items.OrderBy(i => i.LastCatalogPage ?? "").ThenBy(i => i.RowNo))
            {
                var block = new ConfirmationItem
                {
                    CatalogPage = item.LastCatalogPage ?? "",
                    ItemCd = item.ItemCd ?? "",
                    ItemName = item.ItemName ?? "",
                    BrandName = Name(brands, item.BrandCd ?? job.BrandCd),
                    YearName = Name(years, item.LastYearTerm),
                    SeasonName = Name(seasons, item.LastSeason),
                    SportsName = Name(sports, item.SportsCd),
                    SegmentName = Name(segments, item.SegmentCd),
                    PriceWithTax = item.PriceWithTax,
                };

                if (skusByItem.TryGetValue(ItemKey(item.ItemCd, item.MakerItem), out var itemSkus))
                {
                    // Matrix order: SizeNO / ColorNO, then the first row they appear in
                    block.Sizes = itemSkus
                        .GroupBy(s => s.SizeName ?? "")
                        .OrderBy(g => g.Min(s => s.SizeNo ?? int.MaxValue)).ThenBy(g => g.Min(s => s.RowNo))
                        .Select(g => g.Key).ToList();
                    block.Colors = itemSkus
                        .GroupBy(s => s.ColorName ?? "")
                        .OrderBy(g => g.Min(s => s.ColorNo ?? int.MaxValue)).ThenBy(g => g.Min(s => s.RowNo))
                        .Select(g => g.Key).ToList();

                    foreach (var sku in itemSkus)
                    {
                        // One JAN per size + color (the first row wins if there are duplicates)
                        block.Jans.TryAdd((sku.SizeName ?? "", sku.ColorName ?? ""), sku.JanCd ?? "");
                    }
                }

                model.Items.Add(block);
            }

            return model;
        }


        public async Task<ProductSkuDetailsViewModel?> GetProductSkuDetailsData(int importId)
        {
            // =============================================
            // 1. Import information
            // =============================================
            var job = await _context.TImports.AsNoTracking()
                .Where(i => i.ImportId == importId)
                .Select(i => new
                {
                    i.ImportId,
                    i.CatalogNo,
                    i.BrandCd
                })
                .FirstOrDefaultAsync();

            if (job == null) return null;

            // =============================================
            // 2. Brand master
            // =============================================
            var brand = await _context.MCommonBrands.AsNoTracking()
                .Where(b => b.BrandCd == job.BrandCd)
                .Select(b => new
                {
                    b.BrandCd,
                    b.BrandName
                })
                .FirstOrDefaultAsync();

            // =============================================
            // 3. Item master
            // =============================================
            var itemRows = await _context.MCommonItems.AsNoTracking()
                .Where(i =>
                    i.BrandCd == job.BrandCd &&
                    (i.DeleteFlg == null || i.DeleteFlg == 0))
                .OrderBy(i => i.ItemCd)
                .ToListAsync();

            // =============================================
            // 4. SKU master
            // =============================================
            var itemCds = itemRows
                .Select(i => i.ItemCd)
                .Distinct()
                .ToList();

            var skuRows = await _context.MCommonSkus.AsNoTracking()
                .Where(s =>
                    itemCds.Contains(s.ItemCd) &&
                    (s.DeleteFlg == null || s.DeleteFlg == 0))
                .OrderBy(s => s.ItemCd)
                .ThenBy(s => s.AdminNo)
                .ToListAsync();

            // =============================================
            // 5. Segment master
            // =============================================
            var segmentCds = itemRows
                .Select(i => i.SegmentCd)
                .Where(c => !string.IsNullOrEmpty(c))
                .Distinct()
                .ToList();

            var segments = await _context.MSegments.AsNoTracking()
                .Where(s => segmentCds.Contains(s.SegmentCd))
                .ToDictionaryAsync(s => s.SegmentCd, s => s.SegmentName);

            // =============================================
            // 6. Sports master
            // =============================================
            var sportsCds = itemRows
                .Select(i => i.SportsCd)
                .Where(c => !string.IsNullOrEmpty(c))
                .Distinct()
                .ToList();

            var sports = await _context.MSports.AsNoTracking()
                .Where(s => sportsCds.Contains(s.SportCd))
                .ToDictionaryAsync(s => s.SportCd, s => s.SportName);

            // =============================================
            // Helper
            // =============================================
            static string Name(
                Dictionary<string, string?> names,
                string? code)
            {
                if (string.IsNullOrEmpty(code))
                    return "";

                return names.TryGetValue(code, out var name)
                    ? name ?? ""
                    : code;
            }

            // =============================================
            // 7. Build ViewModel
            // =============================================
            var model = new ProductSkuDetailsViewModel
            {
                ImportId = job.ImportId,
                NotFound = false,

                CatalogNo = job.CatalogNo,
                BrandCd = job.BrandCd,
                BrandName = brand?.BrandName ?? "",

                // Temporary values
                CapitalCd = "テニック",
                CapitalName = "オースクリエイト",
                CapitalLongName = "【テニック】オースクリエイト"
            };

            // =============================================
            // 8. Build Items with their SKUs
            // =============================================
            var items = itemRows.Select(item => new
            {
                Page = item.LastCatalogPage ?? "",
                Maker = item.MakerItem ?? "",
                ItemCd = item.ItemCd,
                Name = item.ItemName ?? "",
                Segment = item.SegmentCd ?? "",
                SegmentName = Name(segments, item.SegmentCd),
                Sports = item.SportsCd ?? "",
                SportsName = Name(sports, item.SportsCd),

                ReleaseDate = item.MakerSaleStartDate,
                ApprovalDate = item.ApprovalDate,

                NoticeNo = item.LastInstructionsNo ?? "",
                NoticeDate = item.LastInstructionsDate,

                RegisteredNote = item.CommentInStore ?? "",
                RegisteredCatalog = item.LastCatalogNo ?? "",
                RegisteredCatalogPage = item.LastCatalogPage ?? "",

                Skus = skuRows
                    .Where(s => s.ItemCd == item.ItemCd)
                    .ToList()
            }).Where(i => i.Skus.Count > 0).ToList();

            // =============================================
            // 9. Build SKU Rows
            // =============================================
            var no = 0;

            foreach (var item in items)
            {
                foreach (var sku in item.Skus)
                {
                    no++;

                    var janCd = sku.JanCd ?? "";

                    var isTemp = ProductSkuDetailsViewModel
                        .IsTemporaryJan(janCd);

                    var catalog = string.IsNullOrEmpty(item.RegisteredCatalogPage)
                        ? item.RegisteredCatalog
                        : $"{item.RegisteredCatalog}-{item.RegisteredCatalogPage}";

                    model.Rows.Add(new ProductSkuRow
                    {
                        No = no,

                        Flag = isTemp ? 1 : null,

                        // Admin codes
                        BaseAdminCd = sku.AdminNo.ToString(),
                        SalesAdminCd = sku.AdminNo.ToString(),

                        // Item information
                        CatalogPage = item.Page,
                        MakerItem = sku.MakerItem ?? item.Maker,
                        ItemCd = sku.ItemCd ?? item.ItemCd,
                        ItemName = item.Name,

                        // SKU information
                        SizeName = sku.SizeName ?? "",
                        ColorName = sku.ColorName ?? "",
                        JanCd = janCd,

                        // Sports
                        SportsCd = item.Sports,
                        SportsName = item.SportsName,

                        // Segment
                        SegmentCd = item.Segment,
                        SegmentName = item.SegmentName,

                        // Web item name
                        WebItemName = sku.Skuname ?? "",

                        // Dates
                        ReleaseDate = item.ReleaseDate,
                         

                        SalesStartDate = sku.MakerSaleStartDate,
                          
                        // Notice
                        NoticeNo = item.NoticeNo,

                        NoticeDate = item.NoticeDate,
                           
                        // Notes
                        RegisteredNote = item.RegisteredNote,
                        AddedNote = "",
                        ChangedNote = "",

                        // Catalog
                        RegisteredCatalog = catalog,
                        AddedCatalog = "",
                        ChangedCatalog = "",

                        // Approval
                        ApprovalDate = sku.ApprovalDate
                           
                    });
                }
            }

            return model;
        }

    }
}
