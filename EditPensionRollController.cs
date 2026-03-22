using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PensionCalculate.Models;
using System.Globalization;


namespace PensionCalculate.Controllers
{
    public class EditPensionRollController : Controller
    {
        //
        // GET: /EditPensionRoll/
        PensionNewSystemEntities PE = new PensionNewSystemEntities();
        public ActionResult PensionList()
        {
            return View();
        }

        [HttpPost]
        public ActionResult PensionList(String BankName, int Month, int year)
        {
            List<PensionRollModelNew> _PRM = new List<PensionRollModelNew>();            
            var PenList = from li in PE.tblPensionRoles
                          join U in PE.tbluserdetails on li.PPONumber equals U.PPOID
                          where li.BankName == BankName && li.PaidMonth == Month && li.PaidYear == year
                          select new
                          {
                              li.AccountNo,
                              li.AdaAmount,
                              li.AdaArrear,
                              li.BankName,
                              li.BasicPension,
                              li.CommutationAmount,
                              li.CreatedDate,
                              li.DCRG,
                              li.DCRGArrear,
                              li.FatherName,
                              li.LtcAmount,
                              li.MedicalAllowence,
                              li.Name,
                              li.NetPension,
                              li.OtherArrear,
                              li.PaidDate,
                              li.PaidMonth,
                              li.PaidYear,
                              li.PensionID,
                              li.PensionStatus,
                              li.PPONumber,
                              li.RecoveryAmount,
                              li.Remarks,
                              li.TaxAmount,
                              li.TotalAmount,
                              li.TotalCommutaion,
                              U.Designation,
                              U.PanNo,
                              U.IFSCCODE,
                              U.POC
                          };


            foreach (var item in PenList)
            {
                PensionRollModelNew PRM = new PensionRollModelNew();
                PRM.AccountNO = item.AccountNo;
                PRM.ADAAmount = item.AdaAmount.ToString();
                PRM.ADAArrear = item.AdaArrear.ToString();
                PRM.BankName = item.BankName;
                PRM.BasicPension = item.POC == 3 ? "0" : item.BasicPension.ToString();
                PRM.commutationAmount = item.CommutationAmount.ToString();
                PRM.TotalCommutation = item.TotalCommutaion.ToString();
                PRM.Taxamount = item.TaxAmount.ToString();
                PRM.Remarks = item.Remarks;
                PRM.RecoveryAmount = item.RecoveryAmount.ToString();
                PRM.PPONumber = item.PPONumber.ToString();
                PRM.OtherArrear = item.OtherArrear.ToString();
                PRM.Netpension = item.NetPension.ToString();
                PRM.Name = item.Name;
                PRM.MedicalAllowence = item.MedicalAllowence.ToString();
                PRM.LTCAmount = item.LtcAmount.ToString();
                PRM.familyPension = item.POC == 3 ? item.BasicPension.ToString() : "0";
                PRM.designation = item.POC == 3 ? "wife/Husband Of :" + item.Name : item.Designation;
                PRM.panNo = item.PanNo;
                PRM.year = Convert.ToInt32(item.PaidYear);
                PRM.Month = Convert.ToInt32(item.PaidMonth);
                PRM.PensionID = item.PensionID;
                PRM.TotalAmount = item.TotalAmount.ToString();
                _PRM.Add(PRM);
            }
            ViewData["PensionRoll"] = _PRM;
            return View();
        }

        public int Save(String PPONUMBER, string Name, decimal BasicPension, decimal FamilyPension, decimal ADAAmount, decimal MedicalAllounce, decimal LTCAmount, decimal DCRGARREAR, decimal ADAArrear, decimal OtherArrear, decimal NetPension, decimal TaxAmount, decimal RecoveryAmount, decimal CommutationAmount, decimal TotalAmount, String Remarks, string BankName, int PensionID, int Month, int year,string Paiddate,string CreatedDate)
        {
            int returnvalue = 0;
            DateTime _PaidDate = Paiddate==""?DateTime.Today: Convert.ToDateTime(DateTime.ParseExact(Paiddate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            DateTime _CreatedDate = CreatedDate==""?DateTime.Today: Convert.ToDateTime(DateTime.ParseExact(CreatedDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            if (PensionID > 0)
            {
                tblPensionRole PRM = (from item in PE.tblPensionRoles
                                      where item.PensionID == PensionID
                                      select item).FirstOrDefault();

                
                PRM.AdaAmount = Convert.ToDecimal(ADAAmount);
                PRM.AdaArrear = Convert.ToDecimal(ADAArrear);
                PRM.BasicPension = Convert.ToDecimal(BasicPension.ToString() == "0" ? FamilyPension : BasicPension);
                PRM.DCRGArrear = Convert.ToDecimal(DCRGARREAR);
                PRM.LtcAmount = Convert.ToDecimal(LTCAmount);
                PRM.MedicalAllowence = Convert.ToDecimal(MedicalAllounce);
                PRM.Name = Name;
                PRM.NetPension = Convert.ToDecimal(NetPension);
                PRM.OtherArrear = Convert.ToDecimal(OtherArrear);
                PRM.PaidDate = _PaidDate;
                PRM.PaidMonth = Month;
                PRM.PaidYear = year;
                PRM.CreatedDate = _CreatedDate;    
                PRM.RecoveryAmount = Convert.ToDecimal(RecoveryAmount);
                PRM.CommutationAmount = Convert.ToDecimal(CommutationAmount);
                PRM.TaxAmount = Convert.ToDecimal(TaxAmount);
                PRM.TotalAmount = Convert.ToDecimal(TotalAmount);
                PRM.BankName = BankName;
                PRM.Remarks = Remarks;                                     
                PE.SaveChanges();
                returnvalue = 1;
            }
            else
            {                

                tbluserdetail U = (from ite in PE.tbluserdetails
                                   where ite.PPOID == PPONUMBER
                                   select ite
                                       ).FirstOrDefault();

                tblPensionRole PRM = new tblPensionRole();
                PRM.PPONumber = PPONUMBER;
                PRM.AdaAmount = Convert.ToDecimal(ADAAmount);
                PRM.AdaArrear = Convert.ToDecimal(ADAArrear);
                PRM.BasicPension = Convert.ToDecimal(U.POC==3 ? FamilyPension:BasicPension);
                PRM.DCRGArrear = Convert.ToDecimal(DCRGARREAR);
                PRM.LtcAmount = Convert.ToDecimal(LTCAmount);
                PRM.MedicalAllowence = Convert.ToDecimal(MedicalAllounce);
                PRM.Name = Name;
                PRM.NetPension = Convert.ToDecimal(NetPension);
                PRM.OtherArrear = Convert.ToDecimal(OtherArrear);                                      
                PRM.RecoveryAmount = Convert.ToDecimal(RecoveryAmount);
                PRM.CommutationAmount = Convert.ToDecimal(CommutationAmount);
                PRM.TaxAmount = Convert.ToDecimal(TaxAmount);
                PRM.TotalAmount = Convert.ToDecimal(TotalAmount);
                PRM.BankName = BankName;
                PRM.Remarks = Remarks;                
                PRM.PensionStatus = 2;
                PRM.PaidDate = _PaidDate;
                PRM.PaidMonth = Month;
                PRM.PaidYear = year;
                PRM.CreatedDate = _CreatedDate;
                PE.AddTotblPensionRoles(PRM);                        
                PE.SaveChanges();
                returnvalue = 1;
            }
            return returnvalue;
        }

    }             

}
