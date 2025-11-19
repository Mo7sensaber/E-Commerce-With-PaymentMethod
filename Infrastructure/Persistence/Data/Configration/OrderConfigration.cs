using Domain.Model.OederModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Model.Configration
{
    public class OrderConfigration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.Property(o => o.Subtotal)
                .HasColumnType("decimal(8,2)");
            builder.HasMany(o => o.Items).WithOne().OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(o => o.DelivaryMethod).WithMany().HasForeignKey(p=>p.DelivaryMethodId);
            builder.OwnsOne(o=>o.shipToAddress);
        }
    }
}
