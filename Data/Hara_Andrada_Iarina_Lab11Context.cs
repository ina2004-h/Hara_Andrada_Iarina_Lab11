using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Hara_Andrada_Iarina_Lab11.Models;

namespace Hara_Andrada_Iarina_Lab11.Data
{
    public class Hara_Andrada_Iarina_Lab11Context : DbContext
    {
        public Hara_Andrada_Iarina_Lab11Context (DbContextOptions<Hara_Andrada_Iarina_Lab11Context> options)
            : base(options)
        {
        }

        public DbSet<Hara_Andrada_Iarina_Lab11.Models.ShopList> ShopList { get; set; } = default!;
    }
}
