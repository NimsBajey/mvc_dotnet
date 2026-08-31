using Microsoft.AspNetCore.Mvc;
using MyWebApp.Models;
using Microsoft.Data.SqlClient;

namespace Proj2_creating.Controllers
{

    public class EmployeeController: Controller
    {
        private readonly IConfiguration _configuration;

        public EmployeeController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IActionResult Index()
        {
            List<EmployeeModel> list = new List<EmployeeModel>();

             SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
             string Query = "SELECT Id,fullName,department,salary,email FROM Employee ";

             SqlCommand command = new SqlCommand(Query, connection);
             connection.Open();

             SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                EmployeeModel emp = new EmployeeModel();

                emp.Id = Convert.ToInt32(reader["Id"]);
                emp.salary = Convert.ToDecimal(reader["Salary"]);
                emp.fullName = reader["FullName"].ToString() ?? "";
                emp.email = reader["Email"].ToString() ?? "";
                emp.department = reader["Department"].ToString() ?? "";

                list.Add(emp);
            }
            return View(list);
        }


        public IActionResult createEmployee()
        {
            return View();
        }
        [HttpPost]
        public IActionResult CreateEmployee(EmployeeModel emp)
        {
            using SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
            string query = @"INSERT INTO Employee(FullName,Department,Salary,Email) VALUES 
                (@FullName,@Department,@Salary,@Email)";
            connection.Open();

            using SqlCommand command = new(query, connection);

            command.Parameters.AddWithValue("@fullName", emp.fullName);
            command.Parameters.AddWithValue("@department", emp.department);
            command.Parameters.AddWithValue("@salary", emp.salary);
            command.Parameters.AddWithValue("@email", emp.email);

            command.ExecuteNonQuery();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            EmployeeModel emp = new EmployeeModel();
            using SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));

            string Query = "SELECT Id,FullName,Department,Salary,Email FROM Employee WHERE Id = @Id";
            using SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@Id", id);

            connection.Open();
            
            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                emp = new EmployeeModel();

                emp.Id = Convert.ToInt32(reader["Id"]);
                emp.salary = Convert.ToDecimal(reader["Salary"]);
                emp.fullName = reader["FullName"].ToString() ?? "";
                emp.email = reader["Email"].ToString() ?? "";
                emp.department = reader["Department"].ToString() ?? "";
            }
            return View(emp);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            EmployeeModel? emp = null;
            using SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
            string Query = "SELECT Id,FullName,Department,Salary,Email FROM Employee WHERE Id = @Id";
            using SqlCommand command = new SqlCommand(Query,conn);

            command.Parameters.AddWithValue("@Id", id);
            conn.Open();
            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                emp = new EmployeeModel(); 
                emp.Id = Convert.ToInt32(reader["Id"]);
                emp.salary = Convert.ToDecimal(reader["Salary"]);
                emp.fullName = reader["FullName"].ToString() ?? "";
                emp.email = reader["Email"].ToString() ?? "";
                emp.department = reader["Department"].ToString() ?? "";
            }
            return View(emp);
        }

        [HttpPost]
        public IActionResult Edit(EmployeeModel employee)
        {
            using SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));

           string query = @"UPDATE Employee 
                     SET FullName = @FullName,
                         Department = @Department,
                         Salary = @Salary,
                         Email = @Email 
                     WHERE Id = @Id";

            connection.Open();
            using SqlCommand command = new(query, connection);

            command.Parameters.AddWithValue("@FullName", employee.fullName);
            command.Parameters.AddWithValue("@Department", employee.department);
            command.Parameters.AddWithValue("@Salary", employee.salary);
            command.Parameters.AddWithValue("@Email", employee.email);
            command.Parameters.AddWithValue("@Id", employee.Id);

            command.ExecuteNonQuery();

            return RedirectToAction("Edit");
        }



        [HttpGet]
        public IActionResult Delete(int id)
        {
             using SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
            string Query = "DELETE FROM Employee WHERE Id = @Id";
            using SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@Id", id);
            connection.Open();
            command.ExecuteNonQuery();


            return RedirectToAction("Index");
        }
    
    }
}
