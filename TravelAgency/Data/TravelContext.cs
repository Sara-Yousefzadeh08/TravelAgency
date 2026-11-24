using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;

namespace TravelAgency.Data
{
    public class TravelContext:DbContext
    {
        public TravelContext(DbContextOptions<TravelContext> options) : base(options)
        {
        }
    }
}
