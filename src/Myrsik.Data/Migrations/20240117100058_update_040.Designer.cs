using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Myrsik.Data.Context;
using Myrsik.Data.Models;

namespace Myrsik.Data.Migrations
{
    [DbContext(typeof(DataContext))]
    [Migration("20240117100058_update_040")]
    partial class update_040
    {
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
            modelBuilder
                .HasAnnotation("ProductVersion", "1.1.2")
                .HasAnnotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn);

            modelBuilder.Entity("Myrsik.Data.Models.Category", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd();

                    b.Property<DateTime>("CreatedDate");

                    b.Property<string>("Description");

                    b.Property<string>("Icon")
                        .IsRequired()
                        .HasMaxLength(50);

                    b.Property<bool>("IsDeleted");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(50);

                    b.Property<Guid?>("RecomendedCategoryId");

                    b.Property<string>("SeoDescription")
                        .HasMaxLength(500);

                    b.Property<string>("SeoHeader")
                        .HasMaxLength(500);

                    b.Property<string>("SeoKeywords")
                        .HasMaxLength(500);

                    b.Property<string>("SeoTitle")
                        .HasMaxLength(500);

                    b.Property<string>("SeoUrl")
                        .IsRequired()
                        .HasMaxLength(50);

                    b.Property<DateTime>("UpdatedDate");

                    b.HasKey("Id");

                    b.HasIndex("RecomendedCategoryId");

                    b.HasIndex("SeoUrl")
                        .IsUnique();

                    b.ToTable("Categories");
                });

            modelBuilder.Entity("Myrsik.Data.Models.Customer", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd();

                    b.Property<string>("Address")
                        .IsRequired()
                        .HasMaxLength(256);

                    b.Property<DateTime>("CreatedDate");

                    b.Property<string>("FirstName")
                        .IsRequired()
                        .HasMaxLength(50);

                    b.Property<string>("LastName")
                        .IsRequired()
                        .HasMaxLength(50);

                    b.Property<string>("MiddleName")
                        .IsRequired()
                        .HasMaxLength(50);

                    b.Property<DateTime?>("PassportExpireDate");

                    b.Property<DateTime>("PassportIssueDate");

                    b.Property<string>("PassportIssuedBy")
                        .IsRequired()
                        .HasMaxLength(256);

                    b.Property<string>("PassportNo")
                        .IsRequired()
                        .HasMaxLength(10);

                    b.Property<string>("PersonalNumber")
                        .IsRequired()
                        .HasMaxLength(14);

                    b.Property<string>("Phone")
                        .IsRequired()
                        .HasMaxLength(12);

                    b.Property<string>("SecondaryPhone")
                        .IsRequired()
                        .HasMaxLength(12);

                    b.Property<DateTime>("UpdatedDate");

                    b.HasKey("Id");

                    b.ToTable("Customers");
                });

            modelBuilder.Entity("Myrsik.Data.Models.File", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd();

                    b.Property<string>("FileName")
                        .IsRequired()
                        .HasMaxLength(50);

                    b.Property<int>("Order");

                    b.Property<string>("Path")
                        .IsRequired()
                        .HasMaxLength(256);

                    b.Property<string>("PreviewPath")
                        .IsRequired()
                        .HasMaxLength(256);

                    b.Property<Guid?>("ProductId");

                    b.Property<string>("SharePath")
                        .HasMaxLength(256);

                    b.Property<Guid>("UploadedById");

                    b.Property<DateTime>("UploadedDate");

                    b.HasKey("Id");

                    b.HasIndex("ProductId");

                    b.HasIndex("UploadedById");

                    b.ToTable("Files");
                });

            modelBuilder.Entity("Myrsik.Data.Models.Order", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd();

                    b.Property<string>("Color")
                        .HasMaxLength(20);

                    b.Property<string>("Comment");

                    b.Property<DateTime>("CreatedDate");

                    b.Property<Guid>("CustomerId");

                    b.Property<Guid>("EditedById");

                    b.Property<int>("ShortId");

                    b.Property<int>("Status");

                    b.Property<DateTime>("UpdatedDate");

                    b.HasKey("Id");

                    b.HasIndex("CustomerId");

                    b.HasIndex("EditedById");

                    b.ToTable("Orders");
                });

            modelBuilder.Entity("Myrsik.Data.Models.OrderComment", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd();

                    b.Property<string>("Comment")
                        .IsRequired()
                        .HasMaxLength(500);

                    b.Property<DateTime>("CreatedDate");

                    b.Property<Guid>("OrderId");

                    b.Property<DateTime>("UpdatedDate");

                    b.Property<Guid>("UserId");

                    b.HasKey("Id");

                    b.HasIndex("OrderId");

                    b.HasIndex("UserId");

                    b.ToTable("OrderComments");
                });

            modelBuilder.Entity("Myrsik.Data.Models.OrderDetails", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd();

                    b.Property<DateTime?>("EndDate");

                    b.Property<Guid>("OrderId");

                    b.Property<Guid>("ProductId");

                    b.Property<DateTime>("StartDate");

                    b.HasKey("Id");

                    b.HasIndex("OrderId");

                    b.HasIndex("ProductId");

                    b.ToTable("OrderDetails");
                });

            modelBuilder.Entity("Myrsik.Data.Models.OrderHistory", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd();

                    b.Property<string>("Comment");

                    b.Property<DateTime>("CreatedDate");

                    b.Property<Guid>("CustomerId");

                    b.Property<Guid>("EditedById");

                    b.Property<string>("ItemsJson")
                        .HasColumnName("Items");

                    b.Property<Guid>("OrderId");

                    b.Property<Guid>("ProductId");

                    b.Property<int>("Status");

                    b.Property<DateTime>("UpdatedDate");

                    b.HasKey("Id");

                    b.ToTable("OrderHistory");
                });

            modelBuilder.Entity("Myrsik.Data.Models.OrderProductPrice", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd();

                    b.Property<DateTime>("CreatedDate");

                    b.Property<Guid>("OrderDetailsId");

                    b.Property<int>("Period");

                    b.Property<int>("PeriodType");

                    b.Property<int>("Price");

                    b.HasKey("Id");

                    b.HasIndex("OrderDetailsId");

                    b.ToTable("OrderProductPrices");
                });

            modelBuilder.Entity("Myrsik.Data.Models.OrderRequest", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd();

                    b.Property<string>("Comment")
                        .HasMaxLength(500);

                    b.Property<DateTime>("CreatedDate");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(50);

                    b.Property<string>("Phone")
                        .IsRequired()
                        .HasMaxLength(12);

                    b.Property<Guid>("ProductId");

                    b.Property<int>("Status");

                    b.HasKey("Id");

                    b.HasIndex("ProductId");

                    b.ToTable("OrderRequests");
                });

            modelBuilder.Entity("Myrsik.Data.Models.PeriodPrice", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd();

                    b.Property<DateTime>("CreatedDate");

                    b.Property<Guid?>("OrderDetailsId");

                    b.Property<int>("Period");

                    b.Property<int>("PeriodType");

                    b.Property<int>("Price");

                    b.Property<Guid?>("ProductId");

                    b.HasKey("Id");

                    b.HasIndex("OrderDetailsId");

                    b.HasIndex("ProductId");

                    b.ToTable("PeriodPrices");
                });

            modelBuilder.Entity("Myrsik.Data.Models.Product", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd();

                    b.Property<string>("Bundle")
                        .HasMaxLength(1250);

                    b.Property<Guid>("CategoryId");

                    b.Property<DateTime>("CreatedDate");

                    b.Property<string>("Description")
                        .IsRequired();

                    b.Property<Guid>("EditedById");

                    b.Property<double>("GuaranteePrice");

                    b.Property<string>("Info");

                    b.Property<bool>("IsDeleted");

                    b.Property<string>("Manufacturer")
                        .IsRequired()
                        .HasMaxLength(50);

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(100);

                    b.Property<string>("ProductGroup")
                        .HasMaxLength(100);

                    b.Property<string>("SeoCanonicalUrl")
                        .HasMaxLength(100);

                    b.Property<string>("SeoUrl")
                        .HasMaxLength(100);

                    b.Property<int>("Status");

                    b.Property<DateTime>("UpdatedDate");

                    b.Property<string>("VideoUri")
                        .HasMaxLength(250);

                    b.HasKey("Id");

                    b.HasIndex("CategoryId");

                    b.HasIndex("EditedById");

                    b.HasIndex("Name");

                    b.HasIndex("SeoUrl")
                        .IsUnique();

                    b.ToTable("Products");
                });

            modelBuilder.Entity("Myrsik.Data.Models.ProductHistory", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd();

                    b.Property<string>("Bundle")
                        .HasMaxLength(1250);

                    b.Property<Guid>("CategoryId");

                    b.Property<string>("Description");

                    b.Property<Guid>("EditedById");

                    b.Property<double>("GuaranteePrice");

                    b.Property<string>("Info");

                    b.Property<bool>("IsDeleted");

                    b.Property<string>("Manufacturer")
                        .IsRequired()
                        .HasMaxLength(50);

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(100);

                    b.Property<string>("ProductGroup")
                        .HasMaxLength(100);

                    b.Property<Guid>("ProductId");

                    b.Property<string>("SeoCanonicalUrl")
                        .HasMaxLength(100);

                    b.Property<string>("SeoUrl")
                        .HasMaxLength(100);

                    b.Property<int>("Status");

                    b.Property<DateTime>("UpdateDate");

                    b.Property<string>("VideoUri")
                        .HasMaxLength(250);

                    b.HasKey("Id");

                    b.ToTable("ProductHistory");
                });

            modelBuilder.Entity("Myrsik.Data.Models.Role", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd();

                    b.Property<string>("Name");

                    b.HasKey("Id");

                    b.ToTable("Roles");
                });

            modelBuilder.Entity("Myrsik.Data.Models.User", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd();

                    b.Property<bool>("IsActive");

                    b.Property<bool>("IsDeleted");

                    b.Property<string>("Login")
                        .IsRequired()
                        .HasMaxLength(50);

                    b.Property<string>("Password")
                        .IsRequired()
                        .HasMaxLength(250);

                    b.HasKey("Id");

                    b.ToTable("Users");
                });

            modelBuilder.Entity("Myrsik.Data.Models.UserRoles", b =>
                {
                    b.Property<Guid>("Id");

                    b.Property<Guid>("UserId");

                    b.HasKey("Id", "UserId");

                    b.HasIndex("UserId");

                    b.ToTable("UserRoles");
                });

            modelBuilder.Entity("Myrsik.Data.Models.Category", b =>
                {
                    b.HasOne("Myrsik.Data.Models.Category", "RecomendedCategory")
                        .WithMany()
                        .HasForeignKey("RecomendedCategoryId");
                });

            modelBuilder.Entity("Myrsik.Data.Models.File", b =>
                {
                    b.HasOne("Myrsik.Data.Models.Product")
                        .WithMany("Files")
                        .HasForeignKey("ProductId");

                    b.HasOne("Myrsik.Data.Models.User", "UploadedBy")
                        .WithMany()
                        .HasForeignKey("UploadedById")
                        .OnDelete(DeleteBehavior.Cascade);
                });

            modelBuilder.Entity("Myrsik.Data.Models.Order", b =>
                {
                    b.HasOne("Myrsik.Data.Models.Customer", "Customer")
                        .WithMany("Orders")
                        .HasForeignKey("CustomerId")
                        .OnDelete(DeleteBehavior.Cascade);

                    b.HasOne("Myrsik.Data.Models.User", "EditedBy")
                        .WithMany()
                        .HasForeignKey("EditedById")
                        .OnDelete(DeleteBehavior.Cascade);
                });

            modelBuilder.Entity("Myrsik.Data.Models.OrderComment", b =>
                {
                    b.HasOne("Myrsik.Data.Models.Order")
                        .WithMany("Comments")
                        .HasForeignKey("OrderId")
                        .OnDelete(DeleteBehavior.Cascade);

                    b.HasOne("Myrsik.Data.Models.User", "User")
                        .WithMany()
                        .HasForeignKey("UserId");
                });

            modelBuilder.Entity("Myrsik.Data.Models.OrderDetails", b =>
                {
                    b.HasOne("Myrsik.Data.Models.Order")
                        .WithMany("Items")
                        .HasForeignKey("OrderId")
                        .OnDelete(DeleteBehavior.Cascade);

                    b.HasOne("Myrsik.Data.Models.Product", "Product")
                        .WithMany()
                        .HasForeignKey("ProductId")
                        .OnDelete(DeleteBehavior.Cascade);
                });

            modelBuilder.Entity("Myrsik.Data.Models.OrderProductPrice", b =>
                {
                    b.HasOne("Myrsik.Data.Models.OrderDetails")
                        .WithMany("ProductPrices")
                        .HasForeignKey("OrderDetailsId")
                        .OnDelete(DeleteBehavior.Cascade);
                });

            modelBuilder.Entity("Myrsik.Data.Models.OrderRequest", b =>
                {
                    b.HasOne("Myrsik.Data.Models.Product", "Product")
                        .WithMany()
                        .HasForeignKey("ProductId");
                });

            modelBuilder.Entity("Myrsik.Data.Models.PeriodPrice", b =>
                {
                    b.HasOne("Myrsik.Data.Models.OrderDetails")
                        .WithMany("Intervals")
                        .HasForeignKey("OrderDetailsId");

                    b.HasOne("Myrsik.Data.Models.Product")
                        .WithMany("Prices")
                        .HasForeignKey("ProductId");
                });

            modelBuilder.Entity("Myrsik.Data.Models.Product", b =>
                {
                    b.HasOne("Myrsik.Data.Models.Category", "Category")
                        .WithMany("Products")
                        .HasForeignKey("CategoryId")
                        .OnDelete(DeleteBehavior.Cascade);

                    b.HasOne("Myrsik.Data.Models.User", "EditedBy")
                        .WithMany()
                        .HasForeignKey("EditedById")
                        .OnDelete(DeleteBehavior.Cascade);
                });

            modelBuilder.Entity("Myrsik.Data.Models.UserRoles", b =>
                {
                    b.HasOne("Myrsik.Data.Models.Role", "Role")
                        .WithMany("UserRoles")
                        .HasForeignKey("Id")
                        .OnDelete(DeleteBehavior.Cascade);

                    b.HasOne("Myrsik.Data.Models.User", "User")
                        .WithMany("UserRoles")
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.Cascade);
                });
        }
    }
}
