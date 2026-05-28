using System.ComponentModel;

namespace HotelManager;

public enum RoomState
{
    Available,
    Occupied
}

public sealed class Room
{
    public string Code { get; set; } = "";
    public string Type { get; set; } = "";
    public decimal DailyRate { get; set; }
    public RoomState State { get; set; }
    public Booking? CurrentBooking { get; set; }

    public string StateText => State == RoomState.Available ? "Còn" : "Đang";
}

public sealed class Booking
{
    public string BillId { get; set; } = "";
    public string RoomCode { get; set; } = "";
    public string RoomType { get; set; } = "";
    public string CustomerName { get; set; } = "";
    public string IdentityNumber { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Note { get; set; } = "";
    public DateTime From { get; set; }
    public DateTime To { get; set; }
    public decimal RoomRate { get; set; }
    public BindingList<ServiceUsage> Services { get; } = new();

    public int Nights => Math.Max(1, (int)Math.Ceiling((To - From).TotalDays));
    public decimal RoomCost => Nights * RoomRate;
    public decimal ServiceCost => Services.Sum(item => item.Amount);
    public decimal TotalCost => Services.Count == 0 ? RoomCost : ServiceCost;
}

public sealed class ServiceUsage
{
    public int Id { get; set; }
    public string ServiceName { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal Amount => UnitPrice * Quantity;
}

public sealed class Employee
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Role { get; set; } = "";
    public string Phone { get; set; } = "";
}

public sealed class Assignment
{
    public Employee Employee { get; set; } = new();
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Shift { get; set; } = "";
    public TimeSpan From { get; set; }
    public TimeSpan To { get; set; }
}

public sealed record ChartItem(string Label, decimal Value);

public static class AppData
{
    public static string CurrentManager { get; set; } = "Trần Bảo Duy";
    public static string CurrentRole { get; set; } = "Quản lý";
    public static string CurrentShift { get; set; } = "6h-10h";

    public static BindingList<Room> Rooms { get; } = new();
    public static BindingList<Employee> Employees { get; } = new();
    public static BindingList<Assignment> Assignments { get; } = new();
    public static BindingList<Booking> CompletedBookings { get; } = new();
    public static BindingList<ServiceUsage> ServiceCatalog { get; } = new();

    static AppData()
    {
        SeedRooms();
        SeedEmployees();
        SeedServices();
        SeedOccupiedRooms();
        SeedAssignments();
    }

    public static Booking BookRoom(
        Room room,
        string customerName,
        string identityNumber,
        string phone,
        string note,
        DateTime from,
        DateTime to)
    {
        var booking = new Booking
        {
            BillId = $"HD{DateTime.Now:yyMMddHHmmss}",
            RoomCode = room.Code,
            RoomType = room.Type,
            CustomerName = customerName,
            IdentityNumber = identityNumber,
            Phone = phone,
            Note = note,
            From = from,
            To = to <= from ? from.AddHours(4) : to,
            RoomRate = room.DailyRate
        };

        booking.Services.Add(new ServiceUsage
        {
            Id = 0,
            ServiceName = $"Phòng {room.Code}",
            UnitPrice = booking.RoomCost,
            Quantity = 1
        });

        room.State = RoomState.Occupied;
        room.CurrentBooking = booking;
        return booking;
    }

    public static void CheckOutRoom(Room room)
    {
        if (room.CurrentBooking is not null)
        {
            CompletedBookings.Add(room.CurrentBooking);
        }

        room.State = RoomState.Available;
        room.CurrentBooking = null;
    }

    public static IReadOnlyList<Booking> AllBookingsForStats()
    {
        return CompletedBookings
            .Concat(Rooms.Select(room => room.CurrentBooking).Where(booking => booking is not null)!)
            .Cast<Booking>()
            .ToList();
    }

