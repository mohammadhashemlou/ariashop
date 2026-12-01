# آریاشاپ — فروشگاه اینترنتی (نمونه‌کار)

یک فروشگاه آنلاین کامل و مینیمال با **Nuxt 4 + Tailwind CSS 4** در فرانت‌اند و **ASP.NET Core 8 Web API + Entity Framework Core (SQL Server)** در بک‌اند.

هدف این پروژه، نمایش یک ساختار تمیز و واقعی از یک فروشگاه است: کاتالوگ محصولات، سبد خرید، ثبت سفارش، احراز هویت با JWT و یک پنل مدیریت کامل.

---

## پیش‌نمایش

| صفحه‌ی اصلی | لیست محصولات |
| --- | --- |
| ![صفحه اصلی](docs/screenshots/01-home.jpg) | ![لیست محصولات](docs/screenshots/02-products.jpg) |

| صفحه‌ی محصول | سبد خرید |
| --- | --- |
| ![صفحه محصول](docs/screenshots/03-product-detail.jpg) | ![سبد خرید](docs/screenshots/04-cart.jpg) |

| داشبورد مدیریت | مدیریت محصولات |
| --- | --- |
| ![داشبورد](docs/screenshots/06-admin-dashboard.jpg) | ![مدیریت محصولات](docs/screenshots/07-admin-products.jpg) |

| مدیریت سفارش‌ها | نسخه‌ی موبایل |
| --- | --- |
| ![سفارش‌ها](docs/screenshots/08-admin-orders.jpg) | ![موبایل](docs/screenshots/09-mobile-home.jpg) |

---

## پیش‌نمایش امکانات

### فروشگاه
- صفحه‌ی اصلی با هیرو، دسته‌بندی‌ها، محصولات ویژه و جدیدترین‌ها
- لیست محصولات با جستجو، فیلتر دسته‌بندی، محدوده قیمت، «فقط موجود» و مرتب‌سازی
- صفحه‌ی محصول با تصویر، مشخصات، تعداد و محصولات مشابه
- سبد خرید هوشمند: مهمان (localStorage) و کاربر وارد‌شده (سرور) با ادغام خودکار پس از ورود
- تسویه‌حساب با اعتبارسنجی فرم و ثبت سفارش
- صفحه‌ی سفارش و تاریخچه‌ی سفارش‌های کاربر

### پنل مدیریت
- داشبورد با آمار درآمد، سفارش‌ها، نمودار فروش ۷ روز گذشته و پرفروش‌ترین‌ها
- CRUD محصولات همراه با آپلود تصویر در `wwwroot/uploads`
- CRUD دسته‌بندی‌ها
- مدیریت سفارش‌ها و تغییر وضعیت (بازگشت موجودی در صورت لغو)

### فنی
- احراز هویت JWT با دو نقش `Admin` و `Customer` و هش رمز با BCrypt
- لایه‌بندی تمیز: Models / DTOs / Services / Controllers
- مستندسازی API با Swagger
- مهاجرت‌های EF Core و داده‌ی اولیه‌ی فارسی (دسته‌بندی، ۱۵ محصول و ۵ سفارش نمونه)
- رابط کاربری فارسی، راست‌به‌چپ، فونت وزیرمتن و کاملاً واکنش‌گرا

---

## تکنولوژی‌ها

| لایه | تکنولوژی |
| --- | --- |
| فرانت‌اند | Nuxt 4.7، Vue 3.5، Pinia، Tailwind CSS 4 |
| بک‌اند | ASP.NET Core 8، EF Core 8، JWT، BCrypt، Swagger |
| دیتابیس | SQL Server 2022 |

---

## ساختار پروژه

```
7_shop/
├─ frontend/                 # Nuxt 4
│  └─ app/
│     ├─ assets/css/         # تم و کامپوننت‌های Tailwind
│     ├─ components/         # کامپوننت‌های مشترک و پنل
│     ├─ composables/        # useAuth, useApi, useCart, useFormat, ...
│     ├─ layouts/            # default و admin
│     ├─ middleware/         # auth و admin
│     ├─ pages/              # فروشگاه + /admin
│     ├─ stores/             # سبد خرید (Pinia)
│     └─ types/              # تایپ‌های مشترک API
├─ backend/                  # ASP.NET Core Web API
│  ├─ Controllers/           # Auth, Products, Categories, Cart, Orders, Admin/*
│  ├─ Data/                  # AppDbContext + DbInitializer (Seed)
│  ├─ Dtos/                  # قراردادهای ورودی/خروجی
│  ├─ Middleware/            # مدیریت خطای سراسری
│  ├─ Migrations/            # مهاجرت‌های EF Core
│  ├─ Models/                # موجودیت‌ها
│  ├─ Services/              # TokenService, SlugHelper, DtoMapper
│  └─ wwwroot/uploads/       # تصاویر آپلودی محصولات
└─ global.json               # قفل نسخه‌ی .NET SDK 8
```

