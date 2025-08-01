using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Test.Common
{
    public class ProductType
    {
        [Key]
        public int pk_Prodtypeid { get; set; }
        public string Description { get; set; }
    }
}