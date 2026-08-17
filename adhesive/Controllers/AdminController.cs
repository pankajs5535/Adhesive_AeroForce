using adhesive.Data;
using adhesive.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace adhesive.Controllers
{
    public class AdminController : Controller
    {
        private readonly MyDbContext _context;

        public AdminController(MyDbContext context)
        {
            _context = context;

        }

        public IActionResult Index()
        {
            return View();
        }




        public IActionResult Admin_Signup()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Admin_Signup(Admin admin)
        {
            if (ModelState.IsValid)
            {
                _context.Add(admin);
                _context.SaveChanges();
                return RedirectToAction(nameof(AdminLogin));
            }
            ViewData["Error:"] = "Registration Failed";
            return View();
        }


        public IActionResult AdminLogin()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        //public IActionResult AdminLogin([Bind("Email,Password")] Admin admin)
        public IActionResult AdminLogin(Admin admin)
        {
            //Admin obj = _context.Admin.Where(a => a.Email == dmin.Email && a.Password == dmin.Password).FirstOrDefault();

            //var obj = _context.Admin.Where(a => a.Email == admin.Email && a.Password == admin.Password).FirstOrDefault();

            var obj = _context.Admin.Where(a => a.Email == admin.Email && a.Password == admin.Password).FirstOrDefault();



            if (obj != null)
            {

                //ViewBag.message = "kal";
                return RedirectPermanent("../Admin/Index");
            }
            else if (obj == null)
            {
                return RedirectPermanent("../Home/Index");
            }


            ViewData["Error"] = "Invalid Login Details !!";

            return View();
        }



        //For table tbl_adhesive_name_data
        public IActionResult Adhesive_Name_Data()
        {
            return View(_context.Adhesive_Name_Data.ToList());
        }

        public IActionResult Adhesive_Name_Data_productQty()
        {
            return View(_context.Adhesive_Name_Data.ToList());
        }



        //For table tbl_adhesive_data
        public IActionResult Adhesive_Data()
        {
            return View(_context.Adhesive_Data.ToList());
        }


        public IActionResult AdhesiveData_Analysis()    // For Manufactoring Quantity Summery
        {

            Filladhesive_name();

            //var sum = _context.Adhesive_Data.AsEnumerable().Sum(x => x.Qty_mfg);
            return View(_context.Adhesive_Data.ToList());

        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AdhesiveData_Analysis(DateTime startdate, DateTime enddate, String nom)
        {
            Filladhesive_name();

            var Result = (from x in _context.Adhesive_Data
                          where (x.Mfg_on <= enddate) && (x.Mfg_on >= startdate) && (x.Nomenclature == nom)
                          select x).ToList();

            var sum = (from x in _context.Adhesive_Data
                       where (x.Mfg_on <= enddate) && (x.Mfg_on >= startdate) && (x.Nomenclature == nom)
                       select x).Sum(x => x.Qty_mfg);



            ViewBag.sum = sum;


            //Adhesive_name_data obj = _context.Adhesive_Name_Data.Where(a => a.Nomenclature == nom));
            var Studentdata = _context.Adhesive_Name_Data.Where(x => x.Nomenclature == nom).FirstOrDefault();

            ///Studentdata.Rate = 9;

            Studentdata.Qty_mfg = sum;
            _context.SaveChanges();

            return View(Result);


            //OnGet();
            //return View(_context.Adhesive_Data.ToList());




            //ViewBag.SumTotal = _context.Adhesive_Data.AsEnumerable().Sum(x => x.Qty_mfg<int>(4));


            //int sum = dt.AsEnumerable().Sum(row => row.Field<int>("Salary"));


            //var sum = table.AsEnumerable().Sum(x => x.Field<int>(3));


            //var sum = _context.Adhesive_Data.AsEnumerable().Sum(x => x.Qty_mfg<int>(3));




            /*var Result = (from x in _context.Adhesive_Data
                          where (x.Mfg_on <= enddate) && (x.Mfg_on >= startdate) && (x.Nomenclature == nom)
                          select x).ToList();
            */

            /*
            var Result = (from x in _context.Adhesive_Data
                          where (x.Mfg_on <= enddate) && (x.Mfg_on >= startdate) && (x.Nomenclature == nom)
                          select x).ToList();

            //var sum = _context.Adhesive_Data.AsEnumerable().Sum(x => x.Qty_mfg);

            //ViewBag.SumTotal = sum;

            string rem = Convert.ToString(Result).ToString();

            //int a = Convert.ToInt32(rem);

            int a = int.Parse(rem);

            //int formID = int.Parse(Result.First());


            if (a == 1)
            {
                int lac = 6 + 5;
            }

            */



            ////numerable<> cmputerModel = new IEnumerable<>();

            //IEnumerable<Teacher> teachers = ViewData["Teachers"] as IEnumerable<Teacher>;

            //cmputerModel.Add(Result);
            //cmputerModel.Add(Results);

        }



        public IActionResult AdhesiveData_Analysis_2()    // For Manufactoring Quantity Summery
        {

            Filladhesive_name();
            return View(_context.Adhesive_Data.ToList());

        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AdhesiveData_Analysis_2(DateTime startdate, DateTime enddate, String nom)
        {
            Filladhesive_name();
            //OnGet();

            //ViewBag.SumTotal = _context.Adhesive_Data.AsEnumerable().Sum(x => x.Qty_mfg<int>(4));



            var Result = (from x in _context.Adhesive_Data
                          where (x.Storecredited_on <= enddate) && (x.Storecredited_on >= startdate) && (x.Nomenclature == nom)
                          select x).ToList();



            var sum = (from x in _context.Adhesive_Data
                       where (x.Storecredited_on <= enddate) && (x.Storecredited_on >= startdate) && (x.Nomenclature == nom)
                       select x).Sum(x => x.Qty_mfg);

            ViewBag.sum = sum;

            //Adhesive_name_data obj = _context.Adhesive_Name_Data.Where(a => a.Nomenclature == nom));

            //var obj = _context.Adhesive_Name_Data.Where(a => a.Nomenclature == nom);


            var Studentdata = _context.Adhesive_Name_Data.Where(x => x.Nomenclature == nom).FirstOrDefault();

            ///Studentdata.Rate = 9;

            Studentdata.Qty_storecredited = sum;



            _context.SaveChanges();


            return View(Result);




        }



        public IEnumerable<Adhesive_data> Result { get; set; }

        //For Adhesive Analysis
        public void OnGet()
        {
            Result = _context.Adhesive_Data.ToList();

        }

        public void OnPost(DateTime startdate, DateTime enddate)
        {



            Result = (from x in _context.Adhesive_Data
                      where (x.Mfg_on <= enddate) && (x.Mfg_on >= startdate)
                      select x).ToList();


        }



        public IActionResult Trial()
        {
            return View(_context.Adhesive_Data.ToList());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Trial(DateTime startdate, DateTime enddate)
        {
            var Result = (from x in _context.Adhesive_Data
                          where (x.Mfg_on <= enddate) && (x.Mfg_on >= startdate)
                          select x).ToList();

            return View();
        }





        //DropDown For Adhesive_name_data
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
