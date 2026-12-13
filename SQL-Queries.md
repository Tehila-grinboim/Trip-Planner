# צפייה ב-SQL שנוצר (דרישת EF מספר 7)

הפעלנו לוג ב-Program.cs:
```csharp
options.UseSqlServer(...).LogTo(Console.WriteLine, LogLevel.Information)
```
כל שאילתה ש-EF שולח למסד מודפסת לחלון הקונסול.

---

## שאילתה 1: GET /users/inactive (משתמשות בלי הזמנות)

LINQ:
```csharp
context.Users
    .AsNoTracking()
        .Where(u => !u.Bookings.Any(b => b.Status == BookingStatus.Active))
    .Select(u => new UserDto { Id = u.Id, Name = u.Name, FullName = u.FullName, Role = u.Role.ToString() })
    .ToListAsync();
```

SQL שנוצר:
```sql
 SELECT [u].[Id], [u].[Name], [u].[FullName], CAST([u].[Role] AS nvarchar(max)) AS [Role]
      FROM [Users] AS [u]
      WHERE NOT EXISTS (
          SELECT 1
          FROM [Bookings] AS [b]
          WHERE [u].[Id] = [b].[UserId] AND [b].[Status] = N'Active')

```

מה ראינו:

מה ראינו:
- `!Any(b => b.Status == Active)` תורגם ל-`NOT EXISTS` עם תנאי `AND [b].[Status] = N'Active'` – הבדיקה כולה נעשית במסד, ההזמנות לא נטענות לזיכרון.
- התנאי שבתוך `Any` נכנס ל-WHERE של תת-השאילתה: מחפשים רק הזמנה **פעילה**. משתמשת בלי הזמנות, או שכל ההזמנות שלה בוטלו, לא תמצא כזו, ולכן תופיע בדוח.
- `SELECT 1` – ל-EXISTS לא משנה מה נשלף, רק האם קיימת שורה. יעיל.
- נשלפו רק 4 עמודות בזכות ה-Select ל-DTO. PasswordHash לא יצא מהמסד.
- `ToString()` על ה-enum תורגם ל-`CAST` בתוך המסד.


## שאילתה 2: GET /bookings?userId= (ההזמנות של משתמשת)

LINQ:
```csharp
context.Bookings
    .AsNoTracking()
    .Where(b => b.UserId == userId && b.Status == BookingStatus.Active)
    .OrderBy(b => b.Trip!.Date)
    .Select(b => new BookingDto { ..., TripName = b.Trip!.Name, Destination = b.Trip.Destination, ... })
    .ToListAsync();
```

SQL שנוצר:
```sql
SELECT [b].[Id], [b].[People], [b].[CreatedAt], CAST([b].[Status] AS nvarchar(max)) AS [Status],
       [b].[TripId], [t].[Name] AS [TripName], [t].[Destination], [t].[Date] AS [TripDate],
       [t].[Price], [t].[ImageUrl]
FROM [Bookings] AS [b]
INNER JOIN [Trips] AS [t] ON [b].[TripId] = [t].[Id]
WHERE [b].[UserId] = @userId AND [b].[Status] = N'Active'
ORDER BY [t].[Date]
```

מה ראינו:
- לא כתבנו Include, אבל EF עשה `INNER JOIN` לבד, כי ב-Select השתמשנו בשדות של הטיול.
- נשלפו רק 5 עמודות מהטיול – רק מה שה-DTO צריך.
- `AS [TripName]` – ה-DTO השטוח נבנה כבר במסד.
- `N'Active'` – ה-enum נשמר כמחרוזת (בזכות `HasConversion<string>()`).
- `@userId` – פרמטר ולא ערך בתוך הטקסט, הגנה מפני SQL Injection.
- המיון (`ORDER BY`) נעשה במסד.

---

## שאילתה 3: DELETE /bookings/{id} (ביטול הזמנה)

LINQ:
```csharp
context.Bookings
    .Include(b => b.Trip)
    .FirstOrDefaultAsync(b => b.Id == id);
```

SQL שנוצר:
```sql
SELECT TOP(1) [b].[Id], [b].[CreatedAt], [b].[People], [b].[Status], [b].[TripId], [b].[UserId],
       [t].[Id], [t].[Date], [t].[Description], [t].[Destination], [t].[ImageUrl],
       [t].[MaxPeople], [t].[Name], [t].[Price]
FROM [Bookings] AS [b]
INNER JOIN [Trips] AS [t] ON [b].[TripId] = [t].[Id]
WHERE [b].[Id] = @id
```

מה ראינו:
- `FirstOrDefaultAsync` תורגם ל-`TOP(1)` – מביא רק שורה אחת.
- `Include` תורגם ל-`INNER JOIN`.
- נשלפו **כל** העמודות של שתי הטבלאות, כי Include טוען ישויות מלאות.
- כאן Include מתאים כי משנים את ההזמנה ושומרים – צריך את הישות עצמה ש-context עוקב אחריה.

---

## השוואה: Select מול Include

| | Select ל-DTO (שאילתה 2) | Include (שאילתה 3) |
|---|---|---|
| JOIN | נוצר אוטומטית | נוצר בגלל Include |
| עמודות | רק מה שביקשנו | כל העמודות |
| מעקב של context | לא (AsNoTracking) | כן |
| מתאים ל | קריאה והצגה | שינוי ושמירה |