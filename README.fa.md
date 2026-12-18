# اصول SOLID در سی‌شارپ

[English](README.md) · [Tests](Tests.cs)

<div dir="rtl">

پنج تغییر کوچک در کد بک‌اند. هر مثال به یک دلیل مشخص برای سخت شدن تغییرات می‌پردازد. ابتدا نیازمندی و تست‌ها را بخوانید و سپس تمرین را انجام دهید.

هر فایل نمونه یک برنامهٔ مستقل است. برای اجرای آن به کیت توسعهٔ دات‌نت ۱۰ نیاز دارید. دستور دوم همهٔ تست‌های مخزن را اجرا می‌کند و بار اول بسته‌های تست را از NuGet می‌گیرد.

</div>

```sh
dotnet run -p:PublishAot=false --file SingleResponsibility.cs
dotnet test Examples.Tests.csproj
```

<div dir="rtl">

### راهنمای بازآرایی

| نشانه | اولین تغییر پیشنهادی |
| --- | --- |
| تغییر متن، تست قیمت را خراب می‌کند | محاسبه را از نمایش جدا کنید (SRP) |
| هر قانون تازه نیازمند تغییر حلقه است | قانون‌ها را ترکیب کنید (OCP) |
| یک پیاده‌سازی برای ورودی معتبر خطا می‌دهد | قرارداد مشترک را روی هر دو اجرا کنید (LSP) |
| مصرف‌کنندهٔ گزارش مجبور به پیاده‌سازی نوشتن است | رابط را بر اساس مصرف‌کننده جدا کنید (ISP) |
| تست قانون کسب‌وکار به صف واقعی نیاز دارد | قرارداد خروجی را در لایهٔ قانون تعریف کنید (DIP) |

</div>

## مثال‌ها

[Single responsibility (SRP)](#singleresponsibility) · [Open/closed (OCP)](#openclosed) · [Liskov substitution (LSP)](#liskovsubstitution) · [Interface segregation (ISP)](#interfacesegregation) · [Dependency inversion (DIP)](#dependencyinversion)

### SingleResponsibility

<div dir="rtl">

**اصل تک‌مسئولیتی** — تیم مالی روش گرد کردن تخفیف را عوض می‌کند و پشتیبانی متن رسید را. محاسبه در Pricing و نمایش در Receipt است. متن رسید را تغییر دهید و بررسی کنید که تست محاسبات همچنان موفق است.

</div>

[SingleResponsibility.cs](SingleResponsibility.cs) · `dotnet run -p:PublishAot=false --file SingleResponsibility.cs` → `Due: 90 cents`

### OpenClosed

<div dir="rtl">

**اصل باز و بسته** — برای افزودن قانون جدید نباید حلقهٔ تأیید را تغییر داد. با All رد شدن یک شرط کافی است. قانون ارز مجاز را اضافه کنید. فهرست خالی هم عمداً باعث رد درخواست می‌شود.

</div>

[OpenClosed.cs](OpenClosed.cs) · `dotnet run -p:PublishAot=false --file OpenClosed.cs` → `Approved: False`

### LiskovSubstitution

<div dir="rtl">

**اصل جانشینی لیسکوف** — فراخواننده برای کالای ناموجود انتظار صفر دارد. هم فهرست و هم دیکشنری باید این قرارداد را رعایت کنند. به‌جای GetValueOrDefault از اندیس‌گذار استفاده کنید و ببینید کدام تست مشترک شکست می‌خورد.

</div>

[LiskovSubstitution.cs](LiskovSubstitution.cs) · `dotnet run -p:PublishAot=false --file LiskovSubstitution.cs` → `Missing stock: 0`

### InterfaceSegregation

<div dir="rtl">

**اصل تفکیک رابط‌ها** — داشبورد فقط تعداد تیکت‌ها را می‌خواند و بخش پذیرش تیکت می‌سازد. برای هر مصرف‌کننده رابط کوچکی تعریف شده است. یک گزارش ثابت را جایگزین منبع داده کنید. کنترل مجوز کاربران همچنان باید جداگانه انجام شود.

</div>

[InterfaceSegregation.cs](InterfaceSegregation.cs) · `dotnet run -p:PublishAot=false --file InterfaceSegregation.cs` → `Open: 1`

### DependencyInversion

<div dir="rtl">

**اصل وارونگی وابستگی** — قانون تمدید تعیین می‌کند چه زمانی یادآوری بفرستیم. این قانون فقط به قرارداد ارسال وابسته است. در نقطهٔ شروع برنامه ثبت‌کنندهٔ حافظه‌ای را با یک صف جایگزین کنید. تست‌های قانون تمدید باید بدون شبکه اجرا شوند.

</div>

[DependencyInversion.cs](DependencyInversion.cs) · `dotnet run -p:PublishAot=false --file DependencyInversion.cs` → `Reminder: C42`

---

[شیءگرایی در سی‌شارپ](https://github.com/H-Amini/csharp-oop) · [الگوهای طراحی در سی‌شارپ](https://github.com/H-Amini/csharp-design-patterns)
