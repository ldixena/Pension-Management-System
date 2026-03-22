using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PensionCalculate.Models;

namespace PensionCalculate.Controllers
{
    public class EditBankStatementController : Controller
    {
        //
        // GET: /EditBankStatement/

        PensionNewSystemEntities PE = new PensionNewSystemEntities();
        public ActionResult BankStatementList()
        {
            return View();
        }

        [HttpPost]
        public ActionResult BankStatementList(String BankName, int Month, int year)
        {
            List<BankStatement> _PRM = new List<BankStatement>();

            var PenList = from li in PE.tblBankStatements                          
                          where li.BankName == BankName && li.UPloadMonth == Month && li.Uploadyear == year
                          select new
                          {
                              li.AccountNo,
                              li.AdaAmount,
                              li.ArrearAmount,
                              li.BankName,
                              li.BankStatementID,
                              li.BasicPension,
                              li.CommutateAmount,
                              li.CreatedDate,
                              li.DPay,
                              li.GrossAmount,
                              li.LTC,
                              li.MedicalAmount,
                              li.Narration,
                              li.NetAmount,
                              li.OldAge,
                              li.OtherAmount,
                              li.OtherScheme,
                              li.PensionerName,
                              li.PPOID,
                              li.RecorveryAmount,
                              li.TaxAmount,
                              li.UPloadMonth,
                              li.Uploadyear                              
                          };


            foreach (var item in PenList)
            {
                BankStatement BS = new BankStatement();
                BS.AccountNo = item.AccountNo;
                BS.AdaAmount = Convert.ToString(item.AdaAmount);
                BS.ArrearAmount = Convert.ToString(item.ArrearAmount);
                BS.BankName = item.BankName;
                BS.BasicPension = Convert.ToString(item.BasicPension);
                BS.CommutateAmount = Convert.ToString(item.CommutateAmount);
                BS.DPay = Convert.ToString(item.DPay);
                BS.GrossAmount = Convert.ToString(item.GrossAmount);
                BS.LTC = Convert.ToString(item.LTC);
                BS.MedicalAmount = Convert.ToString(item.MedicalAmount);
                BS.Narration = item.Narration;
                BS.NetAmount = Convert.ToString(item.NetAmount);
                BS.OtherAmount = Convert.ToString(item.OtherAmount);
                BS.OtherScheme = item.OtherScheme;
                BS.PensionerName = item.PensionerName;
                BS.PPONumber = Convert.ToString(item.PPOID);
                BS.RecorveryAmount = Convert.ToString(item.RecorveryAmount);
                BS.TaxAmount = Convert.ToString(item.TaxAmount);
                BS.OldAge = item.BankStatementID.ToString();
                _PRM.Add(BS);
            }
            ViewData["BankStatement"] = _PRM;
            return View();
        }

        public int Save(String PPONUMBER, string Name, decimal BasicPension, decimal DPay, decimal LTCAmount, decimal AdaAmount, decimal MedicalAmount, decimal CommutationAmount, decimal RecoveryAmount, decimal ArrearAmount, decimal TaxAmount, decimal GrossAmount, decimal NetAmount, decimal AccountNo, string BankName,String Narration, int BankStatementId)
        {
            int returnvalue = 0;
            if (BankStatementId > 0)
            {
                tblBankStatement PRM = (from item in PE.tblBankStatements
                                      where item.BankStatementID == BankStatementId
                                      select item).FirstOrDefault();

                PRM.PPOID = PPONUMBER;
                PRM.PensionerName = Name;
                PRM.BasicPension = Convert.ToDecimal(BasicPension);
                PRM.DPay = Convert.ToDecimal(DPay);
                PRM.LTC = Convert.ToDecimal(LTCAmount);
                PRM.AdaAmount = Convert.ToDecimal(AdaAmount);
                PRM.MedicalAmount = Convert.ToDecimal(MedicalAmount);
                PRM.CommutateAmount = CommutationAmount;
                PRM.RecorveryAmount = Convert.ToDecimal(RecoveryAmount);
                PRM.ArrearAmount = Convert.ToDecimal(ArrearAmount);                                    
                PRM.TaxAmount = Convert.ToDecimal(TaxAmount);
                PRM.GrossAmount = Convert.ToDecimal(GrossAmount);
                PRM.NetAmount = Convert.ToDecimal(NetAmount);
                PRM.AccountNo = AccountNo.ToString();
                PRM.BankName = BankName;
                PRM.Narration = Narration;
                PE.SaveChanges();
                returnvalue = 1;
            }
            else
            {
                tblBankStatement PRM = new tblBankStatement();
                PRM.PPOID = PPONUMBER;
                PRM.PensionerName = Name;
                PRM.BasicPension = Convert.ToDecimal(BasicPension);
                PRM.DPay = Convert.ToDecimal(DPay);
                PRM.LTC = Convert.ToDecimal(LTCAmount);
                PRM.AdaAmount = Convert.ToDecimal(AdaAmount);
                PRM.MedicalAmount = Convert.ToDecimal(MedicalAmount);
                PRM.CommutateAmount = CommutationAmount;
                PRM.RecorveryAmount = Convert.ToDecimal(RecoveryAmount);
                PRM.ArrearAmount = Convert.ToDecimal(ArrearAmount);
                PRM.TaxAmount = Convert.ToDecimal(TaxAmount);
                PRM.GrossAmount = Convert.ToDecimal(GrossAmount);
                PRM.NetAmount = Convert.ToDecimal(NetAmount);
                PRM.AccountNo = AccountNo.ToString();
                PRM.BankName = BankName;
                PRM.Narration = Narration;
                PRM.UPloadMonth = DateTime.Today.Month;
                PRM.Uploadyear = DateTime.Today.Year;
                PRM.CreatedDate = DateTime.Today;
                PE.AddTotblBankStatements(PRM);
                PE.SaveChanges();
                returnvalue = 1;
            }
            return returnvalue;
        }


    }
}
