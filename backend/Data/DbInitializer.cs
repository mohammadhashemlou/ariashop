using Microsoft.EntityFrameworkCore;
using Shop.Api.Models;

namespace Shop.Api.Data;

public class DbInitializer
{
    private readonly AppDbContext _db;
    private readonly ILogger<DbInitializer> _logger;

    public DbInitializer(AppDbContext db, ILogger<DbInitializer> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task InitializeAsync()
    {
        if (_db.Database.GetMigrations().Any())
            await _db.Database.MigrateAsync();
        else
            await _db.Database.EnsureCreatedAsync();

        if (await _db.Users.AnyAsync())
            return;

        _logger.LogInformation("در حال ایجاد داده‌های اولیه فروشگاه...");

        var admin = new User
        {
            FullName = "مدیر فروشگاه",
            Email = "admin@ariashop.ir",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
            Role = Roles.Admin,
            PhoneNumber = "09120000000",
            CreatedAt = DateTime.UtcNow.AddDays(-60)
        };

        var customer = new User
        {
            FullName = "سارا محمدی",
            Email = "user@ariashop.ir",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("User@123"),
            Role = Roles.Customer,
            PhoneNumber = "09121111111",
            CreatedAt = DateTime.UtcNow.AddDays(-30)
        };

        await _db.Users.AddRangeAsync(admin, customer);

        var categories = new List<Category>
        {
            new() { Name = "هدفون و اسپیکر", Slug = "audio", Description = "هدفون، ایرباد و اسپیکرهای پرتابل", DisplayOrder = 1 },
            new() { Name = "ساعت هوشمند", Slug = "wearables", Description = "ساعت و مچ‌بند هوشمند", DisplayOrder = 2 },
            new() { Name = "لوازم جانبی موبایل", Slug = "mobile-accessories", Description = "شارژر، پاوربانک و کابل", DisplayOrder = 3 },
            new() { Name = "کیف و کوله", Slug = "bags", Description = "کوله لپ‌تاپ و کیف روزمره", DisplayOrder = 4 },
            new() { Name = "خانه هوشمند", Slug = "smart-home", Description = "لامپ و پریز هوشمند", DisplayOrder = 5 },
            new() { Name = "گیمینگ", Slug = "gaming", Description = "دسته بازی و هدست گیمینگ", DisplayOrder = 6 }
        };

        await _db.Categories.AddRangeAsync(categories);
        await _db.SaveChangesAsync();

        var bySlug = categories.ToDictionary(c => c.Slug, c => c.Id);

        var products = new List<Product>
        {
            new()
            {
                Name = "هدفون بی‌سیم سونی WH-1000XM5", Slug = "sony-wh1000xm5", CategoryId = bySlug["audio"],
                Price = 18_900_000, DiscountPrice = 16_900_000, Stock = 12, IsFeatured = true,
                ShortDescription = "حذف نویز پیشرو در بازار با ۳۰ ساعت باتری",
                Description = "هدفون دور گوشی سونی WH-1000XM5 با پردازنده‌ی اختصاصی V1 و هشت میکروفن، بهترین حذف نویز فعال در کلاس خود را ارائه می‌دهد. باتری تا ۳۰ ساعت پخش موسیقی، شارژ سریع سه دقیقه‌ای برای سه ساعت پخش و پشتیبانی از LDAC و Hi-Res Audio از ویژگی‌های آن است.",
                CreatedAt = DateTime.UtcNow.AddDays(-40)
            },
            new()
            {
                Name = "ایرباد اپل AirPods Pro 2", Slug = "airpods-pro-2", CategoryId = bySlug["audio"],
                Price = 14_500_000, DiscountPrice = 13_200_000, Stock = 8, IsFeatured = true,
                ShortDescription = "حذف نویز فعال با تراشه H2 و کیس شارژ MagSafe",
                Description = "ایرپاد پرو نسل دوم با تراشه H2، حذف نویز فعال دو برابر بهتر و حالت شفافیت تطبیقی را ارائه می‌کند. کیس شارژ MagSafe با اسپیکر داخلی برای پیدا کردن آسان و تا ۳۰ ساعت شنیدن با کیس.",
                CreatedAt = DateTime.UtcNow.AddDays(-35)
            },
            new()
            {
                Name = "اسپیکر بلوتوثی JBL Charge 5", Slug = "jbl-charge-5", CategoryId = bySlug["audio"],
                Price = 7_800_000, Stock = 20,
                ShortDescription = "ضدآب IP67 با ۲۰ ساعت پخش و پاوربانک اضطراری",
                Description = "اسپیکر Charge 5 با درایورهای جدید و دو رادیاتور پسیو، صدای قدرتمند و بیس عمیق تولید می‌کند. مقاوم در برابر آب و گرد و غبار با استاندارد IP67 و قابلیت شارژ گوشی از طریق پورت USB.",
                CreatedAt = DateTime.UtcNow.AddDays(-30)
            },
            new()
            {
                Name = "ساعت هوشمند اپل واچ سری ۹", Slug = "apple-watch-9", CategoryId = bySlug["wearables"],
                Price = 24_500_000, DiscountPrice = 22_900_000, Stock = 6, IsFeatured = true,
                ShortDescription = "نمایشگر همیشه روشن و تراشه S9 با ژست دو انگشت",
                Description = "اپل واچ سری ۹ با تراشه S9 SiP، نمایشگر رتینا همیشه روشن با روشنایی ۲۰۰۰ نیت و قابلیت جدید ضربه‌ی دو انگشت برای پاسخ به تماس و کنترل موسیقی. پایش ضربان قلب، اکسیژن خون و ECG.",
                CreatedAt = DateTime.UtcNow.AddDays(-28)
            },
            new()
            {
                Name = "ساعت هوشمند سامسونگ Galaxy Watch 6", Slug = "galaxy-watch-6", CategoryId = bySlug["wearables"],
                Price = 11_200_000, Stock = 14,
                ShortDescription = "صفحه‌ی گرد سوپر AMOLED و تحلیل خواب پیشرفته",
                Description = "گلکسی واچ ۶ با بدنه‌ی باریک‌تر، نمایشگر بزرگ‌تر و قاب چرخان لمسی. پایش جامع خواب، ترکیب بدنی و ۹۰ ورزش مختلف با باتری تمام‌روز.",
                CreatedAt = DateTime.UtcNow.AddDays(-26)
            },
            new()
            {
                Name = "مچ‌بند شیائومی Smart Band 8", Slug = "mi-smart-band-8", CategoryId = bySlug["wearables"],
                Price = 2_150_000, DiscountPrice = 1_890_000, Stock = 40,
                ShortDescription = "۱۶ روز باتری و نمایشگر AMOLED ۱.۶۲ اینچی",
                Description = "مچ‌بند اسمارت بند ۸ با نمایشگر ۱.۶۲ اینچی AMOLED، بیش از ۱۵۰ حالت ورزشی و تا ۱۶ روز باتری. با بندهای متنوع مغناطیسی قابل شخصی‌سازی است.",
                CreatedAt = DateTime.UtcNow.AddDays(-24)
            },
            new()
            {
                Name = "پاوربانک انکر ۲۰۰۰۰ میلی‌آمپر", Slug = "anker-powerbank-20000", CategoryId = bySlug["mobile-accessories"],
                Price = 3_450_000, Stock = 25,
                ShortDescription = "شارژ سریع ۶۵ وات با نمایشگر دیجیتال",
                Description = "پاوربانک انکر با ظرفیت ۲۰۰۰۰ میلی‌آمپر ساعت و توان خروجی ۶۵ وات، مناسب لپ‌تاپ و موبایل. سه پورت خروجی و نمایشگر دیجیتال درصد شارژ.",
                CreatedAt = DateTime.UtcNow.AddDays(-22)
            },
            new()
            {
                Name = "شارژر دیواری ۶۵ وات GaN", Slug = "gan-charger-65w", CategoryId = bySlug["mobile-accessories"],
                Price = 2_650_000, DiscountPrice = 2_290_000, Stock = 30,
                ShortDescription = "سه پورت با فناوری GaN و ابعاد جمع‌وجور",
                Description = "شارژر ۶۵ واتی با فناوری نیترید گالیم، بسیار کوچک‌تر از شارژرهای معمولی. دو پورت USB-C و یک پورت USB-A با پشتیبانی از PD و QC.",
                CreatedAt = DateTime.UtcNow.AddDays(-20)
            },
            new()
            {
                Name = "کابل تایپ‌سی بافته‌شده ۲ متری", Slug = "usb-c-cable-2m", CategoryId = bySlug["mobile-accessories"],
                Price = 590_000, Stock = 60,
                ShortDescription = "نایلون بافته با تحمل ۲۵۰۰۰ بار خم شدن",
                Description = "کابل USB-C به USB-C با روکش نایلونی بافته‌شده، پشتیبانی از شارژ ۱۰۰ وات و انتقال داده تا ۴۸۰ مگابیت بر ثانیه.",
                CreatedAt = DateTime.UtcNow.AddDays(-18)
            },
            new()
            {
                Name = "کوله لپ‌تاپ ۱۵.۶ اینچی ضدآب", Slug = "laptop-backpack-156", CategoryId = bySlug["bags"],
                Price = 3_900_000, Stock = 10, IsFeatured = true,
                ShortDescription = "محفظه‌ی اختصاصی لپ‌تاپ و پورت شارژ USB",
                Description = "کوله‌ی اداری-دانشجویی با پارچه‌ی ضدآب، جیب اختصاصی لپ‌تاپ تا ۱۵.۶ اینچ، پورت شارژ خارجی و بندهای ارگونومیک برای استفاده‌ی طولانی.",
                CreatedAt = DateTime.UtcNow.AddDays(-16)
            },
            new()
            {
                Name = "کیف دستی چرم طبیعی", Slug = "leather-handbag", CategoryId = bySlug["bags"],
                Price = 5_600_000, DiscountPrice = 4_900_000, Stock = 7,
                ShortDescription = "چرم طبیعی دست‌دوز با آستر پارچه‌ای",
                Description = "کیف دستی زنانه از چرم طبیعی گاوی با دوخت دست، جیب داخلی زیپ‌دار و بند قابل تنظیم. مناسب استفاده‌ی روزمره و مجلسی.",
                CreatedAt = DateTime.UtcNow.AddDays(-14)
            },
            new()
            {
                Name = "لامپ هوشمند شیائومی", Slug = "mi-smart-lamp", CategoryId = bySlug["smart-home"],
                Price = 1_450_000, Stock = 18,
                ShortDescription = "۱۶ میلیون رنگ با کنترل اپلیکیشن و دستیار صوتی",
                Description = "لامپ هوشمند با پشتیبانی از ۱۶ میلیون رنگ، تنظیم دما و شدت نور از طریق اپلیکیشن Mi Home و دستیارهای صوتی. سازگار با سوکت E27.",
                CreatedAt = DateTime.UtcNow.AddDays(-12)
            },
            new()
            {
                Name = "پریز هوشمند TP-Link P110", Slug = "tplink-smart-plug", CategoryId = bySlug["smart-home"],
                Price = 890_000, Stock = 0,
                ShortDescription = "کنترل از راه دور با پایش مصرف برق",
                Description = "پریز هوشمند با پایش لحظه‌ای مصرف انرژی، زمان‌بندی روشن و خاموش شدن و کنترل از راه دور با اپلیکیشن Kasa.",
                CreatedAt = DateTime.UtcNow.AddDays(-10)
            },
            new()
            {
                Name = "دسته بازی دوال‌سنس پلی‌استیشن ۵", Slug = "dualsense-ps5", CategoryId = bySlug["gaming"],
                Price = 8_900_000, DiscountPrice = 8_200_000, Stock = 5, IsFeatured = true,
                ShortDescription = "تریگرهای تطبیقی و بازخورد لمسی پیشرفته",
                Description = "دسته‌ی دوال‌سنس با تریگرهای تطبیقی، بازخورد لمسی دقیق، میکروفن داخلی و بلندگوی یکپارچه. تجربه‌ی بازی نسل جدید روی پلی‌استیشن ۵ و رایانه.",
                CreatedAt = DateTime.UtcNow.AddDays(-8)
            },
            new()
            {
                Name = "هدست گیمینگ HyperX Cloud III", Slug = "hyperx-cloud-3", CategoryId = bySlug["gaming"],
                Price = 6_400_000, Stock = 9,
                ShortDescription = "درایور ۵۳ میلی‌متری و میکروفن جداشدنی",
                Description = "هدست گیمینگ با درایورهای ۵۳ میلی‌متری زاویه‌دار، بالشتک‌های مموری‌فوم و میکروفن جداشدنی با حذف نویز. سازگار با PC، PS5 و Xbox.",
                CreatedAt = DateTime.UtcNow.AddDays(-6)
            }
        };

        await _db.Products.AddRangeAsync(products);
        await _db.SaveChangesAsync();

        await SeedSampleOrdersAsync(customer, products);

        _logger.LogInformation("داده‌های اولیه با موفقیت ایجاد شد.");
    }

    private async Task SeedSampleOrdersAsync(User customer, List<Product> products)
    {
        var sampleOrders = new List<(OrderStatus Status, int DaysAgo, int[] ProductIndexes)>
        {
            (OrderStatus.Delivered, 5, new[] { 0, 6 }),
            (OrderStatus.Shipped, 3, new[] { 3 }),
            (OrderStatus.Paid, 2, new[] { 5, 8, 7 }),
            (OrderStatus.Pending, 1, new[] { 13 }),
            (OrderStatus.Delivered, 6, new[] { 9 })
        };

        var index = 1000;

        foreach (var (status, daysAgo, indexes) in sampleOrders)
        {
            var created = DateTime.UtcNow.AddDays(-daysAgo).AddHours(-index % 7);
            var order = new Order
            {
                OrderNumber = $"AR-{created:yyyyMMdd}-{index++}",
                UserId = customer.Id,
                Status = status,
                ShippingFullName = customer.FullName,
                ShippingPhone = customer.PhoneNumber ?? "09121111111",
                ShippingCity = "تهران",
                ShippingAddress = "خیابان ولیعصر، بالاتر از پارک ساعی، پلاک ۱۲، واحد ۴",
                ShippingPostalCode = "1968" + (index % 900 + 100),
                CreatedAt = created
            };

            foreach (var productIndex in indexes)
            {
                var product = products[productIndex];
                var unitPrice = product.DiscountPrice ?? product.Price;
                order.Items.Add(new OrderItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    ProductSlug = product.Slug,
                    ImageUrl = product.ImageUrl,
                    UnitPrice = unitPrice,
                    Quantity = 1
                });
            }

            order.TotalAmount = order.Items.Sum(i => i.UnitPrice * i.Quantity);
            order.DiscountAmount = order.Items.Sum(i => (products.First(p => p.Id == i.ProductId).Price - i.UnitPrice) * i.Quantity);

            await _db.Orders.AddAsync(order);
        }

        await _db.SaveChangesAsync();
    }
}
