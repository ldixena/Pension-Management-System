using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PensionCalculate.Models;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
using System.Globalization;

namespace PensionCalculate.Controllers
{

    
    public class PreviousPensionController : Controller
    {
        //
        // GET: /PreviousPension/
        PensionNewSystemEntities PE = new PensionNewSystemEntities();
        string str = ConfigurationManager.ConnectionStrings["PensionConnection"].ConnectionString;
        List<NextMonthTaxSaving> _nm = new List<NextMonthTaxSaving>();
        public ActionResult Pension()
        {
            return View();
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
                    {
                        PPOStutus = "5"; // it will indicate that ppo exist in pension role
                    }
                }
            }
            return PPOStutus;
        }

        protected Decimal GetTaxValuePrevious(decimal NetPension, decimal Medicalamount, int Age, int Month, DateTime RetireButNotPPOIssue, DateTime PPOISSUEDate, decimal nextmonthcommutation, decimal nextmonthTotalPension, String PPO)
        {

            NextMonthTaxSaving _nmts = new NextMonthTaxSaving();
            int CCTax = GetccValue();
            int ADANEW = 0;
            decimal taxableamount = 0;
            DateTime _dor2 = RetireButNotPPOIssue;

            int PBmonth = (PPOISSUEDate.Month - _dor2.Month + 12 * (PPOISSUEDate.Year - _dor2.Year)) - 1;
            DateTime firstDayOfTheMonth = new DateTime(_dor2.Year, _dor2.Month, 1);
            _dor2 = Convert.ToDateTime(firstDayOfTheMonth).AddMonths(1);
            if (Month > 0)
            {
                // Decimal MonthlyTax = _tax;// GetTaxValue(calculatedAmount * PBmonth, Age, PBmonth);
                for (int j = 0; j < Month; j++)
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
                    _dor2 = _dor2.AddMonths(1);
                    taxableamount = taxableamount + NetPension + (NetPension * ADANEW) / 100 + Medicalamount;
                    // taxableamount=taxableamount+
                }
            }

            // nextmonthTotalPension
            decimal ActualAmount = 0;
            decimal Amount = taxableamount - nextmonthcommutation;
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
                        {
                            _tax = _tax + (taxableAmount * item.Tax.Value) / 100;
                        }
                    }
                }
                if (_tax > 0)
                {
                    _tax = _tax + _tax * CCTax / 100;
                    if (ActualAmount <= 500000)
                    {
                        _tax = _tax - 5000;
                    }
                    if (_tax > 0)
                    {
                        _tax = _tax / Month;
                    }
                    else
                    {
                        _tax = 0;
                    }
                }
            }
            string _TaxDate = "02-28" + "-" + DateTime.Today.AddYears(1).Year;
            DateTime TaxDate = Convert.ToDateTime(_TaxDate);

            _nmts.date = TaxDate;
            _nmts.Tax = Math.Round(_tax, MidpointRounding.AwayFromZero).ToString();
            _nmts.month = Month;
            _nmts.ppo = PPO;
            _nm.Add(_nmts);

            TempData["saveTax"] = _nm;
            return _tax;
        }

         public int GetccValue()
        {
            int limit = 0;
            SqlConnection con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();


            SqlCommand cmd = new SqlCommand("GetSavingLimit", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                limit = Convert.ToInt32(ds.Tables[0].Rows[0]["Extratax"].ToString());
            }
            return limit;            
        }

         public decimal GetSavingLimit()
         {
             decimal limit = 0;
             SqlConnection con = new SqlConnection(str);
             if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                 con.Open();


             SqlCommand cmd = new SqlCommand("GetSavingLimit", con);
             cmd.CommandType = CommandType.StoredProcedure;
             cmd.CommandTimeout = Int32.MaxValue;
             SqlDataAdapter da = new SqlDataAdapter(cmd);
             DataSet ds = new DataSet();
             da.Fill(ds);
             if (ds.Tables[0].Rows.Count > 0)
             {
                 limit = Convert.ToDecimal(ds.Tables[0].Rows[0]["SavingLimit"].ToString());
             }
             return limit;

         }

        [HttpPost]
        public ActionResult Pension(string Date, string Bankname)
        {
            ViewBag.Date = Date;
            int month = 0;
            int year2 = 0;
            int CCTax = GetccValue();
            string Remarks = string.Empty;
            string RemarksNew = string.Empty;
            decimal savingLimit = GetSavingLimit();

            DateTime _Date = Convert.ToDateTime(DateTime.ParseExact(Date, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            month = _Date.Month;
            year2 = _Date.Year;
            string bank = Bankname == "0" ? "" : ", for the bank " + Bankname;
            Remarks = _Date.ToString("MMM") + " - " + year2 + bank;
            ViewBag.MonthYear = Remarks;

            DateTime currentdadate = DateTime.MinValue;
            int currentda = 0;

            var CurrentDA = (from daitem in PE.tblDas
                             // where daitem.DateOfRate.Value.Year == DateTime.Now.Year
                             orderby daitem.DateOfRate descending
                             select daitem).Take(1);

            foreach (var item in CurrentDA)
            {

                currentda = (item.DaRate.Value);
                currentdadate = Convert.ToDateTime(item.DateOfRate);
                ViewBag.Currentda = currentda + "%";
            }

            DateTime currentdadateRevised = DateTime.MinValue;
            int currentdaRevised = 0;

            var _CurrentDARevised = (from daitem in PE.tblDaReviseds
                                     // where daitem.DateOfRate.Value.Year == DateTime.Now.Year
                                     orderby daitem.DateOfRate descending
                                     select daitem).Take(1);

            foreach (var item in _CurrentDARevised)
            {
                currentdaRevised = (item.DaRate.Value);
                currentdadateRevised = Convert.ToDateTime(item.DateOfRate);
            }

            var _PensionRoll = from _pension in PE.tbluserdetails
                               from rt in PE.tblLtcs.Where(x => x.LTCDate.Value.Month + 1 == month && x.LTCDate.Value.Year == year2 && x.PPONumber == _pension.PPOID).DefaultIfEmpty()
                               from OT in PE.tblOtherArrears.Where(x => x.ArrearDate.Value.Month + 1 == month && x.ArrearDate.Value.Year == year2 && x.PPONumber == _pension.PPOID).DefaultIfEmpty()
                               from R in PE.tblRecoveries.Where(y => y.RecoveryStatus == 1 && (y.RecoveryAmount.Value - y.BalanceAmount) > 0 && y.RecoveryDate < _Date && y.PPONumber == _pension.PPOID).DefaultIfEmpty()
                               from t in PE.tblNextmonthTaxes.Where(m => m.PPONUMBER == _pension.PPOID).DefaultIfEmpty()
                               from Re in PE.tblRelativeDetails.Where(m => m.PPONUMBER == _pension.PPOID).DefaultIfEmpty()
                               where _pension.BasicPensionStatus.Value == 1 && _pension.IsPensionallow == 1 && _pension.DOIPPO < _Date && _pension.BankName == (Bankname == "0" ? _pension.BankName : Bankname)
                               orderby _pension.PPOID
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
                                   LTCStatus = rt.Status,
                                   LTCDate = rt.CreatedDate,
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
                                   _pension.IsRevised
                               };

            List<PensionRollModel> _PensionRollModel = new List<PensionRollModel>();
            PensionNewSystemEntities PR = new PensionNewSystemEntities();
            int srno = 1;
            foreach (var Item in _PensionRoll)
            {
                decimal calculatedAmount = 0;
                int familypension = 0;
                string PensionerName = string.Empty;
                String _BankName = string.Empty;
                String AccountNo = string.Empty;
                string PanNo = string.Empty;
                string IFSCCODe = string.Empty;
                int PensionRound = 0;

                if (Item.RelativeName == string.Empty || Item.RelativeName == null)
                {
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

                    _BankName = Item.BankName;
                    AccountNo = Convert.ToString(Item.AccountNo) == "" ? "" : "`" + Item.AccountNo;
                    PanNo = Item.PanNo;
                    IFSCCODe = Item.IFSCCODE;
                    PensionRound = 1;
                }
                else if (Item.Status == 1 && (DateTime.Today.Year - Item.Reltivebirthdate.Value.Year) <= 25 && _Date <= Item.NextLastPensionDate && Item.Relation == 4 && Item.IsMarried == 0)
                {
                    PensionerName = Item.RelativeName;
                    if (Item.POC == 3 && _Date > Item.BasicPensionEndDate)
                    {
                        calculatedAmount = Math.Round(Convert.ToDecimal((Item.NetFamilyPension.Value * Convert.ToDecimal(Item.Share)) / 100), MidpointRounding.AwayFromZero);
                        familypension = 1;
                    }
                    else
                    {
                        calculatedAmount = Math.Round(Convert.ToDecimal((Item.NetPension.Value * Convert.ToDecimal(Item.Share)) / 100), MidpointRounding.AwayFromZero);
                    }

                    _BankName = Item.RBankName;
                    AccountNo = Item.RAccountNo;
                    PanNo = Item.RPanno;
                    IFSCCODe = Item.RIFSCCODE;
                    if (Item.PendingPensionPeriod == null)
                    {
                        PensionRound = 1;
                    }
                    else
                    {
                        PensionRound = Item.PendingPensionPeriod.Value + 1;
                    }

                }
                else if (Item.Status == 1 && (DateTime.Today.Year - Item.Reltivebirthdate.Value.Year) < 25 && _Date <= Item.NextLastPensionDate && Item.Relation == 5 && Item.IsMarried == 0)
                {

                    PensionerName = Item.RelativeName;
                    if (Item.POC == 3 && _Date > Item.BasicPensionEndDate)
                    {
                        calculatedAmount = Math.Round(Convert.ToDecimal((Item.NetFamilyPension.Value * Convert.ToDecimal(Item.Share)) / 100), MidpointRounding.AwayFromZero);
                        familypension = 1;
                    }
                    else
                    {
                        calculatedAmount = Math.Round(Convert.ToDecimal((Item.NetPension.Value * Convert.ToDecimal(Item.Share)) / 100), MidpointRounding.AwayFromZero);
                    }

                    _BankName = Item.RBankName;
                    AccountNo = Item.RAccountNo;
                    PanNo = Item.RPanno;
                    IFSCCODe = Item.RIFSCCODE;
                    if (Item.PendingPensionPeriod == null)
                    {
                        PensionRound = 1;
                    }
                    else
                    {
                        PensionRound = Item.PendingPensionPeriod.Value + 1;
                    }

                }
                else if (Item.Status == 1 && Item.Relation != 5 && Item.Relation != 4)
                {
                    PensionerName = Item.RelativeName;
                    if (Item.POC == 3 && _Date > Item.BasicPensionEndDate)
                    {
                        calculatedAmount = Math.Round(Convert.ToDecimal((Item.NetFamilyPension.Value * Convert.ToDecimal(Item.Share)) / 100), MidpointRounding.AwayFromZero);
                        familypension = 1;
                    }
                    else
                    {
                        calculatedAmount = Math.Round(Convert.ToDecimal((Item.NetPension.Value * Convert.ToDecimal(Item.Share)) / 100), MidpointRounding.AwayFromZero);
                    }

                    _BankName = Item.RBankName;
                    AccountNo = Item.RAccountNo;
                    PanNo = Item.RPanno;
                    IFSCCODe = Item.RIFSCCODE;
                    PensionRound = 1;

                }


                int Extramonth = 0;
                int Totalmonth = 0;
                string _RetireDate = "04-01" + "-" + _Date.Year;
                int CommtationNo = 0;
                string _CommutationDate = "03-31" + "-" + _Date.AddYears(1).Year;
                DateTime dateCommutation = Convert.ToDateTime(_CommutationDate);
                decimal _comutationmonthly = 0;
                if (Item.DOIPPO.Value.Month == 2)
                {
                    CommtationNo = 1;
                }
                else
                {
                    CommtationNo = 14 - Item.DOIPPO.Value.AddMonths(-1).Month;
                }

                if (_Date > Item.CommutationStartDate && Item.IsCumatationPension == 1)
                {
                    _comutationmonthly = Math.Round(Convert.ToDecimal(Item.CommutationPensionMonthly), MidpointRounding.AwayFromZero);
                }
                if (Item.ISBankPPO == 1)
                {
                    _comutationmonthly = Math.Round(Convert.ToDecimal(Item.CommutationPensionMonthly), MidpointRounding.AwayFromZero);
                }

                DateTime dateRetire = Convert.ToDateTime(_RetireDate);
                DateTime retirebutnotppoissuedate = Item.RetireButNotPPoIssue.Value;
                if (retirebutnotppoissuedate.Year == dateRetire.Year && retirebutnotppoissuedate.Month < dateRetire.Month && Item.BasicPensionStatus.Value == 1)
                {
                    Extramonth = (Item.DOIPPO.Value.Month - Item.RetireButNotPPoIssue.Value.Month + 12 * (Item.DOIPPO.Value.Year - Item.RetireButNotPPoIssue.Value.Year)) - 1; //dateRetire.Month - retirebutnotppoissuedate.Month + 1;
                }
                else if (retirebutnotppoissuedate.Year == dateRetire.Year && retirebutnotppoissuedate.Month >= dateRetire.Month && Item.BasicPensionStatus.Value == 1)
                {
                    Extramonth = (Item.DOIPPO.Value.Month - Item.RetireButNotPPoIssue.Value.Month + 12 * (Item.DOIPPO.Value.Year - Item.RetireButNotPPoIssue.Value.Year)) - 1; //dateRetire.Month - retirebutnotppoissuedate.Month + 1;

                }
                else if (retirebutnotppoissuedate.Year < dateRetire.Year && retirebutnotppoissuedate.Month <= dateRetire.Month && Item.BasicPensionStatus.Value == 1)
                {
                    Extramonth = (Item.DOIPPO.Value.Month - Item.RetireButNotPPoIssue.Value.Month + 12 * (Item.DOIPPO.Value.Year - Item.RetireButNotPPoIssue.Value.Year)) - 1; //year + dateRetire.Month - retirebutnotppoissuedate.Month + 1;
                }
                else if (retirebutnotppoissuedate.Year < dateRetire.Year && retirebutnotppoissuedate.Month > dateRetire.Month && Item.BasicPensionStatus.Value == 1)
                {
                    Extramonth = (Item.DOIPPO.Value.Month - Item.RetireButNotPPoIssue.Value.Month + 12 * (Item.DOIPPO.Value.Year - Item.RetireButNotPPoIssue.Value.Year)) - 1; //year + dateRetire.Month + 12 - retirebutnotppoissuedate.Month - 1;
                }
                int Age = DateTime.Today.Year - Item.DOB.Value.Year;
                decimal _tax = 0;
                if (Extramonth > 0)
                {
                    Totalmonth = Extramonth + CommtationNo;
                    decimal TotalAmountNextMonth = Math.Round(Convert.ToDecimal(((calculatedAmount + (calculatedAmount * Item.LastDa) / 100) + Item.MedicalAllowence))) * CommtationNo;
                    _tax = GetTaxValuePrevious(calculatedAmount, Convert.ToDecimal(Item.MedicalAllowence.Value), Age, Totalmonth, Item.RetireButNotPPoIssue.Value, Item.DOIPPO.Value, _comutationmonthly * CommtationNo, TotalAmountNextMonth, Item.PPOID);
                }

                String NetPen = string.Empty;
                decimal YearlyPension = 0;
                decimal Amount = 0;
                if (Item.TaxDate != null)
                {
                    if (_Date < Item.TaxDate.Value)
                    {
                        _tax = Item.Tax.Value;
                    }
                }
                if (_tax == 0 && (Item.BasicPensionStatus == 0 || Item.BasicPensionStatus == 2))
                {

                    NetPen = Convert.ToString((calculatedAmount + (calculatedAmount * Item.LastDa) / 100) + Item.MedicalAllowence);
                    YearlyPension = (Convert.ToDecimal(NetPen) * 12);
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
                        _tax = _tax + _tax * CCTax / 100;
                        if (YearlyPension <= 500000)
                        {
                            _tax = _tax - 5000;
                        }

                        if (_tax > 0)
                            _tax = _tax / 12;
                        else
                            _tax = 0;
                    }
                }
                int ADANEW2 = 0;

                DateTime _dor2 = DateTime.MinValue;
                _dor2 = Item.RetireButNotPPoIssue.Value;

                int days = DateTime.DaysInMonth(_dor2.Year, _dor2.Month);
                int TotalDays = days - Item.RetireButNotPPoIssue.Value.Day;
                int PensionMonth = 0;
                if (TotalDays > 0)
                {
                    PensionMonth = (12 * (Item.DOIPPO.Value.Year - _dor2.Year) + Item.DOIPPO.Value.Month - _dor2.Month);
                }
                else
                {
                    PensionMonth = (12 * (Item.DOIPPO.Value.Year - _dor2.Year) + Item.DOIPPO.Value.Month - _dor2.Month) - 1;
                    DateTime firstDayOfTheMonth = new DateTime(_dor2.Year, _dor2.Month, 1);
                    _dor2 = Convert.ToDateTime(firstDayOfTheMonth).AddMonths(1);
                }
                

                decimal CALCamount = Convert.ToDecimal(calculatedAmount.ToString());
                int ADAmonth = 0;
                int Changeadaarrear = 0;
                Decimal TotalArrear = 0;
                if (Item.IsRevised == 1)
                {
                    if (Item.LastDa != currentdaRevised)
                    {
                        if (Item.RetireButNotPPoIssue.Value.Month <= 6)
                        {
                            ADAmonth = Item.RetireButNotPPoIssue.Value.Month;
                            if (currentdaRevised > Item.LastDa.Value)
                            {
                                Changeadaarrear = currentdaRevised - Item.LastDa.Value;
                            }
                            else
                            {
                                Changeadaarrear = currentdaRevised;
                            }
                            TotalArrear = Math.Round(Convert.ToDecimal((CALCamount * Changeadaarrear) / 100), MidpointRounding.AwayFromZero) * ADAmonth;
                        }
                        else
                        {
                            ADAmonth = Item.RetireButNotPPoIssue.Value.Month - 6;
                            if (currentdaRevised > Item.LastDa.Value)
                            {
                                Changeadaarrear = currentdaRevised - Item.LastDa.Value;
                            }
                            else
                            {
                                Changeadaarrear = currentdaRevised;
                            }

                            TotalArrear = Math.Round(Convert.ToDecimal((CALCamount * Changeadaarrear) / 100), MidpointRounding.AwayFromZero) * ADAmonth;
                        }
                    }
                }
                else
                {
                    if (Item.LastDa != currentda)
                    {
                        if (Item.RetireButNotPPoIssue.Value.Month <= 6)
                        {
                            ADAmonth = Item.RetireButNotPPoIssue.Value.Month;
                            Changeadaarrear = currentda - Item.LastDa.Value;
                            TotalArrear = Math.Round(Convert.ToDecimal((CALCamount * Changeadaarrear) / 100), MidpointRounding.AwayFromZero) * ADAmonth;
                        }
                        else
                        {
                            ADAmonth = Item.RetireButNotPPoIssue.Value.Month - 6;
                            Changeadaarrear = currentda - Item.LastDa.Value;
                            TotalArrear = Math.Round(Convert.ToDecimal((CALCamount * Changeadaarrear) / 100), MidpointRounding.AwayFromZero) * ADAmonth;
                        }
                    }
                }
                //if (Item.LastDa != currentda)
                //{
                //    if (Item.RetireButNotPPoIssue.Value.Month <= 6)
                //    {
                //        ADAmonth = Item.RetireButNotPPoIssue.Value.Month;
                //        Changeadaarrear = currentda - Item.LastDa.Value;
                //        TotalArrear = Math.Round(Convert.ToDecimal((CALCamount * Changeadaarrear) / 100), MidpointRounding.AwayFromZero) * ADAmonth;
                //    }
                //    else
                //    {
                //        ADAmonth = Item.RetireButNotPPoIssue.Value.Month - 6;
                //        Changeadaarrear = currentda - Item.LastDa.Value;
                //        TotalArrear = Math.Round(Convert.ToDecimal((CALCamount * Changeadaarrear) / 100), MidpointRounding.AwayFromZero) * ADAmonth;
                //    }
                //}


                int counter = 0;
                string CurPPovalue = string.Empty;
                int PPOExist = 0;
                if (month > 0)
                {
                    for (int m = 0; m < PensionRound; m++)
                    {
                        decimal _taxValue = _tax;// GetTaxValue(calculatedAmount * PensionMonth, Age, PensionMonth);
                        for (int j = 0; j < PensionMonth; j++)
                        {
                            string dastartdate = "01/01/" + _dor2.Year;
                            string dasMiddate = "07/01/" + _dor2.Year;
                            DateTime _dastartdate = Convert.ToDateTime(dastartdate);
                            DateTime _dasMiddate = Convert.ToDateTime(dasMiddate);
                            DateTime ADADate = DateTime.MinValue;

                            if (Item.IsRevised == 1)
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
                            }
                            else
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
                            }                            
                            if (Item.IsRevised == 1)
                            {
                                if (ADANEW2 == 0)
                                {
                                    ADANEW2 = 0;
                                }
                            }
                            else
                            {
                                if (ADANEW2 == 0)
                                {
                                    ADANEW2 = Item.LastDa.Value;
                                }
                            }


                            PensionRollModel PRMNEW2 = new PensionRollModel();
                            if (TotalDays > 0)
                            {
                                decimal calc = (calculatedAmount * TotalDays) / days;
                                PRMNEW2.ADAAmount = Convert.ToString(Math.Round((calc * ADANEW2) / 100, MidpointRounding.AwayFromZero));
                            }
                            else {
                                PRMNEW2.ADAAmount = Convert.ToString(Math.Round((calculatedAmount * ADANEW2) / 100, MidpointRounding.AwayFromZero));
                            }
                            if (j == PensionMonth - 1)
                            {
                                PRMNEW2.ADAArrear = TotalArrear.ToString();
                            }
                            else
                            {
                                PRMNEW2.ADAArrear = "0";
                            }

                            if (Item.POC == 3)
                            {
                                if (TotalDays > 0)
                                {
                                    PRMNEW2.BasicPension = "0";
                                    PRMNEW2.familyPension = Convert.ToString(Math.Round(Convert.ToDecimal((calculatedAmount * TotalDays) / days), MidpointRounding.AwayFromZero));
                                }
                                else {
                                    PRMNEW2.BasicPension = "0";
                                    PRMNEW2.familyPension = Convert.ToString(Math.Round(Convert.ToDecimal(calculatedAmount), MidpointRounding.AwayFromZero));
                                }
                                

                            }
                            else
                            {
                                if (TotalDays > 0)
                                {

                                    PRMNEW2.BasicPension = Convert.ToString(Math.Round(Convert.ToDecimal((calculatedAmount * TotalDays) / days), MidpointRounding.AwayFromZero));
                                    PRMNEW2.familyPension = "0";
                                }
                                else {
                                    PRMNEW2.BasicPension = Convert.ToString(Math.Round(Convert.ToDecimal(calculatedAmount), MidpointRounding.AwayFromZero));
                                    PRMNEW2.familyPension = "0";
                                }
                            }
                            if (PPOExist == 0)
                            {
                                CurPPovalue = PPOExistInpensionRole(Item.PPOID);
                                PRMNEW2.CurrentPPO = PPOExistInpensionRole(Item.PPOID);
                                PPOExist = 1;
                            }
                            else if (CurPPovalue == "5")
                            {
                                PRMNEW2.CurrentPPO = "5";
                            }

                            if (Item.Relation > 0)
                            {
                                string Relation = string.Empty;
                                if (Item.Relation == 1)
                                {
                                    Relation = "Father";
                                }
                                else if (Item.Relation == 2)
                                {
                                    Relation = "Mother";
                                }
                                else if (Item.Relation == 3)
                                {
                                    Relation = "Sister";
                                }
                                else if (Item.Relation == 4)
                                {
                                    Relation = "Son";
                                }
                                else if (Item.Relation == 5)
                                {
                                    Relation = "Daughter";
                                }
                                else if (Item.Relation == 6)
                                {
                                    Relation = "Wife";
                                }
                                else
                                {
                                    Relation = "Self";
                                }
                                PRMNEW2.designation = Relation + " of " + Item.Name;
                            }
                            else
                            {
                                PRMNEW2.designation = Item.POC == 3 ? "wife/Husband Of :" + Item.Name : Item.Designation;
                            }


                            PRMNEW2.DCRGArrear = "0";
                            PRMNEW2.DCRG = "0";
                            PRMNEW2.TotalCommutation = "0";
                            PRMNEW2.LTCAmount = "0";
                            PRMNEW2.DCOconcern = Item.DDOConcern;

                            if (Item.Share > 0)
                            {
                                Decimal TotalAmount = (Convert.ToDecimal(Item.MedicalAllowence) * Convert.ToDecimal(Item.Share)) / 100;
                                if (TotalDays > 0)
                                {
                                    PRMNEW2.MedicalAllowence = Convert.ToString(Math.Round((TotalAmount*TotalDays/days), MidpointRounding.AwayFromZero));
                                }
                                else
                                {
                                    PRMNEW2.MedicalAllowence = Convert.ToString(Math.Round(TotalAmount, MidpointRounding.AwayFromZero));
                                }
                                
                                
                            }
                            else
                            {
                                if (TotalDays > 0)
                                {
                                //    PRMNEW2.MedicalAllowence = Convert.ToString(Math.Round((TotalAmount * TotalDays / days), MidpointRounding.AwayFromZero));
                                    PRMNEW2.MedicalAllowence = Convert.ToString(Math.Round(Convert.ToDecimal((Item.MedicalAllowence*TotalDays)/days), MidpointRounding.AwayFromZero));
                                }
                                else
                                {
                                    
                                    PRMNEW2.MedicalAllowence = Convert.ToString(Math.Round(Convert.ToDecimal(Item.MedicalAllowence), MidpointRounding.AwayFromZero));
                                }
                                
                            }
                            PRMNEW2.Name = PensionerName;
                            if (TotalDays > 0)
                            {
                                PRMNEW2.Netpension = Convert.ToString(Math.Round(((calculatedAmount * TotalDays) / days + ((calculatedAmount * TotalDays) / days * ADANEW2) / 100), MidpointRounding.AwayFromZero) + Convert.ToDecimal(PRMNEW2.MedicalAllowence) + Convert.ToDecimal(PRMNEW2.DCRG) + Convert.ToDecimal(PRMNEW2.TotalCommutation) + Convert.ToDecimal(PRMNEW2.LTCAmount) + Convert.ToDecimal(PRMNEW2.OtherArrear) + Convert.ToDecimal(PRMNEW2.DCRGArrear) + Convert.ToDecimal(PRMNEW2.ADAArrear));
                            }
                            else {
                                PRMNEW2.Netpension = Convert.ToString(Math.Round((calculatedAmount + (calculatedAmount * ADANEW2) / 100), MidpointRounding.AwayFromZero) + Convert.ToDecimal(PRMNEW2.MedicalAllowence) + Convert.ToDecimal(PRMNEW2.DCRG) + Convert.ToDecimal(PRMNEW2.TotalCommutation) + Convert.ToDecimal(PRMNEW2.LTCAmount) + Convert.ToDecimal(PRMNEW2.OtherArrear) + Convert.ToDecimal(PRMNEW2.DCRGArrear) + Convert.ToDecimal(PRMNEW2.ADAArrear));
                            }
                            PRMNEW2.PPONumber = Item.PPOID.ToString();
                            PRMNEW2.RecoveryAmount = Convert.ToString(Math.Round(Convert.ToDecimal(Item.RecoveryAmount == null ? 0 : Item.RecoveryAmount), MidpointRounding.AwayFromZero));
                            PRMNEW2.Taxamount = Math.Round(_tax, MidpointRounding.AwayFromZero).ToString();
                            PRMNEW2.commutationAmount = "0";// Convert.ToString(Item.CommutationPensionMonthly);
                            if (Item.ISBankPPO == 1 && _Date > Item.CommutationStartDate)
                            {
                                PRMNEW2.commutationAmount = Convert.ToString(Item.CommutationPensionMonthly);
                            }
                            PRMNEW2.DOR = Convert.ToDateTime(Item.DOR).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.DOR).ToString("dd/MM/yyyy");
                            PRMNEW2.DOE = Convert.ToDateTime(Item.DOE).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.DOE).ToString("dd/MM/yyyy");
                            PRMNEW2.VoluntaryDate = Convert.ToDateTime(Item.VoluntaryRetirementdate).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.VoluntaryRetirementdate).ToString("dd/MM/yyyy");
                            PRMNEW2.Compulsorydate = Convert.ToDateTime(Item.RetirementTypedate).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.RetirementTypedate).ToString("dd/MM/yyyy");
                            PRMNEW2.OtherArrear = "0";
                            PRMNEW2.BankName = _BankName;
                            PRMNEW2.BasicPensionStatus = Item.BasicPensionStatus.Value;
                            PRMNEW2.AccountNO = "`" + AccountNo;
                            if (TotalDays > 0)
                            {
                                RemarksNew = _dor2.AddDays(1).ToString("dd/MM/yyyy") + " To " + days+"/"+ _dor2.Month+"/"+_dor2.Year;
                            }
                            else
                            {
                                RemarksNew = _dor2.ToString("MMM") + " , " + _dor2.Year;
                            }
                            PRMNEW2.Remarks = RemarksNew + ", with " + ADANEW2 + " DA";
                            PRMNEW2.TotalAmount = Convert.ToString(Convert.ToDecimal(PRMNEW2.Netpension) - (Convert.ToDecimal(PRMNEW2.Taxamount) + Convert.ToDecimal(PRMNEW2.RecoveryAmount) + Convert.ToDecimal(PRMNEW2.commutationAmount)));
                            PRMNEW2.IFSCCode = IFSCCODe;
                            PRMNEW2.PensionStatus = 0;
                            PRMNEW2.Month = _dor2.Month;
                            PRMNEW2.year = _dor2.Year;
                            PRMNEW2.panNo = PanNo;
                            PRMNEW2.Srno = srno + "-" + ChangeRoman.ToRoman(j + 1);
                            PRMNEW2.BasicPensionEndDate = Item.POC == 3 ? Convert.ToString(Item.BasicPensionEndDate) : "";
                            _PensionRollModel.Add(PRMNEW2);
                            _dor2 = _dor2.AddMonths(1);
                            counter++;
                            TotalDays = 0;
                        }
                    }
                }
                srno++;
            }
            ViewData["PensionRoll"] = _PensionRollModel;
            TempData["PensionRoll"] = _PensionRollModel;
            return View();
        }

        public int FinalSave(String Date, string BankName, int InsertType)
        {
            DateTime _Date = Convert.ToDateTime(DateTime.ParseExact(Date, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            int month = 0;
            int year = 0;
            int returnvalue = 0;
            if (InsertType != 2)
            {
                List<NextMonthTaxSaving> newo = TempData["saveTax"] as List<NextMonthTaxSaving>;
                if (newo != null)
                {
                    foreach (NextMonthTaxSaving li in newo)
                    {
                        tblNextmonthTax nmt = new tblNextmonthTax();
                        nmt.Tax = Convert.ToDecimal(li.Tax);
                        nmt.TaxDate = li.date;
                        nmt.Month = li.month;
                        nmt.PPONUMBER = li.ppo.ToString();
                        PE.AddTotblNextmonthTaxes(nmt);
                        PE.SaveChanges();
                    }
                }


                if (_Date.Month == 1 && InsertType == 0)
                {
                    month = 12;
                    year = _Date.Year - 1;
                }
                else if (_Date.Month >= 1 && InsertType == 0)
                {
                    month = _Date.Month - 1;
                    year = _Date.Year;
                }
                else
                {
                    month = _Date.Month;
                    year = _Date.Year;
                }



                if (PE.tblPensionRoles.Where(x => x.PaidMonth == month && x.PaidYear == year && x.BankName == BankName).Count() == 0)
                {
                    var _P = TempData["PensionRoll"] as List<PensionRollModel>;
                    int count = 0;
                    int count2 = 0;

                    tblPensionRoleSaveMonth _tblPensionRoleSaveMonth = new tblPensionRoleSaveMonth();
                    _tblPensionRoleSaveMonth.InsertYear = year;
                    _tblPensionRoleSaveMonth.InsertMonth = month;
                    _tblPensionRoleSaveMonth.InsertType = InsertType;
                    PE.AddTotblPensionRoleSaveMonths(_tblPensionRoleSaveMonth);
                    PE.SaveChanges();
                    
                    foreach (var Item in _P)
                    {
                        if (Convert.ToInt32(Item.LastDa) > 0 && count == 0)
                        {
                            UpdateDaAndLastdate(Item.LastDa, Item.LastDadate);
                            count++;
                        }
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
                        PRM.PaidDate = _Date;
                        PRM.PaidMonth = Item.Month;
                        PRM.PaidYear = Item.year;
                        PRM.PPONumber = Convert.ToString(Item.PPONumber);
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
                        //if (Convert.ToDecimal(Item.DCRGArrear) > 0 || Convert.ToDecimal(Item.DCRG)>0)
                        //{
                        //    UpdatedCRGStatus(Convert.ToInt32(Item.PPONumber));
                        //}

                        //if (Convert.ToDecimal(Item.TotalCommutation) > 0)
                        //{
                        //    UpdateCommutationStatus(Convert.ToInt32(Item.PPONumber));
                        //}

                        if (month == 6 || month == 12)
                        {
                            if (count2 == 0)
                            {
                                UPdatelastDaDate(month, year);
                            }
                            count2++;
                        }
                        if (Convert.ToDecimal(Item.RecoveryAmount) > 0)
                        {
                            UPdateRecovery(Convert.ToString(Item.PPONumber), Convert.ToDecimal(Item.RecoveryAmount));
                        }
                        if (Item.BasicPensionStatus == 1)
                        {
                            UpdateBasicPensionStatus(Convert.ToString(Item.PPONumber));
                        }

                    }
                    PE.SaveChanges();
                    returnvalue = 1;
                }
            }
            return returnvalue;
        }

        protected void UPdatelastDaDate(int month, int year)
        {
            DateTime Lastdate = DateTime.MinValue;
            if (month == 6)
            {
                Lastdate = Convert.ToDateTime("07/01/" + DateTime.Now.Year);
            }
            else if (month == 12)
            {
                year = year + 1;
                Lastdate = Convert.ToDateTime("01/01/" + year);
            }
            else if (month == 1)
            {
                Lastdate = Convert.ToDateTime("01/01/" + DateTime.Now.Year);
            }
            //var list = PE.tbluserdetails.Where(x=>x.LastDaStatus==0).ToList();
            foreach (var list in PE.tbluserdetails.Where(x => x.LastDaStatus == 0).ToList())
            {
                list.LastDaStatus = 1;
                list.LastDADate = Lastdate;
            }
            PE.SaveChanges();
        }

        protected void UpdateDaAndLastdate(string Da, string Lastdadate)
        {
            foreach (var list in PE.tbluserdetails.ToList())
            {
                list.LastDaStatus = 0;
                list.LastDADate = Convert.ToDateTime(Lastdadate);
                list.LastDa = Convert.ToInt32(Da);
            }
            PE.SaveChanges();
        }

        protected void UPdateRecovery(String PPONumber, decimal RecoveryAmount)
        {
            tblRecovery R = (from ra in PE.tblRecoveries
                             where ra.PPONumber == PPONumber
                             select ra).FirstOrDefault();

            R.PPONumber = PPONumber;
            R.BalanceAmount = Convert.ToDecimal(R.BalanceAmount) + RecoveryAmount;
            PE.SaveChanges();
        }
        protected void UpdateBasicPensionStatus(String PPONumber)
        {
            tbluserdetail tu = (from dcrgupdate in PE.tbluserdetails
                                where dcrgupdate.PPOID == PPONumber
                                select dcrgupdate).FirstOrDefault();
            tu.BasicPensionStatus = 2;
            PE.SaveChanges();
        }
    }
}
