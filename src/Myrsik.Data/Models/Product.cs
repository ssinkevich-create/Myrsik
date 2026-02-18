using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

using Myrsik.Data.Interfaces;
using System.ComponentModel.DataAnnotations.Schema;
using EntityFrameworkCore.Triggers;
using System.Linq;

namespace Myrsik.Data.Models
{
    public class Product : IEntityBase, ITrackable
    {
        public Guid Id { get; set; }
        [Required]
        [StringLength(100)]
        public String Name { get; set; }
        [Required]
        public String Description { get; set; }
        [Required]
        [StringLength(50)]
        public String Manufacturer { get; set; }
        public Double GuaranteePrice { get; set; }
        public String Info { get; set; }

        [StringLength(250)]
        public String VideoUri { get; set; }

        [StringLength(1250)]
        public String Bundle { get; set; }

        [StringLength(100)]
        public String SeoUrl { get; set; }

        [StringLength(100)]
        public String SeoCanonicalUrl { get; set; }

        [StringLength(100)]
        public String ProductGroup { get; set; }
        [NotMapped]
        public ProductStatus GroupStatus { get; set; }


        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
        public ProductStatus Status { get; set; }
        public bool IsDeleted { get; set; }
        
        public Guid CategoryId { get; set; }
        public Category Category { get; set; }

        public Guid EditedById { get; set; }
        public User EditedBy { get; set; }

        public virtual List<PeriodPrice> Prices { get; set; }
        public virtual List<File> Files { get; set; }
        //public virtual List<ProductHistory> History { get; set; }

        static Product()
        {
            Triggers<Product>.Inserting += entry => entry.Entity.CreatedDate = entry.Entity.UpdatedDate = DateTime.Now;
            Triggers<Product>.Updating += (entry) => 
            {
                var context = entry.Context;

                var entity = context.ChangeTracker.Entries<Product>().Where(t => t.Entity.Id == entry.Entity.Id).First();
                var original = entity.OriginalValues.ToObject() as Product;
                context.Add(new ProductHistory(original));

                entry.Entity.UpdatedDate = DateTime.Now;
            };
        }
    }

    public enum ProductStatus : int
    {
        [Display(Name = "Доступно")]
        Available = 1,
        [Display(Name = "Занято")]
        Booked = 2,
        [Display(Name = "Ремонт")]
        Repair = 3,
        [Display(Name = "Недоступно")]
        Other = 4
    }
}
