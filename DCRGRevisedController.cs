using PensionCalculate.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PensionCalculate.Controllers
{
    public class DCRGRevisedController : Controller
    {
        PensionNewSystemEntities PE = new PensionNewSystemEntities();
        //
        // GET: /DCRGRevised/

        public ActionResult Create(int? id)
        {
            tbluserdetail ud = (from item in PE.tbluserdetails
                                where item.UserId == id
                                select item).FirstOrDefault();

            RevisedDCRGModel UM = new RevisedDCRGModel();
            UM.PPONumber = ud.PPOID;
            UM.DOR = CommanFunction.CheckNullDate(Convert.ToDateTime(ud.DOR));
            UM.LastPay = ud.LastPay.ToString();
            UM.DOJ = CommanFunction.CheckNullDate(Convert.ToDateTime(ud.DOJ));
            UM.EPFRent = Convert.ToString(Math.Ceiling(ud.CumatationPension.Value));
            UM.PanelRent = Convert.ToString(ud.CommutationPensionMonthly.Value);
            //UM.RevisedDCRGAmt = Convert.ToString(ud.Residuary);
            UM.ClassType = ud.ClassType.ToString();
            UM.DCRG = ud.DCRG;
            UM.Halfyearly = ud.Halfyearly;
            UM.HalOfPension = ud.HalfPension.ToString();
            UM.HalOfDCRG = ud.HalfYearlyDCRG.ToString();
            
            return View(UM);
        }

        [HttpPost]
        public ActionResult Create()
        {
            return View();
        }


    }
}
