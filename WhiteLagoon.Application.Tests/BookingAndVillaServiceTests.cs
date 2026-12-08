using System.Linq.Expressions;
using WhiteLagoon.Application.Common.Interfaces;
using WhiteLagoon.Application.Services.Implementations;
using WhiteLagoon.Domain.Entities;
using WhiteLagoon.Domain.Enums;
using Xunit;

namespace WhiteLagoon.Application.Tests;

public sealed class BookingAndVillaServiceTests
{
    [Fact]
    public async Task CreateBookingAsync_CalculatesTotalCostAndSetsPendingStatus()
    {
        var uow = CreateSeededUnitOfWork();
        var bookingService = new BookingService(uow);

        var result = await bookingService.CreateBookingAsync(new Booking
        {
            UserId = "user-1",
            VillaId = 1,
            Name = "Jane Doe",
            Email = "jane@example.com",
            CheckInDate = new DateOnly(2027, 5, 10),
            Nights = 3
        });

        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal(3000, result.Data.TotalCost);
        Assert.Equal(new DateOnly(2027, 5, 13), result.Data.CheckOutDate);
        Assert.Equal(BookingStatus.Pending, result.Data.Status);
        Assert.Equal(1, uow.SaveCalls);
    }

    [Fact]
    public async Task CreateBookingAsync_WhenAllRoomsBookedForDateRange_Fails()
    {
        var uow = CreateSeededUnitOfWork();
        await uow.Booking.AddAsync(new Booking
        {
            Id = 1,
            UserId = "user-1",
            VillaId = 1,
            Name = "Existing Guest",
            Email = "guest1@example.com",
            CheckInDate = new DateOnly(2027, 6, 1),
            CheckOutDate = new DateOnly(2027, 6, 4),
            Nights = 3,
            Status = BookingStatus.Approved
        });
        await uow.Booking.AddAsync(new Booking
        {
            Id = 2,
            UserId = "user-2",
            VillaId = 1,
            Name = "Second Guest",
            Email = "guest2@example.com",
            CheckInDate = new DateOnly(2027, 6, 2),
            CheckOutDate = new DateOnly(2027, 6, 5),
            Nights = 3,
            Status = BookingStatus.CheckedIn
        });

        var bookingService = new BookingService(uow);

        var result = await bookingService.CreateBookingAsync(new Booking
        {
            UserId = "user-3",
            VillaId = 1,
            Name = "Blocked Guest",
            Email = "blocked@example.com",
            CheckInDate = new DateOnly(2027, 6, 2),
            Nights = 2
        });

        Assert.False(result.Success);
        Assert.Contains("No rooms are available", result.ErrorMessage);
    }

    [Fact]
    public async Task GetVillasAvailabilityByDateAsync_AccountsForOverlappingBookingsAndFilters()
    {
        var uow = CreateSeededUnitOfWork();
        await uow.Booking.AddAsync(new Booking
        {
            Id = 10,
            UserId = "user-1",
            VillaId = 1,
            Name = "Guest",
            Email = "guest@example.com",
            CheckInDate = new DateOnly(2027, 7, 10),
            CheckOutDate = new DateOnly(2027, 7, 12),
            Nights = 2,
            Status = BookingStatus.Approved
        });

        var villaService = new VillaService(uow, new FakeFileStorageService());
        var availability = await villaService.GetVillasAvailabilityByDateAsync(
            nights: 2,
            checkInDate: new DateOnly(2027, 7, 10),
            guests: 4);

        var villa1 = Assert.Single(availability, v => v.Villa.Id == 1);
        Assert.Equal(1, villa1.AvailableRooms);
        Assert.True(villa1.IsAvailable);
    }

    [Fact]
    public async Task BookingLifecycle_PaymentCheckInCheckOutAndCancelRefund_TransitionsCorrectly()
    {
        var uow = CreateSeededUnitOfWork();
        var bookingService = new BookingService(uow);

        var created = await bookingService.CreateBookingAsync(new Booking
        {
            UserId = "user-1",
            VillaId = 1,
            Name = "Lifecycle Guest",
            Email = "life@example.com",
            CheckInDate = new DateOnly(2027, 8, 1),
            Nights = 2
        });
        var bookingId = created.Data!.Id;

        var paid = await bookingService.MarkPaymentSuccessfulAsync(bookingId, "wl_session_1", "pi_1");
        Assert.True(paid.Success);
        Assert.Equal(BookingStatus.Approved, created.Data.Status);

        var availableRooms = await bookingService.GetAvailableVillaNumbersForBookingAsync(bookingId);
        Assert.Contains(101, availableRooms);

        var checkedIn = await bookingService.CheckInAsync(bookingId, 101);
        Assert.True(checkedIn.Success);
        Assert.Equal(BookingStatus.CheckedIn, created.Data.Status);
        Assert.Equal(101, created.Data.VillaNumber);

        var completed = await bookingService.CompleteBookingAsync(bookingId);
        Assert.True(completed.Success);
        Assert.Equal(BookingStatus.Completed, created.Data.Status);

        var cancelCompleted = await bookingService.CancelBookingAsync(bookingId);
        Assert.False(cancelCompleted.Success);
    }

