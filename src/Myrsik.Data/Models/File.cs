using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Myrsik.Data.Interfaces;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EntityFrameworkCore.Triggers;

namespace Myrsik.Data.Models
{
    public class File : IEntityBase
    {
        public Guid Id { get; set; }

        [Required]
        [StringLength(50)]
        public String FileName { get; set; }
                
        public DateTime UploadedDate { get; set; }
        public User UploadedBy { get; set; }
        public Guid UploadedById { get; set; }

        [Required]
        [StringLength(256)]
        public String Path { get; set; }

        [Required]
        [StringLength(256)]
        public String PreviewPath { get; set; }
        
        [StringLength(256)]
        public String SharePath { get; set; }

        public int Order { get; set; }

        static File()
        {
            Triggers<File>.Inserting += (entry) =>
            {
                entry.Entity.UploadedDate = DateTime.Now;
            };
        }
    }
}
