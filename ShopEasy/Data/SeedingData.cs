using System;
using ShopEasy.Data;
using ShopEasy.Models;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace ShopEasy.Data
{
    public static class SeedingData
    {
        public static void Seed(AppDbContext context)
        {
            
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            using var transaction = context.Database.BeginTransaction();
            try
            {
                if (!context.Categories.Any())
                {
                    var data = File.ReadAllText("JsonData/categories.json");
                    var categories = JsonSerializer.Deserialize<List<Category>>(data,options);
                    if (categories != null) context.Categories.AddRange(categories);
                    context.SaveChanges();
                }

                if (!context.Customers.Any())
                {
                    var data = File.ReadAllText("JsonData/customers.json");
                    var customers = JsonSerializer.Deserialize<List<Customer>>(data, options);
                    if (customers != null) context.Customers.AddRange(customers);
                    context.SaveChanges();
                }

                if (!context.Tags.Any())
                {
                    var data = File.ReadAllText("JsonData/tags.json");
                    var tags = JsonSerializer.Deserialize<List<Tag>>(data, options);
                    if (tags != null) context.Tags.AddRange(tags);
                }

                if (!context.Discounts.Any())
                {
                    var data = File.ReadAllText("JsonData/discounts.json");
                    var discounts = JsonSerializer.Deserialize<List<Discount>>(data, options);
                    if (discounts != null) context.Discounts.AddRange(discounts);
                }

                if (!context.Products.Any())
                {
                    var data = File.ReadAllText("JsonData/products.json");
                    var products = JsonSerializer.Deserialize<List<Product>>(data, options);
                    if (products != null) context.Products.AddRange(products);
                    context.SaveChanges();
                }

                if (!context.CustomerProfiles.Any())
                {
                    var data = File.ReadAllText("JsonData/customerProfiles.json");
                    var customerProfiles = JsonSerializer.Deserialize<List<CustomerProfile>>(data, options);
                    if (customerProfiles != null) context.CustomerProfiles.AddRange(customerProfiles);
                }

                if (!context.Orders.Any())
                {
                    var data = File.ReadAllText("JsonData/orders.json");
                    var orders = JsonSerializer.Deserialize<List<Order>>(data, options);
                    if (orders != null) context.Orders.AddRange(orders);
                    context.SaveChanges();
                }

                if (!context.OrderItems.Any())
                {
                    var data = File.ReadAllText("JsonData/orderItems.json");
                    var orderItems = JsonSerializer.Deserialize<List<OrderItem>>(data, options);
                    if (orderItems != null) context.OrderItems.AddRange(orderItems);
                }

                if (!context.Payments.Any())
                {
                    var data = File.ReadAllText("JsonData/payments.json");
                    var payments = JsonSerializer.Deserialize<List<Payment>>(data, options);
                    if (payments != null) context.Payments.AddRange(payments);
                }

                if (!context.ProductTags.Any())
                {
                    var data = File.ReadAllText("JsonData/productTags.json");
                    var productTags = JsonSerializer.Deserialize<List<ProductTag>>(data, options);
                    if (productTags != null) context.ProductTags.AddRange(productTags);
                }

                if (!context.Reviews.Any())
                {
                    var data = File.ReadAllText("JsonData/reviews.json");
                    var reviews = JsonSerializer.Deserialize<List<Review>>(data, options);
                    if (reviews != null) context.Reviews.AddRange(reviews);
                }

                context.SaveChanges();
                transaction.Commit();
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                context.SaveChanges();
            }
        }
    }
}

