using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.SqlClient;
using System.Data.OleDb;
using System.Data;
using PensionCalculate.Models;
using System.Configuration;
using OfficeOpenXml;

using PensionCalculate.Models;
using System.Globalization;
using PensionCalculate.Repository;

using WebFormsTest;

namespace PensionCalculate.Controllers
{
    public class PenstionGratutityController : Controller
    {

        string str = ConfigurationManager.ConnectionStrings["PensionConnection"].ConnectionString;
        SqlCommand cmd = null;
        SqlConnection con = null;

        //
        // GET: /OtherArrear/        
        public ActionResult Create()
        {            
            return View();
        }
      
        public JsonResult SavePentionGratuity(PensionGratuityModel obj)
        {
            PensionGratutyRepository repo = new PensionGratutyRepository();
            int i = repo.savePensiongratutity(obj);
            return Json(i);
        }

        public JsonResult GetEmployeeDetailbyEmployeeCode(string Code)
        {
            
    PensionGratutyRepository repo=new PensionGratutyRepository();
    PensionGratuityModel obj = repo.GetPensiongratutity(Code);
    return Json(obj);
        }
        


    }
}
