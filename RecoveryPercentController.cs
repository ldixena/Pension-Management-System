using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PensionCalculate.Models;
using System.Globalization;

namespace PensionCalculate.Controllers
{
    public class RecoveryPercentController : Controller
    {
        //
        // GET: /RecoveryPercent/
        PensionNewSystemEntities PE = new PensionNewSystemEntities();
        public ActionResult Create(Int32? Id)
        {
            List<RecoveryPercentModel> _RecoveryPercentModel = new List<RecoveryPercentModel>();
            var Recoverylist = (from Item in PE.tbl_RecoveryPercent
                                select Item).ToList();

            foreach (var Itm in Recoverylist)
            {
                RecoveryPercentModel RPM = new RecoveryPercentModel();
                RPM.ToDate = Convert.ToDateTime(Itm.ToDate).ToString("dd/MM/yyyy");
                RPM.FromDate = Convert.ToDateTime(Itm.Fromdate).ToString("dd/MM/yyyy");
                RPM.PPONumber = Itm.PPoNumber.ToString();
                RPM.RecoveryPercent = Itm.RecoveryPercent.ToString();
                _RecoveryPercentModel.Add(RPM);
            }
            ViewData["RecoveryData"] = _RecoveryPercentModel;




            if (Id > 0 || Id!=null)
            {
                tbl_RecoveryPercent RPs = (from item in PE.tbl_RecoveryPercent
                                           where item.RecoveryPercent == Id
                                           select item).FirstOrDefault();

                RecoveryPercentModel RPMM = new RecoveryPercentModel();
                RPMM.RecoveryPerId = RPs.RecoveryPerId;
                RPMM.RecoveryPercent = RPs.RecoveryPercent.ToString();
                RPMM.FromDate = Convert.ToDateTime(RPs.Fromdate).ToString("dd/MM/yyyy");
                RPMM.ToDate = Convert.ToDateTime(RPs.ToDate).ToString("dd/MM/yyyy");           
                RPMM.Remarks = RPs.Remarks;
                return View(RPMM);
            }
            
            return View();
        }

        [HttpPost]
        public ActionResult Create(RecoveryPercentModel RP)
        {            
            DateTime _Fromdate = Convert.ToDateTime(DateTime.ParseExact(RP.FromDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            DateTime _Todate = Convert.ToDateTime(DateTime.ParseExact(RP.ToDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));


            if (RP.RecoveryPerId > 0)
            {
                tbl_RecoveryPercent RPs = (from item in PE.tbl_RecoveryPercent
                                          where item.RecoveryPercent == RP.RecoveryPerId
                                          select item).FirstOrDefault();

                RPs.RecoveryPercent = Convert.ToDecimal(RP.RecoveryPercent);
                RPs.ToDate = _Todate;
                RPs.Fromdate = _Fromdate;
                RPs.Remarks = RP.Remarks;
                PE.SaveChanges();


            }
            else
            {
                tbl_RecoveryPercent RPNew = new tbl_RecoveryPercent();
                RPNew.RecoveryPercent = Convert.ToDecimal(RP.RecoveryPercent);
                RPNew.ToDate = _Todate;
                RPNew.Fromdate = _Fromdate;
                RPNew.Remarks = RP.Remarks;
                PE.SaveChanges();
            }
            return RedirectPermanent("Create");
        }


        public Int32 DeleteRecovery(Int32 PPONumber)
        {
            Int32 DeleteId = 0;
            if (PPONumber > 0)
            {
                tbl_RecoveryPercent RPs = (from item in PE.tbl_RecoveryPercent
                                           where item.RecoveryPercent == PPONumber
                                           select item).FirstOrDefault();

                PE.DeleteObject(RPs);
                PE.SaveChanges();
            }
            return DeleteId;
        }

    }
}
