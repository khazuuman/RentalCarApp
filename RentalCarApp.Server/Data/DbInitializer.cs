using Microsoft.EntityFrameworkCore;
using RentalCarApp.Server.Entities;
using RentalCarApp.Server.Models.Enums;
using RentalCarApp.Server.Services;
using System.Diagnostics.Contracts;
using System.Security.Cryptography;
using System.Text;

namespace RentalCarApp.Server.Data
{
    public class DbInitializer
    {
        private static string HashPassword(string password)
        {
            using var hmac = new HMACSHA512();
            var salt = hmac.Key;
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));

            var hashBytes = new byte[salt.Length + hash.Length];
            Array.Copy(salt, 0, hashBytes, 0, salt.Length);
            Array.Copy(hash, 0, hashBytes, salt.Length, hash.Length);

            return Convert.ToBase64String(hashBytes);
        }
        public static void ResetAndSeed(AppDbContext context)
        {
            context.Database.EnsureDeleted();  
            context.Database.Migrate();

            SeedUsers(context);
            context.ChangeTracker.Clear();  

            SeedUserProfiles(context);
            context.ChangeTracker.Clear();  

            SeedCars(context);
            context.ChangeTracker.Clear(); 

            SeedCarAvailabilities(context);
            context.ChangeTracker.Clear();

            SeedCarRentSettings(context);
            context.ChangeTracker.Clear();

            SeedMessages(context);
            context.ChangeTracker.Clear();

            SeedPaymentMethods(context);
            context.ChangeTracker.Clear();

            SeedRentContracts(context);
            context.ChangeTracker.Clear();

            SeedRentOrders(context);
            context.ChangeTracker.Clear();

            SeedPayments(context);
            context.ChangeTracker.Clear();

            SeedReviews(context);
            context.ChangeTracker.Clear();

            SeedTickets(context);
            context.ChangeTracker.Clear();
        }

        private static void SeedUsers(AppDbContext context)
        {
            var now = DateTime.UtcNow;

            string new_hash_pass = HashPassword("123");

            var users = new List<Users>
            {
                new Users
                {
                    Id = 1,
                    username = "admin",
                    role = UserRole.Admin,
                    email = "admin@example.com",
                    password_hash = new_hash_pass,
                    phone = "0123456789",
                    is_verified = true,
                    status = UserStatus.Active,
                    created_at = now,
                    updated_at = now
                },
                new Users
                {
                    Id = 2,
                    username = "tentant1",
                    role = UserRole.Tentant,
                    email = "tentant@example.com",
                    password_hash = new_hash_pass,
                    phone = "0987654321",
                    is_verified = false,
                    status = UserStatus.Active,
                    created_at = now,
                    updated_at = now
                },
                new Users
                {
                    Id = 3,
                    username = "carOwner1",
                    role = UserRole.CarOwner,
                    email = "carowner@example.com",
                    password_hash = new_hash_pass,
                    phone = "0987654321",
                    is_verified = false,
                    status = UserStatus.Active,
                    created_at = now,
                    updated_at = now
                }
            };

            context.Database.OpenConnection();
            try
            {
                context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT dbo.Users ON");
                context.Users.AddRange(users);
                context.SaveChanges();
                context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT dbo.Users OFF");
            }
            finally
            {
                context.Database.CloseConnection();
            }
        }

        private static void SeedUserProfiles(AppDbContext context)
        {
            var profiles = new List<UserProfiles>
            {
                new UserProfiles {
                    user_id = 1,
                    full_name = "Admin System",
                    dob = new DateOnly(1990, 1, 1),
                    cccd_number = "123456789012",
                    gplx_number = "123456789012",
                    cccd_img = "",
                    gplx_img = "",
                    address = "Hanoi, Vietnam",
                    avatar = ""
                },
                new UserProfiles {
                    user_id = 2,
                    full_name = "Nguyen Van A",
                    dob = new DateOnly(1995, 5, 15),
                    cccd_number = "987654321098",
                    gplx_number = "987654321098",
                    cccd_img = "",
                    gplx_img = "",
                    address = "Ho Chi Minh, Vietnam",
                    avatar = ""
                }
            };

            context.UserProfiles.AddRange(profiles);
            context.SaveChanges();
        }

        private static void SeedCars(AppDbContext context)
        {
            var cars = new List<Cars>
        {
            new Cars {
                Id = 1,
                owner_id = 1,
                license_plate = "30A123456",
                brand = "Toyota",
                model = "Vios",
                year = 2019,
                seats = 5,
                gear_type = "Automatic",
                fuel_type = "Gasoline",
                description = "Sedan phổ thông",
                img = new List<string>(),
                registration_img = "",
                status = CarStatus.Active,
                create_at = DateTime.UtcNow
            }
        };

            context.Database.OpenConnection();
            try
            {
                context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT dbo.Cars ON");
                context.Cars.AddRange(cars);
                context.SaveChanges();
                context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT dbo.Cars OFF");
            }
            finally
            {
                context.Database.CloseConnection();
            }
        }

        private static void SeedCarAvailabilities(AppDbContext context)
        {
            var availabilities = new List<CarAvailabilities>
            {
                new CarAvailabilities {
                    car_id = 1,
                    start_time = DateTime.UtcNow,
                    end_time = DateTime.UtcNow.AddDays(7),
                    status = CarAvailableStatus.Busy
                }
            };

            context.CarAvailabilities.AddRange(availabilities);
            context.SaveChanges();
        }

        private static void SeedCarRentSettings(AppDbContext context)
        {
            var settings = new List<CarRentSettings>
        {
            new CarRentSettings {
                car_id = 1,
                price_per_day = 350000,
                price_per_hour = 50000,
                price_per_month = 6000000,
                deposit = 1000000,
                extra_fee_km = 5000,
                extra_fee_hour = 70000,
                policy = "Trả xe đúng giờ",
                maintenance_schedule = "Định kỳ 6 tháng"
            }
        };

            context.CarRentSettings.AddRange(settings);
            context.SaveChanges();
        }

        private static void SeedMessages(AppDbContext context)
        {
            var messages = new List<Messages>
        {
            new Messages {
                from_user_id = 2,
                to_user_id = 1,
                content = "Tôi muốn thuê xe",
                sent_at = DateTime.UtcNow,
                type = MessageType.Text
            }
        };

            context.Messages.AddRange(messages);
            context.SaveChanges();
        }

        private static void SeedPaymentMethods(AppDbContext context)
        {
            var methods = new List<PaymentMethods>
    {
        new PaymentMethods
        {
            Id = 1,
            user_id = 2,
            type = PaymentMethodType.Bank,
            info = "VCB - 0123456789",
            verified = true,
            created_at = DateTime.UtcNow
        },
        new PaymentMethods
        {
            Id = 2,
            user_id = 1,
            type = PaymentMethodType.QR_Code,
            info = "Ảnh QR",
            verified = true,
            created_at = DateTime.UtcNow
        }
    };

            context.Database.OpenConnection();
            try
            {
                context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT dbo.PaymentMethods ON");
                context.PaymentMethods.AddRange(methods);
                context.SaveChanges();
                context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT dbo.PaymentMethods OFF");
            }
            finally
            {
                context.Database.CloseConnection();
            }
        }

        private static void SeedRentOrders(AppDbContext context)
        {
            var orders = new List<RentOrders>
    {
        new RentOrders
        {
            Id = 1,
            car_id = 1,
            renter_id = 2,
            owner_id = 1,
            contract_id = 1,
            start_time = DateTime.UtcNow.AddDays(1),
            end_time = DateTime.UtcNow.AddDays(3),
            pickup_location = "123 Nguyen Hue, Q1, TPHCM",
            dropoff_location = "123 Nguyen Hue, Q1, TPHCM",
            status = RentOrderStatus.Confirmed,
            extra_condition = "Không hút thuốc trong xe",
            created_at = DateTime.UtcNow
        }
    };

            context.Database.OpenConnection();
            try
            {
                context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT dbo.RentOrders ON");
                context.RentOrders.AddRange(orders);
                context.SaveChanges();
                context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT dbo.RentOrders OFF");
            }
            finally
            {
                context.Database.CloseConnection();
            }
        }

        private static void SeedPayments(AppDbContext context)
        {
            var payments = new List<Payments>
            {
                new Payments
                {
                    Id = 1,
                    rent_order_id = 1,
                    method_id = 1,
                    amount = 1000000,
                    deposit_type = DepositType.Full,
                    status = PaymentStatus.Completed,
                    create_at = DateTime.UtcNow
                }
            };

            context.Database.OpenConnection();
            try
            {
                context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT dbo.Payments ON");
                context.Payments.AddRange(payments);
                context.SaveChanges();
                context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT dbo.Payments OFF");
            }
            finally
            {
                context.Database.CloseConnection();
            }
        }

        private static void SeedRentContracts(AppDbContext context)
        {
            var contracts = new List<RentContracts>
            {
                new RentContracts
                {
                    Id = 1,
                    contract_file = "contract_001.pdf",
                    car_km_start = 15000,
                    car_km_end = 15300,
                    fuel_level_start = 0.9m,
                    fuel_level_end = 0.4m,
                    signed_at = DateTime.UtcNow
                }
            };

            context.Database.OpenConnection();
            try
            {
                context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT dbo.RentContracts ON");
                context.RentContracts.AddRange(contracts);
                context.SaveChanges();
                context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT dbo.RentContracts OFF");
            }
            finally
            {
                context.Database.CloseConnection();
            }
        }

        private static void SeedReviews(AppDbContext context)
        {
            var reviews = new List<Reviews>
            {
                new Reviews
                {
                    Id = 1,
                    car_id = 1,
                    owner_id = 1,
                    renter_id = 2,
                    stars = 5,
                    comment = "Xe đẹp, chủ nhiệt tình",
                    create_at = DateTime.UtcNow
                },
                new Reviews
                {
                    Id = 2,
                    car_id = 1,
                    owner_id = 1,
                    renter_id = 2,
                    stars = 4,
                    comment = "Hài lòng về dịch vụ",
                    create_at = DateTime.UtcNow.AddDays(-1)
                }
            };

            context.Database.OpenConnection();
            try
            {
                context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT dbo.Reviews ON");
                context.Reviews.AddRange(reviews);
                context.SaveChanges();
                context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT dbo.Reviews OFF");
            }
            finally
            {
                context.Database.CloseConnection();
            }
        }

        private static void SeedTickets(AppDbContext context)
        {
            var tickets = new List<Tickets>
            {
                new Tickets
                {
                    Id = 1,
                    type = TicketType.Complaint,
                    form_user_id = 2,
                    to_user_id = 1,
                    car_id = 1,
                    owner_id = 1,
                    status = TicketStatus.In_progress,
                    description = "Xe bị chậm giao 30 phút",
                    admin_response = null,
                    response_at = null,
                    created_at = DateTime.UtcNow
                },
                new Tickets
                {
                    Id = 2,
                    type = TicketType.Support,
                    form_user_id = 2,
                    to_user_id = 1,
                    car_id = 1,
                    owner_id = 1,
                    status = TicketStatus.Resolved,
                    description = "Hỏi về chính sách hoàn tiền",
                    admin_response = "Đã phản hồi qua email",
                    response_at = DateTime.UtcNow.AddHours(-2),
                    created_at = DateTime.UtcNow.AddDays(-1)
                }
            };

            context.Database.OpenConnection();
            try
            {
                context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT dbo.Tickets ON");
                context.Tickets.AddRange(tickets);
                context.SaveChanges();
                context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT dbo.Tickets OFF");
            }
            finally
            {
                context.Database.CloseConnection();
            }
        }
    }
}
