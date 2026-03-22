using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PensionCalculate.Models;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using Newtonsoft.Json;

namespace PensionCalculate.Controllers
{
    public class MasterController : Controller
    {
        //
        // GET: /Master/
        string str = ConfigurationManager.ConnectionStrings["PensionConnection"].ConnectionString;
        SqlConnection con = null;
        static string[] PPONolistPrevious;
        static string[] PPONolistLIfe;
        static string[] PPONolistDCRG;
        static string[] PPONolistDiffBPFP;
        SqlCommand cmd = null;
        DataSet ds = new DataSet();
        List<NextMonthTaxSaving> _nm = new List<NextMonthTaxSaving>();
        PensionNewSystemEntities PE = new PensionNewSystemEntities();
        public ActionResult PPoStatus(int? id)
        {

            List<AppSetting> _LTCModel = new List<AppSetting>();
            var LTCList = from List in PE.App_Settings                          
                          select List;

            foreach (var item in LTCList)
            {
                AppSetting LM = new AppSetting();
                LM.AppKey = item.AppKey;
                LM.AppValue = item.Value;
                LM.Description = item.Description;
                LM.Id = item.Id;
                LM.Type = item.Type;
                _LTCModel.Add(LM);
            }
            ViewData["AppSetting"] = _LTCModel;

            if (id > 0)
            {
                var LTCValue = from item in PE.App_Settings
                               where item.Id == id
                               select item;

                AppSetting LM = new AppSetting();
                foreach (var OA in LTCValue)
                {
                    LM.AppKey = OA.AppKey;
                    LM.AppValue = OA.Value;
                    LM.Description = OA.Description;
                    LM.Type = OA.Type;
                    LM.Id = LM.Id;                    
                }
                return View(LM);
            }            
            return View();
        }

        [HttpPost]
        public ActionResult PPoStatus(AppSetting AS)
        {            
            if (AS.Id > 0)
            {
                App_Settings LC = (from _item in PE.App_Settings
                                 where _item.Id == AS.Id
                                 select _item).FirstOrDefault();

                LC.Id = AS.Id;
                LC.AppKey = AS.AppKey;
                LC.Description = AS.Description;
                LC.Type = AS.Type;
                LC.Value = AS.AppValue;                
                PE.SaveChanges();

            }
            else
            {

                App_Settings LC = new App_Settings();
                LC.AppKey = AS.AppKey;
                LC.Description = AS.Description;
                LC.Type = AS.Type;
                LC.Value = AS.AppValue;                
                PE.AddToApp_Settings(LC);
                PE.SaveChanges();
            }
            return RedirectPermanent("PPoStatus");
        }

        public int DeletePPO(int? ID)
        {
            Int32 DeleteStatus = 0;
            if (ID > 0)
            {
                App_Settings LC = (from _item in PE.App_Settings
                             where _item.Id == ID
                             select _item).FirstOrDefault();

                PE.DeleteObject(LC);
                PE.SaveChanges();
            }
            return DeleteStatus;
        }




        /// Compare last month pension role
        /// 

        public ActionResult PensionRole()
        {
            FillBank();
            GetPreviosPPO();
            return View();
        }

