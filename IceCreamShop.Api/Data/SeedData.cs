using System;
using System.Linq;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using IceCreamShop.Api.Models;

namespace IceCreamShop.Api.Data
{
    public static class SeedData
    {
        public static void EnsurePopulated(IApplicationBuilder app)
        {
            using (var scope = app.ApplicationServices.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                context.Database.EnsureCreated();

                if (!context.Categories.Any())
                {
                    context.Categories.AddRange(
                        new Category { Name = "Пломбир", Description = "Классический сливочный пломбир с высокой жирностью" },
                        new Category { Name = "Эскимо", Description = "Мороженое на палочке в шоколадной или фруктовой глазури" },
                        new Category { Name = "Вафельный рожок", Description = "Хрустящий сахарный рожок с начинкой и топпингом" },
                        new Category { Name = "Сорбет", Description = "Освежающий фруктово-ягодный десерт без молока" },
                        new Category { Name = "Семейное (ванночка)", Description = "Крупная упаковка для всей семьи" }
                    );
                    context.SaveChanges();
                }

                if (!context.Manufacturers.Any())
                {
                    context.Manufacturers.AddRange(
                        new Manufacturer { Name = "Чистая Линия", Country = "Россия", Phone = "+7 (495) 120-34-56", Email = "sales@chl.ru" },
                        new Manufacturer { Name = "Коровка из Кореновки", Country = "Россия", Phone = "+7 (861) 424-11-22", Email = "info@korenovka.ru" },
                        new Manufacturer { Name = "Инмарко", Country = "Россия", Phone = "+7 (800) 200-15-15", Email = "support@inmarko.ru" },
                        new Manufacturer { Name = "Санта Бремор", Country = "Беларусь", Phone = "+375 (162) 29-90-00", Email = "ice@santa.by" }
                    );
                    context.SaveChanges();
                }

                if (!context.IceCreams.Any())
                {
                    var catPlombir = context.Categories.First(c => c.Name == "Пломбир").CategoryId;
                    var catEskimo = context.Categories.First(c => c.Name == "Эскимо").CategoryId;
                    var catRozhok = context.Categories.First(c => c.Name == "Вафельный рожок").CategoryId;
                    var catSorbet = context.Categories.First(c => c.Name == "Сорбет").CategoryId;
                    var catFamily = context.Categories.First(c => c.Name == "Семейное (ванночка)").CategoryId;

                    var m1 = context.Manufacturers.First(m => m.Name == "Чистая Линия").ManufacturerId;
                    var m2 = context.Manufacturers.First(m => m.Name == "Коровка из Кореновки").ManufacturerId;
                    var m3 = context.Manufacturers.First(m => m.Name == "Инмарко").ManufacturerId;
                    var m4 = context.Manufacturers.First(m => m.Name == "Санта Бремор").ManufacturerId;

                    context.IceCreams.AddRange(
                        new IceCream { Name = "Пломбир в стаканчике ГОСТ", Flavor = "Ваниль", CategoryId = catPlombir, ManufacturerId = m1, WeightGrams = 80, Price = 89.00m, StockQuantity = 45, IsActive = true },
                        new IceCream { Name = "Пломбир шоколадный", Flavor = "Шоколад", CategoryId = catPlombir, ManufacturerId = m2, WeightGrams = 100, Price = 95.00m, StockQuantity = 38, IsActive = true },
                        new IceCream { Name = "Эскимо в молочном шоколаде", Flavor = "Ваниль и шоколад", CategoryId = catEskimo, ManufacturerId = m1, WeightGrams = 80, Price = 115.00m, StockQuantity = 30, IsActive = true },
                        new IceCream { Name = "Эскимо Магнат Миндаль", Flavor = "Ваниль с миндалём", CategoryId = catEskimo, ManufacturerId = m3, WeightGrams = 75, Price = 149.00m, StockQuantity = 24, IsActive = true },
                        new IceCream { Name = "Рожок Кореновский", Flavor = "Карамель", CategoryId = catRozhok, ManufacturerId = m2, WeightGrams = 110, Price = 125.00m, StockQuantity = 32, IsActive = true },
                        new IceCream { Name = "Сорбет Манго-Маракуйя", Flavor = "Манго и маракуйя", CategoryId = catSorbet, ManufacturerId = m4, WeightGrams = 70, Price = 105.00m, StockQuantity = 20, IsActive = true },
                        new IceCream { Name = "Ванночка Пломбир Фисташка", Flavor = "Фисташка", CategoryId = catFamily, ManufacturerId = m1, WeightGrams = 450, Price = 420.00m, StockQuantity = 12, IsActive = true }
                    );
                    context.SaveChanges();
                }

                if (!context.Customers.Any())
                {
                    context.Customers.AddRange(
                        new Customer { FullName = "Иванов Алексей Сергеевич", Phone = "+7 (916) 111-22-33", Email = "ivanov@mail.ru", LoyaltyCardNumber = "ICE-1001" },
                        new Customer { FullName = "Петрова Мария Дмитриевна", Phone = "+7 (903) 444-55-66", Email = "petrova@yandex.ru", LoyaltyCardNumber = "ICE-1002" },
                        new Customer { FullName = "Смирнов Дмитрий Павлович", Phone = "+7 (925) 777-88-99", Email = "smirnov@gmail.com", LoyaltyCardNumber = "ICE-1003" }
                    );
                    context.SaveChanges();
                }

                if (!context.Purchases.Any())
                {
                    var cust1 = context.Customers.First(c => c.LoyaltyCardNumber == "ICE-1001").CustomerId;
                    var cust2 = context.Customers.First(c => c.LoyaltyCardNumber == "ICE-1002").CustomerId;

                    var ic1 = context.IceCreams.First(i => i.Name == "Пломбир в стаканчике ГОСТ");
                    var ic3 = context.IceCreams.First(i => i.Name == "Эскимо в молочном шоколаде");
                    var ic5 = context.IceCreams.First(i => i.Name == "Рожок Кореновский");
                    var ic6 = context.IceCreams.First(i => i.Name == "Сорбет Манго-Маракуйя");

                    var p1 = new Purchase
                    {
                        ReceiptNumber = "CHK-2026-0001",
                        PurchaseDate = DateTime.Now.AddDays(-2),
                        CustomerId = cust1,
                        PaymentMethod = "Банковская карта",
                        TotalAmount = 2 * ic1.Price + 1 * ic3.Price,
                        Notes = "Покупка по карте лояльности"
                    };

                    var p2 = new Purchase
                    {
                        ReceiptNumber = "CHK-2026-0002",
                        PurchaseDate = DateTime.Now.AddDays(-1),
                        CustomerId = cust2,
                        PaymentMethod = "СБП",
                        TotalAmount = 2 * ic5.Price + 1 * ic6.Price,
                        Notes = "Самовывоз"
                    };

                    var p3 = new Purchase
                    {
                        ReceiptNumber = "CHK-2026-0003",
                        PurchaseDate = DateTime.Now.AddHours(-3),
                        CustomerId = null,
                        PaymentMethod = "Наличные",
                        TotalAmount = 3 * ic1.Price,
                        Notes = "Розничный покупатель без карты"
                    };

                    context.Purchases.AddRange(p1, p2, p3);
                    context.SaveChanges();

                    context.PurchaseItems.AddRange(
                        new PurchaseItem { PurchaseId = p1.PurchaseId, IceCreamId = ic1.IceCreamId, Quantity = 2, UnitPrice = ic1.Price, LineTotal = 2 * ic1.Price },
                        new PurchaseItem { PurchaseId = p1.PurchaseId, IceCreamId = ic3.IceCreamId, Quantity = 1, UnitPrice = ic3.Price, LineTotal = 1 * ic3.Price },
                        new PurchaseItem { PurchaseId = p2.PurchaseId, IceCreamId = ic5.IceCreamId, Quantity = 2, UnitPrice = ic5.Price, LineTotal = 2 * ic5.Price },
                        new PurchaseItem { PurchaseId = p2.PurchaseId, IceCreamId = ic6.IceCreamId, Quantity = 1, UnitPrice = ic6.Price, LineTotal = 1 * ic6.Price },
                        new PurchaseItem { PurchaseId = p3.PurchaseId, IceCreamId = ic1.IceCreamId, Quantity = 3, UnitPrice = ic1.Price, LineTotal = 3 * ic1.Price }
                    );
                    context.SaveChanges();
                }
            }
        }
    }
}
