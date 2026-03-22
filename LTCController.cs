using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PensionCalculate.Models;
using System.Globalization;

namespace PensionCalculate.Controllers
{
    public class LTCController : Controller
    {
        //
        // GET: /LTC/
        PensionNewSystemEntities PE = new PensionNewSystemEntities();       
        void FillPPONumber()
        {                      
            var PPONumber = from PPO in PE.tbluserdetails
                            select new { PPO.PPOID };
            ViewBag.PPONo = PPONumber;
        }

        public ActionResult CreateLTC(int? id)
        {
            int LTCID = 1;
            FillPPONumber();
            if (id == 1000000)
            {
                LTCID = 1;
            }
            else if (id == 10000001)
            {
                LTCID = 0;
            }
            else if (id == 10000002)
            {
                LTCID = 2;
            }

            List<LTCModel> _LTCModel = new List<LTCModel>();
            var LTCList = from List in PE.tblLtcs                                  
                          where List.Status==LTCID
                                  select List;

            foreach (var item in LTCList)
            {
                LTCModel LM  = new LTCModel();
                LM.FromDate  = Convert.ToDateTime(item.FromDate).ToString("dd/MM/yyyy");              
                LM.LTCID     = item.LTCID;
                LM.LTCPeriod = item.LTCPeriod;
                LM.PPONumber = Convert.ToString(item.PPONumber);
                LM.Status    = Convert.ToString(item.Status.Value);
                LM.ToDate    = Convert.ToDateTime(item.Todate).ToString("dd/MM/yyyy");
                _LTCModel.Add(LM);
            }
            ViewData["LTC"] = _LTCModel;

            if (id != null && id > 0 && id < 1000000)
            {
                var LTCValue = from _LTCITEm in PE.tblLtcs
                          from rt in PE.tbluserdetails.Where(x => x.PPOID == _LTCITEm.PPONumber).DefaultIfEmpty()
                          where _LTCITEm.LTCID == id
                          select new { _LTCITEm.PPONumber,
                                       _LTCITEm.LTCID,
                                       _LTCITEm.LTCPeriod,
                                       _LTCITEm.Status,
                                       _LTCITEm.Todate,
                                       _LTCITEm.LTCDate,
                                       _LTCITEm.FromDate,
                                       _LTCITEm.LTCTax,                                       
                                       rt.Name
                          };

                LTCModel LM = new LTCModel();
                foreach (var OA in LTCValue)
                {                    
                    LM.FromDate = Convert.ToDateTime(OA.FromDate).ToString("dd/MM/yyyy");
                    LM.LTCID = OA.LTCID;
                    LM.LTCPeriod = OA.LTCPeriod;
                    LM.PPONumber = Convert.ToString(OA.PPONumber);
                    LM.Status = Convert.ToString(OA.Status.Value);
                    LM.ToDate = Convert.ToDateTime(OA.Todate).ToString("dd/MM/yyyy");
                    LM.LTCDate = CommanFunction.CheckNullDate(OA.Todate);
                    LM.LTCTax = Convert.ToString(OA.LTCTax);
                    ViewBag.PPONumber= Convert.ToString(OA.PPONumber) + " - " +Convert.ToString(OA.Name);
                }
                return View(LM);
            }
            return View();
        }

        [HttpPost]
        public ActionResult CreateLTC(LTCModel LM)
        {
            DateTime _FromDate = Convert.ToDateTime(DateTime.ParseExact(LM.FromDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            DateTime _ToDate = Convert.ToDateTime(DateTime.ParseExact(LM.ToDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            DateTime _LTCdate = Convert.ToDateTime(DateTime.ParseExact(LM.LTCDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            if (LM.LTCID > 0)
            {
                tblLtc LC = (from _item in PE.tblLtcs
                                     where _item.Status == 1 && _item.LTCID == LM.LTCID
                             select _item).FirstOrDefault();
                         
                LC.FromDate  = _FromDate;
                LC.LTCPeriod = LM.LTCPeriod;
                LC.PPONumber = Convert.ToString(LM.PPONumber);
                LC.Status    = Convert.ToInt32(LM.Status);
                LC.Todate    = _ToDate;
                LC.LTCDate   = _LTCdate;
                LC.LTCTax = Convert.ToDecimal(LM.LTCTax == "" ? "0" : LM.LTCTax);
                PE.SaveChanges();
                
            }
            else
            {               

                tblLtc L = new tblLtc();
                L.Amount = 0;
                L.CreatedDate = DateTime.Now;
                L.FromDate = _FromDate;
                L.LTCPeriod = LM.LTCPeriod;
                L.PPONumber =LM.PPONumber;
                L.Status = Convert.ToInt32(LM.Status);
                L.Todate = _ToDate;
                L.LTCDate = _LTCdate;
                L.LTCTax = Convert.ToDecimal(LM.LTCTax == "" ? "0" : LM.LTCTax);
                PE.AddTotblLtcs(L);
                PE.SaveChanges();
            }
            return RedirectPermanent("CreateLTC");
        }

        public int DeleteLTC(int? LTCID)
        {
            Int32 DeleteStatus = 0;
            if (LTCID > 0)
            {
                tblLtc LC = (from _item in PE.tblLtcs
                             where _item.LTCID == LTCID
                             select _item).FirstOrDefault();

                PE.DeleteObject(LC);
                PE.SaveChanges();
            }
            return DeleteStatus;
        }

    }
}