    private static void SeedRooms()
    {
        Rooms.Add(new Room { Code = "01", Type = "2 giường đôi", DailyRate = 420000, State = RoomState.Available });
        Rooms.Add(new Room { Code = "02", Type = "1 giường đôi", DailyRate = 360000, State = RoomState.Occupied });
        Rooms.Add(new Room { Code = "03", Type = "2 giường đơn", DailyRate = 380000, State = RoomState.Available });
        Rooms.Add(new Room { Code = "04", Type = "1 giường đôi", DailyRate = 350000, State = RoomState.Available });
        Rooms.Add(new Room { Code = "05", Type = "2 giường đơn", DailyRate = 390000, State = RoomState.Occupied });
        Rooms.Add(new Room { Code = "06", Type = "1 giường đơn", DailyRate = 280000, State = RoomState.Available });
        Rooms.Add(new Room { Code = "07", Type = "1 giường đôi", DailyRate = 340000, State = RoomState.Occupied });
        Rooms.Add(new Room { Code = "08", Type = "1 giường đôi", DailyRate = 340000, State = RoomState.Available });
        Rooms.Add(new Room { Code = "09", Type = "3 giường đơn", DailyRate = 520000, State = RoomState.Available });
        Rooms.Add(new Room { Code = "10", Type = "1 giường đôi", DailyRate = 350000, State = RoomState.Available });
        Rooms.Add(new Room { Code = "11", Type = "VIP hướng biển", DailyRate = 900000, State = RoomState.Available });
        Rooms.Add(new Room { Code = "12", Type = "Gia đình", DailyRate = 650000, State = RoomState.Available });
    }

    private static void SeedOccupiedRooms()
    {
        var now = DateTime.Today.AddHours(16).AddMinutes(16);
        var samples = new[]
        {
            new { Code = "02", Name = "Minh Teo", Id = "65454", Phone = "0901234567", From = now.AddDays(-2), To = now.AddDays(1) },
            new { Code = "05", Name = "Lan Anh", Id = "0823311224", Phone = "0914455667", From = now.AddDays(-1), To = now.AddDays(2) },
            new { Code = "07", Name = "Hoàng Nam", Id = "0757788991", Phone = "0988123456", From = now.AddDays(-3), To = now.AddDays(1) }
        };

        foreach (var sample in samples)
        {
            var room = Rooms.First(item => item.Code == sample.Code);
            BookRoom(room, sample.Name, sample.Id, sample.Phone, "", sample.From, sample.To);
            room.CurrentBooking!.Services.Add(new ServiceUsage
            {
                Id = 1,
                ServiceName = "Nước suối",
                UnitPrice = 15000,
                Quantity = 2
            });
        }

        CompletedBookings.Add(new Booking
        {
            BillId = "HD092301",
            RoomCode = "03",
            RoomType = "2 giường đơn",
            CustomerName = "Nguyễn Hà",
            IdentityNumber = "012345678",
            Phone = "0900000001",
            From = DateTime.Today.AddDays(-11),
            To = DateTime.Today.AddDays(-9),
            RoomRate = 380000
        });

        CompletedBookings.Add(new Booking
        {
            BillId = "HD092302",
            RoomCode = "09",
            RoomType = "3 giường đơn",
            CustomerName = "Phạm Tâm",
            IdentityNumber = "012345679",
            Phone = "0900000002",
            From = DateTime.Today.AddDays(-7),
            To = DateTime.Today.AddDays(-4),
            RoomRate = 520000
        });
    }

    private static void SeedEmployees()
    {
        Employees.Add(new Employee { Id = 7, FullName = "Lê Di Hân", Role = "Lao công", Phone = "0911111111" });
        Employees.Add(new Employee { Id = 13, FullName = "Trần Bảo Duy", Role = "Quản lý", Phone = "0922222222" });
        Employees.Add(new Employee { Id = 14, FullName = "Nguyễn Mai", Role = "Lễ tân", Phone = "0933333333" });
        Employees.Add(new Employee { Id = 15, FullName = "Phạm Tấn", Role = "Lễ tân", Phone = "0944444444" });
        Employees.Add(new Employee { Id = 16, FullName = "Võ Hồng", Role = "Lao công", Phone = "0955555555" });
    }

    private static void SeedServices()
    {
        ServiceCatalog.Add(new ServiceUsage { Id = 1, ServiceName = "Nước suối", UnitPrice = 15000, Quantity = 1 });
        ServiceCatalog.Add(new ServiceUsage { Id = 2, ServiceName = "Giặt ủi", UnitPrice = 60000, Quantity = 1 });
        ServiceCatalog.Add(new ServiceUsage { Id = 3, ServiceName = "Ăn sáng", UnitPrice = 85000, Quantity = 1 });
        ServiceCatalog.Add(new ServiceUsage { Id = 4, ServiceName = "Đưa đón sân bay", UnitPrice = 250000, Quantity = 1 });
    }

    private static void SeedAssignments()
    {
        Assignments.Add(new Assignment
        {
            Employee = Employees[0],
            StartDate = DateTime.Today,
            EndDate = DateTime.Today,
            Shift = "6h-10h",
            From = new TimeSpan(6, 0, 0),
            To = new TimeSpan(10, 0, 0)
        });
    }
}
