using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Configuration;
using PensionCalculate.Models;
using System.Globalization;

namespace PensionCalculate.Controllers
{
    public class CustomisedPensionrollController : Controller
    {
        string str = ConfigurationManager.ConnectionStrings["PensionConnection"].ConnectionString;
        PensionNewSystemEntities PE = new PensionNewSystemEntities();

        //
        // GET: /CustomisedPensionroll/

        public ActionResult PensionRoll()
        {
            return View();
        }

        [HttpPost]
        public ActionResult PensionRoll(String PPO, int days, string BankName,int? Month,int? Year)
        {            
            int month = 0;
            int year2 = 0;
            string Remarks = string.Empty;
            string RemarksNew = string.Empty;
            decimal savingLimit = 0;

            string date = Month + "/" + 01 + "/" + Year;
            DateTime _Date = Convert.ToDateTime(date);
            _Date = _Date.AddMonths(1).AddDays(-1);
            int _Da = _Date.Day;
            //if (_Date.Day == 1 && _Date.Month == 1)
            //{
            //    month = 12;
            //    year2 = _Date.Year - 1;

            //    string bank = BankName == "0" ? "" : ", for the bank " + BankName;

            //    Remarks = days+"days Pension with" + bank;
            //    ViewBag.MonthYear = Remarks;
            //}
            //else if (_Date.Day == 1)
            //{
            //    month = _Date.Month - 1;
            //    year2 = _Date.Year;
            //    string bank = BankName == "0" ? "" : ", for the bank " + BankName;
            //    Remarks = days + "days Pension with" + bank;
            //    ViewBag.MonthYear = Remarks;
            //}
            //else
            //{
                month = _Date.Month;
                year2 = _Date.Year;
                string bank = BankName == "0" ? "" : ", for the bank " + BankName;
                Remarks = days + "days Pension with" + bank;
                ViewBag.MonthYear = Remarks;
           // }
            DateTime currentdadate = DateTime.MinValue;
            int currentda = 0;

            // For Both Type Previous and current
            var _PensionRoll = from _pension in PE.tbluserdetails
                               where _pension.IsPensionallow == 1 && _pension.BankName == (BankName == "0" ? _pension.BankName : BankName) && _pension.PPOID  == PPO                                   
                               select new
                               {
                                  _pension.PPOID,
                                  Name = _pension.Name,
                                  _pension.WifeName,
                                  _pension.Designation,
                                  _pension.DDOConcern,
                                  _pension.NetPension,
                                  _pension.LastDa,
                                  _pension.LastDADate,
                                  _pension.MedicalAllowence,
                                  _pension.DCRG,
                                  _pension.DCRGStatus,                                       
                                  _pension.LastPay,
                                  _pension.Halfyearly,
                                  _pension.DOB,
                                  _pension.IsSavingAllow,
                                  _pension.SavingAmount,
                                  _pension.SavingTodate,
                                  _pension.DOR,
                                  _pension.CurrentDa,                                       
                                  _pension.DOE,
                                  _pension.VoluntaryRetirementdate,
                                  _pension.RetirementTypedate,
                                  _pension.CommutationPensionMonthly,
                                  _pension.CumatationPension,
                                  _pension.POC,
                                  _pension.BasicPensionEndDate,
                                  _pension.NetFamilyPension,
                                  _pension.DOIPPO,
                                  _pension.BasicPensionStatus,
                                  _pension.RetireButNotPPoIssue,
                                  _pension.CommutationStartDate,
                                  _pension.DateOfRestoration,
                                  _pension.BankName,
                                  _pension.AccountNo,
                                  _pension.CommutationStatus,
                                  _pension.IFSCCODE,
                                  _pension.PanNo                                       

                             };

                List<PensionRollModel> _PensionRollModel = new List<PensionRollModel>();
                PensionNewSystemEntities PR = new PensionNewSystemEntities();
                foreach (var Item in _PensionRoll)
                {
                    var CurrentDA = (from daitem in PE.tblDas
                                     where daitem.DateOfRate.Value.Year == Item.RetireButNotPPoIssue.Value.Year
                                     orderby daitem.DateOfRate descending
                                     select daitem).Take(1);

                    foreach (var item in CurrentDA)
                    {
                        currentda = (item.DaRate.Value);
                        currentdadate = Convert.ToDateTime(item.DateOfRate);

                    }

                    //////////////////////////

                    string dastartdate = "01/01/" + Item.RetireButNotPPoIssue.Value.Year;
                    string dasMiddate = "07/01/" + Item.RetireButNotPPoIssue.Value.Year;
                    DateTime _dastartdate = Convert.ToDateTime(dastartdate);
                    DateTime _dasMiddate = Convert.ToDateTime(dasMiddate);
                    DateTime ADADate = DateTime.MinValue;
                    DateTime _dor = DateTime.MinValue;
                    int ADANEW = 0;

                    var DA = from daitem in PE.tblDas
                             where daitem.DateOfRate.Value.Year == Item.RetireButNotPPoIssue.Value.Year
                             select daitem;

                    _dor = Item.RetireButNotPPoIssue.Value;

                    int i = 0;
                    int _DaCount = DA.Count();
                    if (_DaCount > 0)
                    {
                        foreach (var item in DA)
                        {
                            if (_DaCount > 1)
                            {
                                if (_dor >= _dastartdate && _dor < _dasMiddate)
                                {
                                    ADANEW = item.DaRate.Value;
                                    break;
                                }
                                if (i == 1)
                                {
                                    if (_dor >= _dasMiddate)
                                    {
                                        ADANEW = item.DaRate.Value;
                                        break;
                                    }
                                }
                                i = 1;
                            }
                            else
                            {
                                if (_dor >= _dastartdate && _dor < _dasMiddate)
                                {
                                    ADANEW = item.DaRate.Value;
                                    break;
                                }
                                else
                                {
                                    ADANEW = item.DaRate.Value;
                                    break;
                                }
                            }
                        }
                    }
                    ViewBag.Currentda = ADANEW + "%";
                    /////////////////////////

                    decimal calculatedAmount;
                    int familypension = 0;
                    string PensionerName = string.Empty;
                    if (Item.POC == 3 && _Date > Item.BasicPensionEndDate)
                    {
                        calculatedAmount = Item.NetFamilyPension.Value;
                        PensionerName = Item.WifeName;
                        familypension = 1;
                    }
                    else
                    {
                        calculatedAmount = Item.NetPension.Value;
                        PensionerName = Item.Name;
                    }

                    if (Item.POC == 3)
                    {
                        PensionerName = Item.WifeName;
                    }
                    else
                    {
                        PensionerName = Item.Name;
                    }

                    int CommtationNo = 0;
                    CommtationNo = 14 - Item.DOIPPO.Value.AddMonths(-1).Month;

                    int Age = DateTime.Today.Year - Item.DOB.Value.Year;
                    decimal _tax = 0;

                    String NetPen = string.Empty;
                    decimal YearlyPension = 0;
                    decimal Amount = 0;
                    NetPen = Convert.ToString((calculatedAmount + (calculatedAmount * ADANEW) / 100) + Item.MedicalAllowence);
                    YearlyPension = (Convert.ToDecimal(NetPen) * CommtationNo);
                    if (Item.IsSavingAllow == 1 && Item.SavingTodate > _Date)
                    {
                        if (Item.SavingAmount > savingLimit)
                        {
                            YearlyPension = YearlyPension - savingLimit;
                        }
                        else
                        {
                            YearlyPension = YearlyPension - Item.SavingAmount.Value;
                        }
                    }

                    Amount = YearlyPension;
                    _tax = 0;
                    var TaxListAgeWise = from tax in PE.tblTaxes
                                         where Age >= tax.FromAge && Age < tax.TOAge
                                         orderby tax.AmountTo descending
                                         select new { tax.Amount, tax.AmountTo, tax.Tax };
                    if (Amount > 250000)
                    {
                        foreach (var item in TaxListAgeWise)
                        {
                            decimal taxableAmount = 0;
                            if (Amount > item.Amount && Amount <= item.AmountTo)
                            {
                                taxableAmount = Amount - item.Amount.Value;
                                Amount = Amount - taxableAmount;
                                if (item.Tax.Value > 0)
                                {
                                    _tax = _tax + (taxableAmount * item.Tax.Value) / 100;
                                }
                            }
                        }
                    }
                    _tax = _tax / CommtationNo;
                    if (_tax > 0)
                    {
                        _tax = _tax * days / _Da;
                    }

                    PensionRollModel PRM = new PensionRollModel();
                    PRM.ADAAmount = Convert.ToString(Math.Round((Convert.ToDecimal((calculatedAmount * ADANEW) / 100)*days/_Da), MidpointRounding.AwayFromZero));
                    PRM.ADAArrear = "0";
                    if (Item.POC == 3)
                    {
                        PRM.BasicPension = "0";
                        PRM.familyPension = Convert.ToString(Math.Round((Convert.ToDecimal(calculatedAmount * days) / _Da), MidpointRounding.AwayFromZero));
                    }
                    else
                    {
                        PRM.BasicPension = Convert.ToString(Math.Round((Convert.ToDecimal(calculatedAmount * days) / _Da), MidpointRounding.AwayFromZero));                        
                        PRM.familyPension = "0";
                    }

                    PRM.CurrentPPO = "0";
                    PRM.DCRGArrear = "0";
                    PRM.DCRG = "0";
                    PRM.designation = Item.POC == 3 ? "wife/Husband Of :" + Item.Name : Item.Designation;
                    PRM.TotalCommutation = "0";
                    PRM.DCOconcern = Item.DDOConcern;
                    PRM.LTCAmount = "0";
                    PRM.MedicalAllowence = Convert.ToString(Math.Round((Convert.ToDecimal(Item.MedicalAllowence * days) / _Da), MidpointRounding.AwayFromZero));
                    PRM.Name = PensionerName;
                    PRM.Netpension = Convert.ToString(Math.Round(Convert.ToDecimal(Convert.ToDecimal(PRM.BasicPension) +Convert.ToDecimal(PRM.familyPension)+Convert.ToDecimal(PRM.ADAAmount) + Convert.ToDecimal(PRM.MedicalAllowence) + Convert.ToDecimal(PRM.DCRG) + Convert.ToDecimal(PRM.TotalCommutation) + Convert.ToDecimal(PRM.LTCAmount) + Convert.ToDecimal(PRM.OtherArrear) + Convert.ToDecimal(PRM.DCRGArrear) + Convert.ToDecimal(PRM.ADAArrear)), MidpointRounding.AwayFromZero));

                    PRM.PPONumber = Item.PPOID.ToString();
                    PRM.RecoveryAmount = "0";
                    PRM.Taxamount = (Math.Round(_tax, MidpointRounding.AwayFromZero)).ToString();
                    PRM.commutationAmount = "0";
                    PRM.DOR = Convert.ToDateTime(Item.DOR).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.DOR).ToString("dd/MM/yyyy");
                    PRM.DOE = Convert.ToDateTime(Item.DOE).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.DOE).ToString("dd/MM/yyyy");
                    PRM.VoluntaryDate = Convert.ToDateTime(Item.VoluntaryRetirementdate).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.VoluntaryRetirementdate).ToString("dd/MM/yyyy");
                    PRM.Compulsorydate = Convert.ToDateTime(Item.RetirementTypedate).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.RetirementTypedate).ToString("dd/MM/yyyy");
                    PRM.OtherArrear = "0";
                    PRM.BankName = Item.BankName;
                    PRM.AccountNO = Convert.ToString(Item.AccountNo) == "" ? "" : "`" + Item.AccountNo;
                    PRM.TotalAmount = Convert.ToString(Convert.ToDecimal(PRM.Netpension) - (Convert.ToDecimal(PRM.Taxamount) + Convert.ToDecimal(PRM.RecoveryAmount) + Convert.ToDecimal(PRM.commutationAmount)));
                    PRM.Remarks = Remarks + " Pension provided with " + Item.LastDa + " DA";
                    PRM.Month = _Date.Month;
                    PRM.year = _Date.Year;
                    PRM.BasicPensionStatus = Item.BasicPensionStatus.Value;
                    PRM.IFSCCode = Item.IFSCCODE;
                    PRM.panNo = Item.PanNo;
                    PRM.PensionStatus = 3; // These indicate this Pension is Customised pension
                    _PensionRollModel.Add(PRM);

                }
                ViewData["PensionRoll"] = _PensionRollModel;
                TempData["PensionRoll"] = _PensionRollModel;
                                   
            return View();
        }

        public int FinalSave()
        {            
            int returnvalue = 0;                         

                    var _P = TempData["PensionRoll"] as List<PensionRollModel>;                    
                    foreach (var Item in _P)
                    {                        
                        tblPensionRole PRM = new tblPensionRole();
                        PRM.AdaAmount = Convert.ToDecimal(Item.ADAAmount);
                        PRM.AdaArrear = Convert.ToDecimal(Item.ADAArrear);
                        PRM.BasicPension = Convert.ToDecimal(Item.BasicPension == "0" ? Item.familyPension : Item.BasicPension);
                        PRM.CreatedDate = DateTime.Now;
                        PRM.DCRGArrear = Convert.ToDecimal(Item.DCRGArrear);
                        PRM.FatherName = Item.designation;
                        PRM.LtcAmount = Convert.ToDecimal(Item.LTCAmount);
                        PRM.MedicalAllowence = Convert.ToDecimal(Item.MedicalAllowence);
                        PRM.Name = Item.Name;
                        PRM.NetPension = Convert.ToDecimal(Item.Netpension);
                        PRM.OtherArrear = Convert.ToDecimal(Item.OtherArrear);
                        PRM.PaidDate = DateTime.Today;
                        PRM.PaidMonth = Item.Month;
                        PRM.PaidYear = Item.year;
                        PRM.PPONumber = Item.PPONumber;
                        PRM.RecoveryAmount = Convert.ToDecimal(Item.RecoveryAmount);
                        PRM.CommutationAmount = Convert.ToDecimal(Item.commutationAmount);
                        PRM.TaxAmount = Convert.ToDecimal(Item.Taxamount);
                        PRM.TotalAmount = Convert.ToDecimal(Item.TotalAmount);
                        PRM.BankName = Item.BankName;
                        PRM.Remarks = Item.Remarks;
                        PRM.TotalCommutaion = Convert.ToDecimal(Item.TotalCommutation);
                        PRM.DCRG = Convert.ToDecimal(Item.DCRG);
                        PRM.AccountNo = Item.AccountNO;
                        PRM.PensionStatus = Item.PensionStatus;
                        PE.AddTotblPensionRoles(PRM);                        
                    }
                    PE.SaveChanges();
                    returnvalue = 1;
                
            return returnvalue;
        }
    }
}
