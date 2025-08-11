using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TodoApp.Domain.Entities;

namespace TodoApp.Infrastructure.Configurations
{
    public class TodoConfiguration : IEntityTypeConfiguration<Todo>
    {
        public void Configure(EntityTypeBuilder<Todo> entity)
        {
            entity.ToTable("Todos");

            entity.HasKey(t => t.Id);

            entity.OwnsOne(t => t.Title, title =>
            {
                title.Property(t => t.Value)
                    .HasColumnName("Title")
                    .IsRequired()
                    .HasMaxLength(100);
            });

            entity.OwnsOne(t => t.Description, desc =>
            {
                desc.Property(d => d.Value)
                    .HasColumnName("Description")
                    .HasMaxLength(500);
            });

            entity.Property(t => t.IsCompleted)
                .IsRequired();

            entity.Property(t => t.CreatedAt)
                .IsRequired();

            entity.Property(t => t.UpdatedAt);
        }
    }
}