# آریاشاپ

فروشگاه اینترنتی کالای دیجیتال، با فرانت‌اند Nuxt 4 و بک‌اند ASP.NET Core 8.

## تصاویر

| صفحه‌ی اصلی | حالت تاریک |
| --- | --- |
| ![صفحه اصلی](docs/screenshots/01-home.jpg) | ![حالت تاریک](docs/screenshots/10-home-dark.jpg) |

| لیست محصولات | صفحه‌ی محصول |
| --- | --- |
| ![لیست محصولات](docs/screenshots/02-products.jpg) | ![صفحه محصول](docs/screenshots/03-product-detail.jpg) |

| سبد خرید | داشبورد مدیریت |
| --- | --- |
| ![سبد خرید](docs/screenshots/04-cart.jpg) | ![داشبورد](docs/screenshots/06-admin-dashboard.jpg) |

| مدیریت محصولات | مدیریت سفارش‌ها |
| --- | --- |
| ![مدیریت محصولات](docs/screenshots/07-admin-products.jpg) | ![سفارش‌ها](docs/screenshots/08-admin-orders.jpg) |

| داشبورد در حالت تاریک | نسخه‌ی موبایل |
| --- | --- |
| ![داشبورد تاریک](docs/screenshots/12-admin-dashboard-dark.jpg) | ![موبایل](docs/screenshots/09-mobile-home.jpg) |

## امکانات

**فروشگاه**

- صفحه‌ی اصلی، لیست محصولات با جستجو و فیلتر (دسته‌بندی، محدوده قیمت، موجودی، مرتب‌سازی) و صفحه‌ی محصول
- سبد خرید برای کاربر مهمان (مرورگر) و کاربر وارد‌شده (سرور) که بعد از ورود با هم ادغام می‌شوند
- ثبت سفارش، صفحه‌ی سفارش و تاریخچه‌ی سفارش‌ها
- حالت روشن و تاریک با ذخیره‌ی انتخاب کاربر

**پنل مدیریت**

- داشبورد: درآمد، تعداد سفارش، نمودار فروش هفته و پرفروش‌ترین کالاها
- افزودن، ویرایش و حذف محصول با آپلود تصویر
- مدیریت دسته‌بندی‌ها
- تغییر وضعیت سفارش‌ها (با لغو سفارش، موجودی به انبار برمی‌گردد)

## تکنولوژی

| | |
| --- | --- |
| فرانت‌اند | Nuxt 4، Vue 3، Pinia، Tailwind CSS 4 |
| بک‌اند | ASP.NET Core 8، EF Core 8، JWT، BCrypt، Swagger |
| دیتابیس | SQL Server |

## ساختار

```
frontend/
  app/
    assets/css/      استایل‌ها و متغیرهای رنگ (تم روشن/تاریک)
    components/      کامپوننت‌های مشترک و پنل مدیریت
    composables/     useAuth، useApi، useTheme، useFormat، useToast
    layouts/         default و admin
    middleware/      auth و admin
    pages/           صفحات فروشگاه و /admin
    stores/          سبد خرید
    types/           تایپ‌های API

backend/
  Controllers/       Auth، Products، Categories، Cart، Orders، Admin
  Data/              DbContext و داده‌ی اولیه
  Dtos/              ورودی و خروجی API
  Middleware/        مدیریت خطا
  Migrations/        مهاجرت‌های EF Core
  Models/            موجودیت‌ها
  Services/          TokenService، SlugHelper، DtoMapper
  wwwroot/uploads/   تصاویر محصولات
```

## اجرا

پیش‌نیاز: .NET SDK 8، Node.js 20+، SQL Server

**بک‌اند**

```bash
cd backend
dotnet restore
dotnet ef database update
dotnet run
```

API روی `http://localhost:5080` و مستندات Swagger روی `/swagger` بالا می‌آید. رشته‌ی اتصال در `backend/appsettings.json` قرار دارد.

**فرانت‌اند**

```bash
cd frontend
npm install
cp .env.example .env
npm run dev
```

سایت روی `http://localhost:3000` اجرا می‌شود.

## حساب مدیر

```
ایمیل: admin@ariashop.ir
رمز:   Admin@123
```

بعد از ورود، از منوی کاربر وارد «پنل مدیریت» شوید.

## API

| متد | مسیر | توضیح |
| --- | --- | --- |
| POST | `/api/auth/register` | ثبت‌نام |
| POST | `/api/auth/login` | ورود |
| GET | `/api/auth/me` | کاربر جاری |
| GET | `/api/products` | لیست محصولات (صفحه‌بندی، جستجو، فیلتر) |
| GET | `/api/products/featured` | محصولات ویژه |
| GET | `/api/products/{id-or-slug}` | جزئیات محصول |
| GET | `/api/categories` | دسته‌بندی‌ها |
| GET/POST/PUT/DELETE | `/api/cart` | سبد خرید |
| POST | `/api/cart/merge` | ادغام سبد مهمان |
| POST | `/api/orders` | ثبت سفارش |
| GET | `/api/orders` | سفارش‌های کاربر |
| GET/POST/PUT/DELETE | `/api/admin/products` | مدیریت محصولات |
| GET/POST/PUT/DELETE | `/api/admin/categories` | مدیریت دسته‌بندی‌ها |
| GET/PUT | `/api/admin/orders` | مدیریت سفارش‌ها |
| GET | `/api/admin/stats` | آمار داشبورد |
| POST | `/api/admin/upload` | آپلود تصویر |

---

توسعه داده شده توسط [m.g.hashemlou@gmail.com](mailto:m.g.hashemlou@gmail.com)
