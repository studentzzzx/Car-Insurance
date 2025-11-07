CarInsurance MVC - Entity Framework Assignment Part 4

INCLUDED FILES:
- Controllers/InsureeController.cs
- Views/Insuree/Create.cshtml
- Views/Insuree/Admin.cshtml

INSTRUCTIONS:
1. Copy these files into your ASP.NET MVC project.
2. Ensure your namespace is 'CarInsurance.Controllers'.
3. Build and run the project.
4. Use '/Insuree/Admin' to view all quotes.
5. Upload your project to GitHub and email .mdf/.ldf to your instructor.

Quote Calculation Logic Summary:
- Base: $50/month
- Age: <=18 +$100, 19-25 +$50, >=26 +$25
- Car Year: <2000 +$25, >2015 +$25
- Porsche +$25, Porsche 911 Carrera +$25 extra
- Speeding ticket +$10 each
- DUI +25%
- Full Coverage +50%
