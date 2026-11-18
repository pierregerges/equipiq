using EquipIQ.Core.WorkOrders;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EquipIQ.Infrastructure.Sql.Persistence.Configurations;

/// <summary>Describes how a WorkOrder maps to the WorkOrders table.</summary>
public sealed class WorkOrderConfiguration : IEntityTypeConfiguration<WorkOrder>
{
    public void Configure(EntityTypeBuilder<WorkOrder> builder)
    {
        builder.ToTable(nameof(WorkOrder));

        builder.HasKey(workOrder => workOrder.Id);

        // The entity creates its own ID, so the database must not invent one.
        builder.Property(workOrder => workOrder.Id).ValueGeneratedNever();

        builder.Property(workOrder => workOrder.Title)
            .IsRequired()
            .HasMaxLength(WorkOrder.TitleMaxLength);

        builder.Property(workOrder => workOrder.Description)
            .IsRequired()
            .HasMaxLength(WorkOrder.DescriptionMaxLength);

        builder.Property(workOrder => workOrder.EquipmentName)
            .IsRequired()
            .HasMaxLength(WorkOrder.EquipmentNameMaxLength);

        // Store the enum names ("High", "Open") as text, so the table is readable.
        builder.Property(workOrder => workOrder.Priority)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(workOrder => workOrder.Status)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(workOrder => workOrder.CreatedBy)
            .IsRequired()
            .HasMaxLength(WorkOrder.CreatedByMaxLength);

        builder.Property(workOrder => workOrder.CreatedByAgent);
        builder.Property(workOrder => workOrder.CreatedAt);

        // Domain events live only in memory. They are never stored.
        builder.Ignore(workOrder => workOrder.DomainEvents);

        // Speeds up the filters on the list screen and the dashboard.
        builder.HasIndex(workOrder => workOrder.Status);
        builder.HasIndex(workOrder => workOrder.Priority);
    }
}