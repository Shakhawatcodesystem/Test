using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using Test.Common;

namespace Test.Models
{
    public class DatabaseContext
    {
        public DbSet<ProductType> ProductTypes { get; set; }
    }
}