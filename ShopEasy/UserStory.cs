using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Options;
using Microsoft.Identity.Client;
using ShopEasy.Data;
using ShopEasy.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Eventing.Reader;
using System.Net.NetworkInformation;
using System.Text;
using System.Transactions;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ShopEasy
{
    public class UserStory
    {
        // US-010 — Register a new customer
        public void RegisterCustomer(AppDbContext context)
        {
            using var transaction = context.Database.BeginTransaction();
            try
            {
                var newCustomer = new Customer
                {
                    FullName = "Mona Mohamed",
                    Email = "mona.mohamed1@example.com",
                    PhoneNumber = "01123493954"
                };
                var newProfile = new CustomerProfile
                {
                    Customer = newCustomer,
                    Address = "55 Maadi Corniche",
                    City = "Cairo",
                    PostalCode = "13257",
                    NationalId = "31971035482469"
                };
                context.Customers.Add(newCustomer);
                context.CustomerProfiles.Add(newProfile);
                context.SaveChanges();
                transaction.Commit();
            }
            catch (Exception ex)
            {
                transaction.Rollback();
            }
        }

        //US-011 — View customer profile
        public void ViewProfile(AppDbContext context)
        {
            var CustomerDetails = context.Customers.Include(c => c.Profile).Include(c => c.Orders).SingleOrDefault(c => c.CustomerId == 10);
            if (CustomerDetails != null)
            {
                Console.WriteLine($"CustomerName: {CustomerDetails.FullName}, CustomerId: {CustomerDetails.CustomerId} , Phone: {CustomerDetails.PhoneNumber}" +
                    $" Address: {CustomerDetails.Profile.Address}");
                Console.WriteLine("CustomerOrders:");
                foreach (var order in CustomerDetails.Orders)
                {
                    Console.WriteLine($"OrderId: {order.OrderId} , PlacedAt: {order.PlacedAt} , ShippedAt: {order.ShippedAt}");
                }
            }
            else { Console.WriteLine($"Customer with Id {CustomerDetails.CustomerId} Has no Profile!"); }
        }

        // US-012 — Update customer address
        public void UpdateAddress(AppDbContext context)
        {
            var CustomerInfo = context.Customers.SingleOrDefault(c => c.CustomerId == 128);

            if (CustomerInfo != null)
            {
                context.Entry(CustomerInfo).Reference(c => c.Profile).Load();
                CustomerInfo.Profile.Address = "70 Ramsis St";
            }
            else
            {
                CustomerInfo.Profile = new CustomerProfile
                {

                    Address = "70 Ramsis St",
                    City = " ",
                    PostalCode = " ",
                    NationalId = " "
                };
            }
            context.SaveChanges();
        }

        // US-020 — Browse all active products
        public void ActiveProducts(AppDbContext context)
        {
            var products = context.Products.Include(p => p.Category).AsNoTracking()
                                  .Select(p => new
                                  {
                                      p.Name,
                                      p.Price,
                                      CategoryName = p.Category.Name
                                  }).OrderBy(p => p.Price);
            foreach (var product in products)
            {
                Console.WriteLine($"ProductName: {product.Name} , ProductPrice: {product.Price} , CategoryName: {product.CategoryName}");
            }
        }

        //US-021 — Search products by name or category
        public void SearchProducts(AppDbContext context, string ProductName, string CategoryName)
        {
            var products = context.Products.Include(p => p.Category).AsNoTracking();
            if (!(ProductName == null))
            {
                products = products.Where(p => p.Name.Contains(ProductName));
            }
            else if (!(CategoryName == null))
            {
                products = products.Where(p => p.Category.Name.Contains(CategoryName));
            }
            else { products = products.Where(p => p.Name.Contains(ProductName)); }
            if (products.Any())
            {
                foreach (var product in products)
                {
                    Console.WriteLine($"ProductId: {product.ProductId} , ProductName: {product.Name} , CategoryName: {product.Category.Name} , Price: {product.Price}");
                }
            }
            else { Console.WriteLine("Product Not Found!"); }
        }

        //View product details with tags and reviews
        public void ProductDetails(AppDbContext context)
        {
            var details = context.Products.Include(p => p.productTags).Include(p => p.Tags).Include(p => p.Reviews)
                                           .Select(p => new
                                           {
                                               p.Name,
                                               AverageRating = p.Reviews.Any() ? p.Reviews.Average(r => r.Rating) : 0,
                                               TOtalReviewCount = p.Reviews.Count()
                                           });
            foreach (var product in details)
            {
                Console.WriteLine($"ProductName: {product.Name} , AverageRating: {product.AverageRating} , TOtalReviewCount: {product.TOtalReviewCount}");
            }
        }

        //US-023 — Get top 5 highest-rated products
        public void Top5highestrated(AppDbContext context)
        {
            var Top5Rating = context.Products.Include(p => p.Reviews)
                                      .GroupBy(p => p.ProductId)
                                      .Select(p => new
                                      {
                                          ProductName = p.FirstOrDefault().Name,
                                          AverageRating = p.FirstOrDefault().Reviews.Any() ? p.FirstOrDefault().Reviews.Average(r => r.Rating) : 0
                                      }).OrderByDescending(p => p.AverageRating).Take(5);
            foreach (var product in Top5Rating)
            {
                Console.WriteLine($"ProductName: {product.ProductName} , AverageRating: {product.AverageRating}");
            }
        }

        // US-024 — Deactivate all out-of-stock products
        public void DeactivateProducts(AppDbContext context)
        {
            var products = context.Products.Where(p => p.StockQuantity == 0)
                                   .ExecuteUpdate(p => p.SetProperty(p => p.IsActive, false));
            var count = context.Products.Where(p => p.StockQuantity == 0 && p.IsActive == false)
                   .Count();
            Console.WriteLine(count);
        }

        //US-030 — Place a new order
        public void neworder(AppDbContext context, int Id, List<OrderItem> items)
        {
            using var transaction = context.Database.BeginTransaction();
            try
            {
                var order = new Order { CustomerId = Id, TotalAmount = 0, PlacedAt = DateTime.Now };
                context.Orders.Add(order);

                foreach (var item in items)
                {
                    var product = context.Products.Find(item.ProductId);
                    if (item.Quantity < product.StockQuantity)
                    {
                        product.StockQuantity -= item.Quantity;
                    }
                    else
                    {
                        throw new Exception("Quantity isn't Enough!");
                    }
                    var orderitem = new OrderItem { OrderId = order.OrderId, ProductId = item.ProductId, Quantity = item.Quantity, UnitPrice = item.UnitPrice };
                    order.TotalAmount += product.Price * item.Quantity;
                    context.OrderItems.Add(orderitem);
                }

                var payment = new Payment { OrderId = order.OrderId, Status = "Pending", Amount = order.TotalAmount };
                context.Payments.Add(payment);
                context.SaveChanges();
                transaction.Commit();
            }
            catch (Exception ex)
            {
                transaction.Rollback();
            }
        }

        //US-031 — View order history
        public void OrderHistory(AppDbContext context, int id)
        {
            var orders = context.Orders.Include(o => o.Payment).Where(o => o.CustomerId == id)
                                       .OrderByDescending(o => o.PlacedAt).FirstOrDefault();
            Console.WriteLine($"RecentOrder: {orders.OrderId} , {orders.PlacedAt} , {orders.TotalAmount} , {orders.Payment.Status}");
        }

        //US-032 — Cancel a pending order
        public void CancelPendingOrder(AppDbContext context, int orderid)
        {
            using var transaction = context.Database.BeginTransaction();
            try
            {
                var order = context.Orders.Include(o => o.Items).Include(o => o.Payment).SingleOrDefault(o => o.OrderId == orderid);
                if (order.Status == "Pending" && order != null)
                {
                    order.Status = "Cancelled";
                    order.Payment.Status = "Refunded";
                    context.Orders.Update(order);


                    foreach (var item in order.Items)
                    {
                        var product = context.Products.Find(item.ProductId);
                        product.StockQuantity += item.Quantity;

                    }
                }

                context.SaveChanges();
                transaction.Commit();
            }
            catch (Exception ex)
            {
                transaction.Rollback();
            }
        }

        // US-033 — Monthly revenue report
        public void TotalRevenue(AppDbContext context)
        {
            var OrderGroups = context.Orders.Where(o => o.Status == "Delivered").GroupBy(o => o.PlacedAt.Month).
                                    Select(o => new
                                    {
                                        o.Key,
                                        TotalRevenue = o.Sum(o => o.TotalAmount)
                                    }).OrderBy(o => o.Key);
            foreach (var OrderGroup in OrderGroups)
            {
                Console.WriteLine($"Month: {OrderGroup.Key} , TotalRevenue: {OrderGroup.TotalRevenue}");
            }
        }

        //->US-034 — View pending orders using raw SQL
        public void PendingOrders(AppDbContext context)
        {
            var orders = context.Orders.FromSqlRaw("Select * from shop.Orders Where Status = 'Pending'").ToList();

            var SPUsing = context.Orders.FromSqlRaw("Exec shop.GetPendingOrders").ToList(); // Faster 

            foreach (var item in orders)
            {
                Console.WriteLine($"Using FromSqlRaw -> OrderId: {item.OrderId} , Status: {item.Status}\n");
            }

            foreach (var item in SPUsing)
            {
                Console.WriteLine($"\nUsing stored procedure -> OrderId: {item.OrderId} , Status: {item.Status}");
            }
        }

        // US-040 — Apply a discount code at checkout
        public void DiscountCode(AppDbContext context, string code, int orderId)
        {
            var discount = context.Discounts.SingleOrDefault(d => d.Code == code);
            if (discount != null && (discount.IsActive || discount.ExpiresAt > DateTime.UtcNow))
            {
                if (discount.CurrentUses < discount.MaxUses)
                {
                    var order = context.Orders.Find(orderId);
                    order.TotalAmount = order.TotalAmount - (order.TotalAmount * (discount.Percentage / 100));
                    discount.CurrentUses++;
                }
            }
        }

        // US-041 — Bulk delete expired discounts
        public async Task DeleteExpired(AppDbContext context)
        {
            var deletedCodes = await context.Discounts.AsNoTracking().Where(d => d.ExpiresAt < DateTime.UtcNow || !d.IsActive)
                                     .ExecuteDeleteAsync();
            Console.WriteLine($"count of deleted rows: {deletedCodes}");
        }

        //US-051 — Load customer data using split queries
        public void SplitQueries(AppDbContext context , int customerId)
        {
            var CustomerData = context.Customers.Include(c => c.Orders).ThenInclude(o => o.Items).Include(c => c.Reviews)
                                      .AsSplitQuery().Where(c => c.CustomerId == customerId);
            foreach (var data in CustomerData)
            {
                Console.WriteLine($"CustomerId: {data.CustomerId} , CustomerName: {data.FullName}");
                foreach (var order in data.Orders)
                {
                    Console.WriteLine($"OrderId: {order.OrderId} , OrderStatus: {order.Status}");
                    foreach(var item in order.Items)
                    {
                        Console.WriteLine($"ItemId: {item.OrderItemId} , Quantity: {item.Quantity}");
                    }
                }
                foreach(var review in data.Reviews)
                {
                    Console.WriteLine($"ReviewId: {review.ReviewId} , Comment: {review.Comment}");
                }
            }
        }

        // US-052 — Find customers with no orders
        public void CustomerWithNoOrders(AppDbContext context)
        {
            //  Where + !Any()
            var customers = context.Customers.Where(c => !c.Orders.Any())
                                  .Select(c => new
                                  {
                                      c.FullName, c.Email
                                  });

            // Left join using GroupJoin() 
            var customers_ = context.Customers.GroupJoin(context.Orders, customers => customers.CustomerId, orders => orders.CustomerId,
                (customers, orders) => new { Customers = customers, Orders = orders })
                .SelectMany(c => c.Orders.DefaultIfEmpty() , (c,o) => new {c.Customers , Orders = o})
                .Where(o => o.Orders == null)
                .Select(c => new { c.Customers.FullName, c.Customers.Email });

            foreach (var customer in customers_)
            {
                Console.WriteLine($"CustomerName: {customer.FullName} , Email: {customer.Email}");
            }
        }

        //US-053 — Products ranked by total quantity sold
        public void ProductsWithQuantity(AppDbContext context)
        {
            var products = context.Products.Join(context.OrderItems, p => p.ProductId, o => o.ProductId, (product, orderitem) => new
            {
                Products = product, OrderItems = orderitem})
              .GroupBy(g => g.Products.ProductId)
              .Select(g => new
            {
                ProductName = g.FirstOrDefault().Products.Name,
                TotalSold = g.Sum(o => o.OrderItems.Quantity)
            }).OrderByDescending(o => o.TotalSold);
                           
            foreach(var product in products)
            {
                Console.WriteLine($"ProductName: {product.ProductName} , TotalSold: {product.TotalSold}");
            }
        }
    }
}

