using Myrsik.Data.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Myrsik.ViewModels
{
    public class OrderRequestViewModel : BaseViewModel
    {
        public Guid ProductId { get; set; }

        [Required]
        [StringLength(50)]
        public String Name { get; set; }

        [Required()]
        [StringLength(50)]
        public String Phone {
            get { return !String.IsNullOrEmpty(_phone) ? Regex.Replace(_phone, "[^0-9]", ""): string.Empty; }
            set { _phone = value; }
        }

        private String _phone;

        [StringLength(250)]
        public String Comment { get; set; }

        public ProductOverviewViewModel Product { get; set; }

        public OrderRequestStatus Status { get; set; } = OrderRequestStatus.New;
    }
}