---

## اجرا

### پیش‌نیازها
- .NET SDK 8
- Node.js 20 یا بالاتر
- SQL Server (لوکال یا Docker)

### ۱) بک‌اند

```bash
cd backend
dotnet restore
dotnet ef database update      # ساخت دیتابیس
dotnet run
```

- API روی `http://localhost:5080` بالا می‌آید (اگر پورت دیگری می‌خواهید: `dotnet run --urls http://localhost:5080`).
- Swagger: `http://localhost:5080/swagger`
- رشته‌ی اتصال در `backend/appsettings.json` قابل تغییر است:
  `Server=localhost;Database=AriaShopDb;Trusted_Connection=True;TrustServerCertificate=True`

### ۲) فرانت‌اند

```bash
cd frontend
npm install
cp .env.example .env      # آدرس API را تنظیم کنید
npm run dev
```

سایت روی `http://localhost:3000` اجرا می‌شود.

### حساب‌های نمایشی

| نقش | ایمیل | رمز |
| --- | --- | --- |
| مدیر | `admin@ariashop.ir` | `Admin@123` |
| مشتری | `user@ariashop.ir` | `User@123` |

---

## خلاصه‌ی API

| متد | مسیر | توضیح |
| --- | --- | --- |
| POST | `/api/auth/register` | ثبت‌نام |
| POST | `/api/auth/login` | ورود و دریافت توکن |
| GET | `/api/auth/me` | اطلاعات کاربر جاری |
| GET | `/api/products` | لیست محصولات (صفحه‌بندی، جستجو، فیلتر، مرتب‌سازی) |
| GET | `/api/products/featured` | محصولات ویژه |
| GET | `/api/products/{id-or-slug}` | جزئیات محصول |
| GET | `/api/categories` | دسته‌بندی‌های فعال |
| GET/POST/PUT/DELETE | `/api/cart` | مدیریت سبد خرید کاربر |
| POST | `/api/cart/merge` | ادغام سبد مهمان پس از ورود |
| POST | `/api/orders` | ثبت سفارش از سبد |
| GET | `/api/orders` | سفارش‌های من |
| GET/POST/PUT/DELETE | `/api/admin/products` | مدیریت محصولات (نقش مدیر) |
| GET/POST/PUT/DELETE | `/api/admin/categories` | مدیریت دسته‌بندی‌ها |
| GET/PUT | `/api/admin/orders` | مدیریت سفارش‌ها و وضعیت |
| GET | `/api/admin/stats` | آمار داشبورد |
| POST | `/api/admin/upload` | آپلود تصویر محصول |

---

## تصمیم‌های فنی

- **سبد خرید دو حالته:** برای کاربر مهمان در `localStorage` و برای کاربر وارد‌شده در دیتابیس نگه‌داری می‌شود؛ پس از ورود، سبد مهمان به‌صورت خودکار با سبد سرور ادغام می‌شود.
- **توکن در کوکی:** توکن JWT در کوکی (`aria_token`) ذخیره می‌شود تا رندر سمت سرور و محافظت از مسیرها بدون پرش تصویر انجام شود.
- **قیمت‌ها در بک‌اند محاسبه می‌شوند:** هنگام ثبت سفارش، قیمت و موجودی از دیتابیس خوانده و اعتبارسنجی می‌شود؛ بنابراین دستکاری سبد در مرورگر تأثیری ندارد.
- **حذف نرم موجودی:** با لغو سفارش، موجودی محصولات به انبار برگردانده می‌شود.

## محدودیت‌ها (نسخه‌ی نمونه‌کار)

- درگاه پرداخت واقعی متصل نیست؛ سفارش با وضعیت «در انتظار پرداخت» ثبت می‌شود.
- بازیابی رمز عبور، ارسال ایمیل و پیامک وجود ندارد.
- تصاویر محصولات نمونه آپلود نشده‌اند؛ کارت‌ها با پلیس‌هولدر طراحی‌شده نمایش داده می‌شوند و از پنل مدیریت می‌توانید تصویر واقعی آپلود کنید.
