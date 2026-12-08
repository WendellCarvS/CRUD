using CRUD.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CRUD.Infrastructure.Data.Context
{
    public class DbContext
    {
        public Microsoft.EntityFrameworkCore.DbSet<TDbcontext>   { get; set; }
    }
}
