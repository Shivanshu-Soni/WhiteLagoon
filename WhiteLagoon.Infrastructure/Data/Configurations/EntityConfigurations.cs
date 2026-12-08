using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhiteLagoon.Domain.Entities;

namespace WhiteLagoon.Infrastructure.Data.Configurations;

internal sealed class VillaConfiguration : IEntityTypeConfiguration<Villa>
{
    public void Configure(EntityTypeBuilder<Villa> builder)
    {
        builder.ToTable("Villas");
        builder.HasKey(v => v.Id);

        builder.Property(v => v.Name)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasData(
            new Villa
            {
                Id = 1,
                Name = "Premium Pool Villa",
                Description = "Premium Pool villa with attached bathroom",
                Price = 1000,
                SqFt = 2000,
                Occupancy = 4,
                ImageUrl = "https://via.placeholder.com/150",
                CreatedAt = new DateTime(2024, 1, 1, 12, 0, 0),
                UpdatedAt = new DateTime(2024, 1, 1, 12, 0, 0)
            },
            new Villa
            {
                Id = 2,
                Name = "Super Premium Villa ",
                Description = "Super premium villa",
                Price = 2000,
                SqFt = 3000,
                Occupancy = 6,
                ImageUrl = "https://via.placeholder.com/150",
                CreatedAt = new DateTime(2024, 1, 1, 12, 0, 0),
                UpdatedAt = new DateTime(2024, 1, 1, 12, 0, 0)
            },
            new Villa
            {
                Id = 3,
                Name = "Suite Villa",
                Description = "Presidential Suite villa for exotic experience",
                Price = 3000,
                SqFt = 4000,
                Occupancy = 8,
                ImageUrl = "https://via.placeholder.com/150",
                CreatedAt = new DateTime(2024, 1, 1, 12, 0, 0),
                UpdatedAt = new DateTime(2024, 1, 1, 12, 0, 0)
            });
    }
}

internal sealed class VillaNumberConfiguration : IEntityTypeConfiguration<VillaNumber>
{
    public void Configure(EntityTypeBuilder<VillaNumber> builder)
    {
        builder.ToTable("VillaNumbers");
        builder.HasKey(vn => vn.Villa_Number);

        builder.Property(vn => vn.Villa_Number)
            .ValueGeneratedNever();

        builder.Property(vn => vn.SpecialDetails)
            .HasMaxLength(500);

        builder.HasOne(vn => vn.Villa)
            .WithMany(v => v.VillaNumbers)
            .HasForeignKey(vn => vn.VillaId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasData(
            new VillaNumber { Villa_Number = 101, VillaId = 1, SpecialDetails = "Poolside Ground Suite" },
            new VillaNumber { Villa_Number = 102, VillaId = 1, SpecialDetails = "Garden Patio Suite" },
            new VillaNumber { Villa_Number = 103, VillaId = 1, SpecialDetails = "Sunset View Suite" },
            new VillaNumber { Villa_Number = 201, VillaId = 2, SpecialDetails = "Private Plunge Pool" },
            new VillaNumber { Villa_Number = 202, VillaId = 2, SpecialDetails = "Panoramic Terrace" },
            new VillaNumber { Villa_Number = 301, VillaId = 3, SpecialDetails = "Presidential Oceanfront" },
            new VillaNumber { Villa_Number = 302, VillaId = 3, SpecialDetails = "Royal Penthouse Wing" });
    }
}

internal sealed class AmenityConfiguration : IEntityTypeConfiguration<Amenity>
{
    public void Configure(EntityTypeBuilder<Amenity> builder)
    {
        builder.ToTable("Amenities");
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(a => a.Description)
            .HasMaxLength(500);

        builder.HasOne(a => a.Villa)
            .WithMany(v => v.Amenities)
            .HasForeignKey(a => a.VillaId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasData(
            new Amenity { Id = 1, VillaId = 1, Name = "Private Pool", Description = "Heated infinity plunge pool" },
            new Amenity { Id = 2, VillaId = 1, Name = "High-Speed WiFi", Description = "Dedicated fiber internet" },
            new Amenity { Id = 3, VillaId = 2, Name = "Private Pool & Jacuzzi", Description = "Infinity pool with outdoor spa" },
            new Amenity { Id = 4, VillaId = 2, Name = "Complimentary Breakfast", Description = "Daily chef-prepared breakfast" },
            new Amenity { Id = 5, VillaId = 3, Name = "24/7 Butler Service", Description = "Dedicated personal concierge" },
            new Amenity { Id = 6, VillaId = 3, Name = "Private Beach Access", Description = "Direct beachfront cabana" });
    }
}

internal sealed class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.ToTable("Bookings");
        builder.HasKey(b => b.Id);

        builder.Property(b => b.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(b => b.Email)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(b => b.Phone)
            .HasMaxLength(30);

        builder.Property(b => b.Status)
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.HasOne(b => b.Villa)
            .WithMany(v => v.Bookings)
            .HasForeignKey(b => b.VillaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Identity.ApplicationIdentityUser>()
            .WithMany()
            .HasForeignKey(b => b.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
