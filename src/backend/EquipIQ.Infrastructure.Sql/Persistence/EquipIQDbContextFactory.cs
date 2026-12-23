using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace EquipIQ.Infrastructure.Sql.Persistence;

public sealed class EquipIQDbContextFactory : IDesignTimeDbContextFactory<EquipIQDbContext>
{
    public EquipIQDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<EquipIQDbContext>()
            .UseSqlServer("Server=localhost;Database=EquipIQ_DesignTime;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;

        return new EquipIQDbContext(options);
    }
}
