using System;

using Myrsik.Data.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace Myrsik.Data.Models
{
    public class ProductHistory : IEntityBase
    {
        public ProductHistory()
        { }

        public ProductHistory(Product product)
        {
            Id = Guid.NewGuid();
            ProductId = product.Id;
            CategoryId = product.CategoryId;
            Name = product.Name;
            Description = product.Description;
            Info = product.Info;
            Bundle = product.Bundle;
            GuaranteePrice = product.GuaranteePrice; 
            Manufacturer = product.Manufacturer;
            VideoUri = product.VideoUri;
            SeoUrl = product.SeoUrl;
            SeoCanonicalUrl = product.SeoCanonicalUrl;
            ProductGroup = product.ProductGroup;
            Status = product.Status;
            IsDeleted = product.IsDeleted;

            UpdateDate = product.UpdatedDate;
            EditedById = product.EditedById;
        }

        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public Guid EditedById { get; set; }
        public Guid CategoryId { get; set; }

        [Required]
        [StringLength(50)]
        public String Manufacturer { get; set; }

        public String Description { get; set; }

        [StringLength(1250)]
        public String Bundle { get; set; }

        public Double GuaranteePrice { get; set; }

        public String Info { get; set; }

        [StringLength(250)]
        public String VideoUri { get; set; }

        [Required]
        [StringLength(100)]
        public String Name { get; set; }

        [StringLength(100)]
        public String SeoUrl { get; set; }

        [StringLength(100)]
        public String SeoCanonicalUrl { get; set; }

        [StringLength(100)]
        public String ProductGroup { get; set; }

        public ProductStatus Status { get; set; }
        public DateTime UpdateDate { get; set; }
        public bool IsDeleted { get; set; }
    }
}
