using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PensionCalculate.Models;

namespace PensionCalculate.Controllers
{
    public class PPOProcessingController : Controller
    {
        //
        // GET: /PPOProcessing/

        PensionNewSystemEntities PE = new PensionNewSystemEntities();       

        public ActionResult Create(int? id)
        {

            List<PpoProcessingModal> _PPOProcessingModel = new List<PpoProcessingModal>();
            var LTCList = from List in PE.tblProcessingPPOes
                          where List.IsPayment == 0
                          select List;

            foreach (var item in LTCList)
            {
                PpoProcessingModal PPM = new PpoProcessingModal();
                PPM.Name = item.Name;
                PPM.PPONumber = item.PPONo;
                PPM.ProcessingID = item.ProcessingID;
                PPM.Remarks = item.Remarks;
                PPM.DiaryNo = item.DiaryNo;
                PPM.PensionerType = item.PensionerType.ToString();
                PPM.ReceivedDate = CommanFunction.CheckNullDate(item.ReceivedDate);
                _PPOProcessingModel.Add(PPM);
            }
            ViewData["ProcceingPPO"] = _PPOProcessingModel;

            if (id != null && id > 0)
            {
                tblProcessingPPO OA = (from _item in PE.tblProcessingPPOes
                                       where _item.ProcessingID == id
                                       select _item).FirstOrDefault();

                PpoProcessingModal PPM = new PpoProcessingModal();
                PPM.Remarks = OA.Remarks;
                PPM.ProcessingID = OA.ProcessingID;
                PPM.PPONumber = OA.PPONo;
                PPM.DiaryNo = OA.DiaryNo;
                PPM.Name = OA.Name;
                PPM.PensionerType = OA.PensionerType.ToString();
                PPM.ReceivedDate = CommanFunction.CheckNullDate(OA.ReceivedDate);
                return View(PPM);
            }
            return View();
        }

        [HttpPost]
        public ActionResult Create(PpoProcessingModal PPM)
        {            
            if (PPM.ProcessingID > 0)
            {
                tblProcessingPPO PM = (from _item in PE.tblProcessingPPOes
                             where _item.IsPayment == 0 && _item.ProcessingID == PPM.ProcessingID
                             select _item).FirstOrDefault();

                PM.Remarks = PPM.Remarks;
                PM.ProcessingID = PPM.ProcessingID;
                PM.PPONo = PPM.PPONumber;
                PM.Name = PPM.Name;
                PM.IsPayment = Convert.ToInt32(PPM.IsPayment);
                PM.DiaryNo = PPM.DiaryNo;
                PM.ReceivedDate = CommanFunction.ConvertStringToDate(PPM.ReceivedDate);
                PM.PensionerType =Convert.ToInt32(PPM.PensionerType);
                PE.SaveChanges();

            }
            else
            {

                tblProcessingPPO PM = new tblProcessingPPO();
                PM.Remarks = PPM.Remarks;
                PM.ProcessingID = PPM.ProcessingID;
                PM.PPONo = PPM.PPONumber;
                PM.Name = PPM.Name;
                PM.IsPayment = Convert.ToInt32(PPM.IsPayment);
                PM.DiaryNo = PPM.DiaryNo;
                PM.ReceivedDate = CommanFunction.ConvertStringToDate(PPM.ReceivedDate);
                PM.PensionerType = Convert.ToInt32(PPM.PensionerType);
                PE.AddTotblProcessingPPOes(PM);
                PE.SaveChanges();
            }
            return RedirectPermanent("Create");
        }

        public int Delete(int? ProcessingID)
        {
            Int32 DeleteStatus = 0;
            if (ProcessingID > 0)
            {
                tblProcessingPPO LC = (from _item in PE.tblProcessingPPOes
                             where _item.ProcessingID == ProcessingID
                             select _item).FirstOrDefault();

                PE.DeleteObject(LC);
                PE.SaveChanges();
            }
            return DeleteStatus;
        }

    }
}
