using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using New_ShouhinKanri.Models;

namespace New_ShouhinKanri.Data;

public partial class ShouhinKanriDbContext : DbContext
{
    public ShouhinKanriDbContext(DbContextOptions<ShouhinKanriDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<MCommonBrand> MCommonBrands { get; set; }

    public virtual DbSet<MCommonItem> MCommonItems { get; set; }

    public virtual DbSet<MCommonSku> MCommonSkus { get; set; }

    public virtual DbSet<MMaker> MMakers { get; set; }

    public virtual DbSet<MProgram> MPrograms { get; set; }

    public virtual DbSet<MSeason> MSeasons { get; set; }

    public virtual DbSet<MSegment> MSegments { get; set; }

    public virtual DbSet<MSport> MSports { get; set; }

    public virtual DbSet<MSupplierC> MSupplierCs { get; set; }

    public virtual DbSet<MSupplierT> MSupplierTs { get; set; }

    public virtual DbSet<MUser> MUsers { get; set; }

    public virtual DbSet<MYear> MYears { get; set; }

    public virtual DbSet<TImport> TImports { get; set; }

    public virtual DbSet<TImportItem> TImportItems { get; set; }

    public virtual DbSet<TImportLog> TImportLogs { get; set; }

    public virtual DbSet<TImportSku> TImportSkus { get; set; }

    public virtual DbSet<UserAccessProgram> UserAccessPrograms { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MCommonBrand>(entity =>
        {
            entity.HasKey(e => e.BrandCd);

            entity.ToTable("M_CommonBrand");

            entity.Property(e => e.BrandCd)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("BrandCD");
            entity.Property(e => e.BrandName)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.BrandPrefix)
                .HasMaxLength(3)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MCommonItem>(entity =>
        {
            entity.HasKey(e => new { e.ItemCd, e.ChangeDate });

            entity.ToTable("M_CommonITEM");

            entity.Property(e => e.ItemCd)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ITemCD");
            entity.Property(e => e.ApprovalDateTime).HasColumnType("datetime");
            entity.Property(e => e.BrandCd)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("BrandCD");
            entity.Property(e => e.ColorCount).HasDefaultValue((byte)0);
            entity.Property(e => e.CommentInStore)
                .HasMaxLength(80)
                .IsUnicode(false);
            entity.Property(e => e.CommentOutStore)
                .HasMaxLength(80)
                .IsUnicode(false);
            entity.Property(e => e.DeleteFlg).HasDefaultValue((byte)0);
            entity.Property(e => e.DiscountKbn)
                .HasDefaultValue((byte)0)
                .HasColumnName("DiscountKBN");
            entity.Property(e => e.InsertDateTime).HasColumnType("datetime");
            entity.Property(e => e.InsertOperator)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ItemName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ITemName");
            entity.Property(e => e.ItemNameLong)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .HasColumnName("ITemNameLong");
            entity.Property(e => e.ItemshortName)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("ITEMShortName");
            entity.Property(e => e.LastCatalogNo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("LastCatalogNO");
            entity.Property(e => e.LastCatalogPage)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.LastCatalogText)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.LastInstructionsNo)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("LastInstructionsNO");
            entity.Property(e => e.LastSeason)
                .HasMaxLength(6)
                .IsUnicode(false);
            entity.Property(e => e.LastYearTerm)
                .HasMaxLength(6)
                .IsUnicode(false);
            entity.Property(e => e.MakerItem)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MakerItemForSearch)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MakerITemForSearch");
            entity.Property(e => e.PresentKbn)
                .HasDefaultValue((byte)0)
                .HasColumnName("PresentKBN");
            entity.Property(e => e.PriceOutTax)
                .HasDefaultValue(0m)
                .HasColumnType("money");
            entity.Property(e => e.PriceWithTax)
                .HasDefaultValue(0m)
                .HasColumnType("money");
            entity.Property(e => e.SampleKbn)
                .HasDefaultValue((byte)0)
                .HasColumnName("SampleKBN");
            entity.Property(e => e.SegmentCd)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("SegmentCD");
            entity.Property(e => e.SetKbn)
                .HasDefaultValue((byte)0)
                .HasColumnName("SetKBN");
            entity.Property(e => e.SizeCount).HasDefaultValue((byte)0);
            entity.Property(e => e.SkunameForSearch)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("SKUNameForSearch");
            entity.Property(e => e.SportsCd)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("SportsCD");
            entity.Property(e => e.SupplierC)
                .HasMaxLength(6)
                .IsUnicode(false);
            entity.Property(e => e.SupplierT)
                .HasMaxLength(6)
                .IsUnicode(false);
            entity.Property(e => e.TagName01)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.TagName02)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.TagName03)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.TagName04)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.TagName05)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.TagName06)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.TagName07)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.TagName08)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.TagName09)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.TagName10)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.TaniCd)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("TaniCD");
            entity.Property(e => e.TaxRateFlg)
                .HasDefaultValue((byte)0)
                .HasColumnName("TaxRateFLG");
            entity.Property(e => e.UpdateDateTime).HasColumnType("datetime");
            entity.Property(e => e.UpdateOperator)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.VariousFlg)
                .HasDefaultValue((byte)0)
                .HasColumnName("VariousFLG");
            entity.Property(e => e.VirtualFlg).HasDefaultValue((byte)0);
        });

        modelBuilder.Entity<MCommonSku>(entity =>
        {
            entity.HasKey(e => new { e.AdminNo, e.ChangeDate });

            entity.ToTable("M_CommonSKU");

            entity.HasIndex(e => new { e.JanCd, e.ChangeDate }, "IX_M_CommonSKU_01");

            entity.HasIndex(e => e.DeleteFlg, "IX_M_CommonSKU_02");

            entity.Property(e => e.AdminNo).HasColumnName("AdminNO");
            entity.Property(e => e.BrandCd)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("BrandCD");
            entity.Property(e => e.ColorName)
                .HasMaxLength(32)
                .IsUnicode(false);
            entity.Property(e => e.ColorNameLong)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.ColorNo)
                .HasDefaultValue(0)
                .HasColumnName("ColorNO");
            entity.Property(e => e.CommentInStore)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.CommentOutStore)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.DeleteFlg).HasDefaultValue((byte)0);
            entity.Property(e => e.DiscountKbn)
                .HasDefaultValue((byte)0)
                .HasColumnName("DiscountKBN");
            entity.Property(e => e.InsertDateTime).HasColumnType("datetime");
            entity.Property(e => e.InsertOperator)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ItemCd)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ITemCD");
            entity.Property(e => e.JanCd)
                .HasMaxLength(13)
                .IsUnicode(false)
                .HasColumnName("JanCD");
            entity.Property(e => e.LastCatalogNo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("LastCatalogNO");
            entity.Property(e => e.LastCatalogNolong)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .HasColumnName("LastCatalogNOLong");
            entity.Property(e => e.LastCatalogPage)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.LastCatalogPageLong)
                .HasMaxLength(2000)
                .IsUnicode(false);
            entity.Property(e => e.LastCatalogText)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.LastSeason)
                .HasMaxLength(6)
                .IsUnicode(false);
            entity.Property(e => e.LastYearTerm)
                .HasMaxLength(6)
                .IsUnicode(false);
            entity.Property(e => e.MakerItem)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MakerItemForSearch)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MakerITemForSearch");
            entity.Property(e => e.PresentKbn)
                .HasDefaultValue((byte)0)
                .HasColumnName("PresentKBN");
            entity.Property(e => e.PriceOutTax)
                .HasDefaultValue(0m)
                .HasColumnType("money");
            entity.Property(e => e.PriceWithTax)
                .HasDefaultValue(0m)
                .HasColumnType("money");
            entity.Property(e => e.SampleKbn)
                .HasDefaultValue((byte)0)
                .HasColumnName("SampleKBN");
            entity.Property(e => e.SegmentCd)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("SegmentCD");
            entity.Property(e => e.SetAdminCd)
                .HasDefaultValue(0)
                .HasColumnName("SetAdminCD");
            entity.Property(e => e.SetItemCd)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("SetItemCD");
            entity.Property(e => e.SetKbn)
                .HasDefaultValue((byte)0)
                .HasColumnName("SetKBN");
            entity.Property(e => e.SetSkucd)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("SetSKUCD");
            entity.Property(e => e.SetSu)
                .HasDefaultValue(0)
                .HasColumnName("SetSU");
            entity.Property(e => e.SizeName)
                .HasMaxLength(32)
                .IsUnicode(false);
            entity.Property(e => e.SizeNameLong)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.SizeNo)
                .HasDefaultValue(0)
                .HasColumnName("SizeNO");
            entity.Property(e => e.Skucd)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("SKUCD");
            entity.Property(e => e.Skuname)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("SKUName");
            entity.Property(e => e.SkunameForSearch)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("SKUNameForSearch");
            entity.Property(e => e.SkunameLong)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .HasColumnName("SKUNameLong");
            entity.Property(e => e.SkushortName)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("SKUShortName");
            entity.Property(e => e.SportsCd)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("SportsCD");
            entity.Property(e => e.TaniCd)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("TaniCD");
            entity.Property(e => e.TaxRateFlg)
                .HasDefaultValue((byte)0)
                .HasColumnName("TaxRateFLG");
            entity.Property(e => e.UpdateDateTime).HasColumnType("datetime");
            entity.Property(e => e.UpdateOperator)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.VariousFlg)
                .HasDefaultValue((byte)0)
                .HasColumnName("VariousFLG");
            entity.Property(e => e.VirtualFlg).HasDefaultValue((byte)0);
        });

        modelBuilder.Entity<MMaker>(entity =>
        {
            entity.HasKey(e => e.MakerCd);

            entity.ToTable("M_Maker");

            entity.Property(e => e.MakerCd)
                .HasMaxLength(13)
                .IsUnicode(false)
                .HasColumnName("MakerCD");
            entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");
            entity.Property(e => e.DeletedDateTime).HasColumnType("datetime");
            entity.Property(e => e.MakerName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<MProgram>(entity =>
        {
            entity.HasKey(e => e.FormId);

            entity.ToTable("M_Program");

            entity.Property(e => e.FormId)
                .ValueGeneratedNever()
                .HasColumnName("FormID");
            entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");
            entity.Property(e => e.DisplayName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FormName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Path)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MSeason>(entity =>
        {
            entity.HasKey(e => e.SeasonId);

            entity.ToTable("M_Season");

            entity.Property(e => e.SeasonId)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("SeasonID");
            entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");
            entity.Property(e => e.DeletedDateTime).HasColumnType("datetime");
            entity.Property(e => e.SeasonName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<MSegment>(entity =>
        {
            entity.HasKey(e => e.SegmentCd);

            entity.ToTable("M_Segment");

            entity.Property(e => e.SegmentCd)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("SegmentCD");
            entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");
            entity.Property(e => e.DeletedDateTime).HasColumnType("datetime");
            entity.Property(e => e.SegmentName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<MSport>(entity =>
        {
            entity.HasKey(e => e.SportCd);

            entity.ToTable("M_Sport");

            entity.Property(e => e.SportCd)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("SportCD");
            entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");
            entity.Property(e => e.DeletedDateTime).HasColumnType("datetime");
            entity.Property(e => e.SportName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<MSupplierC>(entity =>
        {
            entity.HasKey(e => e.SupplierCd).HasName("PK_M_Supplier");

            entity.ToTable("M_Supplier_C");

            entity.Property(e => e.SupplierCd)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("SupplierCD");
            entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");
            entity.Property(e => e.DeletedDateTime).HasColumnType("datetime");
            entity.Property(e => e.SupplierName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<MSupplierT>(entity =>
        {
            entity.HasKey(e => e.SupplierCd);

            entity.ToTable("M_Supplier_T");

            entity.Property(e => e.SupplierCd)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("SupplierCD");
            entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");
            entity.Property(e => e.DeletedDateTime).HasColumnType("datetime");
            entity.Property(e => e.SupplierName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<MUser>(entity =>
        {
            entity.HasKey(e => e.UserId);

            entity.ToTable("M_User");

            entity.HasIndex(e => e.UserId, "UX_M_User_UserID").IsUnique();

            entity.Property(e => e.UserId)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("UserID");
            entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");
            entity.Property(e => e.CreatedUserId).HasColumnName("CreatedUserID");
            entity.Property(e => e.DeleteDateTime).HasColumnType("datetime");
            entity.Property(e => e.ModifiedDateTime).HasColumnType("datetime");
            entity.Property(e => e.Password)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.Role).HasDefaultValue(0);
            entity.Property(e => e.UserName)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MYear>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.Year });

            entity.ToTable("M_Year");

            entity.Property(e => e.Id)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("ID");
            entity.Property(e => e.Year)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");
            entity.Property(e => e.DeletedDateTime).HasColumnType("datetime");
            entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<TImport>(entity =>
        {
            entity.HasKey(e => e.ImportId);

            entity.ToTable("T_Import");

            entity.Property(e => e.ImportId).HasColumnName("ImportID");
            entity.Property(e => e.BrandCd)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("BrandCD");
            entity.Property(e => e.CatalogNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CompletedBy)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.CompletedDateTime).HasColumnType("datetime");
            entity.Property(e => e.CurrentStep).HasDefaultValue((byte)1);
            entity.Property(e => e.InsertDateTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.InsertOperator)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.UpdateDateTime).HasColumnType("datetime");
            entity.Property(e => e.UpdateOperator)
                .HasMaxLength(10)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TImportItem>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("T_ImportItem");

            entity.HasIndex(e => new { e.ImportId, e.RowNo }, "IX_T_ImportItem_ImportID_RowNo");

            entity.Property(e => e.ApprovalDateTime).HasColumnType("datetime");
            entity.Property(e => e.BrandCd)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("BrandCD");
            entity.Property(e => e.ColorCount).HasDefaultValue((byte)0);
            entity.Property(e => e.CommentInStore)
                .HasMaxLength(80)
                .IsUnicode(false);
            entity.Property(e => e.CommentOutStore)
                .HasMaxLength(80)
                .IsUnicode(false);
            entity.Property(e => e.DiscountKbn)
                .HasDefaultValue((byte)0)
                .HasColumnName("DiscountKBN");
            entity.Property(e => e.ImportId).HasColumnName("ImportID");
            entity.Property(e => e.InsertDateTime).HasColumnType("datetime");
            entity.Property(e => e.InsertOperator)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ItemCd)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ITemCD");
            entity.Property(e => e.ItemName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ITemName");
            entity.Property(e => e.ItemNameLong)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .HasColumnName("ITemNameLong");
            entity.Property(e => e.ItemshortName)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("ITEMShortName");
            entity.Property(e => e.LastCatalogNo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("LastCatalogNO");
            entity.Property(e => e.LastCatalogPage)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.LastCatalogText)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.LastInstructionsNo)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("LastInstructionsNO");
            entity.Property(e => e.LastSeason)
                .HasMaxLength(6)
                .IsUnicode(false);
            entity.Property(e => e.LastYearTerm)
                .HasMaxLength(6)
                .IsUnicode(false);
            entity.Property(e => e.MakerItem)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MakerItemForSearch)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MakerITemForSearch");
            entity.Property(e => e.PresentKbn)
                .HasDefaultValue((byte)0)
                .HasColumnName("PresentKBN");
            entity.Property(e => e.PriceOutTax)
                .HasDefaultValue(0m)
                .HasColumnType("money");
            entity.Property(e => e.PriceWithTax)
                .HasDefaultValue(0m)
                .HasColumnType("money");
            entity.Property(e => e.SampleKbn)
                .HasDefaultValue((byte)0)
                .HasColumnName("SampleKBN");
            entity.Property(e => e.SegmentCd)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("SegmentCD");
            entity.Property(e => e.SetKbn)
                .HasDefaultValue((byte)0)
                .HasColumnName("SetKBN");
            entity.Property(e => e.SizeCount).HasDefaultValue((byte)0);
            entity.Property(e => e.SkunameForSearch)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("SKUNameForSearch");
            entity.Property(e => e.SportsCd)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("SportsCD");
            entity.Property(e => e.SupplierC)
                .HasMaxLength(6)
                .IsUnicode(false);
            entity.Property(e => e.SupplierT)
                .HasMaxLength(6)
                .IsUnicode(false);
            entity.Property(e => e.TagName01)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.TagName02)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.TagName03)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.TagName04)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.TagName05)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.TagName06)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.TagName07)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.TagName08)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.TagName09)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.TagName10)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.TaniCd)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("TaniCD");
            entity.Property(e => e.TaxRateFlg)
                .HasDefaultValue((byte)0)
                .HasColumnName("TaxRateFLG");
            entity.Property(e => e.UpdateDateTime).HasColumnType("datetime");
            entity.Property(e => e.UpdateOperator)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.VariousFlg)
                .HasDefaultValue((byte)0)
                .HasColumnName("VariousFLG");
            entity.Property(e => e.VirtualFlg).HasDefaultValue((byte)0);

            entity.HasOne(d => d.Import).WithMany()
                .HasForeignKey(d => d.ImportId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_T_ImportItem_T_Import");
        });

        modelBuilder.Entity<TImportLog>(entity =>
        {
            entity.HasKey(e => e.LogId);

            entity.ToTable("T_ImportLog");

            entity.HasIndex(e => e.ImportId, "IX_T_ImportLog_ImportID");

            entity.Property(e => e.LogId).HasColumnName("LogID");
            entity.Property(e => e.Action)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Detail).HasMaxLength(500);
            entity.Property(e => e.FileName).HasMaxLength(260);
            entity.Property(e => e.FromUserId)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("FromUserID");
            entity.Property(e => e.ImportId).HasColumnName("ImportID");
            entity.Property(e => e.LogDateTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.UserId)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("UserID");

            entity.HasOne(d => d.Import).WithMany(p => p.TImportLogs)
                .HasForeignKey(d => d.ImportId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_T_ImportLog_T_Import");
        });

        modelBuilder.Entity<TImportSku>(entity =>
        {
            entity.HasKey(e => new { e.ImportId, e.RowNo });

            entity.ToTable("T_ImportSku");

            entity.HasIndex(e => new { e.ImportId, e.RowNo }, "IX_T_ImportSku_ImportID_RowNo");

            entity.Property(e => e.ImportId).HasColumnName("ImportID");
            entity.Property(e => e.AdminNo).HasColumnName("AdminNO");
            entity.Property(e => e.BrandCd)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("BrandCD");
            entity.Property(e => e.ColorName)
                .HasMaxLength(32)
                .IsUnicode(false);
            entity.Property(e => e.ColorNameLong)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.ColorNo)
                .HasDefaultValue(0)
                .HasColumnName("ColorNO");
            entity.Property(e => e.CommentInStore)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.CommentOutStore)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.DeleteFlg).HasDefaultValue((byte)0);
            entity.Property(e => e.DiscountKbn)
                .HasDefaultValue((byte)0)
                .HasColumnName("DiscountKBN");
            entity.Property(e => e.ErrorMessage).HasMaxLength(1000);
            entity.Property(e => e.InsertDateTime).HasColumnType("datetime");
            entity.Property(e => e.InsertOperator)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ItemCd)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ITemCD");
            entity.Property(e => e.JanCd)
                .HasMaxLength(13)
                .IsUnicode(false)
                .HasColumnName("JanCD");
            entity.Property(e => e.LastCatalogNo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("LastCatalogNO");
            entity.Property(e => e.LastCatalogNolong)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .HasColumnName("LastCatalogNOLong");
            entity.Property(e => e.LastCatalogPage)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.LastCatalogPageLong)
                .HasMaxLength(2000)
                .IsUnicode(false);
            entity.Property(e => e.LastCatalogText)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.LastSeason)
                .HasMaxLength(6)
                .IsUnicode(false);
            entity.Property(e => e.LastYearTerm)
                .HasMaxLength(6)
                .IsUnicode(false);
            entity.Property(e => e.MakerItem)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MakerItemForSearch)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MakerITemForSearch");
            entity.Property(e => e.PresentKbn)
                .HasDefaultValue((byte)0)
                .HasColumnName("PresentKBN");
            entity.Property(e => e.PriceOutTax)
                .HasDefaultValue(0m)
                .HasColumnType("money");
            entity.Property(e => e.PriceWithTax)
                .HasDefaultValue(0m)
                .HasColumnType("money");
            entity.Property(e => e.SampleKbn)
                .HasDefaultValue((byte)0)
                .HasColumnName("SampleKBN");
            entity.Property(e => e.SegmentCd)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("SegmentCD");
            entity.Property(e => e.SetAdminCd)
                .HasDefaultValue(0)
                .HasColumnName("SetAdminCD");
            entity.Property(e => e.SetItemCd)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("SetItemCD");
            entity.Property(e => e.SetKbn)
                .HasDefaultValue((byte)0)
                .HasColumnName("SetKBN");
            entity.Property(e => e.SetSkucd)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("SetSKUCD");
            entity.Property(e => e.SetSu)
                .HasDefaultValue(0)
                .HasColumnName("SetSU");
            entity.Property(e => e.SizeName)
                .HasMaxLength(32)
                .IsUnicode(false);
            entity.Property(e => e.SizeNameLong)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.SizeNo)
                .HasDefaultValue(0)
                .HasColumnName("SizeNO");
            entity.Property(e => e.Skucd)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("SKUCD");
            entity.Property(e => e.Skuname)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("SKUName");
            entity.Property(e => e.SkunameForSearch)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("SKUNameForSearch");
            entity.Property(e => e.SkunameLong)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .HasColumnName("SKUNameLong");
            entity.Property(e => e.SkushortName)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("SKUShortName");
            entity.Property(e => e.SportsCd)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("SportsCD");
            entity.Property(e => e.TaniCd)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("TaniCD");
            entity.Property(e => e.TaxRateFlg)
                .HasDefaultValue((byte)0)
                .HasColumnName("TaxRateFLG");
            entity.Property(e => e.UpdateDateTime).HasColumnType("datetime");
            entity.Property(e => e.UpdateOperator)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.VariousFlg)
                .HasDefaultValue((byte)0)
                .HasColumnName("VariousFLG");
            entity.Property(e => e.VirtualFlg).HasDefaultValue((byte)0);

            entity.HasOne(d => d.Import).WithMany(p => p.TImportSkus)
                .HasForeignKey(d => d.ImportId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_T_ImportSku_T_Import");
        });

        modelBuilder.Entity<UserAccessProgram>(entity =>
        {
            entity.ToTable("UserAccessProgram");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.FormId).HasColumnName("FormID");
            entity.Property(e => e.UserId)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("UserID");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
