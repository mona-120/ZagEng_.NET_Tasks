using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ShopEasy.Data;
using ShopEasy.Models;


namespace ShopEasy
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var builder = new ConfigurationBuilder()
               .SetBasePath(Directory.GetCurrentDirectory())
               .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            IConfiguration configuration = builder.Build();
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            optionsBuilder.UseLazyLoadingProxies().UseSqlServer(connectionString);
            using (var context = new AppDbContext(optionsBuilder.Options))
            {
                context.Database.Migrate();
                SeedingData.Seed(context);
            }


            var options = optionsBuilder.Options;

            using (var context = new AppDbContext(options))
            {
                var userstory = new UserStory();
                //userstory.RegisterCustomer(context);

                // userstory.ViewProfile(context);

                // userstory.UpdateAddress(context);

                //userstory.ActiveProducts(context);

                //userstory.SearchProducts(context,null, "Mobile Phones");
                //userstory.SearchProducts(context,"iPhone 15 Pro", null);

                //userstory.ProductDetails(context);

                // userstory.Top5highestrated(context);

                //userstory.DeactivateProducts(context);

                /*var orderitems = new List<OrderItem> { new OrderItem { ProductId = 5, Quantity = 2 } };
                userstory.neworder(context, 24, orderitems);*/

                //userstory.OrderHistory(context,24);

                //userstory.CancelPendingOrder(context,15);

                // userstory.TotalRevenue(context);

                //userstory.PendingOrders(context);

                // userstory.DiscountCode(context, "SAVE10",1);

                //await userstory.DeleteExpired(context);

                //userstory.SplitQueries(context,20);

                //userstory.CustomerWithNoOrders(context);

                //userstory.ProductsWithQuantity(context);

                
            }
        }
          
    }
}
