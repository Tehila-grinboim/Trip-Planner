# Trip Planner – שרת

שרת Web API למערכת הרשמה לטיולים. משתמשות נרשמות ומתחברות, צופות בטיולים, מזמינות מקומות ומבטלות הזמנות. אדמינית מנהלת את הטיולים והתגיות.

## טכנולוגיות
- ASP.NET Core Web API (.NET 10)
- Entity Framework Core
- SQL Server LocalDB
- Swagger

## איך מריצים
1. מורידים את הפרויקט:
   ```
   git clone https://github.com/Tehila-grinboim/Trip-Planner.git
   ```
2. פותחים ב-Visual Studio.
3. יוצרים את המסד. ב-Package Manager Console:
   ```
   Update-Database
   ```
4. מריצים (F5). ה-Swagger נפתח לבד בכתובת `https://localhost:7012/swagger`.

## משתמשות לבדיקה
| Id | שם משתמש | סיסמה | תפקיד |
|---|---|---|---|
| 1 | admin | admin123 | אדמינית |
| 2 | user1 | user123 | משתמשת רגילה |

פעולות של אדמינית מקבלות את `userId` בכתובת, למשל `POST /trips?userId=1`.

## Endpoints

### טיולים
| פעולה | כתובת | מה עושה |
|---|---|---|
| GET | `/trips` | רשימת טיולים עם סינון, מיון ועימוד |
| GET | `/trips/available` | טיולים עתידיים שיש בהם מקום |
| GET | `/trips/{id}` | טיול אחד |
| POST | `/trips?userId=` | הוספת טיול (אדמינית) |
| PUT | `/trips/{id}?userId=` | עדכון טיול (אדמינית) |
| DELETE | `/trips/{id}?userId=` | מחיקת טיול (אדמינית) |
| POST | `/trips/{id}/tags/{tagId}?userId=` | הוספת תגית לטיול (אדמינית) |
| DELETE | `/trips/{id}/tags/{tagId}?userId=` | הסרת תגית מטיול (אדמינית) |

פרמטרים של `GET /trips`:
- סינון: `destination`, `minPrice`, `maxPrice`, `fromDate`, `toDate`
- מיון: `sortBy` (`date` או `price`), `sortDir` (`asc` או `desc`)
- עימוד: `page` (ברירת מחדל 1), `pageSize` (ברירת מחדל 10, מקסימום 50)

### תגיות
| פעולה | כתובת | מה עושה |
|---|---|---|
| GET | `/tags` | כל התגיות |

### דוחות
| פעולה | כתובת | מה עושה |
|---|---|---|
| GET | `/stats/destinations` | כמות נרשמים לכל יעד |
| GET | `/stats/top-trips?n=5` | הטיולים עם הכי הרבה נרשמים |

## מגבלה מוכרת
ההתחברות בסיסית, בלי טוקן. השרת לא באמת יודע מי פונה אליו, ומי שיודעת מזהה של אדמינית יכולה להתחזות אליה. זה חור מוכר ומכוון, לפי דרישות הפרויקט.
