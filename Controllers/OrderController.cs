using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using RestaurantApp.Models;

namespace RestaurantApp.Controllers
{
    public class OrderController : Controller
    {
        private readonly string _connString;

        public OrderController(IConfiguration configuration)
        {
            _connString = configuration.GetConnectionString("RestaurantDB")!;
        }

        // View All Data (Food Menu + View Orders Summary combo)
        public IActionResult Index()
        {
            OrderViewModel viewModel = new OrderViewModel();

            using (SqlConnection conn = new SqlConnection(_connString))
            {
                conn.Open();
                
                // 1. Get Food Menu List
                SqlCommand cmdMenu = new SqlCommand("SELECT * FROM FoodItems", conn);
                using (SqlDataReader rdr = cmdMenu.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        viewModel.Menu.Add(new FoodItem {
                            FoodID = Convert.ToInt32(rdr["FoodID"]),
                            FoodName = rdr["FoodName"].ToString()!,
                            Category = rdr["Category"].ToString()!,
                            Price = Convert.ToDecimal(rdr["Price"])
                        });
                    }
                }

                // 2. Get Active Orders Joined Summary
                string orderQuery = @"SELECT o.OrderID, o.CustomerName, o.Quantity, o.TotalAmount, f.FoodName, f.Price 
                                      FROM Orders o JOIN FoodItems f ON o.FoodID = f.FoodID";
                SqlCommand cmdOrders = new SqlCommand(orderQuery, conn);
                using (SqlDataReader rdr = cmdOrders.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        viewModel.ActiveOrders.Add(new Order {
                            OrderID = Convert.ToInt32(rdr["OrderID"]),
                            CustomerName = rdr["CustomerName"].ToString()!,
                            Quantity = Convert.ToInt32(rdr["Quantity"]),
                            TotalAmount = Convert.ToDecimal(rdr["TotalAmount"]),
                            FoodName = rdr["FoodName"].ToString()!,
                            UnitPrice = Convert.ToDecimal(rdr["Price"])
                        });
                    }
                }
            }
            return View(viewModel);
        }

        // Place Order (POST)
        [HttpPost]
        public IActionResult PlaceOrder(Order order)
        {
            using (SqlConnection conn = new SqlConnection(_connString))
            {
                string query = "INSERT INTO Orders (CustomerName, FoodID, Quantity, TotalAmount) VALUES (@Name, @FoodID, @Qty, @Total)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", order.CustomerName);
                cmd.Parameters.AddWithValue("@FoodID", order.FoodID);
                cmd.Parameters.AddWithValue("@Qty", order.Quantity);
                cmd.Parameters.AddWithValue("@Total", order.TotalAmount);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            return RedirectToAction("Index");
        }

        // Add Food Item Backend (Bonus points capability)
        [HttpPost]
        public IActionResult AddFood(FoodItem item)
        {
            using (SqlConnection conn = new SqlConnection(_connString))
            {
                string query = "INSERT INTO FoodItems (FoodName, Category, Price) VALUES (@Name, @Cat, @Price)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", item.FoodName);
                cmd.Parameters.AddWithValue("@Cat", item.Category);
                cmd.Parameters.AddWithValue("@Price", item.Price);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            return RedirectToAction("Index");
        }

        // Delete Order Action
        public IActionResult DeleteOrder(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM Orders WHERE OrderID = @ID", conn);
                cmd.Parameters.AddWithValue("@ID", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            return RedirectToAction("Index");
        }
    }
}