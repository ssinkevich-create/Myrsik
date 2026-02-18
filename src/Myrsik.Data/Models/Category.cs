using System;
using System.Collections.Generic;

using Myrsik.Data.Interfaces;
using System.ComponentModel.DataAnnotations;
using EntityFrameworkCore.Triggers;

namespace Myrsik.Data.Models
{
    public class Category : IEntityBase
    {
        public Guid Id { get; set; }

        [Required]
        [StringLength(50)]
        public String Name { get; set; }

        [Required]
        [StringLength(50)]
        public String SeoUrl { get; set; }

        [Required]
        [StringLength(50)]
        public String Icon { get; set; }

        public String Description { get; set; }

        public Boolean IsDeleted { get; set; }

        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }

        [StringLength(500)]
        public String SeoHeader { get; set; }

        [StringLength(500)]
        public String SeoTitle { get; set; }

        [StringLength(500)]
        public String SeoDescription { get; set; }

        [StringLength(500)]
        public String SeoKeywords { get; set; }

        public Guid? RecomendedCategoryId { get; set; }

        public virtual Category RecomendedCategory { get; set; }

        public virtual List<Product> Products { get; set; }

        static Category()
        {
            Triggers<Category>.Inserting += entry => entry.Entity.CreatedDate = entry.Entity.UpdatedDate = DateTime.Now;
            Triggers<Category>.Updating += (entry) =>
            {
                var context = entry.Context;
                entry.Entity.UpdatedDate = DateTime.Now;
            };
        }
    }
}
