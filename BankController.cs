using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PensionCalculate.Models;
using System.Globalization;

namespace PensionCalculate.Controllers
{
    public class BankController : Controller
    {
        //
        // GET: /LTC/
        PensionNewSystemEntities PE = new PensionNewSystemEntities();        
        public ActionResult CreateBank(int? id)
        {
            List<BankModel> _BankModel = new List<BankModel>();
            var BankList = from List in PE.BankMasters                          
                          select List;

            foreach (var item in BankList)
            {
                BankModel LM = new BankModel();
                LM.BankName = item.BankName;
                _BankModel.Add(LM);
            }
            ViewData["LTC"] = _BankModel;

            if (id != null && id > 0 && id < 1000000)
            {
                var Bankvalue = from _LTCITEm in PE.BankMasters                               
                               where _LTCITEm.Id == id
                               select new
                               {
                                   _LTCITEm.BankName
                               };

                BankModel LM = new BankModel();
                foreach (var OA in Bankvalue)
                {                    
                    LM.BankName = Convert.ToString(OA.BankName);                    
                }
                return View(LM);
            }
            return View();
        }

        [HttpPost]
        public ActionResult CreateBank(BankModel LM)
        {            
            if (LM.ID > 0)
            {
                BankMaster LC = (from _item in PE.BankMasters
                                     where _item.Id == LM.ID
                             select _item).FirstOrDefault();


                LC.BankName = LM.BankName;
                PE.SaveChanges();

            }
            else
            {

                BankMaster LC = new BankMaster();
                LC.BankName = LM.BankName;
                PE.AddToBankMasters(LC);
                PE.SaveChanges();
            }
            return RedirectPermanent("CreateBank");
        }

        public int DeleteBank(int? ID)
        {
            Int32 DeleteStatus = 0;
            if (ID > 0)
            {
                BankMaster LC = (from _item in PE.BankMasters
                             where _item.Id == ID
                             select _item).FirstOrDefault();

                PE.DeleteObject(LC);
                PE.SaveChanges();
            }
            return DeleteStatus;
        }

    }
}