        [HttpPost]
        public ActionResult PensionRole(string Date, string Bankname, int InsertType, string ppono)
        {
            Bankname = Bankname == "" ? "0" : Bankname;
            string PpoNo = string.Empty;
            DateTime validamay = Convert.ToDateTime("05/01/2018");
            DateTime RevisedDaDateDA = Convert.ToDateTime("01/01/2016");
            ViewBag.Date = Date;
            int month = 0, year2 = 0, currentda = 0, currentdaRevised = 0;

            int CCTax = GetccValue();
            string Remarks = string.Empty, RemarksNew = string.Empty;

            decimal savingLimit = GetSavingLimit();

            DateTime _Date = CommanFunction.ConvertStringToDate(Date);
            string bank = Bankname == "0" ? string.Empty : ", for the bank " + Bankname;
            if (_Date.Month == 1 && InsertType == 0)
            {
                month = 12;
                year2 = _Date.Year - 1;
                Remarks = _Date.AddMonths(-1).ToString("MMM") + " - " + year2 + bank;
            }
            else if (_Date.Month > 1 && InsertType == 0)
            {
                month = _Date.Month - 1;
                year2 = _Date.Year;
                Remarks = _Date.AddMonths(-1).ToString("MMM") + " - " + year2 + bank;
            }
            else
            {
                month = _Date.Month;
                year2 = _Date.Year;
                Remarks = _Date.ToString("MMM") + " - " + year2 + bank;
            }
            ViewBag.MonthYear = Remarks;

            DateTime currentdadate = DateTime.MinValue;

            var CurrentDA = (from daitem in PE.tblDas
                             orderby daitem.DateOfRate descending
                             select daitem).Take(1);

            foreach (var item in CurrentDA)
            {
                currentda = (item.DaRate.Value);
                currentdadate = Convert.ToDateTime(item.DateOfRate);
                ViewBag.Currentda = currentda + "%";
            }

            DateTime currentdadateRevised = DateTime.MinValue;

            var _CurrentDARevised = (from daitem in PE.tblDaReviseds
                                     orderby daitem.DateOfRate descending
                                     select daitem).Take(1);

            foreach (var item in _CurrentDARevised)
            {
                currentdaRevised = (item.DaRate.Value);
                currentdadateRevised = Convert.ToDateTime(item.DateOfRate);
            }

            // For Both Type Previous and current
            #region All
            if (InsertType == 0)
            {
                if (checkRecordExist(month, year2, InsertType) == 0)
                {
                    // Call Last Month Previous PPO
                    GetLastMonthPPOList(month - 1, year2);
                    GetPPOLastMonthDiffBPADAFP(month - 1, year2);
                    ViewBag.Month = month - 1;
                    ViewBag.year = year2;
                    var _PensionRoll = from _pension in PE.tbluserdetails                                                                              
                                      join LP in PE.tblPensionRoleLastMonths on _pension.PPOID equals LP.PPONumber into temp
                                       from LP in temp.DefaultIfEmpty()
                                       from OT in PE.tblOtherArrears.Where(x => x.ArrearDate.Value.Month == month && x.ArrearDate.Value.Year == year2 && x.PPONumber == _pension.PPOID && x.Status == 1).DefaultIfEmpty()
                                       from R in PE.tblRecoveries.Where(y => y.RecoveryStatus == 1 && (y.RecoveryAmount.Value - y.BalanceAmount) > 0 && y.RecoveryDate < _Date && y.PPONumber == _pension.PPOID).DefaultIfEmpty()
                                       from t in PE.tblNextmonthTaxes.Where(m => m.PPONUMBER == _pension.PPOID && m.TaxDate > _Date).DefaultIfEmpty()
                                       from Re in PE.tblRelativeDetails.Where(m => m.PPONUMBER == _pension.PPOID).DefaultIfEmpty()
                                       from P in PE.tblPensionStops.Where(s => s.PPOID == _pension.PPOID && s.Status == 0 && s.EndDate < _Date).DefaultIfEmpty()
                                       from A in PE.tblAdditionalIncomes.Where(s => s.PPONumber == _pension.PPOID && _Date <= s.TaxEndDate).DefaultIfEmpty()
                                       where _pension.IsPensionallow == 1 && _pension.DOIPPO < _Date && _pension.BankName == (Bankname == "0" ? _pension.BankName : Bankname)
                                       orderby _pension.PPOID.Length, _pension.PPOID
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
                                           _pension.ISMedicalAllowence,
                                           _pension.DCRG,
                                           _pension.DCRGStatus,
                                           //  LTCStatus = rt.Status,
                                           //  LTCDate = rt.CreatedDate,
                                           _pension.LastPay,
                                           _pension.Halfyearly,
                                           _pension.DOB,
                                           _pension.IsSavingAllow,
                                           _pension.SavingAmount,
                                           _pension.SavingTodate,
                                           _pension.DOR,
                                           _pension.CurrentDa,
                                           OtherArrearstatus = OT.Status,
                                           Otherarrear = OT.ArrearAmount,
                                           OtherArrearDate = OT.ArrearDate,
                                           RecoveryAmount = R.InstallmentAmount,
                                           RecoveryStatus = R.RecoveryStatus,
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
                                           _pension.PanNo,
                                           t.Tax,
                                           t.TaxDate,
                                           _pension.ISBankPPO,
                                           Re.RelativeName,
                                           Re.Relation,
                                           Re.Share,
                                           Re.RBankName,
                                           Re.RAccountNo,
                                           Re.RPanno,
                                           Re.RIFSCCODE,
                                           Re.Status,
                                           Reltivebirthdate = Re.DOB,
                                           Re.IsMarried,
                                           Re.PendingPensionPeriod,
                                           Re.NextLastPensionDate,
                                           _pension.IsCumatationPension,
                                           LifeStartDate = P.StartDate,
                                           LifeEndDate = P.EndDate,
                                           _pension.IsRevised,
                                           A.TaxRate,
                                           A.TaxEndDate,
                                           _pension.WifePanNumber,
                                           _pension.Reminder,
                                           oldPPONo = LP.PPONumber,
                                           oldADaAmount = LP.AdaAmount,
                                           oldAdaArrear = LP.AdaArrear,
                                           oldBasicPension = LP.BasicPension,
                                           oldCommutationAmount = LP.CommutationAmount,
                                           oldMedicalAllowence = LP.MedicalAllowence,
                    
                                           oldName = LP.Name,
                                           oldNetPension = LP.NetPension,
                                           oldOtherArrear = LP.OtherArrear,
                    
                                           oldRecoveryAmount = LP.RecoveryAmount,
                                           oldTaxAmount = LP.TaxAmount,
                                           oldTotalAmount = LP.TotalAmount,
                                           oldStatus = LP.Status,
                                           oldRemarks=LP.Remarks,
                                           OldCreatedDate=LP.CreateDate
                                       };

                    var _PensionRollRight = from LP2 in PE.tblPensionRoleLastMonths
                                            join _pension in PE.tbluserdetails on LP2.PPONumber equals _pension.PPOID into temp
                                            from _pension in temp.DefaultIfEmpty()
                                       from OT in PE.tblOtherArrears.Where(x => x.ArrearDate.Value.Month == month && x.ArrearDate.Value.Year == year2 && x.PPONumber == LP2.PPONumber && x.Status == 1).DefaultIfEmpty()
                                       from R in PE.tblRecoveries.Where(y => y.RecoveryStatus == 1 && (y.RecoveryAmount.Value - y.BalanceAmount) > 0 && y.RecoveryDate < _Date && y.PPONumber == LP2.PPONumber).DefaultIfEmpty()
                                       from t in PE.tblNextmonthTaxes.Where(m => m.PPONUMBER == LP2.PPONumber && m.TaxDate > _Date).DefaultIfEmpty()
                                       from Re in PE.tblRelativeDetails.Where(m => m.PPONUMBER == LP2.PPONumber).DefaultIfEmpty()
                                       from P in PE.tblPensionStops.Where(s => s.PPOID == LP2.PPONumber && s.Status == 0 && s.EndDate < _Date).DefaultIfEmpty()
                                       from A in PE.tblAdditionalIncomes.Where(s => s.PPONumber == LP2.PPONumber && _Date <= s.TaxEndDate).DefaultIfEmpty()
                                           where _pension.BankName == (Bankname == "0" ? _pension.BankName : Bankname)                                           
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
                                               _pension.ISMedicalAllowence,
                                               _pension.DCRG,
                                               _pension.DCRGStatus,
                                               //  LTCStatus = rt.Status,
                                               //  LTCDate = rt.CreatedDate,
                                               _pension.LastPay,
                                               _pension.Halfyearly,
                                               _pension.DOB,
                                               _pension.IsSavingAllow,
                                               _pension.SavingAmount,
                                               _pension.SavingTodate,
                                               _pension.DOR,
                                               _pension.CurrentDa,
                                               OtherArrearstatus = OT.Status,
                                               Otherarrear = OT.ArrearAmount,
                                               OtherArrearDate = OT.ArrearDate,
                                               RecoveryAmount = R.InstallmentAmount,
                                               RecoveryStatus = R.RecoveryStatus,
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
                                               _pension.PanNo,
                                               t.Tax,
                                               t.TaxDate,
                                               _pension.ISBankPPO,
                                               Re.RelativeName,
                                               Re.Relation,
                                               Re.Share,
                                               Re.RBankName,
                                               Re.RAccountNo,
                                               Re.RPanno,
                                               Re.RIFSCCODE,
                                               Re.Status,
                                               Reltivebirthdate = Re.DOB,
                                               Re.IsMarried,
                                               Re.PendingPensionPeriod,
                                               Re.NextLastPensionDate,
                                               _pension.IsCumatationPension,
                                               LifeStartDate = P.StartDate,
                                               LifeEndDate = P.EndDate,
                                               _pension.IsRevised,
                                               A.TaxRate,
                                               A.TaxEndDate,
                                               _pension.WifePanNumber,
                                               _pension.Reminder,
                                               oldPPONo = LP2.PPONumber,
                                               oldADaAmount = LP2.AdaAmount,
                                               oldAdaArrear = LP2.AdaArrear,
                                               oldBasicPension = LP2.BasicPension,
                                               oldCommutationAmount = LP2.CommutationAmount,
                                               oldMedicalAllowence = LP2.MedicalAllowence,

                                               oldName = LP2.Name,
                                               oldNetPension = LP2.NetPension,
                                               oldOtherArrear = LP2.OtherArrear,

                                               oldRecoveryAmount = LP2.RecoveryAmount,
                                               oldTaxAmount = LP2.TaxAmount,
                                               oldTotalAmount = LP2.TotalAmount,
                                               oldStatus = LP2.Status,
                                               oldRemarks = LP2.Remarks,
                                               OldCreatedDate=LP2.CreateDate
                                           };


                    //var _PensionRoll = _PensionRollLeft.Union(_PensionRollRight);
                    
                    List<PensionRollModel> _PensionRollModel = new List<PensionRollModel>();
                    PensionNewSystemEntities PR = new PensionNewSystemEntities();
                    int srno = 1;
                    foreach (var Item in _PensionRoll)
                    {                        
                        decimal calculatedAmount = 0;
                        int familypension = 0, PensionRound = 0, LifeCertificateMonth = 0, Extramonth = 0, Totalmonth = 0, CommtationNo = 0;
                        string PensionerName = string.Empty, _BankName = string.Empty, AccountNo = string.Empty, PanNo = string.Empty, IFSCCODe = string.Empty;

                        int FamilyDays = 0, BasicDays = 0, days = 0;
                        if (Item.BasicPensionEndDate.Value.Day >= 1 && Item.BasicPensionEndDate.Value.Day <= 29 && Item.BasicPensionEndDate.Value.Month == _Date.AddMonths(-1).Month && Item.BasicPensionEndDate.Value.Year == _Date.AddMonths(-1).Year && Item.BasicPensionEndDate.Value.Month != 2)
                        {
                            DateTime lastmonthdate = _Date.AddMonths(-1);
                            days = DateTime.DaysInMonth(lastmonthdate.Year, lastmonthdate.Month);
                            if (Item.POC == 3)
                                FamilyDays = days - Item.BasicPensionEndDate.Value.Day;

                            BasicDays = days - FamilyDays;
                        }
                        if (Item.BasicPensionEndDate.Value.Day >= 1 && Item.BasicPensionEndDate.Value.Day < 28 && Item.BasicPensionEndDate.Value.Month == _Date.AddMonths(-1).Month && Item.BasicPensionEndDate.Value.Year == _Date.AddMonths(-1).Year && Item.BasicPensionEndDate.Value.Month == 2)
                        {
                            DateTime lastmonthdate = _Date.AddMonths(-1);
                            days = DateTime.DaysInMonth(Item.BasicPensionEndDate.Value.Year, Item.BasicPensionEndDate.Value.Month);
                            if (Item.POC == 3)
                                FamilyDays = days - Item.BasicPensionEndDate.Value.Day;

                            BasicDays = days - FamilyDays;
                        }

                        if (string.IsNullOrEmpty(Item.RelativeName))
                        {
                            if (Item.POC == 3 && _Date.AddMonths(-1) > Item.BasicPensionEndDate)
                            {
                                calculatedAmount = Item.NetFamilyPension.Value;
                                familypension = 1;
                            }
                            else
                                calculatedAmount = Item.NetPension.Value;

                            PensionerName = Item.POC == 3 ? Item.WifeName : Item.Name;
                            _BankName = Item.BankName;
                            AccountNo = Convert.ToString(Item.AccountNo) == string.Empty ? string.Empty : "`" + Item.AccountNo;
                            PanNo = Item.POC == 3 ? Item.WifePanNumber : Item.PanNo;
                            IFSCCODe = Item.IFSCCODE;
                            PensionRound = 1;
                        }
                        else if (Item.Status == 1 && (DateTime.Today.Year - Item.Reltivebirthdate.Value.Year) <= 25 && _Date <= Item.NextLastPensionDate && (Item.Relation == 4 || Item.Relation == 5) && Item.IsMarried == 0)
                        {
                            if (Item.POC == 3 && _Date > Item.BasicPensionEndDate)
                            {
                                calculatedAmount = Math.Round(Convert.ToDecimal((Item.NetFamilyPension.Value * Convert.ToDecimal(Item.Share)) / 100), MidpointRounding.AwayFromZero);
                                familypension = 1;
                            }
                            else
                                calculatedAmount = Math.Round(Convert.ToDecimal((Item.NetPension.Value * Convert.ToDecimal(Item.Share)) / 100), MidpointRounding.AwayFromZero);

                            if (Item.PendingPensionPeriod == null)
                                PensionRound = 1;
                            else
                                PensionRound = Item.PendingPensionPeriod.Value + 1;
                        }
                        else if (Item.Status == 1 && Item.Relation != 5 && Item.Relation != 4)
                        {
                            if (Item.POC == 3 && _Date > Item.BasicPensionEndDate)
                            {
                                calculatedAmount = Math.Round(Convert.ToDecimal((Item.NetFamilyPension.Value * Convert.ToDecimal(Item.Share)) / 100), MidpointRounding.AwayFromZero);
                                familypension = 1;
                            }
                            else
                                calculatedAmount = Math.Round(Convert.ToDecimal((Item.NetPension.Value * Convert.ToDecimal(Item.Share)) / 100), MidpointRounding.AwayFromZero);

                            PensionRound = 1;
                        }
                        if (Item.Status == 1)
                        {
                            PensionerName = Item.RelativeName;
                            _BankName = Item.RBankName;
                            AccountNo = Item.RAccountNo;
                            PanNo = Item.RPanno;
                            IFSCCODe = Item.RIFSCCODE;
                        }
                        if (FamilyDays > 0 && BasicDays > 0)
                        {
                            decimal BasicPensiono = 0;
                            decimal FAMILYPensiono = 0;
                            BasicPensiono = Math.Round(Convert.ToDecimal((Item.NetPension.Value / days) * BasicDays), MidpointRounding.AwayFromZero);
                            FAMILYPensiono = Math.Round(Convert.ToDecimal((Item.NetFamilyPension.Value / days) * FamilyDays), MidpointRounding.AwayFromZero);
                            calculatedAmount = BasicPensiono + FAMILYPensiono;
                        }
                        // This Code create for Life Certificate Get Month

                        if (Item.LifeStartDate != null && Item.LifeEndDate != null && Item.LifeEndDate > Item.LifeStartDate)
                            LifeCertificateMonth = (Item.LifeEndDate.Value.Year - Item.LifeStartDate.Value.Year) * 12 + (Item.LifeEndDate.Value.Month - Item.LifeStartDate.Value.Month);

                        PensionRound = PensionRound + LifeCertificateMonth;
                        string _RetireDate = "04-01" + "-" + _Date.Year;
                        int Age = DateTime.Today.Year - Item.DOB.Value.Year;
                        decimal _tax = 0;

                        string _CommutationDate = "03-31" + "-" + _Date.AddYears(1).Year;
                        DateTime dateCommutation = Convert.ToDateTime(_CommutationDate);
                        decimal _comutationmonthly = 0;

                        string ComutationCountdate1 = string.Empty, ComutationCountdate2 = string.Empty;
                        DateTime d1 = DateTime.MinValue, d2 = DateTime.MinValue;

                        // it is for commutation amount.
                        if (Item.POC != 3 && _Date > Item.CommutationStartDate && (Item.IsCumatationPension == 1 || Item.ISBankPPO == 1))
                            _comutationmonthly = Math.Round(Convert.ToDecimal(Item.CommutationPensionMonthly), MidpointRounding.AwayFromZero);

                        int TestMonthValue = ((_Date.Year - Item.DOIPPO.Value.Year) * 12 + _Date.Month - Item.DOIPPO.Value.Month) - 1;
                        if (Item.BasicPensionStatus == 1)
                        {
                            if ((_Date.Month == 1 || _Date.Month == 2 || _Date.Month == 3) && (_Date.Year - Item.DOIPPO.Value.Year) == 0)
                            {
                                ComutationCountdate1 = "03-01" + "-" + _Date.AddYears(-1).Year;
                                ComutationCountdate2 = "02-28" + "-" + _Date.Year;
                                d1 = Convert.ToDateTime(ComutationCountdate1);
                                d2 = Convert.ToDateTime(ComutationCountdate2);
                                CommtationNo = (d2.Year - Item.DOIPPO.Value.AddMonths(-1).Year) * 12 + d2.Month - GetNextNoOfMonthPension(Item.DOIPPO.Value);// For Get Next Remaining Month
                            }
                            else if ((_Date.Year - Item.DOIPPO.Value.Year) <= 1 && TestMonthValue < 12)
                            {
                                ComutationCountdate1 = "03-01" + "-" + Item.DOIPPO.Value.Year;
                                ComutationCountdate2 = "02-28" + "-" + Item.DOIPPO.Value.AddYears(1).Year;
                                d1 = Convert.ToDateTime(ComutationCountdate1);
                                d2 = Convert.ToDateTime(ComutationCountdate2);
                                CommtationNo = (d2.Year - Item.DOIPPO.Value.Year) * 12 + d2.Month - GetNextNoOfMonthPension(Item.DOIPPO.Value); // For Get Next Remaining Month
                            }
                            else
                                CommtationNo = 12;


                            // Jis month PPO issue hota hai us month tak previous count hoga.
                            DateTime dateRetire = Convert.ToDateTime(_RetireDate);
                            DateTime retirebutnotppoissuedate = Item.RetireButNotPPoIssue.Value;
                            if (retirebutnotppoissuedate.Year == dateRetire.Year && retirebutnotppoissuedate.Month < dateRetire.Month && Item.BasicPensionStatus.Value == 1)
                                Extramonth = GetPreviousNoOfMonth(Item.DOIPPO.Value, Item.RetireButNotPPoIssue.Value);
                            else if (retirebutnotppoissuedate.Year < dateRetire.Year && retirebutnotppoissuedate.Month <= dateRetire.Month && Item.BasicPensionStatus.Value == 1)
                                Extramonth = GetPreviousNoOfMonth(Item.DOIPPO.Value, Item.RetireButNotPPoIssue.Value);
                            else if (retirebutnotppoissuedate.Year < dateRetire.Year && retirebutnotppoissuedate.Month > dateRetire.Month && Item.BasicPensionStatus.Value == 1)
                                Extramonth = GetPreviousNoOfMonth(Item.DOIPPO.Value, Item.RetireButNotPPoIssue.Value); //(Item.DOIPPO.Value.Month - Item.RetireButNotPPoIssue.Value.Month + 12 * (Item.DOIPPO.Value.Year - Item.RetireButNotPPoIssue.Value.Year)); //year + dateRetire.Month + 12 - retirebutnotppoissuedate.Month - 1;                            

                            if (Extramonth > 0)
                            {
                                Totalmonth = Extramonth + CommtationNo;
                                decimal TotalAmountNextMonth = Math.Round(Convert.ToDecimal(((calculatedAmount + (calculatedAmount * Item.LastDa) / 100) + Item.MedicalAllowence))) * CommtationNo;
                                if (Item.TaxEndDate != null)
                                    _tax = Item.TaxRate.Value;
                                else
                                    _tax = GetTaxValue(calculatedAmount, Convert.ToDecimal(Item.MedicalAllowence.Value), Age, Totalmonth, Item.RetireButNotPPoIssue.Value, Item.DOIPPO.Value, _comutationmonthly * CommtationNo, TotalAmountNextMonth, Item.PPOID, Item.IsRevised.Value, PensionerName);
                            }
                        }

                        String NetPen = string.Empty;
                        decimal Amount, YearlyPension = 0;

                        int NextMonthTaxstatus = 0;
                        if (Item.TaxDate != null)
                        {
                            if (_Date.AddMonths(-1) < Item.TaxDate.Value)
                            {
                                _tax = Item.Tax.Value;
                                NextMonthTaxstatus = 1;
                            }
                        }

                        if (Item.TaxEndDate != null)
                            _tax = Item.TaxRate.Value;
                        else if (_tax == 0 && NextMonthTaxstatus == 0)
                        {
                            int dividevalue = 0;
                            int noofmonth = 0;
                            if (_Date.AddMonths(-1).Month == 1 || _Date.AddMonths(-1).Month == 2)
                                noofmonth = (12 + _Date.AddMonths(-1).Month) - (CommtationNo + 2);
                            else if (_Date.AddMonths(-1).Month > 3 && _Date.AddMonths(-1).Month <= 12)
                                noofmonth = _Date.AddMonths(-1).Month - (CommtationNo + 2);
                            else
                                noofmonth = 13;

                            int TotalNoofmonthcommutation = noofmonth + CommtationNo;
                            // Da Portion
                            NetPen = Convert.ToString((calculatedAmount + (calculatedAmount * Item.LastDa) / 100) + Item.MedicalAllowence - Item.CommutationPensionMonthly);
                            if ((DateTime.Today.Year - Item.DOIPPO.Value.Year <= 1) && TotalNoofmonthcommutation <= 12)
                            {
                                YearlyPension = (Convert.ToDecimal(NetPen) * TotalNoofmonthcommutation);
                                dividevalue = TotalNoofmonthcommutation;
                            }
                            else
                            {
                                //NetPen = Convert.ToString((calculatedAmount + (calculatedAmount * Item.LastDa) / 100) + Item.MedicalAllowence - Item.CommutationPensionMonthly);
                                YearlyPension = (Convert.ToDecimal(NetPen) * 12);
                                dividevalue = 12;
                            }

                            if (Item.IsSavingAllow == 1 && Item.SavingTodate > _Date)
                            {
                                if (Item.SavingAmount > savingLimit)
                                    YearlyPension = YearlyPension - savingLimit;
                                else
                                    YearlyPension = YearlyPension - Item.SavingAmount.Value;
                            }

                            Amount = YearlyPension;
                            _tax = 0;
                            var TaxListAgeWise = from tax in PE.tblTaxes
                                                 where Age >= tax.FromAge && Age < tax.TOAge && tax.Status == 1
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

                            if (YearlyPension <= 350000)
                                _tax = _tax - 2500;

                            _tax = _tax + _tax * CCTax / 100; // cctax Education sas tax

                            if (_tax > 0)
                                _tax = _tax / dividevalue;
                            else
                                _tax = 0;
                        }

                        int Diffmonth = 0;
                        if (_Date.Year == Item.RetireButNotPPoIssue.Value.Year)
                            Diffmonth = _Date.Month - Item.RetireButNotPPoIssue.Value.Month;
                        else if (_Date.Year > Item.RetireButNotPPoIssue.Value.Year)
                            Diffmonth = _Date.Month + (_Date.Year - Item.RetireButNotPPoIssue.Value.Year) * 12 - Item.RetireButNotPPoIssue.Value.Month;

                        for (int m = 0; m < PensionRound; m++)
                        {                            
                            #region This pension create for match current da aur last da
                            PensionRollModel PRM = new PensionRollModel();                            
                            if (Item.IsRevised == 1)
                            {                                
                                if (Item.LastDa == currentdaRevised && Diffmonth > 1)
                                {                                    
                                    PRM.ADAAmount = Convert.ToString(Math.Round(Convert.ToDecimal((calculatedAmount * Item.LastDa) / 100), MidpointRounding.AwayFromZero));
                                    PRM.BasicPension = Item.POC == 3 ? "0" : calculatedAmount.ToString();
                                    PRM.familyPension = Item.POC == 3 ? calculatedAmount.ToString() : "0";
                                    PRM.Revised = Item.IsRevised == 1 ? "Revised" : "Not Revised";
                                    PRM.Reminder = Item.Reminder;
                                    
                                    if (PPONolistPrevious != null)
                                    {
                                        if (PPONolistPrevious.Contains(Item.PPOID))
                                            PRM.CurrentPPO = "8";
                                        else if (PPONolistLIfe.Contains(Item.PPOID))
                                            PRM.CurrentPPO = "9";
                                        else if (PPONolistDCRG.Contains(Item.PPOID))
                                            PRM.CurrentPPO = "10";
                                    }
                                    if (PPONolistDiffBPFP != null)
                                    {
                                        if (PPONolistDiffBPFP.Contains(Item.PPOID) && string.IsNullOrEmpty(PRM.CurrentPPO))
                                            PRM.CurrentPPO = "11";
                                        else if (PPONolistDiffBPFP.Contains(Item.PPOID) && PRM.CurrentPPO == "8")
                                            PRM.CurrentPPO = "88";
                                        else if (PPONolistDiffBPFP.Contains(Item.PPOID) && PRM.CurrentPPO == "9")
                                            PRM.CurrentPPO = "99";
                                        else if (PPONolistDiffBPFP.Contains(Item.PPOID) && PRM.CurrentPPO == "10")
                                            PRM.CurrentPPO = "100";
                                    }


                                    PRM.LTCAmount = PRM.DCRG = PRM.ADAArrear = PRM.DCRGArrear = "0";
                                    if (Item.Relation > 0)
                                        PRM.designation = CommanFunction.Relation(Item.Relation) + " of " + Item.Name;
                                    else
                                        PRM.designation = Item.POC == 3 ? "wife/Husband Of :" + Item.Name : Item.Designation;

                                    PRM.TotalCommutation = "0";
                                    PRM.DCOconcern = Item.DDOConcern;

                                    if (Item.POC != 3 && (_Date > Item.CommutationStartDate && (Item.CommutationStatus == 0 || Item.CommutationStatus == 2)) || Item.ISBankPPO == 1)
                                        PRM.commutationAmount = Convert.ToString(Math.Round(Convert.ToDecimal(Item.CommutationPensionMonthly), MidpointRounding.AwayFromZero));
                                    else
                                        PRM.commutationAmount = "0";

                                    PRM.DOR = CommanFunction.CheckNullDate(Item.DOR.Value);
                                    PRM.DOE = CommanFunction.CheckNullDate(Item.DOE.Value); //Convert.ToDateTime(Item.DOE).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.DOE).ToString("dd/MM/yyyy");
                                    PRM.VoluntaryDate = CommanFunction.CheckNullDate(Item.VoluntaryRetirementdate.Value); //Convert.ToDateTime(Item.VoluntaryRetirementdate).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.VoluntaryRetirementdate).ToString("dd/MM/yyyy");
                                    PRM.Compulsorydate = CommanFunction.CheckNullDate(Item.RetirementTypedate.Value); //Convert.ToDateTime(Item.RetirementTypedate).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.RetirementTypedate).ToString("dd/MM/yyyy");

                                    PRM.OtherArrear = Item.OtherArrearstatus == 1 ? Convert.ToString(Math.Round(Convert.ToDecimal(Item.Otherarrear), MidpointRounding.AwayFromZero)) : "0";

                                    decimal MedicalAllowence = 0;
                                    if (Item.Share > 0)
                                    {
                                        Decimal TotalAmount = (Convert.ToDecimal(MedicalAllowence) * Convert.ToDecimal(Item.Share)) / 100;
                                        PRM.MedicalAllowence = Convert.ToString(Math.Round(TotalAmount, MidpointRounding.AwayFromZero));
                                    }
                                    else if (Item.ISMedicalAllowence == 1)
                                    {
                                        if (Item.MedicalAllowence < 1000 && Item.MedicalAllowence > 0)
                                        {
                                            MedicalAllowence = Item.MedicalAllowence.Value;
                                        }
                                        else
                                        {
                                            MedicalAllowence = 1000;
                                        }
                                    }
                                    PRM.MedicalAllowence = Convert.ToString(Math.Round(Convert.ToDecimal(MedicalAllowence), MidpointRounding.AwayFromZero));

                                    PRM.Name = PensionerName;
                                    PRM.Netpension = Convert.ToString(Math.Round(Convert.ToDecimal(((calculatedAmount + (calculatedAmount * Item.LastDa) / 100) + Convert.ToDecimal(PRM.MedicalAllowence) + Convert.ToDecimal(PRM.DCRG) + Convert.ToDecimal(PRM.TotalCommutation) + Convert.ToDecimal(PRM.LTCAmount) + Convert.ToDecimal(PRM.OtherArrear) + Convert.ToDecimal(PRM.DCRGArrear) + Convert.ToDecimal(PRM.ADAArrear))), MidpointRounding.AwayFromZero));
                                    PRM.PPONumber = Item.PPOID;
                                    PRM.RecoveryAmount = Convert.ToString(Math.Round(Convert.ToDecimal(Item.RecoveryAmount == null ? 0 : Item.RecoveryAmount), MidpointRounding.AwayFromZero));
                                    PRM.Taxamount = (Math.Round(_tax, MidpointRounding.AwayFromZero)).ToString();
                                    PRM.BankName = _BankName;
                                    PRM.AccountNO = AccountNo;

                                    PRM.TotalAmount = Convert.ToString(Convert.ToDecimal(PRM.Netpension) - (Convert.ToDecimal(PRM.Taxamount) + Convert.ToDecimal(PRM.RecoveryAmount) + Convert.ToDecimal(PRM.commutationAmount)));
                                    int _pensionStatus = 0;
                                    if (m == PensionRound - 1)
                                    {
                                        PRM.Remarks = Remarks + " with " + Item.LastDa + " DA";
                                        _pensionStatus = 1;
                                    }
                                    else
                                    {
                                        PRM.Remarks = Item.LifeStartDate.Value.AddMonths(m).ToString("MMM") + " - " + Item.LifeStartDate.Value.AddMonths(m).Year + "Month Pension Reason Life Certificate" + " with " + Item.LastDa + " DA";
                                        _pensionStatus = 4;
                                    }
                                    PRM.Month = month;
                                    PRM.year = year2;
                                    PRM.BasicPensionStatus = Item.BasicPensionStatus.Value;
                                    PRM.IFSCCode = IFSCCODe;
                                    PRM.panNo = PanNo;
                                    PRM.PensionStatus = _pensionStatus;
                                    PRM.BasicPensionEndDate = Item.POC == 3 ? Convert.ToString(Item.BasicPensionEndDate) : string.Empty;
                                    PRM.Srno = srno.ToString();

                                    PRM.LastAda = Convert.ToString(Item.oldADaAmount);
                                    PRM.LastAdaArrear = Convert.ToString(Item.oldAdaArrear);
                                    //PRM.LastBP = Convert.ToString(Item.oldBasicPension);
                                    PRM.LastCommutation = Convert.ToString(Item.oldCommutationAmount);
                                    //PRM.LastFP = Convert.ToString(Item.oldBasicPension);

                                    if (Item.POC <= 2 )
                                    {
                                        PRM.LastBP = Convert.ToString(Item.oldBasicPension);
                                        PRM.LastFP = "0";
                                    }
                                    else if (Item.POC == 3 && Item.Name == Item.oldName)
                                    {
                                        PRM.LastBP = Convert.ToString(Item.oldBasicPension);
                                        PRM.LastFP = "0";
                                    }
                                    else
                                    {
                                        PRM.LastBP = "0";
                                        PRM.LastFP = Convert.ToString(Item.oldBasicPension);
                                    }

                                    PRM.LastMedi = Convert.ToString(Item.oldMedicalAllowence);
                                    PRM.LastName = Convert.ToString(Item.oldName);
                                    PRM.LastNetPension = Convert.ToString(Item.oldNetPension);
                                    PRM.LastOtherArrear = Convert.ToString(Item.oldOtherArrear);
                                    PRM.LastRecovery = Convert.ToString(Item.oldRecoveryAmount);
                                    PRM.LastStatus = Convert.ToString(Item.oldStatus);
                                    PRM.LastTax = Convert.ToString(Item.oldTaxAmount);
                                    PRM.LastTotal = Convert.ToString(Item.oldTotalAmount);
                                    PRM.LastRemarks = Convert.ToString(Item.oldRemarks);
                                    PRM.LastPPONumber = Item.oldPPONo;
                                    

                                    PRM.LastCreateDate = Item.OldCreatedDate.ToString();
                                    PRM.basicDiff = Convert.ToString(Convert.ToDecimal(PRM.BasicPension) - Convert.ToDecimal(PRM.LastBP == "" ? "0" : PRM.LastBP));
                                    PRM.FamilyDiff = Convert.ToString(Convert.ToDecimal(PRM.familyPension) - Convert.ToDecimal(PRM.LastFP==""?"0":PRM.LastFP));
                                    PRM.MedicalDiff = Convert.ToString(Convert.ToDecimal(PRM.MedicalAllowence) - Convert.ToDecimal(PRM.LastMedi == "" ? "0" : PRM.LastMedi));
                                    PRM.AdaAmountDiff = Convert.ToString(Convert.ToDecimal(PRM.ADAAmount) - Convert.ToDecimal(PRM.LastAda == "" ? "0" : PRM.LastAda));
                                    PRM.CommutationDiff = Convert.ToString(Convert.ToDecimal(PRM.commutationAmount) - Convert.ToDecimal(PRM.LastCommutation == "" ? "0" : PRM.LastCommutation));
                                    PRM.RecoveryDiff = Convert.ToString(Convert.ToDecimal(PRM.RecoveryAmount) - Convert.ToDecimal(PRM.LastRecovery == "" ? "0" : PRM.LastRecovery));

                                    _PensionRollModel.Add(PRM);
                                    int ADANEW = 0;
                                    DateTime _dor = DateTime.MinValue;

                                    string CurPPovalue = string.Empty;
                                    int PPOExist = 0;
                                    #region This Section create Previous Month pension
                                    if (Item.BasicPensionStatus == 1)
                                    {
                                        _dor = Item.RetireButNotPPoIssue.Value;
                                        int basicpensionmonth = (Item.DOIPPO.Value.Month - _dor.Month + 12 * (Item.DOIPPO.Value.Year - _dor.Year));
                                        DateTime firstDayOfTheMonth = new DateTime(_dor.Year, _dor.Month, 1);
                                        _dor = Convert.ToDateTime(firstDayOfTheMonth).AddMonths(1);

                                        if (basicpensionmonth > 0)
                                        {
                                            decimal _taxMon = _tax;
                                            for (int j = 0; j < basicpensionmonth; j++)
                                            {
                                                PensionRollModel PRMNEW = new PensionRollModel();
                                                string dastartdate = "01/01/" + _dor.Year;
                                                string dasMiddate = "07/01/" + _dor.Year;
                                                DateTime _dastartdate = Convert.ToDateTime(dastartdate);
                                                DateTime _dasMiddate = Convert.ToDateTime(dasMiddate);
                                                DateTime ADADate = DateTime.MinValue;

                                                var DA = from daitem in PE.tblDaReviseds
                                                         where daitem.DateOfRate.Value.Year == _dor.Year
                                                         select daitem;

                                                var DAOLD = from daitem in PE.tblDas
                                                            where daitem.DateOfRate.Value.Year == _dor.Year
                                                            select daitem;

                                                int i = 0;
                                                if (DA.Count() > 0)
                                                {
                                                    if (_dor < RevisedDaDateDA)
                                                    {
                                                        foreach (var item in DA)
                                                        {
                                                            if (DA.Count() > 1)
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
                                                    else
                                                    {
                                                        // date of retire is back of may 2018
                                                        foreach (var item in DAOLD)
                                                        {
                                                            if (DA.Count() > 1)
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
                                                }
                                                else
                                                    ADANEW = Item.LastDa.Value;

                                                PRMNEW.ADAAmount = Convert.ToString(Math.Round((calculatedAmount * ADANEW) / 100, MidpointRounding.AwayFromZero));
                                                PRMNEW.ADAArrear = "0";
                                                PRMNEW.BasicPension = Convert.ToString(familypension == 0 ? Item.NetPension : 0);
                                                PRMNEW.familyPension = Convert.ToString(familypension == 1 ? Item.NetFamilyPension : 0);
                                                PRMNEW.Revised = Item.IsRevised == 1 ? "Revised" : "Not Revised";
                                                PRMNEW.BasicPension = Item.POC == 3 ? "0" : calculatedAmount.ToString();
                                                PRMNEW.familyPension = Item.POC == 3 ? calculatedAmount.ToString() : "0";

                                                if (PPOExist == 0)
                                                {
                                                    CurPPovalue = PPOExistInpensionRole(Item.PPOID);
                                                    if (CurPPovalue == "5")
                                                    {
                                                        PRMNEW.CurrentPPO = CurPPovalue;
                                                        PPOExist = 1;
                                                    }
                                                }
                                                else if (CurPPovalue == "5")
                                                    PRMNEW.CurrentPPO = "5";
                                                else
                                                    PRMNEW.CurrentPPO = "2";

                                                PRMNEW.OtherArrear = PRMNEW.LTCAmount = PRMNEW.DCRG = PRMNEW.TotalCommutation = PRMNEW.DCRGArrear = "0";
                                                PRMNEW.designation = Item.POC == 3 ? "wife/Husband Of :" + Item.WifeName : Item.Designation;
                                                PRMNEW.DCOconcern = Item.DDOConcern;

                                                decimal MedicalAllowence2 = 0;
                                                if (Item.ISMedicalAllowence == 1)
                                                {
                                                    if (_dor > validamay)
                                                        MedicalAllowence2 = 1000;
                                                    else
                                                        MedicalAllowence2 = 500;
                                                }

                                                if (Item.Share > 0)
                                                {
                                                    Decimal TotalAmount = (Convert.ToDecimal(MedicalAllowence2) * Convert.ToDecimal(Item.Share)) / 100;
                                                    PRMNEW.MedicalAllowence = Convert.ToString(Math.Round(TotalAmount, MidpointRounding.AwayFromZero));
                                                }
                                                else
                                                    PRMNEW.MedicalAllowence = Convert.ToString(Math.Round(Convert.ToDecimal(MedicalAllowence2), MidpointRounding.AwayFromZero));

                                                //PRMNEW.MedicalAllowence = Convert.ToString(Math.Round(Convert.ToDecimal(Item.MedicalAllowence), MidpointRounding.AwayFromZero));
                                                PRMNEW.Name = PensionerName;
                                                PRMNEW.Netpension = Convert.ToString(Math.Round(Convert.ToDecimal((calculatedAmount + (calculatedAmount * ADANEW) / 100) + Convert.ToDecimal(PRMNEW.MedicalAllowence) + Convert.ToDecimal(PRMNEW.DCRG) + Convert.ToDecimal(PRMNEW.TotalCommutation) + Convert.ToDecimal(PRMNEW.LTCAmount) + Convert.ToDecimal(PRMNEW.OtherArrear) + Convert.ToDecimal(PRMNEW.DCRGArrear) + Convert.ToDecimal(PRM.ADAArrear)), MidpointRounding.AwayFromZero));
                                                PRMNEW.PPONumber = Item.PPOID.ToString();
                                                PRMNEW.RecoveryAmount = Convert.ToString(Math.Round(Convert.ToDecimal(Item.RecoveryAmount == null ? 0 : Item.RecoveryAmount), MidpointRounding.AwayFromZero));
                                                PRMNEW.Taxamount = (Math.Round(_taxMon, MidpointRounding.AwayFromZero)).ToString();

                                                if (Item.POC != 3 && Item.ISBankPPO == 1 && _Date > Item.CommutationStartDate)
                                                    PRMNEW.commutationAmount = Convert.ToString(Math.Round(Convert.ToDecimal(Item.CommutationPensionMonthly), MidpointRounding.AwayFromZero));
                                                else
                                                    PRMNEW.commutationAmount = "0";// Convert.ToString(Item.CommutationPensionMonthly);

                                                PRMNEW.DOR = CommanFunction.CheckNullDate(Item.DOR.Value);//).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.DOR).ToString("dd/MM/yyyy");
                                                PRMNEW.BankName = _BankName;
                                                PRMNEW.AccountNO = AccountNo;
                                                PRMNEW.DOE = CommanFunction.CheckNullDate(Item.DOE.Value);//.ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.DOE).ToString("dd/MM/yyyy");
                                                PRMNEW.VoluntaryDate = CommanFunction.CheckNullDate(Item.VoluntaryRetirementdate.Value);//.ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.VoluntaryRetirementdate).ToString("dd/MM/yyyy");
                                                PRMNEW.Compulsorydate = CommanFunction.CheckNullDate(Item.RetirementTypedate.Value);//.ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.RetirementTypedate).ToString("dd/MM/yyyy");

                                                PRMNEW.Month = _dor.Month;
                                                PRMNEW.year = _dor.Year;
                                                RemarksNew = _dor.ToString("MMM") + " , " + _dor.Year;
                                                PRMNEW.Remarks = RemarksNew + " with " + ADANEW + " DA";
                                                PRMNEW.TotalAmount = Convert.ToString(Convert.ToDecimal(PRMNEW.Netpension) - (Convert.ToDecimal(PRMNEW.Taxamount) + Convert.ToDecimal(PRMNEW.RecoveryAmount) + Convert.ToDecimal(PRMNEW.commutationAmount)));
                                                PRMNEW.IFSCCode = IFSCCODe;
                                                PRMNEW.panNo = PanNo;
                                                PRMNEW.PensionStatus = 0;
                                                PRMNEW.BasicPensionEndDate = Item.POC == 3 ? Convert.ToString(Item.BasicPensionEndDate) : "";
                                                PRMNEW.Srno = srno + " - " + ChangeRoman.ToRoman(j + 1);

                                                PRMNEW.LastAda = Convert.ToString(Item.oldADaAmount);
                                                PRMNEW.LastAdaArrear = Convert.ToString(Item.oldAdaArrear);
                                              //  PRMNEW.LastBP = Convert.ToString(Item.oldBasicPension);
                                                PRMNEW.LastCommutation = Convert.ToString(Item.oldCommutationAmount);
                                              //  PRMNEW.LastFP = Convert.ToString(Item.oldBasicPension);


                                                if (Item.POC <= 2)
                                                {
                                                    PRMNEW.LastBP = Convert.ToString(Item.oldBasicPension);
                                                    PRMNEW.LastFP = "0";
                                                }
                                                else if (Item.POC == 3 && Item.Name == Item.oldName)
                                                {
                                                    PRMNEW.LastBP = Convert.ToString(Item.oldBasicPension);
                                                    PRMNEW.LastFP = "0";
                                                }
                                                else
                                                {
                                                    PRMNEW.LastBP = "0";
                                                    PRMNEW.LastFP = Convert.ToString(Item.oldBasicPension);
                                                }
                                                PRMNEW.LastMedi = Convert.ToString(Item.oldMedicalAllowence);
                                                PRMNEW.LastName = Convert.ToString(Item.oldName);
                                                PRMNEW.LastNetPension = Convert.ToString(Item.oldNetPension);
                                                PRMNEW.LastOtherArrear = Convert.ToString(Item.oldOtherArrear);
                                                PRMNEW.LastRecovery = Convert.ToString(Item.oldRecoveryAmount);
                                                PRMNEW.LastStatus = Convert.ToString(Item.oldStatus);
                                                PRMNEW.LastTax = Convert.ToString(Item.oldTaxAmount);
                                                PRMNEW.LastTotal = Convert.ToString(Item.oldTotalAmount);
                                                PRMNEW.LastRemarks = Convert.ToString(Item.oldRemarks);
                                                PRMNEW.LastPPONumber = Item.oldPPONo;

                                                PRMNEW.LastCreateDate = Item.OldCreatedDate.ToString();
                                                PRMNEW.basicDiff = Convert.ToString(Convert.ToDecimal(PRMNEW.BasicPension) - Convert.ToDecimal(PRMNEW.LastBP == "" ? "0" : PRMNEW.LastBP));
                                                PRMNEW.FamilyDiff = Convert.ToString(Convert.ToDecimal(PRMNEW.familyPension) - Convert.ToDecimal(PRMNEW.LastFP == "" ? "0" : PRMNEW.LastFP));

                                                //PRM.basicDiff = Convert.ToString(Convert.ToDecimal(PRM.BasicPension) - Convert.ToDecimal(PRM.LastBP == "" ? "0" : PRM.LastBP));
                                                //PRM.FamilyDiff = Convert.ToString(Convert.ToDecimal(PRM.familyPension) - Convert.ToDecimal(PRM.LastFP == "" ? "0" : PRM.LastFP));

                                                PRMNEW.MedicalDiff = Convert.ToString(Convert.ToDecimal(PRMNEW.MedicalAllowence) - Convert.ToDecimal(PRMNEW.LastMedi == "" ? "0" : PRMNEW.LastMedi));
                                                PRMNEW.AdaAmountDiff = Convert.ToString(Convert.ToDecimal(PRMNEW.ADAAmount) - Convert.ToDecimal(PRMNEW.LastAda == "" ? "0" : PRMNEW.LastAda));
                                                PRMNEW.CommutationDiff = Convert.ToString(Convert.ToDecimal(PRMNEW.commutationAmount) - Convert.ToDecimal(PRMNEW.LastCommutation == "" ? "0" : PRMNEW.LastCommutation));
                                                PRMNEW.RecoveryDiff = Convert.ToString(Convert.ToDecimal(PRMNEW.RecoveryAmount) - Convert.ToDecimal(PRMNEW.LastRecovery == "" ? "0" : PRMNEW.LastRecovery));




                                                _PensionRollModel.Add(PRMNEW);
                                                _dor = _dor.AddMonths(1);
                                            }
                                        }
                                    #endregion
                                    }
                                    srno++;
                                }
                            #endregion
                                else if (Diffmonth > 1)
                                {
                                    int Adadiff = 0;
                                    decimal AdaArrear = 0;
                                    int _DAValue = currentdaRevised;
                                    int monthdiff = ((currentdadateRevised.Year - Item.LastDADate.Value.Year) * 12 + currentdadateRevised.Month - Item.LastDADate.Value.Month) - 1;

                                    if (Item.BasicPensionStatus < 2)
                                    {
                                        if (Item.RetireButNotPPoIssue.Value.Month <= 6)
                                            monthdiff = Item.RetireButNotPPoIssue.Value.Month;
                                        else
                                            monthdiff = Item.RetireButNotPPoIssue.Value.Month - 6;
                                    }


                                    if (monthdiff > 0)
                                    {
                                        if (currentdaRevised > Item.LastDa.Value)
                                            Adadiff = currentdaRevised - Item.LastDa.Value;
                                        else
                                            Adadiff = 0;

                                        AdaArrear = Math.Round(Convert.ToDecimal((calculatedAmount * Adadiff) / 100), MidpointRounding.AwayFromZero) * monthdiff;
                                    }

                                    PRM.ADAAmount = Convert.ToString(Math.Round(Convert.ToDecimal((calculatedAmount * currentdaRevised) / 100), MidpointRounding.AwayFromZero));
                                    PRM.ADAArrear = Math.Round(AdaArrear, MidpointRounding.AwayFromZero).ToString();

                                    PRM.BasicPension = Item.POC == 3 ? "0" : calculatedAmount.ToString();
                                    PRM.familyPension = Item.POC == 3 ? calculatedAmount.ToString() : "0";

                                    //if (Item.DOIPPO.Value.Month == _Date.AddMonths(-1).Month && Item.DOIPPO.Value.Year == _Date.AddMonths(-1).Year)
                                    //    PRM.CurrentPPO = "1";                                    
                                    //else
                                    //    PRM.CurrentPPO = "0";

                                    //     PRM.CurrentPPO = CommanFunction.GetCurrentPPOValue(Item.DOIPPO.Value, _Date);
                                    if (PPONolistPrevious != null)
                                    {
                                        if (PPONolistPrevious.Contains(Item.PPOID))
                                            PRM.CurrentPPO = "8";
                                        else if (PPONolistLIfe.Contains(Item.PPOID))
                                            PRM.CurrentPPO = "9";
                                        else if (PPONolistDCRG.Contains(Item.PPOID))
                                            PRM.CurrentPPO = "10";
                                    }
                                    if (PPONolistDiffBPFP != null)
                                    {
                                        if (PPONolistDiffBPFP.Contains(Item.PPOID) && string.IsNullOrEmpty(PRM.CurrentPPO))
                                            PRM.CurrentPPO = "11";
                                        else if (PPONolistDiffBPFP.Contains(Item.PPOID) && PRM.CurrentPPO == "8")
                                            PRM.CurrentPPO = "88";
                                        else if (PPONolistDiffBPFP.Contains(Item.PPOID) && PRM.CurrentPPO == "9")
                                            PRM.CurrentPPO = "99";
                                        else if (PPONolistDiffBPFP.Contains(Item.PPOID) && PRM.CurrentPPO == "10")
                                            PRM.CurrentPPO = "100";
                                    }
                                    //else
                                    //    PRM.CurrentPPO = "12";

                                    PRM.Reminder = Item.Reminder;
                                    PRM.OtherArrear = PRM.LTCAmount = PRM.TotalCommutation = PRM.DCRG = PRM.DCRGArrear = "0";
                                    PRM.Revised = Item.IsRevised == 1 ? "Revised" : "Not Revised";

                                    if (Item.Relation > 0)
                                        PRM.designation = CommanFunction.Relation(Item.Relation) + " of " + Item.Name;
                                    else
                                        PRM.designation = Item.POC == 3 ? "Wife / Husband Of :" + Item.Name : Item.Designation;

                                    PRM.DCOconcern = Item.DDOConcern;
                                    PRM.OtherArrear = Item.OtherArrearstatus == 1 ? Convert.ToString(Math.Round(Convert.ToDecimal(Item.Otherarrear), MidpointRounding.AwayFromZero)) : "0";

                                    decimal MedicalAllowence8 = 0;
                                    if (Item.ISMedicalAllowence == 1)
                                    {
                                        if (Item.MedicalAllowence < 1000 && Item.MedicalAllowence > 0)
                                        {
                                            MedicalAllowence8 = Item.MedicalAllowence.Value;
                                        }
                                        else
                                        {
                                            MedicalAllowence8 = 1000;
                                        }
                                    }
                                    //  = Item.MedicalAllowence<1000 ? Item.MedicalAllowence.Value: 1000;                                                                                                             
                                    if (Item.Share > 0)
                                    {
                                        Decimal TotalAmount = (Convert.ToDecimal(MedicalAllowence8) * Convert.ToDecimal(Item.Share)) / 100;
                                        PRM.MedicalAllowence = Convert.ToString(Math.Round(TotalAmount, MidpointRounding.AwayFromZero));
                                    }
                                    else
                                        PRM.MedicalAllowence = Convert.ToString(Math.Round(Convert.ToDecimal(MedicalAllowence8), MidpointRounding.AwayFromZero));

                                    PRM.Name = PensionerName;
                                    PRM.Netpension = Convert.ToString(Math.Round((calculatedAmount + (calculatedAmount * currentdaRevised) / 100), MidpointRounding.AwayFromZero) + Convert.ToDecimal(PRM.MedicalAllowence) + Convert.ToDecimal(PRM.DCRG) + Convert.ToDecimal(PRM.TotalCommutation) + Convert.ToDecimal(PRM.LTCAmount) + Convert.ToDecimal(PRM.OtherArrear) + Convert.ToDecimal(PRM.DCRGArrear) + Convert.ToDecimal(PRM.ADAArrear));
                                    PRM.PPONumber = Item.PPOID.ToString();
                                    PRM.RecoveryAmount = Convert.ToString(Math.Round(Convert.ToDecimal(Item.RecoveryAmount == null ? 0 : Item.RecoveryAmount), MidpointRounding.AwayFromZero));
                                    PRM.Taxamount = Math.Round(_tax, MidpointRounding.AwayFromZero).ToString();
                                    PRM.LastDa = currentdaRevised.ToString();
                                    PRM.LastDadate = Convert.ToString(currentdadateRevised);
                                    if (Item.POC != 3 && _Date > Item.CommutationStartDate && (Item.CommutationStatus == 0 || Item.CommutationStatus == 2 || Item.ISBankPPO == 1))
                                        PRM.commutationAmount = Convert.ToString(Math.Round(Convert.ToDecimal(Item.CommutationPensionMonthly), MidpointRounding.AwayFromZero));
                                    else
                                        PRM.commutationAmount = "0";

                                    PRM.TotalAmount = Convert.ToString(Convert.ToDecimal(PRM.Netpension) - (Convert.ToDecimal(PRM.Taxamount) + Convert.ToDecimal(PRM.RecoveryAmount) + Convert.ToDecimal(PRM.commutationAmount)));
                                    PRM.DOR = CommanFunction.CheckNullDate(Item.DOR.Value);// Convert.ToDateTime(Item.DOR).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.DOR).ToString("dd/MM/yyyy");
                                    PRM.DOE = CommanFunction.CheckNullDate(Item.DOE.Value);//).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.DOE).ToString("dd/MM/yyyy");
                                    PRM.VoluntaryDate = CommanFunction.CheckNullDate(Item.VoluntaryRetirementdate.Value);//;).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.VoluntaryRetirementdate).ToString("dd/MM/yyyy");
                                    PRM.Compulsorydate = CommanFunction.CheckNullDate(Item.RetirementTypedate.Value);//).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.RetirementTypedate).ToString("dd/MM/yyyy");

                                    int _pensionStatus = LifeCertificateMonth > 0 ? 4 : 1;
                                    if (m == PensionRound - 1)
                                        PRM.Remarks = Remarks + " with " + _DAValue + " DA";
                                    else
                                        PRM.Remarks = Item.LifeStartDate.Value.AddMonths(m).ToString("MMM") + " - " + Item.LifeStartDate.Value.AddMonths(m).Year + "Month Pension Reason Life Certificate" + " with " + _DAValue + " DA";

                                    PRM.BasicPensionStatus = Item.BasicPensionStatus.Value;
                                    PRM.BankName = _BankName;
                                    PRM.Month = month;
                                    PRM.year = year2;
                                    PRM.BasicPensionEndDate = Item.POC == 3 ? Convert.ToString(Item.BasicPensionEndDate) : "";
                                    PRM.AccountNO = AccountNo;
                                    PRM.IFSCCode = IFSCCODe;
                                    PRM.panNo = PanNo;
                                    PRM.PensionStatus = _pensionStatus;
                                    PRM.Srno = srno.ToString();                                    

                                    PRM.LastAda = Convert.ToString(Item.oldADaAmount);
                                    PRM.LastAdaArrear = Convert.ToString(Item.oldAdaArrear);
                                  //  PRM.LastBP = Convert.ToString(Item.oldBasicPension);
                                    PRM.LastCommutation = Convert.ToString(Item.oldCommutationAmount);
                                  //  PRM.LastFP = Convert.ToString(Item.oldBasicPension);

                                    if (Item.POC <= 2)
                                    {
                                        PRM.LastBP = Convert.ToString(Item.oldBasicPension);
                                        PRM.LastFP = "0";
                                    }
                                    else if (Item.POC == 3 && Item.Name == Item.oldName)
                                    {
                                        PRM.LastBP = Convert.ToString(Item.oldBasicPension);
                                        PRM.LastFP = "0";
                                    }
                                    else
                                    {
                                        PRM.LastBP = "0";
                                        PRM.LastFP = Convert.ToString(Item.oldBasicPension);
                                    }
                                    PRM.LastMedi = Convert.ToString(Item.oldMedicalAllowence);
                                    PRM.LastName = Convert.ToString(Item.oldName);
                                    PRM.LastNetPension = Convert.ToString(Item.oldNetPension);
                                    PRM.LastOtherArrear = Convert.ToString(Item.oldOtherArrear);
                                    PRM.LastRecovery = Convert.ToString(Item.oldRecoveryAmount);
                                    PRM.LastStatus = Convert.ToString(Item.oldStatus);
                                    PRM.LastTax = Convert.ToString(Item.oldTaxAmount);
                                    PRM.LastTotal = Convert.ToString(Item.oldTotalAmount);
                                    PRM.LastRemarks = Convert.ToString(Item.oldRemarks);
                                    PRM.LastPPONumber = Item.oldPPONo;

                                    PRM.LastCreateDate = Item.OldCreatedDate.ToString();
                                    //PRM.basicDiff = Convert.ToString(Convert.ToDecimal(PRM.BasicPension) - Convert.ToDecimal(PRM.LastBP));
                                    //PRM.FamilyDiff = Convert.ToString(Convert.ToDecimal(PRM.familyPension) - Convert.ToDecimal(PRM.LastFP));
                                    PRM.basicDiff = Convert.ToString(Convert.ToDecimal(PRM.BasicPension) - Convert.ToDecimal(PRM.LastBP == "" ? "0" : PRM.LastBP));
                                    PRM.FamilyDiff = Convert.ToString(Convert.ToDecimal(PRM.familyPension) - Convert.ToDecimal(PRM.LastFP == "" ? "0" : PRM.LastFP));
                                    PRM.MedicalDiff = Convert.ToString(Convert.ToDecimal(PRM.MedicalAllowence) - Convert.ToDecimal(PRM.LastMedi == "" ? "0" : PRM.LastMedi));
                                    PRM.AdaAmountDiff = Convert.ToString(Convert.ToDecimal(PRM.ADAAmount) - Convert.ToDecimal(PRM.LastAda == "" ? "0" : PRM.LastAda));
                                    PRM.CommutationDiff = Convert.ToString(Convert.ToDecimal(PRM.commutationAmount) - Convert.ToDecimal(PRM.LastCommutation == "" ? "0" : PRM.LastCommutation));
                                    PRM.RecoveryDiff = Convert.ToString(Convert.ToDecimal(PRM.RecoveryAmount) - Convert.ToDecimal(PRM.LastRecovery == "" ? "0" : PRM.LastRecovery));
                                    PRM.TaxAmountDiff = Convert.ToString(Convert.ToDecimal(PRM.Taxamount) - Convert.ToDecimal(PRM.LastTax == "" ? "0" : PRM.LastTax));

                                    
                                    _PensionRollModel.Add(PRM);
                                    int ADANEW2 = 0;

                                    DateTime _dor2 = DateTime.MinValue;
                                    string CurPPovalue = string.Empty;
                                    int PPOExist = 0;
                                    if (Item.BasicPensionStatus == 1)
                                    {
                                        _dor2 = Item.RetireButNotPPoIssue.Value;
                                        int PBmonth = (Item.DOIPPO.Value.Month - _dor2.Month + 12 * (Item.DOIPPO.Value.Year - _dor2.Year));
                                        DateTime firstDayOfTheMonth = new DateTime(_dor2.Year, _dor2.Month, 1);
                                        _dor2 = Convert.ToDateTime(firstDayOfTheMonth).AddMonths(1);
                                        if (month > 0)
                                        {
                                            Decimal MonthlyTax = _tax;
                                            for (int j = 0; j < PBmonth; j++)
                                            {
                                                string dastartdate = "01/01/" + _dor2.Year;
                                                string dasMiddate = "07/01/" + _dor2.Year;
                                                DateTime _dastartdate = Convert.ToDateTime(dastartdate);
                                                DateTime _dasMiddate = Convert.ToDateTime(dasMiddate);
                                                DateTime ADADate = DateTime.MinValue;

                                                var DA = from daitem in PE.tblDaReviseds
                                                         where daitem.DateOfRate.Value.Year == _dor2.Year
                                                         select daitem;

                                                int i = 0;
                                                int _DaCount = DA.Count();
                                                if (_DaCount > 0)
                                                {
                                                    foreach (var item in DA)
                                                    {
                                                        if (_DaCount > 1)
                                                        {
                                                            if (_dor2 >= _dastartdate && _dor2 < _dasMiddate)
                                                            {
                                                                ADANEW2 = item.DaRate.Value;
                                                                break;
                                                            }
                                                            if (i == 1)
                                                            {
                                                                if (_dor2 >= _dasMiddate)
                                                                {
                                                                    ADANEW2 = item.DaRate.Value;
                                                                    break;
                                                                }
                                                            }
                                                            i = 1;
                                                        }
                                                        else
                                                        {
                                                            if (_dor2 >= _dastartdate && _dor2 < _dasMiddate)
                                                            {
                                                                ADANEW2 = item.DaRate.Value;
                                                                break;
                                                            }
                                                            else
                                                            {
                                                                ADANEW2 = item.DaRate.Value;
                                                                break;
                                                            }
                                                        }
                                                    }
                                                }
                                                PensionRollModel PRMNEW2 = new PensionRollModel();
                                                PRMNEW2.ADAAmount = Convert.ToString(Math.Round((calculatedAmount * ADANEW2) / 100, MidpointRounding.AwayFromZero));

                                                PRMNEW2.BasicPension = Item.POC == 3 ? "0" : calculatedAmount.ToString();
                                                PRMNEW2.familyPension = Item.POC == 3 ? calculatedAmount.ToString() : "0";

                                                if (PPOExist == 0)
                                                {
                                                    CurPPovalue = PPOExistInpensionRole(Item.PPOID);
                                                    if (CurPPovalue == "5")
                                                    {
                                                        PRMNEW2.CurrentPPO = CurPPovalue;
                                                        PPOExist = 1;
                                                    }
                                                }
                                                else if (CurPPovalue == "5")
                                                    PRMNEW2.CurrentPPO = "5";
                                                else
                                                    PRMNEW2.CurrentPPO = "2";

                                                PRMNEW2.ADAArrear = PRMNEW2.DCRGArrear = PRMNEW2.DCRG = PRMNEW2.LTCAmount = PRMNEW2.TotalCommutation = "0";
                                                PRMNEW2.designation = Item.POC == 3 ? "Wife / Husband Of :" + Item.Name : Item.Designation;
                                                PRMNEW2.DCOconcern = Item.DDOConcern;
                                                PRMNEW2.Revised = Item.IsRevised == 1 ? "Revised" : "Not Revised";

                                                decimal MedicalAllowence2 = 0;
                                                if (Item.ISMedicalAllowence == 1)
                                                {
                                                    if (_dor2 > validamay)
                                                        MedicalAllowence2 = 1000;
                                                    else
                                                        MedicalAllowence2 = 500;
                                                }
                                                if (Item.Share > 0)
                                                {
                                                    Decimal TotalAmount = (Convert.ToDecimal(MedicalAllowence2) * Convert.ToDecimal(Item.Share)) / 100;
                                                    PRMNEW2.MedicalAllowence = Convert.ToString(Math.Round(TotalAmount, MidpointRounding.AwayFromZero));
                                                }
                                                else
                                                    PRMNEW2.MedicalAllowence = Convert.ToString(Math.Round(Convert.ToDecimal(MedicalAllowence2), MidpointRounding.AwayFromZero));

                                                PRMNEW2.Name = PensionerName;
                                                PRMNEW2.Netpension = Convert.ToString(Math.Round((calculatedAmount + (calculatedAmount * ADANEW2) / 100), MidpointRounding.AwayFromZero) + Convert.ToDecimal(PRMNEW2.MedicalAllowence) + Convert.ToDecimal(PRMNEW2.DCRG) + Convert.ToDecimal(PRMNEW2.TotalCommutation) + Convert.ToDecimal(PRMNEW2.LTCAmount) + Convert.ToDecimal(PRMNEW2.OtherArrear) + Convert.ToDecimal(PRMNEW2.DCRGArrear) + Convert.ToDecimal(PRMNEW2.ADAArrear));
                                                PRMNEW2.PPONumber = Item.PPOID.ToString();

                                                PRMNEW2.Taxamount = Math.Round(MonthlyTax, MidpointRounding.AwayFromZero).ToString();
                                                PRMNEW2.RecoveryAmount = PRMNEW2.OtherArrear = PRMNEW2.commutationAmount = "0";
                                                if (Item.ISBankPPO == 1)
                                                    PRMNEW2.commutationAmount = Convert.ToString(Item.CommutationPensionMonthly);

                                                PRMNEW2.DOR = CommanFunction.CheckNullDate(Item.DOR.Value);//).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.DOR).ToString("dd/MM/yyyy");
                                                PRMNEW2.DOE = CommanFunction.CheckNullDate(Item.DOE.Value);//.ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.DOE).ToString("dd/MM/yyyy");
                                                PRMNEW2.VoluntaryDate = CommanFunction.CheckNullDate(Item.VoluntaryRetirementdate.Value);//.ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.VoluntaryRetirementdate).ToString("dd/MM/yyyy");
                                                PRMNEW2.Compulsorydate = CommanFunction.CheckNullDate(Item.RetirementTypedate.Value);//.ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.RetirementTypedate).ToString("dd/MM/yyyy");

                                                PRMNEW2.BankName = _BankName;
                                                PRMNEW2.AccountNO = AccountNo;
                                                PRMNEW2.Month = _dor2.Month;
                                                PRMNEW2.year = _dor2.Year;
                                                RemarksNew = _dor2.ToString("MMM") + " , " + _dor2.Year;
                                                PRMNEW2.Remarks = RemarksNew + " with " + ADANEW2 + " DA";
                                                PRMNEW2.TotalAmount = Convert.ToString(Convert.ToDecimal(PRMNEW2.Netpension) - (Convert.ToDecimal(PRMNEW2.Taxamount) + Convert.ToDecimal(PRMNEW2.RecoveryAmount) + Convert.ToDecimal(PRMNEW2.commutationAmount)));
                                                PRMNEW2.IFSCCode = IFSCCODe;
                                                PRMNEW2.panNo = PanNo;
                                                PRMNEW2.PensionStatus = 0;
                                                PRMNEW2.BasicPensionEndDate = Item.POC == 3 ? Convert.ToString(Item.BasicPensionEndDate) : "";
                                                PRMNEW2.Srno = srno + " - " + ChangeRoman.ToRoman(j + 1);
                                                PRMNEW2.LastAda = Convert.ToString(Item.oldADaAmount);
                                                PRMNEW2.LastAdaArrear = Convert.ToString(Item.oldAdaArrear);
                                             //   PRMNEW2.LastBP = Convert.ToString(Item.oldBasicPension);
                                                PRMNEW2.LastCommutation = Convert.ToString(Item.oldCommutationAmount);
                                               // PRMNEW2.LastFP = Convert.ToString(Item.oldBasicPension);

                                                if (Item.POC <= 2)
                                                {
                                                    PRMNEW2.LastBP = Convert.ToString(Item.oldBasicPension);
                                                    PRMNEW2.LastFP = "0";
                                                }
                                                else if (Item.POC == 3 && Item.Name == Item.oldName)
                                                {
                                                    PRMNEW2.LastBP = Convert.ToString(Item.oldBasicPension);
                                                    PRMNEW2.LastFP = "0";
                                                }
                                                else
                                                {
                                                    PRMNEW2.LastBP = "0";
                                                    PRMNEW2.LastFP = Convert.ToString(Item.oldBasicPension);
                                                }

                                                PRMNEW2.LastMedi = Convert.ToString(Item.oldMedicalAllowence);
                                                PRMNEW2.LastName = Convert.ToString(Item.oldName);
                                                PRMNEW2.LastNetPension = Convert.ToString(Item.oldNetPension);
                                                PRMNEW2.LastOtherArrear = Convert.ToString(Item.oldOtherArrear);
                                                PRMNEW2.LastRecovery = Convert.ToString(Item.oldRecoveryAmount);
                                                PRMNEW2.LastStatus = Convert.ToString(Item.oldStatus);
                                                PRMNEW2.LastTax = Convert.ToString(Item.oldTaxAmount);
                                                PRMNEW2.LastTotal = Convert.ToString(Item.oldTotalAmount);
                                                PRMNEW2.LastRemarks = Convert.ToString(Item.oldRemarks);
                                                PRMNEW2.LastPPONumber = Item.oldPPONo;


                                                PRMNEW2.LastCreateDate = Item.OldCreatedDate.ToString();
                                                PRMNEW2.basicDiff = Convert.ToString(Convert.ToDecimal(PRMNEW2.BasicPension) - Convert.ToDecimal(PRMNEW2.LastBP == "" ? "0" : PRMNEW2.LastBP));
                                                PRMNEW2.FamilyDiff = Convert.ToString(Convert.ToDecimal(PRMNEW2.familyPension) - Convert.ToDecimal(PRMNEW2.LastFP == "" ? "0" : PRMNEW2.LastFP));
                                                PRMNEW2.MedicalDiff = Convert.ToString(Convert.ToDecimal(PRMNEW2.MedicalAllowence) - Convert.ToDecimal(PRMNEW2.LastMedi == "" ? "0" : PRMNEW2.LastMedi));
                                                PRMNEW2.AdaAmountDiff = Convert.ToString(Convert.ToDecimal(PRMNEW2.ADAAmount) - Convert.ToDecimal(PRMNEW2.LastAda == "" ? "0" : PRMNEW2.LastAda));
                                                PRMNEW2.CommutationDiff = Convert.ToString(Convert.ToDecimal(PRMNEW2.commutationAmount) - Convert.ToDecimal(PRMNEW2.LastCommutation == "" ? "0" : PRMNEW2.LastCommutation));
                                                PRMNEW2.RecoveryDiff = Convert.ToString(Convert.ToDecimal(PRMNEW2.RecoveryAmount) - Convert.ToDecimal(PRMNEW2.LastRecovery == "" ? "0" : PRMNEW2.LastRecovery));
                                                PRMNEW2.TaxAmountDiff = Convert.ToString(Convert.ToDecimal(PRMNEW2.Taxamount) - Convert.ToDecimal(PRMNEW2.LastTax == "" ? "0" : PRMNEW2.LastTax));


                                                _PensionRollModel.Add(PRMNEW2);
                                                _dor2 = _dor2.AddMonths(1);
                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                if (Item.LastDa == currentda && Diffmonth > 1)
                                {
                                    PRM.ADAAmount = Convert.ToString(Math.Round(Convert.ToDecimal((calculatedAmount * Item.LastDa) / 100), MidpointRounding.AwayFromZero));
                                    PRM.BasicPension = Item.POC == 3 ? "0" : calculatedAmount.ToString();
                                    PRM.familyPension = Item.POC == 3 ? calculatedAmount.ToString() : "0";

                                    if (PPONolistPrevious != null)
                                    {
                                        if (PPONolistPrevious.Contains(Item.PPOID))
                                            PRM.CurrentPPO = "8";
                                        else if (PPONolistLIfe.Contains(Item.PPOID))
                                            PRM.CurrentPPO = "9";
                                        else if (PPONolistDCRG.Contains(Item.PPOID))
                                            PRM.CurrentPPO = "10";
                                    }
                                    if (PPONolistDiffBPFP != null)
                                    {
                                        if (PPONolistDiffBPFP.Contains(Item.PPOID) && string.IsNullOrEmpty(PRM.CurrentPPO))
                                            PRM.CurrentPPO = "11";
                                        else if (PPONolistDiffBPFP.Contains(Item.PPOID) && PRM.CurrentPPO == "8")
                                            PRM.CurrentPPO = "88";
                                        else if (PPONolistDiffBPFP.Contains(Item.PPOID) && PRM.CurrentPPO == "9")
                                            PRM.CurrentPPO = "99";
                                        else if (PPONolistDiffBPFP.Contains(Item.PPOID) && PRM.CurrentPPO == "10")
                                            PRM.CurrentPPO = "100";
                                    }
                                    //else
                                    //    PRM.CurrentPPO = "12";

                                    PRM.Reminder = Item.Reminder;
                                    PRM.ADAArrear = PRM.LTCAmount = PRM.TotalCommutation = PRM.DCRG = PRM.DCRGArrear = "0";

                                    if (Item.Relation > 0)
                                        PRM.designation = CommanFunction.Relation(Item.Relation) + " of " + Item.Name;
                                    else
                                        PRM.designation = Item.POC == 3 ? "wife/Husband Of :" + Item.Name : Item.Designation;

                                    PRM.Revised = Item.IsRevised == 1 ? "Revised" : "Not Revised";
                                    PRM.DCOconcern = Item.DDOConcern;
                                    //PRM.LTCAmount =Item.LTCStatus == 1? Convert.ToString(Math.Round(Convert.ToDecimal(calculatedAmount * Item.LastDa) / 100, MidpointRounding.AwayFromZero)):"0";                                   

                                    if (Item.POC != 3 && _Date > Item.CommutationStartDate && (Item.CommutationStatus == 0 || Item.CommutationStatus == 2 || Item.ISBankPPO == 1))
                                        PRM.commutationAmount = Convert.ToString(Math.Round(Convert.ToDecimal(Item.CommutationPensionMonthly), MidpointRounding.AwayFromZero));
                                    else
                                        PRM.commutationAmount = "0";

                                    PRM.DOR = CommanFunction.CheckNullDate(Item.DOR.Value);//.ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.DOR).ToString("dd/MM/yyyy");
                                    PRM.DOE = CommanFunction.CheckNullDate(Item.DOE.Value);//.ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.DOE).ToString("dd/MM/yyyy");
                                    PRM.VoluntaryDate = CommanFunction.CheckNullDate(Item.VoluntaryRetirementdate.Value);//.ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.VoluntaryRetirementdate).ToString("dd/MM/yyyy");
                                    PRM.Compulsorydate = CommanFunction.CheckNullDate(Item.RetirementTypedate.Value);//.ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.RetirementTypedate).ToString("dd/MM/yyyy");
                                    PRM.OtherArrear = Item.OtherArrearstatus == 1 ? Convert.ToString(Math.Round(Convert.ToDecimal(Item.Otherarrear), MidpointRounding.AwayFromZero)) : "0";

                                    ViewBag.DOr = "C";
                                    string test = string.Empty;
                                    decimal MedicalAllowence3 = 0;
                                    if (Item.ISMedicalAllowence == 1)
                                    {
                                        test = test + "1";
                                        if (Item.MedicalAllowence < 1000 && Item.MedicalAllowence > 0)
                                        {
                                            test = test + "2";
                                            MedicalAllowence3 = Item.MedicalAllowence.Value;
                                        }
                                        else
                                        {
                                            MedicalAllowence3 = 1000;
                                        }
                                    }

                                    //PRM.MedicalAllowence = Convert.ToString(Math.Round(Convert.ToDecimal(MedicalAllowence3), MidpointRounding.AwayFromZero));

                                    if (Item.Share > 0)
                                    {
                                        Decimal TotalAmount = (Convert.ToDecimal(MedicalAllowence3) * Convert.ToDecimal(Item.Share)) / 100;
                                        PRM.MedicalAllowence = Convert.ToString(Math.Round(TotalAmount, MidpointRounding.AwayFromZero));
                                    }
                                    else
                                        PRM.MedicalAllowence = Convert.ToString(Math.Round(Convert.ToDecimal(MedicalAllowence3), MidpointRounding.AwayFromZero));

                                    PRM.Name = PensionerName;
                                    PRM.Netpension = Convert.ToString(Math.Round(Convert.ToDecimal(((calculatedAmount + (calculatedAmount * Item.LastDa) / 100) + Convert.ToDecimal(PRM.MedicalAllowence) + Convert.ToDecimal(PRM.DCRG) + Convert.ToDecimal(PRM.TotalCommutation) + Convert.ToDecimal(PRM.LTCAmount) + Convert.ToDecimal(PRM.OtherArrear) + Convert.ToDecimal(PRM.DCRGArrear) + Convert.ToDecimal(PRM.ADAArrear))), MidpointRounding.AwayFromZero));

                                    PRM.PPONumber = Item.PPOID.ToString();
                                    PRM.RecoveryAmount = Convert.ToString(Math.Round(Convert.ToDecimal(Item.RecoveryAmount == null ? 0 : Item.RecoveryAmount), MidpointRounding.AwayFromZero));
                                    PRM.Taxamount = (Math.Round(_tax, MidpointRounding.AwayFromZero)).ToString();

                                    PRM.BankName = _BankName;
                                    PRM.AccountNO = AccountNo;
                                    PRM.TotalAmount = Convert.ToString(Convert.ToDecimal(PRM.Netpension) - (Convert.ToDecimal(PRM.Taxamount) + Convert.ToDecimal(PRM.RecoveryAmount) + Convert.ToDecimal(PRM.commutationAmount)));

                                    int _pensionStatus = 0;
                                    _pensionStatus = LifeCertificateMonth > 0 ? 4 : 1;
                                    if (m == PensionRound - 1)
                                        PRM.Remarks = Remarks + " with " + Item.LastDa + " DA";
                                    else
                                        PRM.Remarks = Item.LifeStartDate.Value.AddMonths(m).ToString("MMM") + " - " + Item.LifeStartDate.Value.AddMonths(m).Year + "Month Pension Reason Life Certificate" + " with " + Item.LastDa + " DA";

                                    PRM.Month = month;
                                    PRM.year = year2;
                                    PRM.BasicPensionStatus = Item.BasicPensionStatus.Value;
                                    PRM.IFSCCode = IFSCCODe;
                                    PRM.panNo = PanNo;
                                    PRM.PensionStatus = _pensionStatus;
                                    PRM.BasicPensionEndDate = Item.POC == 3 ? Convert.ToString(Item.BasicPensionEndDate) : "";
                                    PRM.Srno = srno.ToString();

                                    PRM.LastAda = Convert.ToString(Item.oldADaAmount);
                                    PRM.LastAdaArrear = Convert.ToString(Item.oldAdaArrear);
                                    
                                    PRM.LastCommutation = Convert.ToString(Item.oldCommutationAmount);

                                    //PRM.LastBP = Convert.ToString(Item.oldBasicPension);
                                    //PRM.LastFP = Convert.ToString(Item.oldBasicPension);

                                    if (Item.POC <= 2)
                                    {
                                        PRM.LastBP = Convert.ToString(Item.oldBasicPension);
                                        PRM.LastFP = "0";
                                    }
                                    else if (Item.POC == 3 && Item.Name == Item.oldName)
                                    {
                                        PRM.LastBP = Convert.ToString(Item.oldBasicPension);
                                        PRM.LastFP = "0";
                                    }
                                    else
                                    {
                                        PRM.LastBP = "0";
                                        PRM.LastFP = Convert.ToString(Item.oldBasicPension);
                                    }



                                    PRM.LastMedi = Convert.ToString(Item.oldMedicalAllowence);
                                    PRM.LastName = Convert.ToString(Item.oldName);
                                    PRM.LastNetPension = Convert.ToString(Item.oldNetPension);
                                    PRM.LastOtherArrear = Convert.ToString(Item.oldOtherArrear);
                                    PRM.LastRecovery = Convert.ToString(Item.oldRecoveryAmount);
                                    PRM.LastStatus = Convert.ToString(Item.oldStatus);
                                    PRM.LastTax = Convert.ToString(Item.oldTaxAmount);
                                    PRM.LastTotal = Convert.ToString(Item.oldTotalAmount);
                                    PRM.LastRemarks = Convert.ToString(Item.oldRemarks);
                                    PRM.LastPPONumber = Item.oldPPONo;

                                    PRM.LastCreateDate = Item.OldCreatedDate.ToString();
                                    //PRM.basicDiff = Convert.ToString(Convert.ToDecimal(PRM.BasicPension) - Convert.ToDecimal(PRM.LastBP));
                                    //PRM.FamilyDiff = Convert.ToString(Convert.ToDecimal(PRM.familyPension) - Convert.ToDecimal(PRM.LastFP));

                                    PRM.basicDiff = Convert.ToString(Convert.ToDecimal(PRM.BasicPension) - Convert.ToDecimal(PRM.LastBP == "" ? "0" : PRM.LastBP));
                                    PRM.FamilyDiff = Convert.ToString(Convert.ToDecimal(PRM.familyPension) - Convert.ToDecimal(PRM.LastFP == "" ? "0" : PRM.LastFP));
                                    PRM.MedicalDiff = Convert.ToString(Convert.ToDecimal(PRM.MedicalAllowence) - Convert.ToDecimal(PRM.LastMedi == "" ? "0" : PRM.LastMedi));
                                    PRM.AdaAmountDiff = Convert.ToString(Convert.ToDecimal(PRM.ADAAmount) - Convert.ToDecimal(PRM.LastAda == "" ? "0" : PRM.LastAda));
                                    PRM.CommutationDiff = Convert.ToString(Convert.ToDecimal(PRM.commutationAmount) - Convert.ToDecimal(PRM.LastCommutation == "" ? "0" : PRM.LastCommutation));
                                    PRM.RecoveryDiff = Convert.ToString(Convert.ToDecimal(PRM.RecoveryAmount) - Convert.ToDecimal(PRM.LastRecovery == "" ? "0" : PRM.LastRecovery));
                                    PRM.TaxAmountDiff = Convert.ToString(Convert.ToDecimal(PRM.Taxamount) - Convert.ToDecimal(PRM.LastTax == "" ? "0" : PRM.LastTax));




                                    _PensionRollModel.Add(PRM);
                                    int ADANEW = 0;
                                    DateTime _dor = DateTime.MinValue;

                                    string CurPPovalue = string.Empty;
                                    int PPOExist = 0;
                                    #region This Section create Previous Month pension
                                    if (Item.BasicPensionStatus == 1)
                                    {
                                        _dor = Item.RetireButNotPPoIssue.Value;
                                        int basicpensionmonth = (Item.DOIPPO.Value.Month - _dor.Month + 12 * (Item.DOIPPO.Value.Year - _dor.Year)) - 1;
                                        DateTime firstDayOfTheMonth = new DateTime(_dor.Year, _dor.Month, 1);
                                        _dor = Convert.ToDateTime(firstDayOfTheMonth).AddMonths(1);
                                        if (basicpensionmonth > 0)
                                        {
                                            decimal _taxMon = _tax;
                                            for (int j = 0; j < basicpensionmonth; j++)
                                            {
                                                PensionRollModel PRMNEW = new PensionRollModel();
                                                string dastartdate = "01/01/" + _dor.Year;
                                                string dasMiddate = "07/01/" + _dor.Year;
                                                DateTime _dastartdate = Convert.ToDateTime(dastartdate);
                                                DateTime _dasMiddate = Convert.ToDateTime(dasMiddate);
                                                DateTime ADADate = DateTime.MinValue;

                                                var DA = from daitem in PE.tblDas
                                                         where daitem.DateOfRate.Value.Year == _dor.Year
                                                         select daitem;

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
                                                else
                                                {
                                                    ADANEW = Item.LastDa.Value;
                                                }

                                                PRMNEW.ADAAmount = Convert.ToString(Math.Round((calculatedAmount * ADANEW) / 100, MidpointRounding.AwayFromZero));

                                                PRMNEW.BasicPension = Convert.ToString(familypension == 0 ? Item.NetPension : 0);
                                                PRMNEW.familyPension = Convert.ToString(familypension == 1 ? Item.NetFamilyPension : 0);
                                                PRMNEW.Revised = Item.IsRevised == 1 ? "Revised" : "Not Revised";
                                                PRMNEW.BasicPension = Item.POC == 3 ? "0" : calculatedAmount.ToString();
                                                PRMNEW.familyPension = Item.POC == 3 ? "0" : calculatedAmount.ToString();

                                                if (PPOExist == 0)
                                                {
                                                    CurPPovalue = PPOExistInpensionRole(Item.PPOID);
                                                    if (CurPPovalue == "5")
                                                    {
                                                        PRMNEW.CurrentPPO = CurPPovalue;
                                                        PPOExist = 1;
                                                    }
                                                }
                                                else if (CurPPovalue == "5")
                                                    PRMNEW.CurrentPPO = "5";
                                                else
                                                    PRMNEW.CurrentPPO = "2";

                                                PRMNEW.OtherArrear = PRMNEW.TotalCommutation = PRMNEW.LTCAmount = PRMNEW.DCRG = PRMNEW.ADAArrear = PRMNEW.DCRGArrear = "0";
                                                PRMNEW.designation = Item.POC == 3 ? "wife/Husband Of :" + Item.WifeName : Item.Designation;
                                                PRMNEW.DCOconcern = Item.DDOConcern;

                                                decimal MedicalAllowence4 = 0;
                                                if (Item.ISMedicalAllowence == 1)
                                                {
                                                    if (_dor > validamay)
                                                        MedicalAllowence4 = 1000;
                                                    else
                                                        MedicalAllowence4 = 500;
                                                }

                                                if (Item.Share > 0)
                                                {
                                                    Decimal TotalAmount = (Convert.ToDecimal(MedicalAllowence4) * Convert.ToDecimal(Item.Share)) / 100;
                                                    PRMNEW.MedicalAllowence = Convert.ToString(Math.Round(TotalAmount, MidpointRounding.AwayFromZero));
                                                }
                                                else
                                                    PRMNEW.MedicalAllowence = Convert.ToString(Math.Round(Convert.ToDecimal(MedicalAllowence4), MidpointRounding.AwayFromZero));

                                                //PRMNEW.MedicalAllowence = Convert.ToString(Math.Round(Convert.ToDecimal(Item.MedicalAllowence), MidpointRounding.AwayFromZero));
                                                PRMNEW.Name = PensionerName;
                                                PRMNEW.Netpension = Convert.ToString(Math.Round(Convert.ToDecimal((calculatedAmount + (calculatedAmount * ADANEW) / 100) + Convert.ToDecimal(PRMNEW.MedicalAllowence) + Convert.ToDecimal(PRMNEW.DCRG) + Convert.ToDecimal(PRMNEW.TotalCommutation) + Convert.ToDecimal(PRMNEW.LTCAmount) + Convert.ToDecimal(PRMNEW.OtherArrear) + Convert.ToDecimal(PRMNEW.DCRGArrear) + Convert.ToDecimal(PRM.ADAArrear)), MidpointRounding.AwayFromZero));
                                                PRMNEW.PPONumber = Item.PPOID.ToString();
                                                PRMNEW.RecoveryAmount = Convert.ToString(Math.Round(Convert.ToDecimal(Item.RecoveryAmount == null ? 0 : Item.RecoveryAmount), MidpointRounding.AwayFromZero));
                                                PRMNEW.Taxamount = (Math.Round(_taxMon, MidpointRounding.AwayFromZero)).ToString();

                                                if (Item.POC != 3 && Item.ISBankPPO == 1 && _Date > Item.CommutationStartDate)
                                                    PRMNEW.commutationAmount = Convert.ToString(Math.Round(Convert.ToDecimal(Item.CommutationPensionMonthly), MidpointRounding.AwayFromZero));
                                                else
                                                    PRMNEW.commutationAmount = "0";// Convert.ToString(Item.CommutationPensionMonthly);

                                                PRMNEW.DOR = CommanFunction.CheckNullDate(Item.DOR.Value);//.ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.DOR).ToString("dd/MM/yyyy");
                                                PRMNEW.BankName = _BankName;
                                                PRMNEW.AccountNO = AccountNo;
                                                PRMNEW.DOE = CommanFunction.CheckNullDate(Item.DOE.Value);//.ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.DOE).ToString("dd/MM/yyyy");
                                                PRMNEW.VoluntaryDate = CommanFunction.CheckNullDate(Item.VoluntaryRetirementdate.Value);//.ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.VoluntaryRetirementdate).ToString("dd/MM/yyyy");
                                                PRMNEW.Compulsorydate = CommanFunction.CheckNullDate(Item.RetirementTypedate.Value);//.ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.RetirementTypedate).ToString("dd/MM/yyyy");

                                                PRMNEW.Month = _dor.Month;
                                                PRMNEW.year = _dor.Year;
                                                RemarksNew = _dor.ToString("MMM") + " , " + _dor.Year;
                                                PRMNEW.Remarks = RemarksNew + " with " + ADANEW + " DA";
                                                PRMNEW.TotalAmount = Convert.ToString(Convert.ToDecimal(PRMNEW.Netpension) - (Convert.ToDecimal(PRMNEW.Taxamount) + Convert.ToDecimal(PRMNEW.RecoveryAmount) + Convert.ToDecimal(PRMNEW.commutationAmount)));
                                                PRMNEW.IFSCCode = IFSCCODe;
                                                PRMNEW.panNo = PanNo;
                                                PRMNEW.PensionStatus = 0;
                                                PRMNEW.BasicPensionEndDate = Item.POC == 3 ? Convert.ToString(Item.BasicPensionEndDate) : string.Empty;
                                                PRMNEW.Srno = srno + " - " + ChangeRoman.ToRoman(j + 1);

                                                PRMNEW.LastAda = Convert.ToString(Item.oldADaAmount);
                                                PRMNEW.LastAdaArrear = Convert.ToString(Item.oldAdaArrear);                                           

                                                if (Item.POC == 1)
                                                {
                                                    PRMNEW.LastBP = Convert.ToString(Item.oldBasicPension);
                                                    PRMNEW.LastFP = "0";
                                                }
                                                else if (Item.POC == 3 && Item.Name == Item.oldName)
                                                {
                                                    PRMNEW.LastBP = Convert.ToString(Item.oldBasicPension);
                                                    PRMNEW.LastFP = "0";
                                                }
                                                else
                                                {
                                                    PRMNEW.LastBP = "0";
                                                    PRMNEW.LastFP = Convert.ToString(Item.oldBasicPension); 
                                                }


                                                
                                                PRMNEW.LastCommutation = Convert.ToString(Item.oldCommutationAmount);
                                                
                                                PRMNEW.LastMedi = Convert.ToString(Item.oldMedicalAllowence);
                                                PRMNEW.LastName = Convert.ToString(Item.oldName);
                                                PRMNEW.LastNetPension = Convert.ToString(Item.oldNetPension);
                                                PRMNEW.LastOtherArrear = Convert.ToString(Item.oldOtherArrear);
                                                PRMNEW.LastRecovery = Convert.ToString(Item.oldRecoveryAmount);
                                                PRMNEW.LastStatus = Convert.ToString(Item.oldStatus);
                                                PRMNEW.LastTax = Convert.ToString(Item.oldTaxAmount);
                                                PRMNEW.LastTotal = Convert.ToString(Item.oldTotalAmount);
                                                PRMNEW.LastRemarks = Convert.ToString(Item.oldRemarks);
                                                PRMNEW.LastPPONumber = Item.oldPPONo;

                                                PRMNEW.LastCreateDate = Item.OldCreatedDate.ToString();
                                                
                                                PRMNEW.basicDiff = Convert.ToString(Convert.ToDecimal(PRMNEW.BasicPension) - Convert.ToDecimal(PRMNEW.LastBP == "" ? "0" : PRMNEW.LastBP));
                                                PRMNEW.FamilyDiff = Convert.ToString(Convert.ToDecimal(PRMNEW.familyPension) - Convert.ToDecimal(PRMNEW.LastFP == "" ? "0" : PRMNEW.LastFP));

                                                PRMNEW.MedicalDiff = Convert.ToString(Convert.ToDecimal(PRMNEW.MedicalAllowence) - Convert.ToDecimal(PRMNEW.LastMedi == "" ? "0" : PRMNEW.LastMedi));
                                                PRMNEW.AdaAmountDiff = Convert.ToString(Convert.ToDecimal(PRMNEW.ADAAmount) - Convert.ToDecimal(PRMNEW.LastAda == "" ? "0" : PRMNEW.LastAda));
                                                PRMNEW.CommutationDiff = Convert.ToString(Convert.ToDecimal(PRMNEW.commutationAmount) - Convert.ToDecimal(PRMNEW.LastCommutation == "" ? "0" : PRMNEW.LastCommutation));
                                                PRMNEW.RecoveryDiff = Convert.ToString(Convert.ToDecimal(PRMNEW.RecoveryAmount) - Convert.ToDecimal(PRMNEW.LastRecovery == "" ? "0" : PRMNEW.LastRecovery));
                                                PRMNEW.TaxAmountDiff = Convert.ToString(Convert.ToDecimal(PRMNEW.Taxamount) - Convert.ToDecimal(PRMNEW.LastTax == "" ? "0" : PRMNEW.LastTax));


                                                _PensionRollModel.Add(PRMNEW);
                                                _dor = _dor.AddMonths(1);
                                            }
                                        }
                                    #endregion
                                    }
                                    srno++;
                                }
                                else if (Diffmonth > 1)
                                {
                                    int Adadiff = 0;
                                    decimal AdaArrear = 0;
                                    int monthdiff = 0;
                                    int AdaMonthDiff = ((currentdadate.Year - Item.LastDADate.Value.Year) * 12 + currentdadate.Month - Item.LastDADate.Value.Month) - 1;
                                    if (Item.RetireButNotPPoIssue.Value.Month <= 6)
                                        monthdiff = Item.RetireButNotPPoIssue.Value.Month;
                                    else
                                        monthdiff = Item.RetireButNotPPoIssue.Value.Month - 6;

                                    if (monthdiff > 0)
                                    {
                                        Adadiff = currentda - Item.LastDa.Value;
                                        AdaArrear = Math.Round(Convert.ToDecimal((calculatedAmount * Adadiff) / 100), MidpointRounding.AwayFromZero) * AdaMonthDiff;
                                    }

                                    PRM.ADAAmount = Convert.ToString(Math.Round(Convert.ToDecimal((calculatedAmount * currentda) / 100), MidpointRounding.AwayFromZero));
                                    PRM.ADAArrear = Math.Round(AdaArrear, MidpointRounding.AwayFromZero).ToString();
                                    PRM.BasicPension = Item.POC == 3 ? "0" : calculatedAmount.ToString();
                                    PRM.familyPension = Item.POC == 3 ? calculatedAmount.ToString() : "0";
                                    PRM.Reminder = Item.Reminder;
                                    if (PPONolistPrevious != null)
                                    {
                                        if (PPONolistPrevious.Contains(Item.PPOID))
                                            PRM.CurrentPPO = "8";
                                        else if (PPONolistLIfe.Contains(Item.PPOID))
                                            PRM.CurrentPPO = "9";
                                        else if (PPONolistDCRG.Contains(Item.PPOID))
                                            PRM.CurrentPPO = "10";
                                    }
                                    if (PPONolistDiffBPFP != null)
                                    {
                                        if (PPONolistDiffBPFP.Contains(Item.PPOID) && string.IsNullOrEmpty(PRM.CurrentPPO))
                                            PRM.CurrentPPO = "11";
                                        else if (PPONolistDiffBPFP.Contains(Item.PPOID) && PRM.CurrentPPO == "8")
                                            PRM.CurrentPPO = "88";
                                        else if (PPONolistDiffBPFP.Contains(Item.PPOID) && PRM.CurrentPPO == "9")
                                            PRM.CurrentPPO = "99";
                                        else if (PPONolistDiffBPFP.Contains(Item.PPOID) && PRM.CurrentPPO == "10")
                                            PRM.CurrentPPO = "100";
                                    }

                                    PRM.TotalCommutation = PRM.DCRG = PRM.LTCAmount = PRM.DCRGArrear = "0";
                                    if (Item.Relation > 0)
                                        PRM.designation = CommanFunction.Relation(Item.Relation) + " of " + Item.Name;
                                    else
                                        PRM.designation = Item.POC == 3 ? "wife/Husband Of :" + Item.Name : Item.Designation;

                                    PRM.DCOconcern = Item.DDOConcern;
                                    PRM.Revised = Item.IsRevised == 1 ? "Revised" : "Not Revised";
                                    PRM.OtherArrear = Item.OtherArrearstatus == 1 ? Convert.ToString(Math.Round(Convert.ToDecimal(Item.Otherarrear), MidpointRounding.AwayFromZero)) : "0";

                                    decimal MedicalAllowence5 = 0;
                                    if (Item.ISMedicalAllowence == 1)
                                        MedicalAllowence5 = 1000;

                                    if (Item.Share > 0)
                                    {
                                        Decimal TotalAmount = (Convert.ToDecimal(MedicalAllowence5) * Convert.ToDecimal(Item.Share)) / 100;
                                        PRM.MedicalAllowence = Convert.ToString(Math.Round(TotalAmount, MidpointRounding.AwayFromZero));
                                    }
                                    else
                                        PRM.MedicalAllowence = Convert.ToString(Math.Round(Convert.ToDecimal(MedicalAllowence5), MidpointRounding.AwayFromZero));

                                    PRM.Name = PensionerName;
                                    PRM.Netpension = Convert.ToString(Math.Round((calculatedAmount + (calculatedAmount * currentda) / 100), MidpointRounding.AwayFromZero) + Convert.ToDecimal(PRM.MedicalAllowence) + Convert.ToDecimal(PRM.DCRG) + Convert.ToDecimal(PRM.TotalCommutation) + Convert.ToDecimal(PRM.LTCAmount) + Convert.ToDecimal(PRM.OtherArrear) + Convert.ToDecimal(PRM.DCRGArrear) + Convert.ToDecimal(PRM.ADAArrear));
                                    PRM.PPONumber = Item.PPOID.ToString();
                                    PRM.RecoveryAmount = Convert.ToString(Math.Round(Convert.ToDecimal(Item.RecoveryAmount == null ? 0 : Item.RecoveryAmount), MidpointRounding.AwayFromZero));
                                    PRM.Taxamount = Math.Round(_tax, MidpointRounding.AwayFromZero).ToString();
                                    PRM.LastDa = currentda.ToString();
                                    PRM.LastDadate = Convert.ToString(currentdadate);
                                    if (Item.POC != 3 && _Date > Item.CommutationStartDate && (Item.CommutationStatus == 0 || Item.CommutationStatus == 2 || Item.ISBankPPO == 1))
                                        PRM.commutationAmount = Convert.ToString(Math.Round(Convert.ToDecimal(Item.CommutationPensionMonthly), MidpointRounding.AwayFromZero));
                                    else
                                        PRM.commutationAmount = "0";

                                    PRM.TotalAmount = Convert.ToString(Convert.ToDecimal(PRM.Netpension) - (Convert.ToDecimal(PRM.Taxamount) + Convert.ToDecimal(PRM.RecoveryAmount) + Convert.ToDecimal(PRM.commutationAmount)));
                                    PRM.DOR = CommanFunction.CheckNullDate(Item.DOR.Value);//.ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.DOR).ToString("dd/MM/yyyy");
                                    PRM.DOE = CommanFunction.CheckNullDate(Item.DOE.Value);//.ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.DOE).ToString("dd/MM/yyyy");
                                    PRM.VoluntaryDate = CommanFunction.CheckNullDate(Item.VoluntaryRetirementdate.Value);//.ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.VoluntaryRetirementdate).ToString("dd/MM/yyyy");
                                    PRM.Compulsorydate = CommanFunction.CheckNullDate(Item.RetirementTypedate.Value);//.ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.RetirementTypedate).ToString("dd/MM/yyyy");

                                    int _pensionStatus = LifeCertificateMonth > 0 ? 4 : 1;

                                    if (m == PensionRound - 1)
                                        PRM.Remarks = Remarks + " with " + currentda.ToString() + " DA";
                                    else
                                        PRM.Remarks = Item.LifeStartDate.Value.AddMonths(m).ToString("MMM") + " - " + Item.LifeStartDate.Value.AddMonths(m).Year + "Month Pension Reason Life Certificate" + " with " + Item.LastDa + " DA";

                                    PRM.BasicPensionStatus = Item.BasicPensionStatus.Value;
                                    PRM.BankName = _BankName;
                                    PRM.Month = month;
                                    PRM.year = year2;
                                    PRM.BasicPensionEndDate = Item.POC == 3 ? Convert.ToString(Item.BasicPensionEndDate) : string.Empty;
                                    PRM.AccountNO = AccountNo;
                                    PRM.IFSCCode = IFSCCODe;
                                    PRM.panNo = PanNo;

                                    PRM.PensionStatus = 1;
                                    PRM.Srno = srno.ToString();
                                    PRM.LastAda = Convert.ToString(Item.oldADaAmount);
                                    PRM.LastAdaArrear = Convert.ToString(Item.oldAdaArrear);                                    
                                    PRM.LastCommutation = Convert.ToString(Item.oldCommutationAmount);

                                    //PRM.LastBP = Convert.ToString(Item.oldBasicPension);
                                    //PRM.LastFP = Convert.ToString(Item.oldBasicPension);
                                    if (Item.POC == 1)
                                    {
                                        PRM.LastBP = Convert.ToString(Item.oldBasicPension);
                                        PRM.LastFP = "0";
                                    }
                                    else if (Item.POC == 3 && Item.Name == Item.oldName)
                                    {
                                        PRM.LastBP = Convert.ToString(Item.oldBasicPension);
                                        PRM.LastFP = "0";
                                    }
                                    else
                                    {
                                        PRM.LastBP = "0";
                                        PRM.LastFP = Convert.ToString(Item.oldBasicPension);
                                    }



                                    PRM.LastMedi = Convert.ToString(Item.oldMedicalAllowence);
                                    PRM.LastName = Convert.ToString(Item.oldName);
                                    PRM.LastNetPension = Convert.ToString(Item.oldNetPension);
                                    PRM.LastOtherArrear = Convert.ToString(Item.oldOtherArrear);
                                    PRM.LastRecovery = Convert.ToString(Item.oldRecoveryAmount);
                                    PRM.LastStatus = Convert.ToString(Item.oldStatus);
                                    PRM.LastTax = Convert.ToString(Item.oldTaxAmount);
                                    PRM.LastTotal = Convert.ToString(Item.oldTotalAmount);
                                    PRM.LastRemarks = Convert.ToString(Item.oldRemarks);
                                    PRM.LastPPONumber = Item.oldPPONo;

                                    PRM.LastCreateDate = Item.OldCreatedDate.ToString();
                                    PRM.basicDiff = Convert.ToString(Convert.ToDecimal(PRM.BasicPension) - Convert.ToDecimal(PRM.LastBP == "" ? "0" : PRM.LastBP));
                                    PRM.FamilyDiff = Convert.ToString(Convert.ToDecimal(PRM.familyPension) - Convert.ToDecimal(PRM.LastFP == "" ? "0" : PRM.LastFP));
                                    PRM.MedicalDiff = Convert.ToString(Convert.ToDecimal(PRM.MedicalAllowence) - Convert.ToDecimal(PRM.LastMedi == "" ? "0" : PRM.LastMedi));
                                    PRM.AdaAmountDiff = Convert.ToString(Convert.ToDecimal(PRM.ADAAmount) - Convert.ToDecimal(PRM.LastAda == "" ? "0" : PRM.LastAda));
                                    PRM.CommutationDiff = Convert.ToString(Convert.ToDecimal(PRM.commutationAmount) - Convert.ToDecimal(PRM.LastCommutation == "" ? "0" : PRM.LastCommutation));
                                    PRM.RecoveryDiff = Convert.ToString(Convert.ToDecimal(PRM.RecoveryAmount) - Convert.ToDecimal(PRM.LastRecovery == "" ? "0" : PRM.LastRecovery));


                                    _PensionRollModel.Add(PRM);
                                    int ADANEW2 = 0;

                                    DateTime _dor2 = DateTime.MinValue;
                                    string CurPPovalue = string.Empty;
                                    int PPOExist = 0;
                                    if (Item.BasicPensionStatus == 1) // if Basic Pension Status 1 its mean previous pension are pending. who will give here.
                                    {
                                        _dor2 = Item.RetireButNotPPoIssue.Value;
                                        //int PBmonth = (Item.DOIPPO.Value.Month - _dor2.Month + 12 * (Item.DOIPPO.Value.Year - _dor2.Year)) - 1;
                                        int PBmonth = (Item.DOIPPO.Value.Month - _dor2.Month + 12 * (Item.DOIPPO.Value.Year - _dor2.Year));
                                        DateTime firstDayOfTheMonth = new DateTime(_dor2.Year, _dor2.Month, 1);
                                        _dor2 = Convert.ToDateTime(firstDayOfTheMonth).AddMonths(1);
                                        if (month > 0)
                                        {
                                            Decimal MonthlyTax = _tax;// GetTaxValue(calculatedAmount * PBmonth, Age, PBmonth);
                                            for (int j = 0; j < PBmonth; j++)
                                            {
                                                string dastartdate = "01/01/" + _dor2.Year;
                                                string dasMiddate = "07/01/" + _dor2.Year;
                                                DateTime _dastartdate = Convert.ToDateTime(dastartdate);
                                                DateTime _dasMiddate = Convert.ToDateTime(dasMiddate);
                                                DateTime ADADate = DateTime.MinValue;

                                                var DA = from daitem in PE.tblDas
                                                         where daitem.DateOfRate.Value.Year == _dor2.Year
                                                         select daitem;

                                                int i = 0;
                                                int _DaCount = DA.Count();
                                                if (_DaCount > 0)
                                                {
                                                    foreach (var item in DA)
                                                    {
                                                        if (_DaCount > 1)
                                                        {
                                                            if (_dor2 >= _dastartdate && _dor2 < _dasMiddate)
                                                            {
                                                                ADANEW2 = item.DaRate.Value;
                                                                break;
                                                            }
                                                            if (i == 1)
                                                            {
                                                                if (_dor2 >= _dasMiddate)
                                                                {
                                                                    ADANEW2 = item.DaRate.Value;
                                                                    break;
                                                                }
                                                            }
                                                            i = 1;
                                                        }
                                                        else
                                                        {
                                                            if (_dor2 >= _dastartdate && _dor2 < _dasMiddate)
                                                            {
                                                                ADANEW2 = item.DaRate.Value;
                                                                break;
                                                            }
                                                            else
                                                            {
                                                                ADANEW2 = item.DaRate.Value;
                                                                break;
                                                            }
                                                        }
                                                    }
                                                }
                                                PensionRollModel PRMNEW2 = new PensionRollModel();
                                                PRMNEW2.ADAAmount = Convert.ToString(Math.Round((calculatedAmount * ADANEW2) / 100, MidpointRounding.AwayFromZero));
                                                PRMNEW2.Revised = Item.IsRevised == 1 ? "Revised" : "Not Revised";
                                                PRMNEW2.BasicPension = Item.POC == 3 ? "0" : calculatedAmount.ToString();
                                                PRMNEW2.familyPension = Item.POC == 3 ? calculatedAmount.ToString() : "0";
                                                PRMNEW2.Reminder = Item.Reminder;
                                                if (PPOExist == 0)
                                                {
                                                    CurPPovalue = PPOExistInpensionRole(Item.PPOID);
                                                    if (CurPPovalue == "5")
                                                    {
                                                        PRMNEW2.CurrentPPO = CurPPovalue;
                                                        PPOExist = 1;
                                                    }
                                                }
                                                else if (CurPPovalue == "5")
                                                    PRMNEW2.CurrentPPO = "5";
                                                else
                                                    PRMNEW2.CurrentPPO = "2";

                                                PRMNEW2.OtherArrear = PRMNEW2.commutationAmount = PRMNEW2.RecoveryAmount = PRMNEW2.DCRG = PRMNEW2.TotalCommutation = PRMNEW2.LTCAmount = PRMNEW2.ADAArrear = PRMNEW2.DCRGArrear = "0";
                                                PRMNEW2.designation = Item.POC == 3 ? "wife/Husband Of :" + Item.Name : Item.Designation;
                                                PRMNEW2.DCOconcern = Item.DDOConcern;

                                                decimal MedicalAllowence6 = 0;
                                                if (Item.ISMedicalAllowence == 1)
                                                {
                                                    if (_dor2 > validamay)
                                                        MedicalAllowence6 = 1000;
                                                    else
                                                        MedicalAllowence6 = 500;
                                                }

                                                if (Item.Share > 0)
                                                {
                                                    Decimal TotalAmount = (Convert.ToDecimal(MedicalAllowence6) * Convert.ToDecimal(Item.Share)) / 100;
                                                    PRMNEW2.MedicalAllowence = Convert.ToString(Math.Round(TotalAmount, MidpointRounding.AwayFromZero));
                                                }
                                                else
                                                    PRMNEW2.MedicalAllowence = Convert.ToString(Math.Round(Convert.ToDecimal(MedicalAllowence6), MidpointRounding.AwayFromZero));


                                                PRMNEW2.Name = PensionerName;
                                                PRMNEW2.Netpension = Convert.ToString(Math.Round((calculatedAmount + (calculatedAmount * ADANEW2) / 100), MidpointRounding.AwayFromZero) + Convert.ToDecimal(PRMNEW2.MedicalAllowence) + Convert.ToDecimal(PRMNEW2.DCRG) + Convert.ToDecimal(PRMNEW2.TotalCommutation) + Convert.ToDecimal(PRMNEW2.LTCAmount) + Convert.ToDecimal(PRMNEW2.OtherArrear) + Convert.ToDecimal(PRMNEW2.DCRGArrear) + Convert.ToDecimal(PRMNEW2.ADAArrear));
                                                PRMNEW2.PPONumber = Item.PPOID.ToString();

                                                PRMNEW2.Taxamount = Math.Round(MonthlyTax, MidpointRounding.AwayFromZero).ToString();
                                                if (Item.ISBankPPO == 1)
                                                    PRMNEW2.commutationAmount = Convert.ToString(Item.CommutationPensionMonthly);

                                                PRMNEW2.DOR = CommanFunction.CheckNullDate(Item.DOR.Value);//.ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.DOR).ToString("dd/MM/yyyy");
                                                PRMNEW2.DOE = CommanFunction.CheckNullDate(Item.DOE.Value);//.ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.DOE).ToString("dd/MM/yyyy");
                                                PRMNEW2.VoluntaryDate = CommanFunction.CheckNullDate(Item.VoluntaryRetirementdate.Value);//.ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.VoluntaryRetirementdate).ToString("dd/MM/yyyy");
                                                PRMNEW2.Compulsorydate = CommanFunction.CheckNullDate(Item.RetirementTypedate.Value);//.ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.RetirementTypedate).ToString("dd/MM/yyyy");
                                                PRMNEW2.BankName = _BankName;
                                                PRMNEW2.AccountNO = AccountNo;
                                                PRMNEW2.Month = _dor2.Month;
                                                PRMNEW2.year = _dor2.Year;
                                                RemarksNew = _dor2.ToString("MMM") + " , " + _dor2.Year;
                                                PRMNEW2.Remarks = RemarksNew + " with " + ADANEW2 + " DA";
                                                PRMNEW2.TotalAmount = Convert.ToString(Convert.ToDecimal(PRMNEW2.Netpension) - (Convert.ToDecimal(PRMNEW2.Taxamount) + Convert.ToDecimal(PRMNEW2.RecoveryAmount) + Convert.ToDecimal(PRMNEW2.commutationAmount)));
                                                PRMNEW2.IFSCCode = IFSCCODe;
                                                PRMNEW2.panNo = PanNo;
                                                PRMNEW2.PensionStatus = _pensionStatus;
                                                PRMNEW2.BasicPensionEndDate = Item.POC == 3 ? Convert.ToString(Item.BasicPensionEndDate) : "";
                                                PRMNEW2.Srno = srno + " - " + ChangeRoman.ToRoman(j + 1);

                                                PRMNEW2.LastAda = Convert.ToString(Item.oldADaAmount);
                                                PRMNEW2.LastAdaArrear = Convert.ToString(Item.oldAdaArrear);
                                                //PRMNEW2.LastBP = Convert.ToString(Item.oldBasicPension);
                                                PRMNEW2.LastCommutation = Convert.ToString(Item.oldCommutationAmount);
                                                //PRMNEW2.LastFP = Convert.ToString(Item.oldBasicPension);

                                                if (Item.POC == 1)
                                                {
                                                    PRMNEW2.LastBP = Convert.ToString(Item.oldBasicPension);
                                                    PRMNEW2.LastFP = "0";
                                                }
                                                else if (Item.POC == 3 && Item.Name == Item.oldName)
                                                {
                                                    PRMNEW2.LastBP = Convert.ToString(Item.oldBasicPension);
                                                    PRMNEW2.LastFP = "0";
                                                }
                                                else
                                                {
                                                    PRMNEW2.LastBP = "0";
                                                    PRMNEW2.LastFP = Convert.ToString(Item.oldBasicPension);
                                                }

                                                PRMNEW2.LastMedi = Convert.ToString(Item.oldMedicalAllowence);
                                                PRMNEW2.LastName = Convert.ToString(Item.oldName);
                                                PRMNEW2.LastNetPension = Convert.ToString(Item.oldNetPension);
                                                PRMNEW2.LastOtherArrear = Convert.ToString(Item.oldOtherArrear);
                                                PRMNEW2.LastRecovery = Convert.ToString(Item.oldRecoveryAmount);
                                                PRMNEW2.LastStatus = Convert.ToString(Item.oldStatus);
                                                PRMNEW2.LastTax = Convert.ToString(Item.oldTaxAmount);
                                                PRMNEW2.LastTotal = Convert.ToString(Item.oldTotalAmount);
                                                PRMNEW2.LastRemarks = Convert.ToString(Item.oldRemarks);
                                                PRMNEW2.LastPPONumber = Item.oldPPONo;
                                                PRMNEW2.LastCreateDate = Item.OldCreatedDate.ToString();
                                                
                                                PRMNEW2.basicDiff = Convert.ToString(Convert.ToDecimal(PRMNEW2.BasicPension) - Convert.ToDecimal(PRMNEW2.LastBP == "" ? "0" : PRMNEW2.LastBP));
                                                PRMNEW2.FamilyDiff = Convert.ToString(Convert.ToDecimal(PRMNEW2.familyPension) - Convert.ToDecimal(PRMNEW2.LastFP == "" ? "0" : PRMNEW2.LastFP));

                                                PRMNEW2.MedicalDiff = Convert.ToString(Convert.ToDecimal(PRMNEW2.MedicalAllowence) - Convert.ToDecimal(PRMNEW2.LastMedi == "" ? "0" : PRMNEW2.LastMedi));
                                                PRMNEW2.AdaAmountDiff = Convert.ToString(Convert.ToDecimal(PRMNEW2.ADAAmount) - Convert.ToDecimal(PRMNEW2.LastAda == "" ? "0" : PRMNEW2.LastAda));
                                                PRMNEW2.CommutationDiff = Convert.ToString(Convert.ToDecimal(PRMNEW2.commutationAmount) - Convert.ToDecimal(PRMNEW2.LastCommutation == "" ? "0" : PRMNEW2.LastCommutation));
                                                PRMNEW2.RecoveryDiff = Convert.ToString(Convert.ToDecimal(PRMNEW2.RecoveryAmount) - Convert.ToDecimal(PRMNEW2.LastRecovery == "" ? "0" : PRMNEW2.LastRecovery));
                                                PRMNEW2.TaxAmountDiff = Convert.ToString(Convert.ToDecimal(PRMNEW2.Taxamount) - Convert.ToDecimal(PRMNEW2.LastTax == "" ? "0" : PRMNEW2.LastTax));
                                                _PensionRollModel.Add(PRMNEW2);
                                                _dor2 = _dor2.AddMonths(1);
                                            }
                                        }
                                    }
                                }
                            }
                        }                    
                        srno++;
                    }

                    foreach (var Item in _PensionRollRight)
                    {
                        if (Item.oldStatus == 99)
                        {
                            ViewBag.Message = "Hello Done";
                            PensionRollModel PRM = new PensionRollModel();
                            PRM.LastAda = Convert.ToString(Item.oldADaAmount);
                            PRM.LastAdaArrear = Convert.ToString(Item.oldAdaArrear);
                            PRM.LastBP = Convert.ToString(Item.oldBasicPension);
                            PRM.LastCommutation = Convert.ToString(Item.oldCommutationAmount);
                            PRM.LastFP = Convert.ToString(Item.oldBasicPension);
                            PRM.LastMedi = Convert.ToString(Item.oldMedicalAllowence);
                            PRM.LastName = Convert.ToString(Item.oldName);
                            PRM.LastNetPension = Convert.ToString(Item.oldNetPension);
                            PRM.LastOtherArrear = Convert.ToString(Item.oldOtherArrear);
                            PRM.LastRecovery = Convert.ToString(Item.oldRecoveryAmount);
                            PRM.LastStatus = Convert.ToString(Item.oldStatus);
                            PRM.LastTax = Convert.ToString(Item.oldTaxAmount);
                            PRM.LastTotal = Convert.ToString(Item.oldTotalAmount);
                            PRM.LastRemarks = Convert.ToString(Item.oldRemarks);
                            PRM.LastPPONumber = Item.oldPPONo;
                            _PensionRollModel.Add(PRM);
                            srno++;
                        }
                    }




                    ViewData["PensionRoll"] = _PensionRollModel;
                    TempData["PensionRoll"] = _PensionRollModel;
                }
                else
                {
                    ViewBag.Message = "This Month Pension Roll has been already Generated";
                }
            }
            #endregion            
            GetPreviosPPO();
            FillBank();
            return View();
        }

        public ActionResult LastMonthAbstractPensionRoll()
        {
            List<AllUserDetailWithBank> _AllUserDetailWithBank = new List<AllUserDetailWithBank>();
            con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();

            cmd = new SqlCommand("LastMonthPenstionRollAbstract", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;            
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    AllUserDetailWithBank BM = new AllUserDetailWithBank();
                    BM.Bankname = ds.Tables[0].Rows[i]["Cr_Date"].ToString();                    // Month Name
                    BM.AccountNo = ds.Tables[0].Rows[i]["NoOfRecords"].ToString(); // Count
                    BM.BankPension = ds.Tables[0].Rows[i]["BasicPension"].ToString();// BasicPension
                    BM.FamilyPension = ds.Tables[0].Rows[i]["FamilyPension"].ToString();// BasicPension
                    BM.MedicalAllowence = ds.Tables[0].Rows[i]["MedicalAllowence"].ToString();
                    BM.AdaAmount = ds.Tables[0].Rows[i]["AdaAmount"].ToString();
                    BM.ArrearAmount = ds.Tables[0].Rows[i]["AdaArrea"].ToString();
                    BM.OtherAmount = ds.Tables[0].Rows[i]["OtherArrear"].ToString();
                    BM.GrossAmount = ds.Tables[0].Rows[i]["TotalAmount"].ToString();
                    BM.Tax = ds.Tables[0].Rows[i]["TaxAmount"].ToString();
                    BM.RecorveryAmount = ds.Tables[0].Rows[i]["RecoveryAmount"].ToString();
                    BM.CommutateAmount = ds.Tables[0].Rows[i]["CommutationAmount"].ToString();
                    BM.NetPension = ds.Tables[0].Rows[i]["NetPension"].ToString();
                    _AllUserDetailWithBank.Add(BM);
                }
            }

            ViewData["_AllUserDetailWithBank"] = _AllUserDetailWithBank;
            return View();
        }


        private int GetPreviousNoOfMonth(DateTime doiPpo, DateTime retireButNotPPOIssuedate)
        {
            int NoOfMonth = 0;
            if (doiPpo.Day > 0 && doiPpo.Day < 30)
                NoOfMonth = (doiPpo.Month - retireButNotPPOIssuedate.Month + 12 * (doiPpo.Year - retireButNotPPOIssuedate.Year)) - 1; //year + dateRetire.Month + 12 - retirebutnotppoissuedate.Month - 1;                    
            else
                NoOfMonth = (doiPpo.Month - retireButNotPPOIssuedate.Month + 12 * (doiPpo.Year - retireButNotPPOIssuedate.Year));

            return NoOfMonth;
        }

        void FillBank()
        {
            var Bank = PE.BankMasters.ToList();
            ViewBag.Bank = Bank;
        }

        protected void GetPreviosPPO()
        {
            DateTime DO = DateTime.Now.AddMonths(1);

            var _PensionRoll = (from _pension in PE.tbluserdetails
                                where _pension.BasicPensionStatus.Value == 1 && _pension.IsPensionallow == 1 && _pension.DOIPPO < DO
                                select _pension).ToList();

            if (_PensionRoll != null)
                ViewBag.PreviousPPO = _PensionRoll.Select(N => new SelectListItem { Text = N.PPOID, Value = N.PPOID.ToString() });

        }

        public int GetccValue()
        {
            int limit = 0;
            con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();

            cmd = new SqlCommand("GetSavingLimit", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
                limit = Convert.ToInt32(ds.Tables[0].Rows[0]["Extratax"].ToString());

            return limit;
        }

        public decimal GetSavingLimit()
        {
            decimal limit = 0;
            con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();

            cmd = new SqlCommand("GetSavingLimit", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            SqlDataAdapter da = new SqlDataAdapter(cmd);

            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
                limit = Convert.ToDecimal(ds.Tables[0].Rows[0]["SavingLimit"].ToString());

            return limit;
        }

        protected int checkRecordExist(int month, int year, int inserttype)
        {
            int returnvalue = 0;
            tblPensionRoleSaveMonth prsm = (from item in PE.tblPensionRoleSaveMonths
                                            where item.InsertMonth == month && item.InsertType == inserttype && item.InsertYear == year
                                            select item).FirstOrDefault();
            if (prsm != null)
                returnvalue = prsm.MonthID;

            return returnvalue;
        }

        protected void GetLastMonthPPOList(int month, int Year)
        {
            string ReturnValue = string.Empty;
            try
            {
                con = new SqlConnection(str);
                if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                    con.Open();

                cmd = new SqlCommand("GetPpoNoNotInLastMonth", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = Int32.MaxValue;
                cmd.Parameters.AddWithValue("@Month", month);
                cmd.Parameters.AddWithValue("@year", Year);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);
                if (ds != null)
                {
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0][0].ToString()))
                        PPONolistPrevious = ds.Tables[0].Rows[0][0].ToString().Split(',');

                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0][1].ToString()))
                        PPONolistLIfe = ds.Tables[0].Rows[0][1].ToString().Split(',');

                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0][2].ToString()))
                        PPONolistDCRG = ds.Tables[0].Rows[0][2].ToString().Split(',');
                }
                //object obj = cmd.ExecuteScalar();
                //ReturnValue=obj.ToString();
            }
            catch { }
            finally
            {
                con.Close();
            }
        }

        protected void GetPPOLastMonthDiffBPADAFP(int month, int Year)
        {
            string ReturnValue = string.Empty;
            try
            {
                con = new SqlConnection(str);
                if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                    con.Open();

                cmd = new SqlCommand("GetDiffFromLastMonthBPFPADA", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = Int32.MaxValue;
                cmd.Parameters.AddWithValue("@Month", month);
                cmd.Parameters.AddWithValue("@Year", Year);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);
                if (ds != null)
                {
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0][0].ToString()))
                        PPONolistDiffBPFP = ds.Tables[0].Rows[0][0].ToString().Split(',');

                }
                //object obj = cmd.ExecuteScalar();
                //ReturnValue=obj.ToString();
            }
            catch { }
            finally
            {
                con.Close();
            }
        }

        public string PPOExistInpensionRole(String PPOID)
        {
            string PPOStutus = string.Empty;
            if (!string.IsNullOrEmpty(PPOID))
            {
                tblPensionRole DA = (from _item in PE.tblPensionRoles
                                     where _item.PPONumber == PPOID
                                     select _item).FirstOrDefault();
                if (DA != null)
                {
                    if (DA.BasicPension > 0)
                        PPOStutus = "5"; // it will indicate that ppo exist in pension role                    
                }
            }
            return PPOStutus;
        }

        protected Decimal GetTaxValue(decimal NetPension, decimal Medicalamount, int Age, int Month, DateTime RetireButNotPPOIssue, DateTime PPOISSUEDate, decimal nextmonthcommutation, decimal nextmonthTotalPension, String PPO, int Isrevised, string Name)
        {
            NextMonthTaxSaving _nmts = new NextMonthTaxSaving();
            int CCTax = GetccValue();
            int ADANEW = 0;
            decimal taxableamount = 0;
            DateTime _dor2 = RetireButNotPPOIssue;
            DateTime firstDayOfTheMonth = new DateTime(_dor2.Year, _dor2.Month, 1);
            _dor2 = Convert.ToDateTime(firstDayOfTheMonth).AddMonths(1);
            if (Month > 0)
            {
                for (int j = 0; j < Month; j++)
                {
                    string dastartdate = "01/01/" + _dor2.Year;
                    string dasMiddate = "07/01/" + _dor2.Year;
                    DateTime _dastartdate = Convert.ToDateTime(dastartdate);
                    DateTime _dasMiddate = Convert.ToDateTime(dasMiddate);
                    DateTime ADADate = DateTime.MinValue;

                    if (Isrevised == 0)
                    {
                        var DA = from daitem in PE.tblDas
                                 where daitem.DateOfRate.Value.Year == _dor2.Year
                                 select daitem;

                        int i = 0;
                        int _DaCount = DA.Count();
                        if (_DaCount > 0)
                        {
                            foreach (var item in DA)
                            {
                                if (_DaCount > 1)
                                {
                                    if (_dor2 >= _dastartdate && _dor2 < _dasMiddate)
                                    {
                                        ADANEW = item.DaRate.Value;
                                        break;
                                    }
                                    if (i == 1)
                                    {
                                        if (_dor2 >= _dasMiddate)
                                        {
                                            ADANEW = item.DaRate.Value;
                                            break;
                                        }
                                    }
                                    i = 1;
                                }
                                else
                                {
                                    if (_dor2 >= _dastartdate && _dor2 < _dasMiddate)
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
                    }
                    else
                    {

                        var DA = from daitem in PE.tblDaReviseds
                                 where daitem.DateOfRate.Value.Year == _dor2.Year
                                 select daitem;

                        int i = 0;
                        int _DaCount = DA.Count();
                        if (_DaCount > 0)
                        {
                            foreach (var item in DA)
                            {
                                if (_DaCount > 1)
                                {
                                    if (_dor2 >= _dastartdate && _dor2 < _dasMiddate)
                                    {
                                        ADANEW = item.DaRate.Value;
                                        break;
                                    }
                                    if (i == 1)
                                    {
                                        if (_dor2 >= _dasMiddate)
                                        {
                                            ADANEW = item.DaRate.Value;
                                            break;
                                        }
                                    }
                                    i = 1;
                                }
                                else
                                {
                                    if (_dor2 >= _dastartdate && _dor2 < _dasMiddate)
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


                    }
                    _dor2 = _dor2.AddMonths(1);
                    taxableamount = taxableamount + NetPension + (NetPension * ADANEW) / 100 + Medicalamount;
                }
            }

            //nextmonthTotalPension
            decimal ActualAmount = 0;
            decimal Amount = taxableamount - nextmonthcommutation;
            decimal _taxAmount = Amount;
            ActualAmount = Amount;
            decimal _tax = 0;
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
                            _tax = _tax + (taxableAmount * item.Tax.Value) / 100;
                    }
                }
                if (_tax > 0)
                {
                    _tax = _tax + _tax * CCTax / 100;
                    if (ActualAmount <= 350000)
                        _tax = _tax - 2500;

                    if (_tax > 0)
                        _tax = _tax / Month;
                    else
                        _tax = 0;
                }
            }
            string _TaxDate = "02-28" + "-" + DateTime.Today.AddYears(1).Year;
            DateTime TaxDate = Convert.ToDateTime(_TaxDate);

            _nmts.date = TaxDate;
            _nmts.Tax = Math.Round(_tax, MidpointRounding.AwayFromZero).ToString();
            _nmts.month = Month;
            _nmts.ppo = PPO;
            _nmts.name = Name;
            _nmts.Netamount = _taxAmount;
            _nmts.CreatedDate = DateTime.Now;
            _nm.Add(_nmts);

            TempData["saveTax"] = _nm;
            return _tax;
        }

        private int GetNextNoOfMonthPension(DateTime doiPpo)
        {
            int NoOfMonth = 0;
            if (doiPpo.Day > 0 && doiPpo.Day < 30)
                NoOfMonth = doiPpo.Month - 1; //year + dateRetire.Month + 12 - retirebutnotppoissuedate.Month - 1;                    
            else
                NoOfMonth = doiPpo.Month;

            return NoOfMonth;
        }

        public string GetAbstractLastMonthdetail(string Type)
        {
            string ans = string.Empty;
            try
            {
                try
                {
                    DataSet ds = new DataSet();
                    con = new SqlConnection(str);
                    if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                        con.Open();

                    cmd = new SqlCommand("LastMonthPenstionRollAbstractDetail", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Type", Type);
                    cmd.CommandTimeout = Int32.MaxValue;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);
                    List<PensionRollModel> _DocumentModel = new List<PensionRollModel>();
                    if (ds != null)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                            {
                                PensionRollModel DM = new PensionRollModel();
                                DM.PPONumber = Convert.ToString(ds.Tables[0].Rows[i]["PPOID"]);
                                DM.BasicPension = Convert.ToString(ds.Tables[0].Rows[i]["BP"]);
                                DM.familyPension = Convert.ToString(ds.Tables[0].Rows[i]["FP"]);
                                DM.ADAAmount = Convert.ToString(ds.Tables[0].Rows[i]["AdaAmount"]);
                                DM.MedicalAllowence = Convert.ToString(ds.Tables[0].Rows[i]["MedicalAllowence"]);
                                DM.ADAArrear = Convert.ToString(ds.Tables[0].Rows[i]["AdaArrear"]);
                                DM.OtherArrear = Convert.ToString(ds.Tables[0].Rows[i]["OtherArrear"]);
                                DM.TotalAmount = Convert.ToString(ds.Tables[0].Rows[i]["TotalAmount"]);
                                DM.Taxamount = Convert.ToString(ds.Tables[0].Rows[i]["TaxAmount"]);

                                DM.RecoveryAmount = Convert.ToString(ds.Tables[0].Rows[i]["RecoveryAmount"]);
                                DM.commutationAmount = Convert.ToString(ds.Tables[0].Rows[i]["CommutationAmount"]);
                                DM.Netpension = Convert.ToString(ds.Tables[0].Rows[i]["NetPension"]);
                                _DocumentModel.Add(DM);
                            }
                        }
                    }
                    ans = JsonConvert.SerializeObject(_DocumentModel, Formatting.Indented);
                }
                catch (Exception ex)
                { }
            }
            catch
            {

            }
            return ans;
        }



    }
}
