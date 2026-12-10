using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using OnlineRestApp.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
namespace OnlineRestApp.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult DisplayAllProduct()
        {
            SqlConnection con = new SqlConnection();
            con.ConnectionString = "Server=PRAGADEESH\\MSSQLSERVER01;Database=BBAppDb;Trusted_Connection=True;TrustServerCertificate=True;";
            con.Open();
            if (con.State == ConnectionState.Open)
            {
                Console.WriteLine("Connection is open");
            }
            else 
            {
                Console.WriteLine("Connection is closed");
            }
            SqlCommand com = new SqlCommand(); 
            com.Connection = con;
            com.CommandText = "select * from  Product";
            SqlDataReader dr = com.ExecuteReader(); 
            List<Product> products = new List<Product>(); 
            if (dr.HasRows) 
            {
                while (dr.Read()) 
                {
                    Product product = new Product(); 
                    product.ProductId = Convert.ToInt32(dr["ProductId"]);
                    product.ProductName = dr["ProductName"].ToString();
                    product.Quantity = dr["Quantity"].ToString();
                    product.Price = Convert.ToDecimal(dr["Price"]);
                    products.Add(product);
                }
            }
            return View(products);
        }
        public IActionResult SaveProduct(Product P)
        {
            SqlConnection con = new SqlConnection();
            con.ConnectionString = "Server=PRAGADEESH\\MSSQLSERVER01;Database=BBAppDb;Trusted_Connection=True;TrustServerCertificate=True;";
            SqlCommand cmd=new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into Product(ProductId,ProductName,Quantity,Price) values(@ProductId,@ProductName,@Quantity,@Price)";
            cmd.Parameters.AddWithValue("@ProductId", P.ProductId);
            cmd.Parameters.AddWithValue("@ProductName", P.ProductName);
            cmd.Parameters.AddWithValue("@Quantity", P.Quantity);
            cmd.Parameters.AddWithValue("@Price", P.Price);
            if(con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            else
            {
                con.Close();
                
            }
            cmd.ExecuteNonQuery();
            con.Close();
            return RedirectToAction("DisplayAllProduct");
        }
        public IActionResult Create()
        {
            return View("Create");
        }
    }
}
