using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TripPlannerApi.Migrations
{
    /// <inheritdoc />
    public partial class RealisticTripDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "Name", "Price" },
                values: new object[] { "5 ימים בפריז, כולל טיסות, מלון וארוחות בוקר. מגדל אייפל, שיט על נהר הסיין ויום בגנים, בקצב רגוע ובמסלולים נגישים.", "פריז למשפחות", 3890m });

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "Name", "Price" },
                values: new object[] { "5 ימים בלונדון, כולל טיסות ומלון במרכז העיר. ביג בן, גשר המצודה והשווקים, במסלולים ארוכים ברגל שמתאימים למי שאוהב ללכת הרבה.", "לונדון ברגל", 4290m });

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Description", "Name", "Price" },
                values: new object[] { "4 ימים בבודפסט, כולל טיסות ומלון. בניין הפרלמנט, שיט ערב על הדנובה ויום בפארק העירוני, מתאים גם לילדים.", "בודפסט על הדנובה", 2490m });

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Description", "Name", "Price" },
                values: new object[] { "3 ימים בווינה, כולל טיסה ומלון. ארמון שנברון והגנים שלו, העיר העתיקה ובתי הקפה, בקבוצה קטנה.", "וינה בשלושה ימים", 1500m });

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Description", "Name", "Price" },
                values: new object[] { "5 ימים ברומא, כולל טיסות, מלון ומדריך. הקולוסיאום, הפורום הרומי ומזרקת טרווי, עם ערב חופשי בטרסטוורה.", "רומא העתיקה", 3290m });

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Description", "Name", "Price" },
                values: new object[] { "7 ימים בגאורגיה, כולל טיסות, מלונות והסעות. העיר העתיקה של טביליסי, מבצר נריקלה ויומיים בהרי הקווקז.", "טביליסי והקווקז", 3690m });

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Description", "Name", "Price" },
                values: new object[] { "8 ימים בניו יורק, כולל טיסות ומלון במנהטן. אמפייר סטייט, סנטרל פארק, פסל החירות וגשר ברוקלין.", "ניו יורק הגדולה", 9900m });

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Description", "Name", "Price" },
                values: new object[] { "14 ימים בצפון הודו, כולל טיסות, מלונות ומדריך. דלהי, הטאג' מהאל באגרה והארמונות של ג'איפור.", "הודו הקלאסית", 11900m });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "Name", "Price" },
                values: new object[] { "תיאור טיול 1", "טיול 1", 150m });

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "Name", "Price" },
                values: new object[] { "תיאור טיול 2", "טיול 2", 220m });

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Description", "Name", "Price" },
                values: new object[] { "תיאור טיול 3", "טיול 3", 90m });

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Description", "Name", "Price" },
                values: new object[] { "תיאור טיול 4", "טיול 4", 300m });

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Description", "Name", "Price" },
                values: new object[] { "תיאור טיול 5", "טיול 5", 120m });

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Description", "Name", "Price" },
                values: new object[] { "תיאור טיול 6", "טיול 6", 250m });

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Description", "Name", "Price" },
                values: new object[] { "תיאור טיול 7", "טיול 7", 80m });

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Description", "Name", "Price" },
                values: new object[] { "טיול שכבר עבר", "טיול 8", 180m });
        }
    }
}
