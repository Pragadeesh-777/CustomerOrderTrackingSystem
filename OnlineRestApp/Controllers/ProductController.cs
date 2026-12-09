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
            con.Open(); // Open the connection to the database //Only one time to excuted
            if (con.State == ConnectionState.Open)// Check if the connection is open
            {
                Console.WriteLine("Connection is open");
            }
            else // Check if the connection is closed
            {
                Console.WriteLine("Connection is closed");
            }
            SqlCommand com = new SqlCommand(); // Create a new SqlCommand
            com.Connection = con;// Set the connection for the command
            com.CommandText = "select * from  Product";// Set the command text to select all records from the Employee table
            //com.BeginExecuteNonQuery(); // Execute the command asynchronously
            //com.BeginExecuteReader(); // Execute the command asynchronously and return a SqlDataReader
            SqlDataReader dr = com.ExecuteReader(); 
            // Execute the command and return a SqlDataReader points to the memory where the data is stored
            List<Product> products = new List<Product>(); // Create a list to hold the products
            if (dr.HasRows) // Check if the SqlDataReader has any rows
            {
                while (dr.Read()) // Read each row from the SqlDataReader
                {
                    Product product = new Product(); // Create a new Product object why? because we need to store the data in the object its mandatory to create a new object or not 
                    product.ProductId = Convert.ToInt32(dr["ProductId"]);
                    product.ProductName = dr["ProductName"].ToString();
                    product.Quantity = dr["Quantity"].ToString();
                    product.Price = Convert.ToDecimal(dr["Price"]);
                    products.Add(product);
                }
            }
            return View(products);// Return the list of products to the view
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
