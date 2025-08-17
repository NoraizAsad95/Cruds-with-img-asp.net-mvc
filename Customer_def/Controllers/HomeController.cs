using Customer_def.Context;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;



namespace Customer_def.Controllers
{
    public class HomeController : Controller
    {
        dbTestEntities dbObj  = new dbTestEntities();
        public ActionResult Customer(int? id )
        {

            List<tblCity> list = dbObj.tblCities.ToList();
            ViewBag.Cities = new SelectList(list, "city_id", "City_name");

            if (id == 0 || id == null)
                return View(new tblCustomer());
            else
                return View(dbObj.tblCustomers.Find(id));
  
        }

        [HttpPost]
        public ActionResult AddCustomer(HttpPostedFileBase file, tblCustomer Model)
        {
            List<tblCity> list = dbObj.tblCities.ToList();
            ViewBag.Cities = new SelectList(list, "city_id", "City_name");

            if (ModelState.IsValid)
            {

                if (file != null && file.ContentLength > 0)
                {
                    string filename = Path.GetFileName(file.FileName);
                    string _filename = DateTime.Now.ToString("yymmssfff") + filename;
                    string extension = Path.GetExtension(file.FileName);
                    string path = Path.Combine(Server.MapPath("~/Images/"), _filename);
                    Model.Img = "~/Images/" + _filename;

                    if (extension.ToLower() == ".jpg" || extension.ToLower() == ".jpeg" || extension.ToLower() == ".png")
                    {
                        if (file.ContentLength <= 1000000)
                        {
                            file.SaveAs(path); // Save new image
                        }
                        else
                        {
                            ViewBag.msg = "File size is too large (must be <= 1MB)";
                            return View(Model);
                        }
                    }
                    else
                    {
                        ViewBag.msg = "Invalid file format. Only .jpg, .jpeg, and .png are allowed.";
                        return View(Model);
                    }
                }

                else if (Model.customer_id != 0)
                {
                    // for hidden field
                }

                else
                {
                    ViewBag.msg = "Image is required for new customers.";
                    return View(Model);
                }


                if (Model.customer_id == 0)
                {
                    Model.Dated = DateTime.Now;
                    dbObj.tblCustomers.Add(Model);
                }
                else
                {
                    dbObj.Entry(Model).State = System.Data.Entity.EntityState.Modified;
                    dbObj.Entry(Model).Property(x => x.Dated).IsModified = false;
                }

                dbObj.SaveChanges();
                return RedirectToAction("Display");
            }

            return View(Model);
        }


        public ActionResult Display()
        {
            var list = dbObj.tblCustomers.ToList();
            return View(list);
        }

        public ActionResult Delete(int id)
        {
            var res = dbObj.tblCustomers.Where(data => data.customer_id == id).First();
            dbObj.tblCustomers.Remove(res);
            dbObj.SaveChanges();
            var list = dbObj.tblCustomers.ToList();

            return RedirectToAction("Display"); 
        }
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}