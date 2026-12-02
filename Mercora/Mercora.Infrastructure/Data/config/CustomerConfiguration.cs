using Mercora.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mercora.Infrastructure.Data.config
{
    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
           builder.HasKey(x=>x.UserId);

            builder.HasOne(x=>x.User).WithOne(x=>x.Customer).HasForeignKey<Customer>(x=>x.UserId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
