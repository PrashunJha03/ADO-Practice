using ADOPractice.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Microsoft.Data.SqlClient;
namespace ADOPractice.Controllers
{
    public class HomeController : Controller
    {
        SqlConnection db;
        SqlCommand cm;
        string st = "";
        string con = "";
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(IFormCollection fc)
        {
            con = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=ADOPractice;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";
            db = new SqlConnection(con);
            db.Open();
            st = "insert into Student values(" + fc["id"] + ",'" + fc["sn"] + "'," + fc["sa"] + "," + fc["sf"] + ")";
            cm = new SqlCommand(st, db);
            cm.ExecuteNonQuery();
            db.Close();
            ViewBag.msg = "RECORD SAVED";
            return View("Index");
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
