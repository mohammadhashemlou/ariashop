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

## تکنولوژی‌های استفاده‌شده

### فرانت‌اند

**Nuxt 4** — فریم‌ورک Vue با رندر سمت سرور (SSR). صفحه‌ی اصلی، لیست محصولات و صفحه‌ی محصول روی سرور رندر می‌شوند تا بارگذاری اولیه سریع‌تر باشد و محتوای محصولات برای موتور جستجو قابل خواندن باشد. مسیریابی فایل‌محور، لایه‌بندی و middleware هم از خود Nuxt می‌آید.

**Vue 3 (Composition API)** — همه‌ی کامپوننت‌ها با `<script setup>` و TypeScript نوشته شده‌اند.

**Pinia** — مدیریت state سبد خرید. سبد مهمان در `localStorage` نگه داشته می‌شود و سبد کاربر وارد‌شده در دیتابیس؛ بعد از ورود، سبد مهمان با سبد سرور ادغام می‌شود.

**Tailwind CSS 4** — استایل‌دهی utility-first به‌همراه توکن‌های رنگی معنایی (`surface`، `content`، `line`، `muted`، `dim`) که به‌صورت CSS variable تعریف شده‌اند. به همین دلیل حالت روشن و تاریک فقط با عوض‌شدن همان متغیرها کار می‌کند و لازم نیست کلاس‌ها دو بار نوشته شوند.

**TypeScript** — تایپ مشترک برای همه‌ی پاسخ‌های API در `frontend/app/types`، تا تغییر در قرارداد API در زمان کامپایل مشخص شود.

### بک‌اند

**ASP.NET Core 8 Web API** — کنترلرهای REST با لایه‌بندی ساده: `Models` برای موجودیت‌ها، `Dtos` برای ورودی/خروجی، `Services` برای منطق مشترک و `Controllers` برای نقاط پایانی. اعتبارسنجی ورودی‌ها با Data Annotation انجام می‌شود.

**Entity Framework Core 8** — دسترسی به داده با Code First و مهاجرت‌های نسخه‌دار (`Migrations/`). روابط، ایندکس‌های یکتا و دقت اعشار قیمت‌ها در `AppDbContext` تنظیم شده‌اند.

**SQL Server** — دیتابیس اصلی پروژه.

**JWT + BCrypt** — احراز هویت بدون session. توکن شامل شناسه و نقش کاربر است و در کوکی نگه داشته می‌شود تا هم رندر سمت سرور کار کند و هم middleware بتواند مسیرهای محافظت‌شده را بشناسد. رمزها با BCrypt هش می‌شوند و دو نقش `Admin` و `Customer` داریم.

**Swagger** — مستندسازی و تست API روی `/swagger` با پشتیبانی از توکن Bearer.

### نکات پیاده‌سازی

- قیمت و موجودی هنگام ثبت سفارش سمت سرور محاسبه و اعتبارسنجی می‌شوند؛ دستکاری سبد در مرورگر تأثیری ندارد.
- با لغو سفارش، موجودی محصولات به انبار برمی‌گردد.
- آپلود تصویر در `wwwroot/uploads` ذخیره و به‌صورت استاتیک سرو می‌شود.
- داده‌ی اولیه (دسته‌بندی، محصول و چند سفارش) هنگام اولین اجرا ساخته می‌شود.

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
