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
    public class MasterController : Controller
    {
        private readonly MyDbContext _context;

        public MasterController(MyDbContext context)
        {
            _context = context;

        }




        //Insert Query of Adhesive_Name_Data Query Starts
        public IActionResult Insert_AdhesiveNameData(int? id)
        {
            if (id != null)
            {
                //Filladhesive_name();
                //Adhesive_name_data ands = _context.Adhesive_Name_Data.Where(a => a.Id_and == id).FirstOrDefault();

                Adhesive_name_data ands = _context.Adhesive_Name_Data.Where(a => a.Id_and == id).FirstOrDefault();
                return View(ands);
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Insert_AdhesiveNameData(Adhesive_name_data ands)
        {
            //Filladhesive_name();
            if (ModelState.IsValid)
            {
                if (ands.Id_and == 0)
                {
                    _context.Adhesive_Name_Data.Add(ands);
                }
                else
                {
                    _context.Adhesive_Name_Data.Update(ands);
                }
                _context.SaveChanges();
                return RedirectToAction(nameof(CloseForm));
            }
            return View();
        }

        //Insert Query of Adhesive_Name_Data Query Ends




        //Update Query of Adhesive_Name_Data Query Starts

       

        //Update Query of Adhesive_Name_Data Query Ends

        //Close Form Adhesive_Name_Data Starts   
        public IActionResult CloseForm()
        {
            return View();
        }
        //Insert Query of Adhesive_Name_Data Query Ends



        //Delete Query of Adhesive_Name_Data Query Ends
        public IActionResult Delete_Adhesive_Name_Data(int? id)
        {
            if (id != null)
            {
                Adhesive_name_data adhesive_Name_Data = _context.Adhesive_Name_Data.Where(a => a.Id_and == id).FirstOrDefault();
                return View(adhesive_Name_Data);

            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete_Adhesive_Name_Data(Adhesive_name_data adhesive_Name_Data)
        {
            if (adhesive_Name_Data.Id_and != 0)
            {
                _context.Adhesive_Name_Data.Remove(adhesive_Name_Data);
                _context.SaveChanges();
                return RedirectToAction(nameof(CloseForm));

            }
            return View();
        }

        //Delete Query of Adhesive_Name_Data Query Ends




        //Adhesive Data
        public IActionResult Insert_AdhesiveData(int? id)
        {
            Filladhesive_name();
            if (id != null)
            {
                Adhesive_data ad = _context.Adhesive_Data.Where(a => a.Id == id).FirstOrDefault();
                return View(ad);
            }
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




        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Insert_AdhesiveData(Adhesive_data adhesive_Data)
        {
            //DropDown_For_AdhessiveData();

            Filladhesive_name();

            if (ModelState.IsValid)
            {
                if (adhesive_Data.Id == 0)
                {
                    _context.Adhesive_Data.Add(adhesive_Data);
                }
                else
                {
                    _context.Adhesive_Data.Update(adhesive_Data);
                }
                _context.SaveChanges();
                return RedirectToAction(nameof(CloseForm));
            }
            return View();
        }


        public IActionResult Delete_AdhesiveData(int? id)
        {
            if (id != null)
            {
                Adhesive_data adhesive_Data = _context.Adhesive_Data.Where(a => a.Id == id).FirstOrDefault();
                return View(adhesive_Data);

            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete_AdhesiveData(Adhesive_data adhesive_Data)
        {
            if (adhesive_Data.Id != 0)
            {
                _context.Adhesive_Data.Remove(adhesive_Data);
                _context.SaveChanges();
                return RedirectToAction(nameof(CloseForm));

            }
            return View();
        }


        //Adhesive Analysis




        public IActionResult Index()
        {
            return View();
        }
    }
}
