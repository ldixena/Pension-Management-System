using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PensionCalculate.Models;
using System.Globalization;

namespace PensionCalculate.Controllers
{
    public class SavingAmountController : Controller
    {
        //
        // GET: /SavingAmount/

        PensionNewSystemEntities PE = new PensionNewSystemEntities();


        void FillPPONumber()
        {


            var PPONumber = from PPO in PE.tbluserdetails
                            select new { PPO.PPOID };
            ViewBag.PPONo = PPONumber;
        }

        public ActionResult Create(int? id)
        {
            FillPPONumber();


            List<SavingDetail> _LTCModel = new List<SavingDetail>();
            var saving = from List in PE.tbl_savingDetail                          
                          select List;

            foreach (var item in saving)
            {
                SavingDetail LM = new SavingDetail();                
                LM.SavingID = item.SavingID;
                LM.PPOID = item.PPOID.ToString();
                LM.Saving80C = item.C80CSaving.ToString();
                LM.Saving80U = item.C80USaving.ToString();
                LM.SavingOther = item.remarks;
                LM.remarks = item.remarks;
                LM.ToDate = Convert.ToDateTime(item.ToDate).ToString("dd/MM/yyyy");
                LM.FromDate = Convert.ToDateTime(item.FromDate).ToString("dd/MM/yyyy");
                _LTCModel.Add(LM);
            }
            ViewData["SavingDetail"] = _LTCModel;

            if (id != null && id > 0)
            {
                tbl_savingDetail OA = (from _LTCITEm in PE.tbl_savingDetail
                             where _LTCITEm.SavingID == id
                             select _LTCITEm).FirstOrDefault();

                SavingDetail LM = new SavingDetail();
                LM.FromDate = Convert.ToDateTime(OA.FromDate).ToString("dd/MM/yyyy");
                LM.SavingID = OA.SavingID;
                LM.remarks = OA.remarks;
                LM.PPOID = Convert.ToString(OA.PPOID);
                LM.Saving80C = Convert.ToString(OA.C80CSaving);
                LM.Saving80U = Convert.ToString(OA.C80USaving);
                LM.SavingOther = Convert.ToString(OA.OtherSaving);
                LM.ToDate = Convert.ToDateTime(OA.ToDate).ToString("dd/MM/yyyy");
                return View(LM);
            }
            return View();
        }

        [HttpPost]
        public ActionResult Create(SavingDetail SD)
        {
            DateTime _FromDate = Convert.ToDateTime(DateTime.ParseExact(SD.FromDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            DateTime _ToDate = Convert.ToDateTime(DateTime.ParseExact(SD.ToDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));            
            if (SD.SavingID > 0)
            {
                tbl_savingDetail _SD = (from _item in PE.tbl_savingDetail
                             where  _item.SavingID == SD.SavingID
                             select _item).FirstOrDefault();

                _SD.FromDate = _FromDate;
                _SD.ToDate = _ToDate;
                _SD.C80CSaving = Convert.ToDecimal(SD.Saving80C == "" ? "0" : SD.Saving80C); ;
                _SD.PPOID = Convert.ToString(SD.PPOID);
                _SD.remarks = SD.remarks.ToString();
                _SD.OtherSaving = Convert.ToDecimal(SD.SavingOther == "" ? "0" : SD.SavingOther);
                _SD.C80USaving = Convert.ToDecimal(SD.Saving80U == "" ? "0" : SD.Saving80U);
                PE.SaveChanges();

            }
            else
            {
                tbl_savingDetail _SD = new tbl_savingDetail();
                _SD.FromDate = _FromDate;
                _SD.ToDate = _ToDate;
                _SD.C80CSaving = Convert.ToDecimal(SD.Saving80C == "" ? "0" : SD.Saving80C); ;
                _SD.PPOID = Convert.ToString(SD.PPOID);
                _SD.remarks = SD.remarks.ToString();
                _SD.OtherSaving = Convert.ToDecimal(SD.SavingOther == "" ? "0" : SD.SavingOther);
                _SD.C80USaving = Convert.ToDecimal(SD.Saving80U == "" ? "0" : SD.Saving80U);
                PE.AddTotbl_savingDetail(_SD);
                PE.SaveChanges();
            }
            return RedirectPermanent("Create");
        }

        public int Delete(int? ID)
        {
            Int32 DeleteStatus = 0;
            if (ID > 0)
            {
                tbl_savingDetail LC = (from _item in PE.tbl_savingDetail
                             where _item.SavingID == ID
                             select _item).FirstOrDefault();

                PE.DeleteObject(LC);
                PE.SaveChanges();
            }
            return DeleteStatus;
        }

    }
}
