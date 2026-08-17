using adhesive.Data;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using adhesive.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace adhesive.Controllers
{
    public class UsersController : Controller
    {

        private readonly MyDbContext _context;


        public UsersController(MyDbContext context)
        {
            _context = context;
        }


        public IActionResult Index()
        {
            return View();
        }


        public IActionResult User_Signup()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult User_Signup(User user)
        {
            if (ModelState.IsValid)
            {
                _context.Add(user);
                _context.SaveChanges();
                return RedirectToAction(nameof(UserLogin));
            }
            ViewData["Error:"] = "Registration Failed";
            return View();

        }


        public IActionResult UserLogin()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        //public IActionResult AdminLogin([Bind("Email,Password")] Admin admin)
        public IActionResult UserLogin(User user)
        {


            var obj = _context.User.Where(a => a.Email == user.Email && a.Password == user.Password).FirstOrDefault();



            if (obj != null)
            {

                //ViewBag.message = "kal";
                return RedirectPermanent("../Users/Index");
            }
            else if (obj == null)
            {
                return RedirectPermanent("../Home/Index");
            }


            ViewData["Error"] = "Invalid Login Details !!";

            return View();
        }



        //Show table to User

        public IActionResult Adhesive_Name_Data()
        {
            return View(_context.Adhesive_Name_Data.ToList());
        }


        public IActionResult Adhesive_Data()
        {
            return View(_context.Adhesive_Data.ToList());
        }




        public IActionResult AdhesiveData_Analysis(DateTime startdate, DateTime enddate, String nom)    // For Manufactoring Quantity Summery
        {

            Filladhesive_name();


            var Result = (from x in _context.Adhesive_Data
                          where (x.Mfg_on <= enddate) && (x.Mfg_on >= startdate) && (x.Nomenclature == nom)
                          select x).ToList();

            var sum = (from x in _context.Adhesive_Data
                       where (x.Mfg_on <= enddate) && (x.Mfg_on >= startdate) && (x.Nomenclature == nom)
                       select x).Sum(x => x.Qty_mfg);



            ViewBag.sum = sum;



            return View(_context.Adhesive_Data.ToList());

        }



        public IActionResult AdhesiveData_Analysis_2(DateTime startdate, DateTime enddate, String nom)    // For Manufactoring Quantity Summery
        {

            Filladhesive_name();



            var Result = (from x in _context.Adhesive_Data
                          where (x.Storecredited_on <= enddate) && (x.Storecredited_on >= startdate) && (x.Nomenclature == nom)
                          select x).ToList();



            var sum = (from x in _context.Adhesive_Data
                       where (x.Storecredited_on <= enddate) && (x.Storecredited_on >= startdate) && (x.Nomenclature == nom)
                       select x).Sum(x => x.Qty_mfg);

            ViewBag.sum = sum;


            return View(_context.Adhesive_Data.ToList());

        }



        public IActionResult Adhesive_Name_Data_productQty()
        {
            return View(_context.Adhesive_Name_Data.ToList());
        }





        public void Filladhesive_name()
        {

            List<SelectListItem> adhesive_name = (from c in _context.Adhesive_Name_Data
                                                  orderby c.MyDatetime ascending
                                                  select new SelectListItem() { Text = c.Nomenclature, Value = c.Nomenclature }).ToList();


            adhesive_name.Insert(0, new SelectListItem()
            {
                Text = "---Select---",
                Value = string.Empty

            });

            ViewBag.Adhesive_name = adhesive_name;

        }

    }
}
