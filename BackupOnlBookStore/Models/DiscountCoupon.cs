using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BackupOnlBookStore.Models
{
    public class DiscountCoupon
    {
        public int Id { get; set; }
        [Required, StringLength(30)] public string Code { get; set; }
        public bool IsPercentage { get; set; }
        [Column(TypeName = "money")] public decimal Amount { get; set; }
        public DateTime? ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public bool IsActive { get; set; } = true;
    }
}