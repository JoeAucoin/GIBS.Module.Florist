using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Oqtane.Models;

namespace GIBS.Module.Florist.Models
{
    [Table("GIBSFlorist")]
    public class Florist : IAuditable
    {
        [Key]
        public int FloristId { get; set; }
        public int ModuleId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string Dimensions { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public string ThumbnailImage { get; set; }
        public string DetailImage { get; set; }
        public string ExtraLargeImage { get; set; }
        public string DetailPageLink { get; set; }
        public string ShoppingCartLink { get; set; }
        public bool Everyday { get; set; }
        public bool Birthday { get; set; }
        public bool Anniversary { get; set; }
        public bool LoveAndRomance { get; set; }
        public bool GetWell { get; set; }
        public bool NewBaby { get; set; }
        public bool ThankYou { get; set; }
        public bool Sympathy { get; set; }
        public string Category { get; set; }

        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }
    }
}