    private static InMemoryUnitOfWork CreateSeededUnitOfWork()
    {
        var uow = new InMemoryUnitOfWork();
        uow.SeedVillas(
            new Villa { Id = 1, Name = "Ocean Villa", Price = 1000, SqFt = 2000, Occupancy = 4 },
            new Villa { Id = 2, Name = "Small Studio", Price = 500, SqFt = 800, Occupancy = 2 });
        uow.SeedVillaNumbers(
            new VillaNumber { Villa_Number = 101, VillaId = 1 },
            new VillaNumber { Villa_Number = 102, VillaId = 1 },
            new VillaNumber { Villa_Number = 201, VillaId = 2 });
        return uow;
    }

    private sealed class FakeFileStorageService : IFileStorageService
    {
        public Task<string> SaveImageAsync(Stream fileStream, string fileName, string folderName, CancellationToken cancellationToken = default)
            => Task.FromResult($"/{folderName}/{fileName}");

        public void DeleteImage(string? imageUrl) { }
    }

    private sealed class InMemoryUnitOfWork : IUnitOfWork
    {
        private readonly InMemoryVillaRepository _villas = new();
        private readonly InMemoryVillaNumberRepository _villaNumbers = new();
        private readonly InMemoryAmenityRepository _amenities = new();
        private readonly InMemoryBookingRepository _bookings = new();

        public IVillaRepository Villa => _villas;
        public IVillaNumberRepository VillaNumber => _villaNumbers;
        public IAmenityRepository Amenity => _amenities;
        public IBookingRepository Booking => _bookings;
        public int SaveCalls { get; private set; }

        public void SeedVillas(params Villa[] items) => _villas.Seed(items);
        public void SeedVillaNumbers(params VillaNumber[] items) => _villaNumbers.Seed(items);

        public Task SaveAsync(CancellationToken cancellationToken = default)
        {
            SaveCalls++;
            return Task.CompletedTask;
        }
    }

    private class InMemoryRepository<T> : IRepository<T> where T : class
    {
        protected readonly List<T> Items = [];

        public void Seed(params T[] items) => Items.AddRange(items);

        public Task<IReadOnlyList<T>> GetAllAsync(
            Expression<Func<T, bool>>? filter = null,
            string? includeProperties = null,
            bool tracked = false,
            CancellationToken cancellationToken = default)
        {
            IEnumerable<T> query = Items;
            if (filter is not null)
            {
                query = query.Where(filter.Compile());
            }

            return Task.FromResult<IReadOnlyList<T>>(query.ToList());
        }

        public Task<T?> GetAsync(
            Expression<Func<T, bool>> filter,
            string? includeProperties = null,
            bool tracked = false,
            CancellationToken cancellationToken = default)
            => Task.FromResult(Items.FirstOrDefault(filter.Compile()));

        public virtual Task AddAsync(T entity, CancellationToken cancellationToken = default)
        {
            Items.Add(entity);
            return Task.CompletedTask;
        }

        public Task<bool> AnyAsync(Expression<Func<T, bool>> filter, CancellationToken cancellationToken = default)
            => Task.FromResult(Items.Any(filter.Compile()));

        public void Remove(T entity) => Items.Remove(entity);
    }

    private sealed class InMemoryVillaRepository : InMemoryRepository<Villa>, IVillaRepository
    {
        public void Update(Villa villa) { }
    }

    private sealed class InMemoryVillaNumberRepository : InMemoryRepository<VillaNumber>, IVillaNumberRepository
    {
        public void Update(VillaNumber villaNumber) { }
    }

    private sealed class InMemoryAmenityRepository : InMemoryRepository<Amenity>, IAmenityRepository
    {
        public void Update(Amenity amenity) { }
    }

    private sealed class InMemoryBookingRepository : InMemoryRepository<Booking>, IBookingRepository
    {
        private int _nextId = 1;

        public override Task AddAsync(Booking entity, CancellationToken cancellationToken = default)
        {
            if (entity.Id == 0)
            {
                entity.Id = _nextId++;
            }

            return base.AddAsync(entity, cancellationToken);
        }

        public void Update(Booking booking) { }
    }
}
