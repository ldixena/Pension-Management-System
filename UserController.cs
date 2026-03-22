using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PensionCalculate.Models;
using System.Globalization;
using System.Configuration;
using System.Web.UI.WebControls;
using System.IO;
using System.Web.UI;
using System.Data.SqlClient;
using System.Data;
using OfficeOpenXml;
using System.Text;



namespace PensionCalculate.Controllers
{
    public class UserController : Controller
    {
        //
        // GET: /User/
        string str = ConfigurationManager.ConnectionStrings["PensionConnection"].ConnectionString;
        SqlConnection con = null;
        static string[] PPONolistPrevious;
        static string[] PPONolistLIfe;
        static string[] PPONolistDCRG;
        static string[] PPONolistDiffBPFP;
        SqlCommand cmd = null;
        List<NextMonthTaxSaving> _nm = new List<NextMonthTaxSaving>();
        CommanFunction CF = new CommanFunction();
        DataSet ds = new DataSet();
        PensionNewSystemEntities PE = new PensionNewSystemEntities();
        const int pageSize = 10;
         
        public ActionResult CreateUser(int? id)
        {
            FillBank();

            if (id != null && id > 0)
            {
                tbluserdetail _userDetail = (from _user in PE.tbluserdetails
                                             where _user.UserId == id
                                             select _user).FirstOrDefault();

                if (_userDetail != null)
                {
                    if (_userDetail.IsPensionallow == 0)
                    {
                        tblBankStatement bs = (from item in PE.tblBankStatements
                                               where item.PPOID == _userDetail.PPOID
                                               orderby item.CreatedDate descending
                                               select item
                                                 ).FirstOrDefault();

                        if (bs != null)
                            ViewBag.LastMonthBasicPension = bs.BasicPension;
                    }
                    else
                    {
                        tblPensionRole pen2 = (from item in PE.tblPensionRoles
                                               where item.PPONumber == _userDetail.PPOID
                                               orderby item.CreatedDate descending
                                               select item
                                                     ).FirstOrDefault();

                        if (pen2 != null)
                            ViewBag.LastMonthBasicPension = pen2.BasicPension;
                    }

                    tblPensionRole Pen = (from item in PE.tblPensionRoles
                                          where item.PPONumber == _userDetail.PPOID
                                          orderby item.PaidYear, item.PaidMonth
                                          select item
                                              ).FirstOrDefault();

                    UserModel _userUpdate = new UserModel();
                    _userUpdate.UserID = _userDetail.UserId;
                    _userUpdate.PPONumber = _userDetail.PPOID;
                    _userUpdate.ProvisionalPension = _userDetail.ProvisionalPension.Value;
                    _userUpdate.FileNo = _userDetail.FileNo;
                    _userUpdate.Name = _userDetail.Name;
                    _userUpdate.FatherName = _userDetail.FatherName;
                    _userUpdate.Address = _userDetail.PermanentAddress;
                    _userUpdate.WifeName = _userDetail.WifeName;
                    _userUpdate.IsWifeAlive = Convert.ToBoolean(_userDetail.WifeAlive);
                    _userUpdate.Relation = Convert.ToInt32(_userDetail.Relation);
                    _userUpdate.MobileNo = _userDetail.MobileNo;
                    _userUpdate.AlternateNo = _userDetail.AlternateNo;
                    _userUpdate.EmailID = _userDetail.EmailID;
                    _userUpdate.ClassType = Convert.ToString(_userDetail.ClassType);
                    _userUpdate.Designation = _userDetail.Designation;
                    _userUpdate.DDOConCern = _userDetail.DDOConcern;
                    _userUpdate.DOR = CommanFunction.CheckNullDate(_userDetail.DOR.Value); //Convert.ToDateTime(_userDetail.DOR).ToString("dd/MM/yyyy");
                    _userUpdate.DOJ = CommanFunction.CheckNullDate(_userDetail.DOJ.Value); //Convert.ToDateTime(_userDetail.DOJ).ToString("dd/MM/yyyy");
                    _userUpdate.DOE = CommanFunction.CheckNullDate(_userDetail.DOE.Value); //Convert.ToDateTime(_userDetail.DOE).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(_userDetail.DOE).ToString("dd/MM/yyyy");
                    _userUpdate.DOB = CommanFunction.CheckNullDate(_userDetail.DOB.Value); //Convert.ToDateTime(_userDetail.DOB).ToString("dd/MM/yyyy");
                    //_userUpdate.BankName = _userDetail.BankName;
                    ViewBag.BankName = _userDetail.BankName;
                    _userUpdate.BranchCode = _userDetail.BranchCode;
                    _userUpdate.IFSCCode = _userDetail.IFSCCODE;
                    _userUpdate.AccountNo = _userDetail.AccountNo;
                    _userUpdate.POC = Convert.ToString(_userDetail.POC.Value);
                    _userUpdate.PaySalary = _userDetail.PayScale;
                    _userUpdate.LastPay = Convert.ToString(_userDetail.LastPay);
                    _userUpdate.BasicPension = _userDetail.BasicPension.Value;
                    _userUpdate.RevisedPension = _userDetail.RevisedPension == null ? 0 : _userDetail.RevisedPension.Value;
                    _userUpdate.DCRG = Math.Ceiling(Convert.ToDecimal(_userDetail.DCRG)).ToString();
                    _userUpdate.Halfyearly = _userDetail.Halfyearly;
                    _userUpdate.HalOfDCRG = _userDetail.HalfYearlyDCRG.ToString();
                    _userUpdate.HalOfPension = _userDetail.HalfPension.ToString();
                    _userUpdate.QualifingService = _userDetail.Qualifyservice;
                    _userUpdate.AddQualifyingService = _userDetail.AddService;
                    _userUpdate.LessQualifyingService = _userDetail.LessQualifyingService;
                    _userUpdate.NetQualifyingService = _userDetail.NetQualifyingService;
                    _userUpdate.PIM = _userDetail.PIM;
                    _userUpdate.IsMedicalAllowence = Convert.ToBoolean(_userDetail.ISMedicalAllowence);
                    _userUpdate.medicalallowence = Convert.ToString(_userDetail.MedicalAllowence);
                    _userUpdate.IsCummuativePension = Convert.ToBoolean(_userDetail.IsCumatationPension);
                    _userUpdate.CummatativePension = Convert.ToString(Math.Ceiling(_userDetail.CumatationPension.Value));
                    _userUpdate.CommutaionPension = Convert.ToString(_userDetail.CommutationPensionMonthly.Value);
                    _userUpdate.Residuary = Convert.ToString(_userDetail.Residuary);
                    _userUpdate.ArrearDCRG = Convert.ToString(_userDetail.DCRGARREAR.Value);
                    _userUpdate.FamilyPensionRevised = Convert.ToDecimal(_userDetail.FamilyPensionRevised.Value);
                    _userUpdate.ADA = Convert.ToString(_userDetail.CurrentDa.Value);
                    //_userUpdate.PPOStatus = Convert.ToInt32(_userDetail.PPOStatus);
                    FillPPOStatus(Convert.ToString(_userDetail.PPOStatus));
                    ViewBag.HDNPPOStatus = _userDetail.PPOStatus;
                    if (CommanFunction.CheckNullDate(_userDetail.PensionStartdate) != "")
                        _userUpdate.PensionStartDate = CommanFunction.CheckNullDate(_userDetail.PensionStartdate);
                    else
                    {
                        string Month = "";
                        if (Pen != null)
                        {
                            Month = Convert.ToString(Pen.PaidMonth);
                            if (Pen.PaidMonth.ToString().Length == 1)
                            {
                                Month = "0" + Pen.PaidMonth.ToString();
                            }
                            string firstPension = "01/" + Month + "/" + Pen.PaidYear;
                            _userUpdate.PensionStartDate = firstPension;
                        }
                    }

                    _userUpdate.Panno = _userDetail.PanNo;
                    _userUpdate.DobWife = CommanFunction.CheckNullDate(_userDetail.DOBWife.Value); //Convert.ToDateTime(_userDetail.DOBWife).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(_userDetail.DOBWife).ToString("dd/MM/yyyy");
                    _userUpdate.AvgLastPay = Convert.ToString(_userDetail.AverageLastPay);
                    _userUpdate.FamilyPension = Convert.ToString(_userDetail.FamilyPension);
                    _userUpdate.CommutationPensionCheckNo = _userDetail.CommutationCheckNo;
                    _userUpdate.CommutationPensionCheckDate = CommanFunction.CheckNullDate(_userDetail.CommutationCheckDate.Value); //Convert.ToDateTime(_userDetail.CommutationCheckDate).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(_userDetail.CommutationCheckDate).ToString("dd/MM/yyyy");
                    _userUpdate.RestorationDate = CommanFunction.CheckNullDate(_userDetail.DateOfRestoration.Value); //Convert.ToDateTime(_userDetail.DateOfRestoration).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(_userDetail.DateOfRestoration).ToString("dd/MM/yyyy");
                    _userUpdate.IsPensionAllow = Convert.ToBoolean(_userDetail.IsPensionallow == 1 ? 1 : 0);
                    _userUpdate.DOIPPO = CommanFunction.CheckNullDate(_userDetail.DOIPPO.Value); //Convert.ToDateTime(_userDetail.DOIPPO).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(_userDetail.DOIPPO).ToString("dd/MM/yyyy");
                    _userUpdate.DOCommutaion = CommanFunction.CheckNullDate(_userDetail.CommutationStartDate);//Convert.ToDateTime(_userDetail.CommutationStartDate).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(_userDetail.CommutationStartDate).ToString("dd/MM/yyyy");
                    ViewBag.PPODate = CommanFunction.CheckNullDate(_userDetail.DOIPPO.Value);// Convert.ToDateTime(_userDetail.DOIPPO).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(_userDetail.DOIPPO).ToString("dd/MM/yyyy");
                    _userUpdate.Voluntarydate = CommanFunction.CheckNullDate(_userDetail.VoluntaryRetirementdate.Value);// Convert.ToDateTime(_userDetail.VoluntaryRetirementdate).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(_userDetail.VoluntaryRetirementdate).ToString("dd/MM/yyyy");
                    _userUpdate.RetirementTypedate = CommanFunction.CheckNullDate(_userDetail.RetirementTypedate.Value);// Convert.ToDateTime(_userDetail.RetirementTypedate).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(_userDetail.RetirementTypedate).ToString("dd/MM/yyyy");
                    _userUpdate.IsDepartment = Convert.ToBoolean(_userDetail.IsDepartment);
                    _userUpdate.DCRGCheckNo = _userDetail.DCRGCheckNo;
                    _userUpdate.WithHeld = _userDetail.WithHeld.ToString();
                    _userUpdate.Recovery = _userDetail.Recovery.ToString();
                    _userUpdate.Net = _userDetail.NetAmountDCRG.ToString();
                    _userUpdate.ReleaseWithHeld = Convert.ToBoolean(_userDetail.ISWithHeldRelease);
                    _userUpdate.BasicPensionEnddate = CommanFunction.CheckNullDate(_userDetail.BasicPensionEndDate.Value);// Convert.ToDateTime(_userDetail.BasicPensionEndDate).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(_userDetail.BasicPensionEndDate).ToString("dd/MM/yyyy");
                    _userUpdate.AsWorkCharges = _userDetail.AsWorkcharges;
                    _userUpdate.DailyBasis = _userDetail.DailyWages;
                    _userUpdate.MemoNo = _userDetail.MemoNo;
                    _userUpdate.Height = _userDetail.Height;
                    _userUpdate.AadharNo = _userDetail.AadharNo;

                    _userUpdate.WifePanNo = _userDetail.WifePanNumber;

                    _userUpdate.IsRevised = Convert.ToBoolean(_userDetail.IsRevised);
                    _userUpdate.IsStopPerManently = Convert.ToBoolean(_userDetail.StopPermanently);
                    _userUpdate.MemoDate = CommanFunction.CheckNullDate(_userDetail.MemoDate.Value);// Convert.ToDateTime(_userDetail.MemoDate).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(_userDetail.MemoDate).ToString("dd/MM/yyyy");

                    _userUpdate.CommutationRecovery = Convert.ToString(_userDetail.CommutationRecovery);
                    _userUpdate.NetCommutation = Convert.ToString(_userDetail.NetCommutation);
                    _userUpdate.BasicOne = Convert.ToString(_userDetail.BasicOne);
                    _userUpdate.BasicTwo = Convert.ToString(_userDetail.Basictwo);
                    _userUpdate.BasicThree = Convert.ToString(_userDetail.BasicThree);
                    _userUpdate.FamilyOne = Convert.ToString(_userDetail.FamilyOne);
                    _userUpdate.FamilyTwo = Convert.ToString(_userDetail.FamilyTwo);
                    _userUpdate.FamilyThree = Convert.ToString(_userDetail.FamilyThree);

                    _userUpdate.AveragePayOne = Convert.ToString(_userDetail.AveragePay1);
                    _userUpdate.AveragePayTwo = Convert.ToString(_userDetail.AveragePay2);
                    _userUpdate.AveragePayThree = Convert.ToString(_userDetail.AveragePay3);
                    _userUpdate.AveragePayFour = Convert.ToString(_userDetail.AveragePay4);

                    _userUpdate.AverageMonthOne = _userDetail.AverageMonth1;
                    _userUpdate.AverageMonthTwo =_userDetail.AverageMonth2;
                    _userUpdate.AverageMonthThree = _userDetail.AverageMonth3;
                    _userUpdate.AverageMonthFour = _userDetail.AverageMonth4;

                    _userUpdate.GradePay1 = Convert.ToString(_userDetail.gradepay1);
                    _userUpdate.GradePay2 = Convert.ToString(_userDetail.gradepay2);
                    _userUpdate.GradePay3 = Convert.ToString(_userDetail.gradepay3);
                    _userUpdate.GradePay4 = Convert.ToString(_userDetail.gradepay4);


                    _userUpdate.LastIncrementDate = CommanFunction.CheckNullDate(_userDetail.LastIncrementDate);
                    _userUpdate.Increment1 = Convert.ToString(_userDetail.Increment1);
                    _userUpdate.Increment2 = Convert.ToString(_userDetail.Increment2);

                    _userUpdate.LastPay1 = Convert.ToString(_userDetail.LastPay1);
                    _userUpdate.LastPaySP = Convert.ToString(_userDetail.LastPaySP);
                    _userUpdate.LastPayGP = Convert.ToString(_userDetail.LastPayGP);

                    _userUpdate.ACPL = Convert.ToString(_userDetail.ACPL);
                    _userUpdate.FPL = Convert.ToString(_userDetail.FPL);
                    _userUpdate.FamilyEnhanceType = Convert.ToInt32(_userDetail.FamilyPensionType);
                    _userUpdate.EmployeeType = _userDetail.EmployeeType;
                    _userUpdate.EmployeeTypeValue = _userDetail.EmployeeValue;
                    _userUpdate.ACP1 = Convert.ToString(_userDetail.ACP1);
                    _userUpdate.ACP2 = Convert.ToString(_userDetail.ACP2);
                    _userUpdate.ACP3 = Convert.ToString(_userDetail.ACP3);

                    _userUpdate.ModAcp1 = Convert.ToString(_userDetail.ModACP1);
                    _userUpdate.ModAcp2 = Convert.ToString(_userDetail.ModACP2);
                    _userUpdate.ModAcp3 = Convert.ToString(_userDetail.ModACP3);
                    
                    return View(_userUpdate);
                }
            }
            else
            {
                FillPPOStatus(string.Empty);
            }
            return View();
        }     

        [HttpPost]
        public ActionResult CreateUser(UserModel UM)
        {

            DateTime _DOBWife = CommanFunction.ConvertStringToDate(UM.DobWife);
            DateTime _DOB = CommanFunction.ConvertStringToDate(UM.DOB);
            DateTime _DOJ = CommanFunction.ConvertStringToDate(UM.DOJ);
            DateTime _DOR = CommanFunction.ConvertStringToDate(UM.DOR);
            DateTime _DOe = CommanFunction.ConvertStringToDate(UM.DOE);
            DateTime _CommutationDate = CommanFunction.ConvertStringToDate(UM.CommutationPensionCheckDate);
            DateTime _RestorationDate = CommanFunction.ConvertStringToDate(UM.RestorationDate);
            DateTime _DORetirementType = CommanFunction.ConvertStringToDate(UM.RetirementTypedate);
            DateTime _DOV = CommanFunction.ConvertStringToDate(UM.Voluntarydate);

            DateTime _DOIPPO = CommanFunction.ConvertStringToDate(UM.DOIPPO);
            DateTime _Pensioneffectdate = CommanFunction.ConvertStringToDate(UM.EffectDate);

            DateTime _DOCommutaionStart = CommanFunction.ConvertStringToDate(UM.DOCommutaion);
            DateTime _BasicPensionenddate = CommanFunction.ConvertStringToDate(UM.BasicPensionEnddate);
            DateTime _MemoDate = CommanFunction.ConvertStringToDate(UM.MemoDate);
            DateTime _PensionStartDate = CommanFunction.ConvertStringToDate(UM.PensionStartDate);
            //DateTime _DOBWife = Convert.ToDateTime(DateTime.ParseExact(UM.DobWife == null ? "01/01/1900" : UM.DobWife, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            //DateTime _DOB = Convert.ToDateTime(DateTime.ParseExact(UM.DOB, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            //DateTime _DOJ = Convert.ToDateTime(DateTime.ParseExact(UM.DOJ, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            //DateTime _DOR = Convert.ToDateTime(DateTime.ParseExact(UM.DOR, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            //DateTime _DOe = Convert.ToDateTime(DateTime.ParseExact(UM.DOE == null ? "01/01/1900" : UM.DOE, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            //DateTime _CommutationDate = Convert.ToDateTime(DateTime.ParseExact(UM.CommutationPensionCheckDate == null ? "01/01/1900" : UM.CommutationPensionCheckDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            //DateTime _RestorationDate = Convert.ToDateTime(DateTime.ParseExact(UM.RestorationDate == null ? "01/01/1900" : UM.RestorationDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            //DateTime _DORetirementType = Convert.ToDateTime(DateTime.ParseExact((UM.RetirementTypedate == null || UM.RetirementTypedate=="01/01/0001") ? "01/01/1900" : UM.RetirementTypedate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            //DateTime _DOV = Convert.ToDateTime(DateTime.ParseExact((UM.Voluntarydate == null || UM.Voluntarydate == "01/01/0001") ? "01/01/1900" : UM.Voluntarydate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));

            //DateTime _DOIPPO = Convert.ToDateTime(DateTime.ParseExact(UM.DOIPPO == null ? "01/01/1900" : UM.DOIPPO, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            //DateTime _Pensioneffectdate = Convert.ToDateTime(DateTime.ParseExact(UM.EffectDate == null ? "01/01/1900" : UM.EffectDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));

            //DateTime _DOCommutaionStart = Convert.ToDateTime(DateTime.ParseExact((UM.DOCommutaion == null || UM.DOCommutaion == "01/01/0001") ? "01/01/1900" : UM.DOCommutaion, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            //DateTime _BasicPensionenddate = Convert.ToDateTime(DateTime.ParseExact(UM.BasicPensionEnddate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));            
            //DateTime _MemoDate = Convert.ToDateTime(DateTime.ParseExact(UM.MemoDate == null ? "01/01/1900" : UM.MemoDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));

            DateTime basicPensionStartdate = Convert.ToDateTime("01/01/1900");
            DateTime basicPensionENDDate = Convert.ToDateTime("01/01/1900");
            DateTime RetirebutnotPPOIssuedate = Convert.ToDateTime("01/01/1900");
            int status = 0;

            if (UM.POC == "2")
            {
                DateTime _Voluntarydate = CommanFunction.ConvertStringToDate(UM.Voluntarydate);
                DateTime firstDayOfTheMonth = new DateTime(_Voluntarydate.Year, _Voluntarydate.Month, 1);
                basicPensionStartdate = Convert.ToDateTime(firstDayOfTheMonth).AddMonths(1);                
                if ((_DOIPPO.Month - _Voluntarydate.Month + (_DOIPPO.Year - _Voluntarydate.Year) * 12) > 0)
                {
                    RetirebutnotPPOIssuedate = _Voluntarydate;
                    status = 1;
                }                
            }
            else if (UM.RetirementType != "1")
            {
                DateTime _RetirementTypedate = CommanFunction.ConvertStringToDate(UM.RetirementTypedate);
                DateTime firstDayOfTheMonth = new DateTime(_RetirementTypedate.Year, _RetirementTypedate.Month, 1);
                basicPensionStartdate = Convert.ToDateTime(firstDayOfTheMonth).AddMonths(1);                
                if ((_DOIPPO.Month - _RetirementTypedate.Month + (_DOIPPO.Year - _RetirementTypedate.Year) * 12) > 0)
                {
                    RetirebutnotPPOIssuedate = _RetirementTypedate;
                    status = 1;
                }                 
            }
            
            else if (UM.DOE != null && UM.DOE != "01/01/1900")
            {
                DateTime _DOE = CommanFunction.ConvertStringToDate(UM.DOE);
                DateTime firstDayOfTheMonth = new DateTime(_DOE.Year, _DOE.Month, 1);
                DateTime firstDayOfTheMonthDOR = new DateTime(_DOR.Year, _DOR.Month, 1);
                basicPensionStartdate = Convert.ToDateTime(firstDayOfTheMonth).AddMonths(1);                
                if ((_DOIPPO.Month - _DOE.Month + (_DOIPPO.Year - _DOE.Year) * 12) > 0)
                {
                    RetirebutnotPPOIssuedate = _DOE;
                    status = 1;
                }                 
            }
            else
            {                
                DateTime firstDayOfTheMonth = new DateTime(_DOR.Year, _DOR.Month, 1);
                basicPensionStartdate = Convert.ToDateTime(firstDayOfTheMonth).AddMonths(1);                
                if ((_DOIPPO.Month - _DOR.Month + (_DOIPPO.Year - _DOR.Year) * 12) > 0)
                {
                    RetirebutnotPPOIssuedate = _DOR;
                    status = 1;
                }                
            }

            if (UM.UserID > 0)
            {
                CreateHistory(UM);
                tbluserdetail UD = (from _user in PE.tbluserdetails
                                             where _user.UserId == UM.UserID
                                             select _user).FirstOrDefault();

                UD.PensionStartdate = _PensionStartDate;
                UD.AccountNo = UM.AccountNo;
                UD.AlternateNo = UM.AlternateNo;
                UD.BankName = UM.BankName;
                UD.BranchCode = UM.BranchCode;                
                UD.CumatationPension = CommanFunction.ConvertStringValueToDecimal(UM.CummatativePension);
                UD.DDOConcern = UM.DDOConCern;
                UD.Designation = UM.Designation;
                UD.DOB = _DOB;
                UD.DOJ = _DOJ;
                UD.DOR = _DOR;
                UD.DOE = _DOe;
                UD.Reminder = UM.Reminder;
                UD.DOIPPO = _DOIPPO;
                UD.CommutationStartDate = _DOCommutaionStart;
                UD.FatherName = UM.FatherName;
                UD.FileNo = UM.FileNo;
                UD.IFSCCODE = UM.IFSCCode;
                UD.IsCumatationPension = Convert.ToInt32(UM.IsCummuativePension);
                UD.ISMedicalAllowence = Convert.ToInt32(UM.IsMedicalAllowence);
                UD.LastPay = Convert.ToDecimal(UM.LastPay);
                UD.MedicalAllowence = CommanFunction.ConvertStringValueToDecimal(UM.medicalallowence);
                UD.MobileNo = UM.MobileNo;

                UD.Name = UM.Name;
                UD.PayScale = UM.PaySalary;
                UD.PermanentAddress = UM.Address;
                UD.PIM = UM.PIM;
                
                UD.PPOStatus = UM.PPOStatus.ToString();
                //_userUpdate.PPOStatus = _userDetail.PPOStatus;
                UD.POC = Convert.ToInt32(UM.POC);
                UD.PPOID = UM.PPONumber;
                UD.WifeAlive = Convert.ToInt32(UM.IsWifeAlive);
                UD.AverageLastPay = Convert.ToDecimal(UM.AvgLastPay);
                UD.DOBWife = _DOBWife;
                UD.WifeName = UM.WifeName;
                UD.EmailID = UM.EmailID;
                UD.Qualifyservice = UM.QualifingService;
                UD.Residuary = CommanFunction.ConvertStringValueToDecimal(UM.Residuary);
                UD.Halfyearly = UM.Halfyearly;
                
                UD.HalfPension = Convert.ToInt32(UM.HalOfPension);
                UD.HalfYearlyDCRG =Convert.ToInt32(UM.HalOfDCRG);
                UD.DCRG = UM.DCRG;
                UD.ClassType = Convert.ToInt32(UM.ClassType);
                UD.BasicPension = UM.BasicPension;
                UD.RevisedPension = UM.RevisedPension;

                if (UM.RevisedPension == 0)                
                    UD.NetPension = UM.BasicPension;                
                else                
                    UD.NetPension = UM.RevisedPension;
                                
                if (UM.FamilyPensionRevised == 0)                
                    UD.NetFamilyPension = Convert.ToDecimal(UM.FamilyPension);                
                else                
                    UD.NetFamilyPension = UM.FamilyPensionRevised;

                UD.FamilyPensionRevised = UM.FamilyPensionRevised;
                UD.CommutationPensionMonthly = CommanFunction.ConvertStringValueToDecimal(UM.CommutaionPension);
                UD.LessQualifyingService = UM.LessQualifyingService;
                UD.NetQualifyingService = UM.NetQualifyingService;
                UD.Relation = Convert.ToString(UM.Relation);
                UD.ProvisionalPension = UM.ProvisionalPension;
                UD.CurrentDa =Convert.ToInt32(UM.ADA);
                UD.DCRGARREAR = CommanFunction.ConvertStringValueToDecimal(UM.ArrearDCRG);
                UD.PanNo = UM.Panno;
                UD.FamilyPension = CommanFunction.ConvertStringValueToDecimal(UM.FamilyPension);
                UD.CommutationCheckNo = UM.CommutationPensionCheckNo;
                UD.CommutationCheckDate = _CommutationDate;
                UD.DateOfRestoration = _RestorationDate;            
                UD.DCRGCheckNo = UM.DCRGCheckNo;
                UD.CurrentAge = (_DOR.Year - _DOB.Year) + 1;
                UD.IsPensionallow =Convert.ToInt32(UM.IsPensionAllow);
                UD.StopPermanently = Convert.ToInt32(UM.IsStopPerManently);
                UD.AddService = UM.AddQualifyingService;
                UD.RetirementType = Convert.ToInt32(UM.RetirementType);
                UD.RetirementTypedate = _DORetirementType;
                UD.VoluntaryRetirementdate = _DOV;
                UD.Remarks = UM.Remarks;
                UD.BasicPensionStartDate = basicPensionStartdate;
                UD.BasicPensionEndDate = _BasicPensionenddate;               
                UD.CommutaionStopDate = Convert.ToDateTime("01/01/1900");
                UD.IsDepartment = Convert.ToInt32(UM.IsDepartment);
                UD.ISWithHeldRelease = Convert.ToInt32(UM.ReleaseWithHeld);
                UD.NetAmountDCRG = CommanFunction.ConvertStringValueToDecimal(UM.Net);
                UD.WithHeld = CommanFunction.ConvertStringValueToDecimal(UM.WithHeld);
                UD.Recovery = CommanFunction.ConvertStringValueToDecimal(UM.Recovery);
                UD.MFA = Convert.ToInt32(UM.MFA);
                UD.PensionWithEffect = _Pensioneffectdate;
                UD.MemoDate = _MemoDate;
                UD.MemoNo = UM.MemoNo;
                UD.AadharNo = UM.AadharNo;
                UD.Height = UM.Height;
                UD.DailyWages = UM.DailyBasis;
                UD.AsWorkcharges = UM.AsWorkCharges;
                UD.WifePanNumber = UM.WifePanNo;
                UD.EPFShare = CommanFunction.ConvertStringValueToDecimal(UM.EPFShare);
                UD.PanelRent = CommanFunction.ConvertStringValueToDecimal(UM.PanelRent);
                UD.Shortageamount = CommanFunction.ConvertStringValueToDecimal(UM.ShortageAmount);
                UD.OtherAmount = CommanFunction.ConvertStringValueToDecimal(UM.OtherAmount);
                UD.IsRevised = Convert.ToInt32(UM.IsRevised);
                UD.CommutationRecovery = Convert.ToDecimal(UM.CommutationRecovery == "" ? "0" : UM.CommutationRecovery);
                UD.NetCommutation = Convert.ToDecimal(UM.NetCommutation == "" ? "0" : UM.NetCommutation);
                UD.BasicOne = Convert.ToDecimal(UM.BasicOne == "" ? "0" : UM.BasicOne);
                UD.Basictwo = Convert.ToDecimal(UM.BasicTwo == "" ? "0" : UM.BasicTwo);
                UD.BasicThree = Convert.ToDecimal(UM.BasicThree == "" ? "0" : UM.BasicThree);


                UD.FamilyOne = Convert.ToDecimal(UM.FamilyOne == "" ? "0" : UM.FamilyOne);
                UD.FamilyTwo = Convert.ToDecimal(UM.FamilyTwo == "" ? "0" : UM.FamilyTwo);
                UD.FamilyThree = Convert.ToDecimal(UM.FamilyThree == "" ? "0" : UM.FamilyThree);
                UD.LastIncrementDate = CommanFunction.ConvertStringToDate(UM.LastIncrementDate);
                UD.Increment1 = CommanFunction.ConvertStringValueToDecimal(UM.Increment1);
                UD.Increment2 = CommanFunction.ConvertStringValueToDecimal(UM.Increment2);


                UD.AveragePay1 = CommanFunction.ConvertStringValueToDecimal(UM.AveragePayOne);
                UD.AveragePay2 = CommanFunction.ConvertStringValueToDecimal(UM.AveragePayTwo);
                UD.AveragePay3 = CommanFunction.ConvertStringValueToDecimal(UM.AveragePayThree);
                UD.AveragePay4 = CommanFunction.ConvertStringValueToDecimal(UM.AveragePayFour);

                UD.AverageMonth1 = UM.AverageMonthOne;
                UD.AverageMonth2 = UM.AverageMonthTwo;
                UD.AverageMonth3 = UM.AverageMonthThree;
                UD.AverageMonth4 = UM.AverageMonthFour;

                UD.EmployeeType = UM.EmployeeType;
                UD.EmployeeValue = UM.EmployeeTypeValue;

                UD.LastPay1 = Convert.ToDecimal(UM.LastPay1 == "" ? "0" : UM.LastPay1);
                UD.LastPaySP = Convert.ToDecimal(UM.LastPaySP == "" ? "0" : UM.LastPaySP);
                UD.LastPayGP = Convert.ToDecimal(UM.LastPayGP == "" ? "0" : UM.LastPayGP);

                UD.gradepay1 = Convert.ToDecimal(UM.GradePay1 == "" ? "0" : UM.GradePay1);
                UD.gradepay2 = Convert.ToDecimal(UM.GradePay2 == "" ? "0" : UM.GradePay2);
                UD.gradepay3 = Convert.ToDecimal(UM.GradePay3 == "" ? "0" : UM.GradePay3);
                UD.gradepay4 = Convert.ToDecimal(UM.GradePay4 == "" ? "0" : UM.GradePay4);
                UD.ACPL = UM.ACPL;
                UD.FPL = UM.FPL;
                UD.FamilyPensionType = UM.FamilyEnhanceType;
                
                UD.ACP1 = CommanFunction.ConvertStringValueToDecimal(UM.ACP1);
                UD.ACP2 = CommanFunction.ConvertStringValueToDecimal(UM.ACP2);
                UD.ACP3 = CommanFunction.ConvertStringValueToDecimal(UM.ACP3);
                UD.ModACP1 = CommanFunction.ConvertStringValueToDecimal(UM.ModAcp1);
                UD.ModACP2 = CommanFunction.ConvertStringValueToDecimal(UM.ModAcp2);
                UD.ModACP3 = CommanFunction.ConvertStringValueToDecimal(UM.ModAcp3);

                PE.SaveChanges();
                CreateLogin(UM);
                return RedirectToActionPermanent("Thanks");
            }
            else
            {                                
                DateTime currentdadate = DateTime.MinValue;
                int currentda = 0;
                
                var CurrentDA = (from daitem in PE.tblDas                              
                              orderby daitem.DateOfRate descending
                              select daitem).Take(1);
                foreach (var item in CurrentDA)
                {
                    currentda = (item.DaRate.Value);
                    currentdadate =Convert.ToDateTime(item.DateOfRate);
                }

                tbluserdetail UD = new tbluserdetail();
                UD.AccountNo = UM.AccountNo;
                UD.AlternateNo = UM.AlternateNo;
                UD.BankName = UM.BankName;
                UD.BranchCode = UM.BranchCode;
                UD.CreateDate = DateTime.Today;
                
                UD.DDOConcern = UM.DDOConCern;
                UD.Designation = UM.Designation;
                UD.DOB = _DOB;
                UD.DOJ = _DOJ;
                UD.DOR = _DOR;
                UD.DOE=_DOe;
                UD.DOIPPO = _DOIPPO;
                
                UD.FatherName = UM.FatherName;
                UD.FileNo = UM.FileNo;
                UD.IFSCCODE = UM.IFSCCode;
                UD.PensionStartdate = _PensionStartDate;
                UD.ISMedicalAllowence = Convert.ToInt32(UM.IsMedicalAllowence);
                UD.LastPay = Convert.ToDecimal(UM.LastPay);
                UD.MedicalAllowence = CommanFunction.ConvertStringValueToDecimal(UM.medicalallowence);
                UD.MobileNo = UM.MobileNo;
                UD.Name = UM.Name;
                UD.PayScale = UM.PaySalary;
                UD.PermanentAddress = UM.Address;
                UD.PIM = UM.PIM;
                UD.POC = Convert.ToInt32(UM.POC);
                UD.PPOID = UM.PPONumber;
                UD.WifeAlive = Convert.ToInt32(UM.IsWifeAlive);
                UD.WifeName = UM.WifeName;
                UD.EmailID = UM.EmailID;
                UD.Qualifyservice = UM.QualifingService;                
                UD.Halfyearly = UM.Halfyearly;
                UD.PPOStatus = UM.PPOStatus.ToString();
                UD.HalfPension = Convert.ToInt32(UM.HalOfPension);
                UD.HalfYearlyDCRG = Convert.ToInt32(UM.HalOfDCRG);
                UD.Reminder = UM.Reminder;
                UD.DCRG = UM.DCRG;
                UD.ClassType =Convert.ToInt32(UM.ClassType);
                UD.BasicPension = UM.BasicPension;

                UD.CommutationStartDate = _DOCommutaionStart;
                UD.CumatationPension = CommanFunction.ConvertStringValueToDecimal(UM.CummatativePension);
                UD.RevisedPension = UM.RevisedPension;
                UD.IsCumatationPension = Convert.ToInt32(UM.IsCummuativePension);
                UD.Residuary = CommanFunction.ConvertStringValueToDecimal(UM.Residuary);
                UD.NetPension = UM.RevisedPension.ToString() == "0" ? UM.BasicPension : UM.RevisedPension;
                UD.CommutationPensionMonthly = UM.CommutaionPension == "" ? 0 : Convert.ToDecimal(UM.CommutaionPension);
                UD.CommutationCheckNo = UM.CommutationPensionCheckNo;
                UD.CommutationCheckDate = _CommutationDate;
                UD.CommutationStatus = 0;
                UD.CommutaionStopDate = Convert.ToDateTime("01/01/1900");

                UD.FamilyPensionRevised = UM.FamilyPensionRevised;
                UD.NetFamilyPension = Convert.ToString(UM.FamilyPensionRevised) == "0" ? Convert.ToDecimal(UM.FamilyPension) : UM.FamilyPensionRevised;                
                UD.LessQualifyingService = UM.LessQualifyingService;
                UD.NetQualifyingService = UM.NetQualifyingService;
                UD.Relation =Convert.ToString(UM.Relation);
                UD.ProvisionalPension = UM.ProvisionalPension;
                UD.CurrentDa=Convert.ToInt32(TempData["ADA"]);
                UD.AverageLastPay = Convert.ToDecimal(UM.AvgLastPay);
                UD.DOBWife = _DOBWife;
                UD.AdaDate = Convert.ToDateTime(Convert.ToDateTime(TempData["ADADATE"]).ToString("dd/MM/yyyy")=="01/01/0001"?"01/01/1900":TempData["ADADATE"]);
                UD.LastDa=currentda;
                UD.LastDADate = _DOIPPO;
                UD.DCRGARREAR = UM.ArrearDCRG == string.Empty ? 0 : Convert.ToDecimal(UM.ArrearDCRG);
                UD.DCRGStatus = Convert.ToInt32(TempData["DCRGStatus"]);
                UD.PanNo = UM.Panno;
                UD.FamilyPension = CommanFunction.ConvertStringValueToDecimal(UM.FamilyPension);                
                UD.DateOfRestoration = _RestorationDate;
                UD.RecoveryAmount = 0;
                UD.OtherArrear = 0;
                UD.DCRGCheckNo = UM.DCRGCheckNo;
                UD.CurrentAge = (_DOR.Year - _DOB.Year)+1;
                UD.IsPensionallow = Convert.ToInt32(UM.IsPensionAllow);
                UD.AddService = UM.AddQualifyingService;
                UD.RetirementType =Convert.ToInt32(UM.RetirementType);
                UD.RetirementTypedate = _DORetirementType;
                UD.VoluntaryRetirementdate = _DOV;
                UD.Remarks = UM.Remarks;
                UD.BasicPensionStartDate = basicPensionStartdate;
                UD.BasicPensionEndDate = _BasicPensionenddate;
                UD.RetireButNotPPoIssue = RetirebutnotPPOIssuedate;
                UD.BasicPensionStatus = status;
                UD.StopPermanently = Convert.ToInt32(UM.IsStopPerManently);
                UD.IsDepartment = Convert.ToInt32(UM.IsDepartment);
                UD.DCRGARREARSTATUS = 0;
                UD.ISWithHeldRelease = Convert.ToInt32(UM.ReleaseWithHeld);
                UD.NetAmountDCRG = CommanFunction.ConvertStringValueToDecimal(UM.Net);
                UD.WithHeld = CommanFunction.ConvertStringValueToDecimal(UM.WithHeld);
                UD.Recovery = CommanFunction.ConvertStringValueToDecimal(UM.Recovery);
                UD.MFA = Convert.ToInt32(UM.MFA);
                UD.PensionWithEffect = _Pensioneffectdate;
                UD.WifePanNumber = UM.WifePanNo;
                UD.MemoDate = _MemoDate;
                UD.MemoNo = UM.MemoNo;
                UD.AadharNo = UM.AadharNo;
                UD.Height = UM.Height;
                UD.DailyWages = UM.DailyBasis;
                UD.AsWorkcharges = UM.AsWorkCharges;
                UD.IsRevised = Convert.ToInt32(UM.IsRevised);
                UD.EPFShare = CommanFunction.ConvertStringValueToDecimal(UM.EPFShare);
                UD.PanelRent = CommanFunction.ConvertStringValueToDecimal(UM.PanelRent);
                UD.Shortageamount = CommanFunction.ConvertStringValueToDecimal(UM.ShortageAmount);
                UD.OtherAmount = CommanFunction.ConvertStringValueToDecimal(UM.OtherAmount);
                UD.EPFReleased = 0;
                UD.PanelRentReleased = 0;
                UD.WithHeldReleased = 0;
                UD.RecoveryReleased = 0;
                UD.SortRentReleased = 0;
                UD.OtherAmountReleased = 0;
                UD.CommutationRecovery = Convert.ToDecimal(UM.CommutationRecovery == "" ? "0" : UM.CommutationRecovery);
                UD.NetCommutation = Convert.ToDecimal(UM.NetCommutation == "" ? "0" : UM.NetCommutation);

                UD.BasicOne = Convert.ToDecimal(UM.BasicOne == "" ? "0" : UM.BasicOne);
                UD.Basictwo = Convert.ToDecimal(UM.BasicTwo == "" ? "0" : UM.BasicTwo);
                UD.BasicThree = Convert.ToDecimal(UM.BasicThree == "" ? "0" : UM.BasicThree);


                UD.FamilyOne = Convert.ToDecimal(UM.FamilyOne == "" ? "0" : UM.FamilyOne);
                UD.FamilyTwo = Convert.ToDecimal(UM.FamilyTwo == "" ? "0" : UM.FamilyTwo);
                UD.FamilyThree = Convert.ToDecimal(UM.FamilyThree == "" ? "0" : UM.FamilyThree);
                UD.LastIncrementDate = CommanFunction.ConvertStringToDate(UM.LastIncrementDate);
                UD.Increment1 = CommanFunction.ConvertStringValueToDecimal(UM.Increment1);
                UD.Increment2 = CommanFunction.ConvertStringValueToDecimal(UM.Increment2);

                UD.AveragePay1 = CommanFunction.ConvertStringValueToDecimal(UM.AveragePayOne);
                UD.AveragePay2 = CommanFunction.ConvertStringValueToDecimal(UM.AveragePayTwo);
                UD.AveragePay3 = CommanFunction.ConvertStringValueToDecimal(UM.AveragePayThree);
                UD.AveragePay4 = CommanFunction.ConvertStringValueToDecimal(UM.AveragePayFour);
                UD.AverageMonth1 = UM.AverageMonthOne;
                UD.AverageMonth2 = UM.AverageMonthTwo;
                UD.AverageMonth3 = UM.AverageMonthThree;
                UD.AverageMonth4 = UM.AverageMonthFour;

                UD.gradepay1 = Convert.ToDecimal(UM.GradePay1 == "" ? "0" : UM.GradePay1);
                UD.gradepay2 = Convert.ToDecimal(UM.GradePay2 == "" ? "0" : UM.GradePay2);
                UD.gradepay3 = Convert.ToDecimal(UM.GradePay3 == "" ? "0" : UM.GradePay3);
                UD.gradepay4 = Convert.ToDecimal(UM.GradePay4 == "" ? "0" : UM.GradePay4);

                UD.EmployeeType = UM.EmployeeType;
                UD.EmployeeValue = UM.EmployeeTypeValue;

                UD.LastPay1 = Convert.ToDecimal(UM.LastPay1 == "" ? "0" : UM.LastPay1);
                UD.LastPaySP = Convert.ToDecimal(UM.LastPaySP == "" ? "0" : UM.LastPaySP);
                UD.LastPayGP = Convert.ToDecimal(UM.LastPayGP == "" ? "0" : UM.LastPayGP);
                UD.ACPL = UM.ACPL;
                UD.FPL = UM.FPL;
                UD.FamilyPensionType = UM.FamilyEnhanceType;
                UD.ACP1 = CommanFunction.ConvertStringValueToDecimal(UM.ACP1);
                UD.ACP2 = CommanFunction.ConvertStringValueToDecimal(UM.ACP2);
                UD.ACP3 = CommanFunction.ConvertStringValueToDecimal(UM.ACP3);
                UD.ModACP1 = CommanFunction.ConvertStringValueToDecimal(UM.ModAcp1);
                UD.ModACP2 = CommanFunction.ConvertStringValueToDecimal(UM.ModAcp2);
                UD.ModACP3 = CommanFunction.ConvertStringValueToDecimal(UM.ModAcp3);

                PE.AddTotbluserdetails(UD);
                PE.SaveChanges();

                CreateLogin(UM);
                return RedirectToAction("CalculationSheet",UM);                                
            }
            return View();
        }

        public ActionResult UserDetails(int page = 1, int sortBy = 1, bool isAsc = true, string search = null)
        {                        
            List<UserModel> _userModel = new List<UserModel>();
            var Userlist = from um in PE.tbluserdetails
                           where search==null
                           || um.PPOID == search
                           || um.Name.Contains(search)
                           || um.Designation.Contains(search)
                           orderby um.PPOID ascending
                            select um;
            foreach (var item in Userlist)
            {
                UserModel _UMM = new UserModel();
                _UMM.PPONumber = item.PPOID;
                _UMM.FileNo = item.FileNo;
                _UMM.Name = item.Name;
                _UMM.FatherName = item.FatherName;
                _UMM.Address = item.PermanentAddress;
                _UMM.WifeName = item.WifeName;
                _UMM.MobileNo = item.MobileNo;
                _UMM.Designation = item.Designation;
                _UMM.DDOConCern = item.DDOConcern;
                _UMM.DOB = Convert.ToDateTime(item.DOB).ToString("dd/MM/yyyy");
                _UMM.DOJ = Convert.ToDateTime(item.DOJ).ToString("dd/MM/yyyy");
                _UMM.DOR = Convert.ToDateTime(item.DOR).ToString("dd/MM/yyyy");
                _UMM.PaySalary =Convert.ToString(item.PayScale);
                _UMM.LastPay = Convert.ToString(item.LastPay);
                _UMM.BasicPension = item.BasicPension.Value;
                _UMM.DOE = Convert.ToDateTime(item.DOE).ToString("dd/MM/yyyy") == "01/01/1900" ? string.Empty : Convert.ToDateTime(item.DOE).ToString("dd/MM/yyyy");
                _UMM.Voluntarydate = Convert.ToDateTime(item.VoluntaryRetirementdate).ToString("dd/MM/yyyy") == "01/01/1900" ? string.Empty : Convert.ToDateTime(item.VoluntaryRetirementdate).ToString("dd/MM/yyyy");
                _UMM.RetirementTypedate = Convert.ToDateTime(item.RetirementTypedate).ToString("dd/MM/yyyy") == "01/01/1900" ? string.Empty : Convert.ToDateTime(item.RetirementTypedate).ToString("dd/MM/yyyy");
                _UMM.UserID = item.UserId;                
                _userModel.Add(_UMM);
            }
            
            ViewBag.TotalPages = (int)Math.Ceiling((double)_userModel.Count() / pageSize);
            _userModel = _userModel.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            ViewBag.CurrentPage = page;
            ViewBag.PageSize = pageSize;
            ViewBag.Search = search == string.Empty ? "0" : search;
            ViewBag.SortBy = sortBy;
            ViewBag.IsAsc = isAsc;
            return View(_userModel);
        }

        public String GetRetirementDate(string DOB,int ClassType)
        {
            string DOR = string.Empty;
            if (!string.IsNullOrEmpty(DOB))
            {
                DateTime _DOR = DateTime.MinValue;
                DateTime _DOB = CommanFunction.ConvertStringToDate(DOB);//, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
                DateTime firstDayOfTheMonth = new DateTime(_DOB.Year, _DOB.Month, 1);
                int day = _DOB.Day;
                DateTime ddend = firstDayOfTheMonth;
                if (ClassType == 2 || ClassType==3)
                {                    
                    if (day > 1)                    
                        _DOR = ddend.AddYears(60).AddMonths(1).AddDays(-1);                    
                    else                    
                        _DOR = ddend.AddYears(60).AddDays(-1);
                    
                    DOR = _DOR.ToString("dd/MM/yyyy");
                }
                else
                {
                    if (day > 1)                    
                        _DOR = ddend.AddYears(58).AddMonths(1).AddDays(-1);                    
                    else                    
                        _DOR = ddend.AddYears(58).AddDays(-1);//.AddMonths(-1);                    
                   
                    DOR = _DOR.ToString("dd/MM/yyyy");
                }                
            }
            return DOR;
        }

        public String CalculateCummuativeAmount(string DOB, string DOR, decimal BasicPension)
        {
            string Cummativeamount = string.Empty,ResiduaryAmount = string.Empty;            
            decimal CummatedPension = 0;
            if (!string.IsNullOrEmpty(DOB) && !string.IsNullOrEmpty(DOR))
            {
                DateTime _DOB = Convert.ToDateTime(DateTime.ParseExact(DOB, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
                DateTime _DOR = Convert.ToDateTime(DateTime.ParseExact(DOR, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
                
                string[] DOBdate = DOB.Split('/');
                string[] DORdate = DOR.Split('/');
                int year=0;                              
                if (Convert.ToInt32(DORdate[2]) > Convert.ToInt32(DOBdate[2]))
                {
                    int monthh;
                    if (_DOB.Month == 1)
                    {
                        monthh = _DOR.Month - (_DOB.Month - 1);
                        if (monthh == 12)                        
                            year = Convert.ToInt32(DORdate[2]) - Convert.ToInt32(DOBdate[2]) + 1 + 1;                        
                        else                        
                            year = Convert.ToInt32(DORdate[2]) - Convert.ToInt32(DOBdate[2]) + 1;                        
                    }
                    else                    
                        year = Convert.ToInt32(DORdate[2]) - Convert.ToInt32(DOBdate[2]) + 1;                                                    
                }
                decimal AgeActualvalue = 0;
                var Agevalue = from item in PE.tblCommutationValues
                               where item.BirthdayNextAge == year
                               select new{item.CommutationValue};
                foreach (var a in Agevalue)
                {
                    AgeActualvalue = Convert.ToDecimal(a.CommutationValue);
                }

                 CummatedPension = Math.Ceiling((BasicPension * 40) / 100);
                 decimal AgeFactor = Math.Floor(Convert.ToDecimal((AgeActualvalue * 12 * (BasicPension * 40) / 100)));
                ResiduaryAmount= Convert.ToString(BasicPension -CummatedPension);
                Cummativeamount = Convert.ToString(AgeFactor);

            }
            return Cummativeamount + "_" + ResiduaryAmount + "_" + CummatedPension.ToString() ;
        }

        public String CalculateBasicAndFamily(string DOV, string DOR, string DOE, decimal BasicPension,decimal FamilyPension,string PPONO)
        {
            tbluserdetail _userDetail = (from _user in PE.tbluserdetails
                                         where _user.PPOID == PPONO
                                         select _user).FirstOrDefault();


            if (_userDetail !=null)
            {
                tblBankStatement bs = (from item in PE.tblBankStatements
                                       where item.PPOID == PPONO
                                       orderby item.CreatedDate descending
                                       select item
                                         ).FirstOrDefault();
            }

            decimal BasicPensionReview = 0;
            decimal BasicPensionReviewThree = 0;
            DateTime CcheckI = Convert.ToDateTime("01/01/1947");
            DateTime CcheckR=Convert.ToDateTime("03/31/2004");
            DateTime CcheckV=Convert.ToDateTime("12/31/2005");
            DateTime CcheckE=Convert.ToDateTime("12/31/2015");
            int Case = 0;
            DateTime _DOV = DateTime.MinValue;
            DateTime _DOE = DateTime.MinValue;
            DateTime _DOR = DateTime.MinValue;
            if (!string.IsNullOrEmpty(DOV))
            {
                _DOV = Convert.ToDateTime(DateTime.ParseExact(DOV, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            }
            if (!string.IsNullOrEmpty(DOE))
            {
                _DOE = Convert.ToDateTime(DateTime.ParseExact(DOE, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            }
            if (!string.IsNullOrEmpty(DOR))
            {
                _DOR = Convert.ToDateTime(DateTime.ParseExact(DOR, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            }
             
            
            
            if (BasicPension > 0)
            {
                //if (_DOV > CcheckI || _DOE > CcheckI || _DOR > CcheckI) manoj sir ke kahne pe commment kar raha hu 13/07/2020
                //{
                    if ((_DOV > CcheckV || _DOE > CcheckV || _DOR > CcheckV) && (_DOV <= CcheckE || _DOE <= CcheckE || _DOR <= CcheckE))
                    {
                      //  BasicPensionReview = BasicPension * Convert.ToDecimal(2.26);
                        BasicPensionReviewThree = Math.Ceiling(BasicPension * Convert.ToDecimal(2.57));
                        Case = 3;
                    }

                    else if ((_DOV > CcheckR || _DOE > CcheckR || _DOR > CcheckR) && (_DOV <= CcheckV || _DOE <= CcheckV || _DOR <= CcheckV))
                    {
                        BasicPensionReview = Math.Ceiling(BasicPension * Convert.ToDecimal(1.5067));
                        BasicPensionReviewThree = Math.Ceiling(BasicPensionReview * Convert.ToDecimal(2.57));
                        Case = 2;
                    }
                    else if (_DOV <= CcheckR || _DOE <= CcheckR || _DOR <= CcheckR)
                    {
                        Case = 1;
                        BasicPensionReview = Math.Ceiling(BasicPension * Convert.ToDecimal(2.26));
                        BasicPensionReviewThree = Math.Ceiling(BasicPensionReview * Convert.ToDecimal(2.57));
                    }
                //}
                
            }
            if (FamilyPension > 0)
            {
               // if (_DOV > CcheckI || _DOE > CcheckI || _DOR > CcheckI)
               // {
                    if ((_DOV > CcheckV || _DOE > CcheckV || _DOR > CcheckV) && (_DOV <= CcheckE || _DOE <= CcheckE || _DOR <= CcheckE))
                    {
                        //BasicPensionReview = FamilyPension * Convert.ToDecimal(2.26);
                        BasicPensionReviewThree = FamilyPension * Convert.ToDecimal(2.57);
                        
                        Case = 3;
                    }

                    else if ((_DOV > CcheckR || _DOE > CcheckR || _DOR > CcheckR) && (_DOV <= CcheckV || _DOE <= CcheckV || _DOR <= CcheckV))
                    {
                        BasicPensionReview = FamilyPension * Convert.ToDecimal(1.5067);
                        BasicPensionReviewThree = Math.Ceiling(BasicPensionReview * Convert.ToDecimal(2.57));
                        Case = 2;
                    }
                    else if (_DOV <= CcheckR || _DOE <= CcheckR || _DOR <= CcheckR)
                    {
                        Case = 1;
                        BasicPensionReview = Math.Ceiling(FamilyPension * Convert.ToDecimal(2.26));
                        BasicPensionReviewThree = Math.Ceiling(BasicPensionReview * Convert.ToDecimal(2.57));
                    }
                //}
            }
            return Case + "_" + BasicPensionReview + "_" + BasicPensionReviewThree;
        }

        public String CalculatePension(string DOJ, string DOR, decimal lastPay, int ClassType)
        {
            TempData["DCRGStatus"] = null;
            int ADa = 0;
            string TotalAmount = string.Empty, Qualifyingservicesss = string.Empty, HalfYearly = string.Empty, DCRG = string.Empty;
            Decimal FamilyRevisedPension = 0, RevisedPension = 0, familyPension = 0, Basicamount = 0;
            if (!string.IsNullOrEmpty(DOJ) && !string.IsNullOrEmpty(DOR))
            {
                DateTime _DOJ = Convert.ToDateTime(DateTime.ParseExact(DOJ, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
                DateTime _DOR = Convert.ToDateTime(DateTime.ParseExact(DOR, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
                string Checkdate1 = "04-17-2009";
                string Checkdate2 = "08-25-2014";
                DateTime date1 = Convert.ToDateTime(Checkdate1);
                DateTime date2 = Convert.ToDateTime(Checkdate2);
                string[] DOJdate = DOJ.Split('/');
                string[] DORdate = DOR.Split('/');
                int year = 0,Month = 0,day = 0,qualifyingservice = 0;
                                
                if ((Convert.ToInt32(DORdate[0]) >= Convert.ToInt32(DOJdate[0])) && (Convert.ToInt32(DORdate[1]) >= Convert.ToInt32(DOJdate[1])))
                {
                    year = Convert.ToInt32(DORdate[2]) - Convert.ToInt32(DOJdate[2]);
                    Month = Convert.ToInt32(DORdate[1]) - Convert.ToInt32(DOJdate[1]);
                    day = Convert.ToInt32(DORdate[0]) - Convert.ToInt32(DOJdate[0]);
                }
                else if ((Convert.ToInt32(DORdate[0]) > Convert.ToInt32(DOJdate[0])) && (Convert.ToInt32(DORdate[1]) < Convert.ToInt32(DOJdate[1])))
                {
                    day = Convert.ToInt32(DORdate[0]) - Convert.ToInt32(DOJdate[0]);
                    year = (Convert.ToInt32(DORdate[2]) - 1) - Convert.ToInt32(DOJdate[2]);
                    Month = (Convert.ToInt32(DORdate[1]) + 12) - Convert.ToInt32(DOJdate[1]);
                }
                else if ((Convert.ToInt32(DORdate[0]) < Convert.ToInt32(DOJdate[0])) && (Convert.ToInt32(DORdate[1]) > Convert.ToInt32(DOJdate[1])))
                {
                    year = Convert.ToInt32(DORdate[2]) - Convert.ToInt32(DOJdate[2]);
                    Month = (Convert.ToInt32(DORdate[1]) - 1) - Convert.ToInt32(DOJdate[1]);
                    day = (Convert.ToInt32(DORdate[0]) + 30) - Convert.ToInt32(DOJdate[0]);
                }
                else if ((Convert.ToInt32(DORdate[0]) <= Convert.ToInt32(DOJdate[0])) && (Convert.ToInt32(DORdate[1]) < Convert.ToInt32(DOJdate[1])))
                {
                    if ((Convert.ToInt32(DORdate[0]) == Convert.ToInt32(DOJdate[0])))
                    {
                        day = Convert.ToInt32(DORdate[0]) - Convert.ToInt32(DOJdate[0]);
                    }
                    else
                    {
                        Month = (Convert.ToInt32(DORdate[1]) - 1);
                        day = (Convert.ToInt32(DORdate[0]) + 30) - Convert.ToInt32(DOJdate[0]);
                    }
                    year = (Convert.ToInt32(DORdate[2]) - 1) - Convert.ToInt32(DOJdate[2]);
                    Month = Month + 12 - Convert.ToInt32(DOJdate[1]);
                }
                int year2 = 0;
                if (_DOR < date1)
                {
                    if (year >= 33)                    
                        qualifyingservice = 33;
                    else if (Month >= 3 && Month <= 8)
                    {
                        if (year < 24)
                            year2 = 48;
                        else
                            year2 = year * 2 + 1;
                    }
                    else if (Month >= 9 && Month <= 12)
                    {
                        if (year < 32)
                        {
                            if (year < 24)
                                year = 48;
                            else
                                year2 = year * 2 + 2;                            
                        }
                        else
                        {
                            year = year * 2 + 1;                            
                        }
                    }
                    else
                    {
                        if (year < 24)
                            year = 48;
                        else
                            year = year * 2;                        
                    }
                    if (year2 > 0)
                    {
                        qualifyingservice = year2;
                        Basicamount = (lastPay * year2) / 132;
                    }
                    else
                    {

                        Basicamount = (lastPay * qualifyingservice*2) / 132;
                    }
                    
                }
                else if (_DOR > date1 && _DOR <= date2)
                {
                    if (year >= 28)                    
                        qualifyingservice = 28;                    
                    else                    
                        qualifyingservice = year;
                    
                    Basicamount = (lastPay * qualifyingservice * 2) / 112;
                }
                else if (_DOR > date2)
                {
                    if (year >= 20)                    
                        qualifyingservice = 20;                    
                    else                    
                        qualifyingservice = year;
                    
                    Basicamount = (lastPay * qualifyingservice * 2) / 80;
                }                
                int dcrgstatus = 0;
                string dastartdate = "01/01/" + _DOR.Year;
                string dasMiddate = "07/01/" + _DOR.Year;
                DateTime _dastartdate = Convert.ToDateTime(dastartdate);
                DateTime _dasMiddate = Convert.ToDateTime(dasMiddate);
                DateTime ADADate = DateTime.MinValue;
              
                    var DA = from daitem in PE.tblDas
                             where daitem.DateOfRate.Value.Year == _DOR.Year
                             select daitem;

                    int i = 0;
                    int _DaCount = DA.Count();
                    if (_DaCount > 0)
                    {
                        foreach (var item in DA)
                        {
                            if (_DaCount > 1)
                            {
                                if (_DOR >= _dastartdate && _DOR < _dasMiddate)
                                {
                                    ADa = item.DaRate.Value;
                                    ADADate = item.DateOfRate.Value;
                                    break;
                                }
                                if (i == 1)
                                {
                                    if (_DOR >= _dasMiddate)
                                    {
                                        ADa = item.DaRate.Value;
                                        ADADate = item.DateOfRate.Value;
                                        break;
                                    }
                                }
                                i = 1;
                            }
                            else
                            {
                                if (_DOR >= _dastartdate && _DOR < _dasMiddate)
                                {
                                    ADa = item.DaRate.Value;
                                    ADADate = item.DateOfRate.Value;
                                    break;
                                }
                                else
                                {
                                    ADa = item.DaRate.Value;
                                    ADADate = item.DateOfRate.Value;
                                    dcrgstatus = 1;
                                    TempData["DCRGStatus"] = dcrgstatus;
                                }                                
                                break;
                            }
                        }
                    }
                    else
                    {
                        int lastyear = _DOR.Year - 1;
                        var DAlast = (from daitem in PE.tblDas
                                      where daitem.DateOfRate.Value.Year == lastyear
                                      orderby daitem.DateOfRate descending
                                      select daitem).Take(1);

                        foreach (var itemNew in DAlast)
                        {
                             ADa = itemNew.DaRate.Value;
                            ADADate = itemNew.DateOfRate.Value;
                            dcrgstatus = 1;
                            TempData["DCRGStatus"] = dcrgstatus;
                        }
                    }
                    if (ClassType < 3)
                    {
                        if ((year * 2) > 66)
                        {
                            HalfYearly = qualifyingservice + "/" + 66;
                            DCRG = Convert.ToString(((lastPay + Math.Round(((lastPay * ADa) / 100), 0, MidpointRounding.AwayFromZero)) * 66) / 4);
                        }
                        else
                        {
                            HalfYearly = qualifyingservice + "/" + year * 2;
                            DCRG = Convert.ToString(((lastPay + Math.Round(((lastPay * ADa) / 100), 0, MidpointRounding.AwayFromZero)) * (year * 2)) / 4);
                        }
                    }
                    else
                    {
                        if ((year * 2) > 70)
                        {
                            HalfYearly = qualifyingservice * 2 + "/" + 70;
                            DCRG = Convert.ToString(((lastPay + Math.Round(((lastPay * ADa) / 100), 0, MidpointRounding.AwayFromZero)) * 70) / 4);
                        }
                        else
                        {
                            HalfYearly = qualifyingservice * 2 + "/" + year * 2;
                            DCRG = Convert.ToString(((lastPay + Math.Round(((lastPay * ADa) / 100), 0, MidpointRounding.AwayFromZero)) * (year * 2)) / 4);
                        }
                    }
                
                familyPension = (lastPay * 30) / 100;
                

                TotalAmount = Convert.ToString(Math.Ceiling(Basicamount));
                TempData["Qualifyingservice"] = year + "-" + Month + "-" + day;
                TempData["ADA"] = ADa;
                TempData["ADADATE"] = ADADate;

                string Startdate1 = "04-01-2004";
                string EndDate2 = "12-31-2005";
                DateTime Che1 = Convert.ToDateTime(Startdate1);
                DateTime Che2 = Convert.ToDateTime(EndDate2);
                if (_DOR >= Che1 && _DOR <= Che2)
                {
                    RevisedPension = Convert.ToDecimal(TotalAmount) * Convert.ToDecimal(1.506);
                    FamilyRevisedPension = familyPension * Convert.ToDecimal(1.506);
                }
                else if (_DOR < Che1)
                {
                    RevisedPension = Convert.ToDecimal(TotalAmount) * Convert.ToDecimal(2.26);
                    FamilyRevisedPension = familyPension * Convert.ToDecimal(2.26);
                }
                else
                {
                    RevisedPension = 0;
                    FamilyRevisedPension = 0;
                }


            }


            return TotalAmount + "_" + Convert.ToString(TempData["Qualifyingservice"]) + "_" + HalfYearly + "_" + Math.Round(Convert.ToDecimal(DCRG),MidpointRounding.AwayFromZero).ToString() + "_" + ADa + "_" + Math.Ceiling(familyPension) + "_" + Math.Ceiling(RevisedPension) + "_" + FamilyRevisedPension;
        }

        public String GetRevisedPension(string DOR, decimal BasicPay)
        {
            DateTime _DOR = CommanFunction.ConvertStringToDate(DOR);//, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            decimal RevisedPension = 0;
            string Startdate1 = "04-01-2004";
            string EndDate2 = "12-31-2005";
            DateTime Che1 = Convert.ToDateTime(Startdate1);
            DateTime Che2 = Convert.ToDateTime(EndDate2);
            if (_DOR >= Che1 && _DOR <= Che2)            
                RevisedPension = BasicPay * Convert.ToDecimal(1.506);            
            else if (_DOR < Che1)            
                RevisedPension = BasicPay * Convert.ToDecimal(2.26);            
            else            
                RevisedPension = 0;
            
            return Math.Ceiling(RevisedPension).ToString();
        }

        public String CalculatePensionByDOE(string DOJ, string DOE, decimal lastPay, string DOR, int ClassType)
        {            
            int ADa = 0;
            string TotalAmount = string.Empty,Qualifyingservicesss = string.Empty,HalfYearly = string.Empty,DCRG = string.Empty;                                    
            Decimal RevisedPension = 0,FamilyRevisedPension = 0,Basicamount = 0;            
            if (!string.IsNullOrEmpty(DOJ) && !string.IsNullOrEmpty(DOE))
            {
                DateTime _DOJ = CommanFunction.ConvertStringToDate(DOJ);//, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
                DateTime _DOE = CommanFunction.ConvertStringToDate(DOE);//, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
                string Checkdate1 = "04-17-2009";
                string Checkdate2 = "08-25-2014";
                DateTime date1 = Convert.ToDateTime(Checkdate1);
                DateTime date2 = Convert.ToDateTime(Checkdate2);
                string[] DOJdate = DOJ.Split('/');
                string[] DORdate = DOE.Split('/');
                int year = 0,day = 0,qualifyingservice = 0,Month = 0,year2 = 0;                                
                if ((Convert.ToInt32(DORdate[0]) >= Convert.ToInt32(DOJdate[0])) && (Convert.ToInt32(DORdate[1]) >= Convert.ToInt32(DOJdate[1])))
                {
                    year = Convert.ToInt32(DORdate[2]) - Convert.ToInt32(DOJdate[2]);
                    Month = Convert.ToInt32(DORdate[1]) - Convert.ToInt32(DOJdate[1]);
                    day = Convert.ToInt32(DORdate[0]) - Convert.ToInt32(DOJdate[0]);
                }
                else if ((Convert.ToInt32(DORdate[0]) > Convert.ToInt32(DOJdate[0])) && (Convert.ToInt32(DORdate[1]) < Convert.ToInt32(DOJdate[1])))
                {
                    day = Convert.ToInt32(DORdate[0]) - Convert.ToInt32(DOJdate[0]);

                    year = (Convert.ToInt32(DORdate[2]) - 1) - Convert.ToInt32(DOJdate[2]);
                    Month = (Convert.ToInt32(DORdate[1]) + 12) - Convert.ToInt32(DOJdate[1]);
                }
                else if ((Convert.ToInt32(DORdate[0]) < Convert.ToInt32(DOJdate[0])) && (Convert.ToInt32(DORdate[1]) > Convert.ToInt32(DOJdate[1])))
                {
                    year = Convert.ToInt32(DORdate[2]) - Convert.ToInt32(DOJdate[2]);
                    Month = (Convert.ToInt32(DORdate[1]) - 1) - Convert.ToInt32(DOJdate[1]);
                    day = (Convert.ToInt32(DORdate[0]) + 30) - Convert.ToInt32(DOJdate[0]);
                }
                else if ((Convert.ToInt32(DORdate[0]) <= Convert.ToInt32(DOJdate[0])) && (Convert.ToInt32(DORdate[1]) < Convert.ToInt32(DOJdate[1])))
                {
                    if ((Convert.ToInt32(DORdate[0]) == Convert.ToInt32(DOJdate[0])))
                    {
                        day = Convert.ToInt32(DORdate[0]) - Convert.ToInt32(DOJdate[0]);
                    }
                    else
                    {
                        Month = (Convert.ToInt32(DORdate[1]) - 1);
                        day = (Convert.ToInt32(DORdate[0]) + 30) - Convert.ToInt32(DOJdate[0]);
                    }
                    year = (Convert.ToInt32(DORdate[2]) - 1) - Convert.ToInt32(DOJdate[2]);
                    Month = Month + 12 - Convert.ToInt32(DOJdate[1]);
                }

                if (_DOE < date1)
                {
                    if (year >= 33)
                    {
                        qualifyingservice = 33 * 2;
                        year2 = year * 2;
                    }
                    else if (Month >= 3 && Month <= 8)
                    {
                        if (year < 24)                        
                            year2 = 48;                        
                        else                        
                            year2 = year * 2 + 1;
                                                
                        qualifyingservice = GetQualifyingServiceOnExpiredate(DOR,DOJ,1);
                    }
                    else if (Month >= 9 && Month <= 12)
                    {
                        if (year < 32)
                        {
                            if (year < 24)                            
                                year2 = 48;                            
                            else                            
                                year2 = year * 2 + 2;                            
                            
                            qualifyingservice = GetQualifyingServiceOnExpiredate(DOR,DOJ,1);
                        }
                        else
                        {
                            year2 = year * 2 + 1;
                            qualifyingservice = GetQualifyingServiceOnExpiredate(DOR,DOJ,1);
                        }
                    }
                    else
                    {
                        if (year < 24)                        
                            year2 = 48;                        
                        else                        
                            year2 = year * 2;                        
                        
                        qualifyingservice = GetQualifyingServiceOnExpiredate(DOR,DOJ,1);
                    }
                    Basicamount = (lastPay * qualifyingservice) / 132;
                }
                else if (_DOE > date1 && _DOE <= date2)
                {
                    if (year >= 28)
                    {
                        qualifyingservice = 28 * 2;
                        if (Month >= 3 && Month <= 8)                        
                            year2 = year * 2 + 1;                        
                        else if (Month >= 9 && Month <= 12)                        
                            year2 = year * 2 + 2;                        
                        else                        
                            year2 = year * 2;                        
                    }
                    else if (Month >= 3 && Month <= 8)
                    {
                        if (year < 24)                        
                            year2 = 48;                        
                        else                        
                            year2 = year * 2 + 1;
                        
                        qualifyingservice = GetQualifyingServiceOnExpiredate(DOR,DOJ,2);
                    }
                    else if (Month >= 9 && Month <= 12)
                    {
                        if (year< 27)
                        {
                            if (year < 24)                            
                                year2 = 48;                            
                            else                            
                                year2 = year * 2 + 2;
                            
                            qualifyingservice = GetQualifyingServiceOnExpiredate(DOR,DOJ,2);
                        }
                    }
                    else
                    {
                        if (year < 24)                       
                            year2 = 48;                        
                        else                        
                            year2 = year * 2;
                        
                        qualifyingservice = GetQualifyingServiceOnExpiredate(DOR,DOJ,2);
                    }
                    Basicamount = (lastPay * qualifyingservice) / 112;
                }
                else if (_DOE > date2)
                {
                    if (year >= 20)
                    {
                        qualifyingservice = 20 * 2;

                        if (Month >= 3 && Month <= 8)                        
                            year2 = year * 2 + 1;                        
                        else if (Month >= 9 && Month <= 12)                        
                            year2 = year * 2 + 2;                        
                        else                        
                            year2 = year * 2;                        

                    }
                    else if (Month >= 3 && Month <= 8)
                    {
                        if (year < 20)                        
                            year2 = 48;                        
                        else                        
                            year2 = year * 2 + 1;                        
                        
                        qualifyingservice = GetQualifyingServiceOnExpiredate(DOR,DOJ,3);
                    }
                    else if (Month >= 9 && Month <= 12)
                    {
                        if (year < 19)
                        {
                            if (year < 20)                            
                                year2 = 48;                            
                            else                            
                                year2 = year * 2 + 2;
                                               
                            qualifyingservice = GetQualifyingServiceOnExpiredate(DOR,DOJ,3);
                        }                       
                    }
                    else
                    {
                        if (year < 20)                        
                            year2 = 48;                        
                        else                        
                            year2 = year * 2;
                               
                        qualifyingservice = GetQualifyingServiceOnExpiredate(DOR,DOJ,3);
                    }
                    Basicamount = (lastPay * qualifyingservice) / 80;
                }


                int dcrgstatus = 0;
                string dastartdate = "01/01/" + _DOE.Year;
                string dasMiddate = "07/01/" + _DOE.Year;
                DateTime _dastartdate = Convert.ToDateTime(dastartdate);
                DateTime _dasMiddate = Convert.ToDateTime(dasMiddate);
                DateTime ADADate = DateTime.MinValue;

                var DA = from daitem in PE.tblDas
                         where daitem.DateOfRate.Value.Year == _DOE.Year
                         select daitem;

                int i = 0;
                int _DaCount = DA.Count();
                if (_DaCount > 0)
                {
                    foreach (var item in DA)
                    {


                        if (_DaCount > 1)
                        {
                            if (_DOE >= _dastartdate && _DOE < _dasMiddate)
                            {
                                ADa = item.DaRate.Value;
                                ADADate = item.DateOfRate.Value;
                                break;
                            }
                            if (i == 1)
                            {
                                if (_DOE >= _dasMiddate)
                                {
                                    ADa = item.DaRate.Value;
                                    ADADate = item.DateOfRate.Value;
                                    break;
                                }
                            }
                            i = 1;
                        }
                        else
                        {
                            if (_DOE >= _dastartdate && _DOE < _dasMiddate)
                            {
                                ADa = item.DaRate.Value;
                                ADADate = item.DateOfRate.Value;
                                break;
                            }
                            else
                            {
                                ADa = item.DaRate.Value;
                                ADADate = item.DateOfRate.Value;
                                dcrgstatus = 1;
                                TempData["DCRGStatus"] = dcrgstatus;
                            }                           
                            break;
                        }
                    }
                }
                else
                {
                    int lastyear = _DOE.Year - 1;
                    var DAlast = (from daitem in PE.tblDas
                                  where daitem.DateOfRate.Value.Year == lastyear
                                  orderby daitem.DateOfRate descending
                                  select daitem).Take(1);

                    foreach (var itemNew in DAlast)
                    {
                        ADa = itemNew.DaRate.Value;
                        ADADate = itemNew.DateOfRate.Value;                        
                    }
                }
                if (ClassType < 3)
                {
                    if ((year * 2) > 66)
                    {
                        HalfYearly = qualifyingservice + "/" + 66;
                        DCRG = Convert.ToString(((lastPay + ((lastPay * ADa) / 100)) * 66) / 4);
                    }
                    else
                    {
                        HalfYearly = qualifyingservice + "/" + year2;
                        DCRG = Convert.ToString(((lastPay + ((lastPay * ADa) / 100)) * (year2)) / 4);
                    }
                }
                else
                {
                    if ((year * 2) > 70)
                    {
                        HalfYearly = qualifyingservice + "/" + 70;
                        DCRG = Convert.ToString(((lastPay + ((lastPay * ADa) / 100)) * 70) / 4);
                    }
                    else
                    {
                        HalfYearly = qualifyingservice + "/" + year2;
                        DCRG = Convert.ToString(((lastPay + ((lastPay * ADa) / 100)) * (year2)) / 4);
                    }
                }
                decimal familyPension = (lastPay * 30) / 100;                     

                TotalAmount = Convert.ToString(Math.Ceiling(Basicamount));
                TempData["Qualifyingservice"] = year + "-" + Month + "-" + day;
                TempData["ADA"] = ADa;
                TempData["ADADATE"] = ADADate;

                string Startdate1 = "04-01-2004";
                string EndDate2 = "12-31-2005";
                DateTime Che1 = Convert.ToDateTime(Startdate1);
                DateTime Che2 = Convert.ToDateTime(EndDate2);
                if (_DOE >= Che1 && _DOE <= Che2)
                {
                    RevisedPension = Convert.ToDecimal(TotalAmount) * Convert.ToDecimal(1.506);
                    FamilyRevisedPension = familyPension * Convert.ToDecimal(1.506);
                }
                else if (_DOE < Che1)
                {
                    RevisedPension = Convert.ToDecimal(TotalAmount) * Convert.ToDecimal(2.26);
                    FamilyRevisedPension = familyPension * Convert.ToDecimal(2.26);
                }
                else
                {
                    RevisedPension = 0;
                    FamilyRevisedPension = 0;
                }

            }


            return TotalAmount + "_" + Math.Round(Convert.ToDecimal(DCRG), MidpointRounding.AwayFromZero).ToString() + "_" + Math.Ceiling(RevisedPension) + "_" + HalfYearly + "_" + ADa + "_" + FamilyRevisedPension;
        }

        public ActionResult CalculationSheet(UserModel UM)
        {
            decimal WithAda=Convert.ToDecimal(UM.LastPay)*107/100;
            decimal Totalvaluewithada=Convert.ToDecimal(UM.LastPay)+WithAda;
            string basicpension = CalculatePension(UM.DOJ.ToString(), UM.DOR.ToString(), Convert.ToDecimal(UM.LastPay), Convert.ToInt32(UM.ClassType));
            string [] basic=basicpension.Split('_');
            decimal pension = Convert.ToDecimal(basic[0].ToString());
            DateTime _DOB = CommanFunction.ConvertStringToDate(UM.DOB);//, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            DateTime _DOR = CommanFunction.ConvertStringToDate(UM.DOR);//, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            int age = (_DOR.Year - _DOB.Year) + 1;
            
            decimal AgeActualvalue = 0;
            var Agevalue = from item in PE.tblCommutationValues
                           where item.BirthdayNextAge == age
                           select new { item.CommutationValue };
            foreach (var a in Agevalue)
            {
                AgeActualvalue = Convert.ToDecimal(a.CommutationValue);
            }

            decimal AgeFactor = AgeActualvalue * 12 * (pension * 40) / 100;            
            ViewBag.Name = UM.Name + " , " + UM.Designation; 
            ViewBag.DOR = UM.DOR;
            ViewBag.DOB = UM.DOB;
            ViewBag.DOJ = UM.DOJ;
            ViewBag.Qualifyingservice = UM.QualifingService;
            ViewBag.halfyearly = UM.Halfyearly;
            ViewBag.LastBasicPay = UM.LastPay;
            ViewBag.Pension = pension;
            ViewBag.FamilyPension = UM.FamilyPension;
            ViewBag.DCRG = UM.DCRG;

            ViewBag.DailyWages = "N/A";
            ViewBag.WorkCharges = "N/A";
            ViewBag.Regular = "N/A";

            if (Convert.ToInt32(UM.IsCummuativePension) == 1)
            {
                ViewBag.CommutaionBP = pension;
                ViewBag.CommutedPension = pension * 40 / 100;
                ViewBag.ResiduaryPension = pension - (pension * 40 / 100);
                ViewBag.NextAge = age;
                ViewBag.AgeFactor = Math.Ceiling(AgeFactor);
            }
            else
            {
                ViewBag.CommutaionBP = "N/A";
                ViewBag.CommutedPension = "N/A";
                ViewBag.ResiduaryPension = "N/A";
                ViewBag.NextAge = "N/A";
                ViewBag.AgeFactor = "N/A";
            }
            TempData["UM"] = UM;
            return View();
        }      

        [HttpPost]
        public ActionResult PFPD()
        {
            UserModel UM = TempData["UM"] as UserModel;
            string basicpension = CalculatePension(UM.DOJ.ToString(), UM.DOR.ToString(), Convert.ToDecimal(UM.LastPay), Convert.ToInt32(UM.ClassType));
            string [] basic=basicpension.Split('_');
            decimal pension = Convert.ToDecimal(basic[0].ToString());
            decimal WithAda=Convert.ToDecimal(UM.LastPay)*107/100;
            decimal Totalvaluewithada = Convert.ToDecimal(UM.LastPay) + WithAda;
            DateTime _DOR = Convert.ToDateTime(DateTime.ParseExact(UM.DOR, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));

            if (UM.DOE != null)
            {
                ViewBag.DOR = UM.DOE;
            }
            else
            {
                ViewBag.DOR = UM.DOR;
            }
            ViewBag.Name = UM.Name + " , " + UM.Designation; 
            ViewBag.DOB = UM.DOB;
            ViewBag.DOJ = UM.DOJ;
            ViewBag.GrossService = UM.QualifingService;
            ViewBag.LessNonQualifyingservice = UM.LessQualifyingService == "" ? "NA" : UM.LessQualifyingService;
            ViewBag.NetQualifyingService = UM.NetQualifyingService;
            ViewBag.lastPay = UM.LastPay;
            ViewBag.WifeName = UM.WifeName == "" ? "NA" : UM.WifeName;
            ViewBag.Relation = UM.Relation==1?"Wife":"Husband";
            if (UM.POC == "2")
            {
                DateTime _Voluntarydate = Convert.ToDateTime(DateTime.ParseExact(UM.Voluntarydate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
                DateTime firstDayOfTheMonth = new DateTime(_Voluntarydate.Year, _Voluntarydate.Month, 1);
                ViewBag.FromDate = Convert.ToDateTime(firstDayOfTheMonth).AddMonths(1).ToString("dd/MM/yyyy");
                ViewBag.Todate = UM.IsWifeAlive == false ? "Till Date" : Convert.ToDateTime(firstDayOfTheMonth).AddYears(7).AddMonths(1).AddDays(-1).ToString("dd/MM/yyyy");
                ViewBag.FromDatee = UM.IsWifeAlive == false ? "NA" : Convert.ToDateTime(firstDayOfTheMonth).AddYears(7).AddMonths(1).ToString("dd/MM/yyyy");                 
            }
            else if (UM.RetirementType != "1")
            {
                DateTime _RetirementTypedate = Convert.ToDateTime(DateTime.ParseExact(UM.RetirementTypedate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
                DateTime firstDayOfTheMonth = new DateTime(_RetirementTypedate.Year, _RetirementTypedate.Month, 1);
                ViewBag.FromDate = Convert.ToDateTime(firstDayOfTheMonth).AddMonths(1).ToString("dd/MM/yyyy");
                ViewBag.Todate = UM.IsWifeAlive == false ? "Till Date" : Convert.ToDateTime(firstDayOfTheMonth).AddYears(7).AddMonths(1).AddDays(-1).ToString("dd/MM/yyyy");
                ViewBag.FromDatee = UM.IsWifeAlive == false ? "NA" : Convert.ToDateTime(firstDayOfTheMonth).AddYears(7).AddMonths(1).ToString("dd/MM/yyyy");                                                               
            }
            else if (UM.DOE!=null && UM.DOE != "01/01/1900")
            {
                DateTime _DOE = Convert.ToDateTime(DateTime.ParseExact(UM.DOE, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
                DateTime firstDayOfTheMonth = new DateTime(_DOE.Year, _DOE.Month, 1);
                ViewBag.FromDate = Convert.ToDateTime(firstDayOfTheMonth).AddMonths(1).ToString("dd/MM/yyyy");
                ViewBag.Todate = UM.IsWifeAlive == false ? "Till Date" : Convert.ToDateTime(firstDayOfTheMonth).AddYears(7).AddMonths(1).AddDays(-1).ToString("dd/MM/yyyy");
                ViewBag.FromDatee = UM.IsWifeAlive == false ? "NA" : Convert.ToDateTime(firstDayOfTheMonth).AddYears(7).AddMonths(1).ToString("dd/MM/yyyy");
            }
            else
            {               
                DateTime firstDayOfTheMonth = new DateTime(_DOR.Year, _DOR.Month, 1);
                ViewBag.FromDate = Convert.ToDateTime(firstDayOfTheMonth).AddMonths(1).ToString("dd/MM/yyyy");
                ViewBag.Todate = UM.IsWifeAlive == false ? "Till Date" : Convert.ToDateTime(firstDayOfTheMonth).AddYears(7).AddMonths(1).AddDays(-1).ToString("dd/MM/yyyy");
                ViewBag.FromDatee = UM.IsWifeAlive == false ? "NA" : Convert.ToDateTime(firstDayOfTheMonth).AddYears(7).AddMonths(1).ToString("dd/MM/yyyy");
            }
            
            ViewBag.BasicPension = pension;
            
            ViewBag.Todatee = UM.IsWifeAlive==false?"NA": "Onward";
            ViewBag.Familypension = UM.IsWifeAlive==false?0: (Convert.ToInt32(UM.LastPay)*30)/100;
            ViewBag.DCRG = UM.DCRG;
            ViewBag.LPC = "NA";
            ViewBag.NOCCP = "NA";
            ViewBag.NetPayable = UM.DCRG;
            TempData["UM"] = UM;
            return View();
        }

        public String CalculateNetQualifyingService(string DOR, string QAFService, string LESSService, string HalfYearly, decimal lastPay, decimal DA,int ClassType)
        {
            int year = 0, year2 = 0, Month = 0, day = 0, qualifyingservice = 0;

            decimal Basicamount = 0, RevisedPension = 0; 
            string _Halfyearly = HalfYearly;
            string _TotalYear = string.Empty, DCRG = string.Empty;            
            string[] half = HalfYearly.Split('/');            
            if (!string.IsNullOrEmpty(QAFService) && !string.IsNullOrEmpty(LESSService))
            {
                string[] _QAFService = QAFService.Split('-');
                string[] _LESSService = LESSService.Split('-');

                if (Convert.ToInt32(_QAFService[0]) > Convert.ToInt32(_LESSService[0]))
                    if ((Convert.ToInt32(_QAFService[1]) >= Convert.ToInt32(_LESSService[1])) && (Convert.ToInt32(_QAFService[2]) > Convert.ToInt32(_LESSService[2])))
                    {
                        year = Convert.ToInt32(_QAFService[0]) - Convert.ToInt32(_LESSService[0]);
                        Month = Convert.ToInt32(_QAFService[1]) - Convert.ToInt32(_LESSService[1]);
                        day = Convert.ToInt32(_QAFService[2]) - Convert.ToInt32(_LESSService[2]);
                    }
                    else  if ((Convert.ToInt32(_QAFService[1]) >= Convert.ToInt32(_LESSService[1])) && (Convert.ToInt32(_QAFService[2]) < Convert.ToInt32(_LESSService[2])))
                    {                        
                        if ((Convert.ToInt32(_QAFService[1]) == Convert.ToInt32(_LESSService[1])))
                        {
                            year = (Convert.ToInt32(_QAFService[0]) - 1) - Convert.ToInt32(_LESSService[0]);
                            Month = Convert.ToInt32(_QAFService[1]) + 11 - Convert.ToInt32(_LESSService[1]);
                        }
                        else
                        {
                            year = Convert.ToInt32(_QAFService[0]) - Convert.ToInt32(_LESSService[0]);
                            Month = (Convert.ToInt32(_QAFService[1])-1) - Convert.ToInt32(_LESSService[1]);                            
                        }
                        day = Convert.ToInt32(_QAFService[2]) + 30 - Convert.ToInt32(_LESSService[2]);
                    }
                    else if ((Convert.ToInt32(_QAFService[1]) < Convert.ToInt32(_LESSService[1])) && (Convert.ToInt32(_QAFService[2]) >= Convert.ToInt32(_LESSService[2])))
                    {
                        day = Convert.ToInt32(_QAFService[2]) - Convert.ToInt32(_LESSService[2]);
                        year = (Convert.ToInt32(_QAFService[0]) - 1) - Convert.ToInt32(_LESSService[0]);
                        Month = (Convert.ToInt32(_QAFService[1]) + 12) - Convert.ToInt32(_LESSService[1]);
                    }
                    else if ((Convert.ToInt32(_QAFService[1]) > Convert.ToInt32(_LESSService[1])) && (Convert.ToInt32(_QAFService[2]) < Convert.ToInt32(_LESSService[2])))
                    {
                        year = Convert.ToInt32(_QAFService[0]) - Convert.ToInt32(_LESSService[0]);
                        Month = (Convert.ToInt32(_QAFService[1]) - 1) - Convert.ToInt32(_LESSService[1]);
                        day = (Convert.ToInt32(_QAFService[2]) + 30) - Convert.ToInt32(_LESSService[2]);
                    }
                    else if ((Convert.ToInt32(_QAFService[1]) < Convert.ToInt32(_LESSService[1])) && (Convert.ToInt32(_QAFService[2]) <= Convert.ToInt32(_LESSService[2])))
                    {
                        if (Convert.ToInt32(_QAFService[2]) == Convert.ToInt32(_LESSService[2]))
                        {
                            day = Convert.ToInt32(_QAFService[2]) - Convert.ToInt32(_LESSService[2]);
                        }
                        else
                        {
                            Month = (Convert.ToInt32(_QAFService[1]) - 1);
                            day = (Convert.ToInt32(_QAFService[2]) + 30) - Convert.ToInt32(_LESSService[2]);
                        }
                        year = (Convert.ToInt32(_QAFService[0]) - 1) - Convert.ToInt32(_LESSService[0]);
                        Month = Month + 12 - Convert.ToInt32(_LESSService[1]);
                    }                    

            }
            else if (!string.IsNullOrEmpty(QAFService))
            {
                string[] _QAFService = QAFService.Split('-');
                year = Convert.ToInt32(_QAFService[0]);
                Month = Convert.ToInt32(_QAFService[1]);
                day = Convert.ToInt32(_QAFService[2]);
            }


            DateTime _DOR = Convert.ToDateTime(DateTime.ParseExact(DOR, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            string Checkdate1 = "04-17-2009";
            string Checkdate2 = "08-25-2014";
            DateTime date1 = Convert.ToDateTime(Checkdate1);
            DateTime date2 = Convert.ToDateTime(Checkdate2);

            if (_DOR < date1)
            {
                if (year >= 33)
                {
                    qualifyingservice = 33*2;
                    year2 = year*2;
                    
                }
                else if(Month>=3 && Month<=8)
                {
                    year2 = year*2 + 1;
                    qualifyingservice = year2;
                }
                else if (Month >= 9 && Month <= 12)
                {
                    if (year < 32)
                    {
                        year2 = year*2 + 2;
                        qualifyingservice = year2;
                    }
                    else
                    {
                        year2 = year*2 + 1;
                        qualifyingservice = year2;
                    }
                }
                else
                {
                    year2 = year * 2;
                    qualifyingservice = year2;
                }
                Basicamount = (lastPay * qualifyingservice) / 132;
            }
            else if (_DOR > date1 && _DOR <= date2)
            {
                if (year >= 28)
                {
                    
                    qualifyingservice = 28*2;
                    if (Month >= 3 && Month <= 8)
                    {
                        year2 = year * 2 + 1;
                    }
                    else if (Month >= 9 && Month <= 12)
                    {
                        year2 = year * 2 + 2;
                    }
                    else
                    {
                        year2 = year * 2;
                    }
                }
                else if (Month >= 3 && Month <= 8)
                {
                    year2 = year * 2 + 1;
                    qualifyingservice = year2;
                }
                else if (Month >= 9 && Month <= 12)
                {
                    if (year * 2 + 2 <= 56)
                    {
                        year2 = year * 2 + 2;
                        qualifyingservice = year2;
                    }
                                        
                }
                else
                {
                    year2 = year * 2;
                    qualifyingservice = year2;
                }
                Basicamount = (lastPay * qualifyingservice) / 112;
            }
            else if (_DOR > date2)
            {
                if (year >= 20)
                {
                    qualifyingservice = 20*2;
                   
                    if (Month >= 3 && Month <= 8)
                    {
                        year2 = year * 2 + 1;                       
                    }
                    else if (Month >= 9 && Month <= 12)
                    {
                        year2 = year * 2 + 2;
                    }
                    else
                    {
                        year2 = year * 2;                        
                    }

                }
                else if (Month >= 3 && Month <= 8)
                {
                    year2 = year * 2 + 1;   
                    qualifyingservice = year2;
                }
                else if (Month >= 9 && Month <= 12)
                {
                    if (year < 19)
                    {
                        year2 = year * 2 + 2;
                        qualifyingservice = year2;
                    }
                    else
                    {
                        year2 = year * 2 + 2;
                        qualifyingservice = year2;
                    }
                }
                else
                {
                    year2 = year * 2;
                    qualifyingservice = year2;
                }
                Basicamount = (lastPay * qualifyingservice) / 80;
            }

            if (ClassType < 3)
            {
                if (year2 > 66)
                {
                    _Halfyearly = qualifyingservice + "/" + 66;
                    DCRG = Convert.ToString(((lastPay + ((lastPay * DA) / 100)) * 66) / 4);
                }
                else
                {
                    _Halfyearly = qualifyingservice + "/" + year2;
                    DCRG = Convert.ToString(((lastPay + ((lastPay * DA) / 100)) * (year2)) / 4);

                }
            }
            else
            {
                if (year2 > 70)
                {
                    _Halfyearly = qualifyingservice + "/" + 70;
                    DCRG = Convert.ToString(((lastPay + ((lastPay * DA) / 100)) * 70) / 4);
                }
                else
                {
                    _Halfyearly = qualifyingservice + "/" + year2;
                    DCRG = Convert.ToString(((lastPay + ((lastPay * DA) / 100)) * (year2)) / 4);
                }
            }
            _TotalYear = year + "-" + Month + "-" + day;            
            string Startdate1 = "04-01-2004";
            string EndDate2 = "12-31-2005";
            DateTime Che1 = Convert.ToDateTime(Startdate1);
            DateTime Che2 = Convert.ToDateTime(EndDate2);
            if (_DOR >= Che1 && _DOR <= Che2)
            {
                RevisedPension = Convert.ToDecimal(Math.Ceiling(Basicamount)) * Convert.ToDecimal(1.506);
            }
            else if (_DOR < Che1)
            {
                RevisedPension = Convert.ToDecimal(Math.Ceiling(Basicamount)) * Convert.ToDecimal(2.26);
            }
            else
            {
                RevisedPension = 0;
            }



            return _TotalYear + "_" + _Halfyearly + "_" + Math.Ceiling(Basicamount) + "_" + Math.Round(Convert.ToDecimal(DCRG), MidpointRounding.AwayFromZero) + "_" + Math.Ceiling(RevisedPension);
        }

        [HttpPost]
        public ActionResult CommutaionPension()
        {
            UserModel UM = TempData["UM"] as UserModel;
            DateTime _DOB = CommanFunction.ConvertStringToDate(UM.DOB);//, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));

            ViewBag.DOR = UM.DOR;
            ViewBag.DOB = UM.DOB;
            ViewBag.PPONo = UM.PPONumber;
            ViewBag.Name=UM.Name +" , "+ UM.Designation; 
            ViewBag.PERCommutaion = "40%";
            ViewBag.AGE = Convert.ToString(DateTime.Today.Year - _DOB.Year);
            ViewBag.ResiduaryPension = UM.Residuary == null ? "NA" : UM.Residuary;
            ViewBag.CommutasionPensionMonthly = UM.CommutaionPension == null ? "NA" : UM.CommutaionPension;
            ViewBag.cummationpansion = UM.CummatativePension == null ? "NA" : UM.CummatativePension;
            ViewBag.cummationpansion2 = UM.CummatativePension == null ? "NA" : UM.CummatativePension + " Rs. " + CommanFunction.NumbersToWords(Convert.ToInt32(UM.CummatativePension));
            ViewBag.PPONO = UM.PPONumber;
            ViewBag.BasicPension = UM.BasicPension;
            return View();
        }

        public ActionResult Thanks()
        {
            return View();
        }

        public int Delete(Int32 UserID)
        {
            int i = 0;
            try
            {
                tbluserdetail UD = (from itemdelete in PE.tbluserdetails
                                    where itemdelete.UserId == UserID
                                    select itemdelete).FirstOrDefault();
                PE.DeleteObject(UD);
                PE.SaveChanges();
                i = 1;
            }
            catch
            {
                i = 0;
            }
            return i;
        }

        public int CheckPPONumber(String PPONumber)
        {
            int checkstatus = 0;
            if (PE.tbluserdetails.Count(m=>m.PPOID==PPONumber)> 0)            
                checkstatus = 1;
            
            return checkstatus;
        }

        public int CheckPPONumberInPensionRole(String PPONumber)
        {
            int checkstatus = 0;
            if (PE.tblPensionRoles.Count(m => m.PPONumber == PPONumber) > 0)            
                checkstatus = 1;            

            return checkstatus;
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

        public ActionResult PensionRole()
        {
            FillBank();
            GetPreviosPPO();
            return View();
        }

        [HttpPost]
        public ActionResult ExportToExcel1(string Date, string Bankname, int InsertType, string ppono)
        {
            // Replace this with your actual data retrieval logic
            var data = GetYourData(Date,Bankname,InsertType,ppono);

            // Create a new Excel package
            using (var package = new ExcelPackage())
            {
                // Add a new worksheet
                var worksheet = package.Workbook.Worksheets.Add("Sheet1");

                // Add headers
                worksheet.Cells[1, 1].Value = "Name";
                worksheet.Cells[1, 2].Value = "Email";
                worksheet.Cells[1, 1].Value = "Name";
                worksheet.Cells[1, 2].Value = "Email";
                worksheet.Cells[1, 1].Value = "Name";
                worksheet.Cells[1, 2].Value = "Email";
                worksheet.Cells[1, 1].Value = "Name";
                worksheet.Cells[1, 2].Value = "Email";
                worksheet.Cells[1, 1].Value = "Name";
                worksheet.Cells[1, 2].Value = "Email";
                worksheet.Cells[1, 1].Value = "Name";
                worksheet.Cells[1, 2].Value = "Email";
                worksheet.Cells[1, 1].Value = "Name";
                worksheet.Cells[1, 2].Value = "Email";

                // Add data
                int row = 2;
                foreach (var item in data)
                {
                    worksheet.Cells[row, 1].Value = item.Name;
                    worksheet.Cells[row, 2].Value = item.AccountNO;
                    worksheet.Cells[row, 1].Value = item.ADAAmount;
                    worksheet.Cells[row, 2].Value = item.ADAArrear;
                    worksheet.Cells[row, 1].Value = item.BankName;
                    worksheet.Cells[row, 2].Value = item.BasicPension;
                    worksheet.Cells[row, 1].Value = item.LastOtherArrear;
                    worksheet.Cells[row, 2].Value = item.LastTotal;
                    worksheet.Cells[row, 1].Value = item.LTCAmount;
                    worksheet.Cells[row, 2].Value = item.Netpension;
                    row++;
                }

                // Set the content type and file name
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", "attachment; filename=exported_data.xlsx");

                // Write the Excel package to the response stream
                Response.BinaryWrite(package.GetAsByteArray());
                Response.End();
            }

            return null;
        }

        private List<PensionRollModel> GetYourData(string Date, string Bankname, int InsertType, string ppono)
        {
            List<PensionRollModel> _PensionRollModel = new List<PensionRollModel>();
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
                //month = _Date.Month;
                year2 = _Date.Year;
                Remarks = _Date.AddMonths(-0).ToString("MMM") + " - " + year2 + bank;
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
                ViewBag.month = month;
                ViewBag.year2 = year2;
                ViewBag.InsertType = InsertType;
                if (checkRecordExist(month, year2, InsertType) == 0)
                {
                    // Call Last Month Previous PPO
                    GetLastMonthPPOList(month - 1, year2);
                    GetPPOLastMonthDiffBPADAFP(month - 1, year2);
                    ViewBag.Month = month - 1;
                    //ViewBag.year = month - 1;
                    ViewBag.year = year2;
                    var _PensionRoll = from _pension in PE.tbluserdetails
                                       //from rt in PE.tblLtcs.Where(l => l.LTCDate.Value.Month == month && l.LTCDate.Value.Year == year2 && l.PPONumber == _pension.PPOID).DefaultIfEmpty()
                                       from OT in PE.tblOtherArrears.Where(x => x.ArrearDate.Value.Month == month && x.ArrearDate.Value.Year == year2 && x.PPONumber == _pension.PPOID && x.Status == 1).DefaultIfEmpty()
                                       //from LP in PE.tblPensionRoleLastMonths.Where(x => x.PPONumber == _pension.PPOID).DefaultIfEmpty()
                                       //from PRM in PE.tblPensionRoles.Where(x => x.CreatedDate.Value.Month != LastMonth && x.CreatedDate.Value.Year != Lastyear && x.PPONumber == _pension.PPOID).DefaultIfEmpty()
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
                                           _pension.DOBWife,
                                           _pension.Reminder
                                       };

                   // List<PensionRollModel> _PensionRollModel = new List<PensionRollModel>();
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
                        if (Item.RetireButNotPPoIssue != null)
                        {
                            if (_Date.Year == Item.RetireButNotPPoIssue.Value.Year)
                                Diffmonth = _Date.Month - Item.RetireButNotPPoIssue.Value.Month;
                            else if (_Date.Year > Item.RetireButNotPPoIssue.Value.Year)
                                Diffmonth = _Date.Month + (_Date.Year - Item.RetireButNotPPoIssue.Value.Year) * 12 - Item.RetireButNotPPoIssue.Value.Month;
                        }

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
                                    //if (Item.DOIPPO.Value.Month == _Date.AddMonths(-1).Month && Item.DOIPPO.Value.Year == _Date.AddMonths(-1).Year)
                                    //    PRM.CurrentPPO = "1";                                    
                                    //else
                                    //    PRM.CurrentPPO = "0";

                                    // PRM.CurrentPPO = CommanFunction.GetCurrentPPOValue(Item.DOIPPO.Value, _Date);  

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
                                    PRM.panNo = Item.POC == 3 ? Item.WifePanNumber : Item.PanNo;
                                    PRM.POC = Item.POC.Value;
                                    PRM.DOB = CommanFunction.CheckNullDate(Item.DOB.Value);
                                    if (Item.POC == 3)
                                    {
                                        PRM.WifePanNo = Item.WifePanNumber;
                                        PRM.WifeDOB = CommanFunction.CheckNullDate(Item.DOBWife);
                                    }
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
                                                PRMNEW.panNo = Item.POC == 3 ? Item.WifePanNumber : Item.PanNo;
                                                PRMNEW.PensionStatus = 0;
                                                PRMNEW.BasicPensionEndDate = Item.POC == 3 ? Convert.ToString(Item.BasicPensionEndDate) : "";
                                                PRMNEW.Srno = srno + " - " + ChangeRoman.ToRoman(j + 1);
                                                PRMNEW.POC = Item.POC.Value;
                                                PRMNEW.DOB = CommanFunction.CheckNullDate(Item.DOB.Value);
                                                if (Item.POC == 3)
                                                {
                                                    PRMNEW.WifePanNo = Item.WifePanNumber;
                                                    PRMNEW.WifeDOB = CommanFunction.CheckNullDate(Item.DOBWife);
                                                }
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
                                    // PRM.ADAArrear = Math.Round(AdaArrear, MidpointRounding.AwayFromZero).ToString();
                                    PRM.ADAArrear = "0.00";
                                    string adarreaer = Math.Round(AdaArrear, MidpointRounding.AwayFromZero).ToString();

                                    if (adarreaer != "0")
                                    {
                                        string abc = "0";
                                    }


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

                                    ViewBag.DOr = "a";
                                    decimal MedicalAllowence8 = 0;
                                    if (Item.ISMedicalAllowence == 1)
                                    {
                                        if (Item.MedicalAllowence < 1000 && Item.MedicalAllowence > 0)
                                            MedicalAllowence8 = Item.MedicalAllowence.Value;
                                        else
                                            MedicalAllowence8 = 1000;
                                    }
                                    //  = Item.MedicalAllowence<1000 ? Item.MedicalAllowence.Value: 1000;                                                                         
                                    ViewBag.DOr = "B";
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
                                    PRM.panNo = Item.POC == 3 ? Item.WifePanNumber : PanNo;
                                    PRM.PensionStatus = _pensionStatus;
                                    PRM.Srno = srno.ToString();
                                    PRM.panNo = Item.PanNo;
                                    PRM.POC = Item.POC.Value;
                                    PRM.DOB = CommanFunction.CheckNullDate(Item.DOB.Value);
                                    if (Item.POC == 3)
                                    {
                                        PRM.WifePanNo = Item.WifePanNumber;
                                        PRM.WifeDOB = CommanFunction.CheckNullDate(Item.DOBWife);
                                    }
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
                                                //PRMNEW2.ADAAmount = Convert.ToString(Math.Round((calculatedAmount) / 100, MidpointRounding.AwayFromZero));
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
                                                //PRMNEW2.Netpension = Convert.ToString(Math.Round((calculatedAmount + (calculatedAmount * ADANEW2) / 100), MidpointRounding.AwayFromZero) + Convert.ToDecimal(PRMNEW2.MedicalAllowence) + Convert.ToDecimal(PRMNEW2.DCRG) + Convert.ToDecimal(PRMNEW2.TotalCommutation) + Convert.ToDecimal(PRMNEW2.LTCAmount) + Convert.ToDecimal(PRMNEW2.OtherArrear) + Convert.ToDecimal(PRMNEW2.DCRGArrear) + Convert.ToDecimal(PRMNEW2.ADAArrear));
                                                PRMNEW2.Netpension = Convert.ToString(Math.Round((calculatedAmount + (calculatedAmount * ADANEW2) / 100), MidpointRounding.AwayFromZero) + Convert.ToDecimal(PRMNEW2.MedicalAllowence) + Convert.ToDecimal(PRMNEW2.DCRG) + Convert.ToDecimal(PRMNEW2.TotalCommutation) + Convert.ToDecimal(PRMNEW2.LTCAmount) + Convert.ToDecimal(PRMNEW2.OtherArrear) + Convert.ToDecimal(PRMNEW2.DCRGArrear) + Convert.ToDecimal(adarreaer));

                                                PRMNEW2.PPONumber = Item.PPOID.ToString();

                                                PRMNEW2.Taxamount = Math.Round(MonthlyTax, MidpointRounding.AwayFromZero).ToString();///adarreaer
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
                                                PRM.panNo = Item.POC == 3 ? Item.WifePanNumber : Item.PanNo;
                                                PRM.POC = Item.POC.Value;
                                                PRM.DOB = CommanFunction.CheckNullDate(Item.DOB.Value);
                                                if (Item.POC == 3)
                                                {
                                                    PRM.WifePanNo = Item.WifePanNumber;
                                                    PRM.WifeDOB = CommanFunction.CheckNullDate(Item.DOBWife);
                                                }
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

                                    decimal MedicalAllowence3 = 0;
                                    if (Item.ISMedicalAllowence == 1)
                                    {
                                        if (Item.MedicalAllowence < 1000 && Item.MedicalAllowence > 0)
                                            MedicalAllowence3 = Item.MedicalAllowence.Value;
                                        else
                                            MedicalAllowence3 = 1000;
                                    }
                                    if (Item.Share > 0)
                                    {
                                        Decimal TotalAmount = (Convert.ToDecimal(MedicalAllowence3) * Convert.ToDecimal(Item.Share)) / 100;
                                        PRM.MedicalAllowence = Convert.ToString(Math.Round(TotalAmount, MidpointRounding.AwayFromZero));
                                    }
                                    else
                                        PRM.MedicalAllowence = Convert.ToString(Math.Round(Convert.ToDecimal(MedicalAllowence3), MidpointRounding.AwayFromZero));

                                    PRM.Name = PensionerName;
                                    //PRM.Netpension = Convert.ToString(Math.Round(Convert.ToDecimal(((calculatedAmount + (calculatedAmount * Item.LastDa) / 100) + Convert.ToDecimal(PRM.MedicalAllowence) + Convert.ToDecimal(PRM.DCRG) + Convert.ToDecimal(PRM.TotalCommutation) + Convert.ToDecimal(PRM.LTCAmount) + Convert.ToDecimal(PRM.OtherArrear) + Convert.ToDecimal(PRM.DCRGArrear) + Convert.ToDecimal(PRM.ADAArrear))), MidpointRounding.AwayFromZero));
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
                                    PRM.PensionStatus = _pensionStatus;
                                    PRM.BasicPensionEndDate = Item.POC == 3 ? Convert.ToString(Item.BasicPensionEndDate) : "";
                                    PRM.Srno = srno.ToString();

                                    PRM.panNo = Item.POC == 3 ? Item.WifePanNumber : Item.PanNo;
                                    PRM.POC = Item.POC.Value;
                                    PRM.DOB = CommanFunction.CheckNullDate(Item.DOB.Value);
                                    if (Item.POC == 3)
                                    {
                                        PRM.WifePanNo = Item.WifePanNumber;
                                        PRM.WifeDOB = CommanFunction.CheckNullDate(Item.DOBWife);
                                    }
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

                                                PRMNEW.Name = PensionerName;
                                                // PRMNEW.Netpension = Convert.ToString(Math.Round(Convert.ToDecimal((calculatedAmount + (calculatedAmount * ADANEW) / 100) + Convert.ToDecimal(PRMNEW.MedicalAllowence) + Convert.ToDecimal(PRMNEW.DCRG) + Convert.ToDecimal(PRMNEW.TotalCommutation) + Convert.ToDecimal(PRMNEW.LTCAmount) + Convert.ToDecimal(PRMNEW.OtherArrear) + Convert.ToDecimal(PRMNEW.DCRGArrear) + Convert.ToDecimal(PRM.ADAArrear)), MidpointRounding.AwayFromZero));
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
                                                PRMNEW.PensionStatus = 0;
                                                PRMNEW.panNo = Item.POC == 3 ? Item.WifePanNumber : Item.PanNo;
                                                PRMNEW.BasicPensionEndDate = Item.POC == 3 ? Convert.ToString(Item.BasicPensionEndDate) : string.Empty;
                                                PRMNEW.Srno = srno + " - " + ChangeRoman.ToRoman(j + 1);


                                                if (Item.POC == 3)
                                                {
                                                    PRMNEW.WifePanNo = Item.WifePanNumber;
                                                    PRMNEW.WifeDOB = CommanFunction.CheckNullDate(Item.DOBWife);
                                                }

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
                                    string adarrear = Math.Round(AdaArrear, MidpointRounding.AwayFromZero).ToString();
                                    PRM.ADAArrear = "0.00";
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
                                    //  PRM.Netpension = Convert.ToString(Math.Round((calculatedAmount + (calculatedAmount * currentda) / 100), MidpointRounding.AwayFromZero) + Convert.ToDecimal(PRM.MedicalAllowence) + Convert.ToDecimal(PRM.DCRG) + Convert.ToDecimal(PRM.TotalCommutation) + Convert.ToDecimal(PRM.LTCAmount) + Convert.ToDecimal(PRM.OtherArrear) + Convert.ToDecimal(PRM.DCRGArrear) + Convert.ToDecimal(PRM.ADAArrear));
                                    PRM.Netpension = Convert.ToString(Math.Round((calculatedAmount + (calculatedAmount * currentda) / 100), MidpointRounding.AwayFromZero) + Convert.ToDecimal(PRM.MedicalAllowence) + Convert.ToDecimal(PRM.DCRG) + Convert.ToDecimal(PRM.TotalCommutation) + Convert.ToDecimal(PRM.LTCAmount) + Convert.ToDecimal(PRM.OtherArrear) + Convert.ToDecimal(PRM.DCRGArrear) + Convert.ToDecimal(adarrear));

                                    PRM.PPONumber = Item.PPOID.ToString();//adarrear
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
                                    PRM.PensionStatus = 1;
                                    PRM.Srno = srno.ToString();

                                    PRM.panNo = Item.POC == 3 ? Item.WifePanNumber : Item.PanNo;
                                    PRM.POC = Item.POC.Value;
                                    PRM.DOB = CommanFunction.CheckNullDate(Item.DOB.Value);
                                    if (Item.POC == 3)
                                    {
                                        PRM.WifePanNo = Item.WifePanNumber;
                                        PRM.WifeDOB = CommanFunction.CheckNullDate(Item.DOBWife);
                                    }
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

                                                PRMNEW2.PensionStatus = _pensionStatus;
                                                PRMNEW2.BasicPensionEndDate = Item.POC == 3 ? Convert.ToString(Item.BasicPensionEndDate) : "";
                                                PRMNEW2.Srno = srno + " - " + ChangeRoman.ToRoman(j + 1);
                                                PRMNEW2.panNo = Item.POC == 3 ? Item.WifePanNumber : Item.PanNo;
                                                PRMNEW2.POC = Item.POC.Value;
                                                PRMNEW2.DOB = CommanFunction.CheckNullDate(Item.DOB.Value);

                                                if (Item.POC == 3)
                                                {
                                                    PRMNEW2.WifePanNo = Item.WifePanNumber;
                                                    PRMNEW2.WifeDOB = CommanFunction.CheckNullDate(Item.DOBWife);
                                                }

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
                    //ViewData["PensionRoll"] = _PensionRollModel;
                    //TempData["PensionRoll"] = _PensionRollModel;
                    return _PensionRollModel;
                }
                else
                {
                    ViewBag.Message = "This Month Pension Roll has been already Generated";
                }
            }
            #endregion
            #region Previous
            else if (InsertType == 1)
            {
                var _PensionRoll = from _pension in PE.tbluserdetails
                                   //from rt in PE.tblLtcs.Where(x => x.LTCDate.Value.Month == month && x.LTCDate.Value.Year == year2 && x.PPONumber == _pension.PPOID).DefaultIfEmpty()
                                   //from OT in PE.tblOtherArrears.Where(x => x.ArrearDate.Value.Month + 1 == month && x.ArrearDate.Value.Year == year2 && x.PPONumber == _pension.PPOID).DefaultIfEmpty()
                                   from R in PE.tblRecoveries.Where(y => y.RecoveryStatus == 1 && (y.RecoveryAmount.Value - y.BalanceAmount) > 0 && y.RecoveryDate < _Date && y.PPONumber == _pension.PPOID).DefaultIfEmpty()
                                   from t in PE.tblNextmonthTaxes.Where(m => m.PPONUMBER == _pension.PPOID && m.TaxDate > _Date).DefaultIfEmpty()
                                   from Re in PE.tblRelativeDetails.Where(m => m.PPONUMBER == _pension.PPOID).DefaultIfEmpty()
                                   from P in PE.tblPensionStops.Where(s => s.PPOID == _pension.PPOID && s.Status == 0 && s.EndDate < _Date).DefaultIfEmpty()
                                   from A in PE.tblAdditionalIncomes.Where(s => s.PPONumber == _pension.PPOID && _Date <= s.TaxEndDate).DefaultIfEmpty()
                                   where (_pension.BasicPensionStatus.Value == 1 && _pension.IsPensionallow == 1 && _pension.DOIPPO < _Date
                                   && _pension.BankName == (Bankname == "0" ? _pension.BankName : Bankname)) || (P.Status == 0 && _pension.BasicPensionStatus.Value > 1)
                                   orderby _pension.PPOID
                                   select new
                                   {
                                       _pension.PPOID,
                                       Name = _pension.Name,
                                       _pension.WifeName,
                                       _pension.Designation,
                                       _pension.DDOConcern,
                                       _pension.NetPension,
                                       _pension.BasicPension,
                                       _pension.RevisedPension,
                                       _pension.FamilyPension,
                                       _pension.FamilyPensionRevised,
                                       _pension.LastDa,
                                       _pension.LastDADate,
                                       _pension.MedicalAllowence,
                                       _pension.ISMedicalAllowence,
                                       _pension.DCRG,
                                       _pension.DCRGStatus,
                                       //LTCStatus = rt.Status,
                                       //LTCDate = rt.CreatedDate,
                                       _pension.LastPay,
                                       _pension.Halfyearly,
                                       _pension.DOB,
                                       _pension.IsSavingAllow,
                                       _pension.SavingAmount,
                                       _pension.SavingTodate,
                                       _pension.DOR,
                                       _pension.CurrentDa,
                                       //OtherArrearstatus = OT.Status,
                                       //Otherarrear = OT.ArrearAmount,
                                       //OtherArrearDate = OT.ArrearDate,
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
                                       LifeCertificateStatus = P.Status,
                                       _pension.IsRevised,
                                       A.TaxRate,
                                       A.TaxEndDate,
                                       _pension.WifePanNumber,
                                       _pension.Reminder,
                                       _pension.DOBWife
                                   };

               // List<PensionRollModel> _PensionRollModel = new List<PensionRollModel>();
                PensionNewSystemEntities PR = new PensionNewSystemEntities();
                int srno = 1;
                foreach (var Item in _PensionRoll)
                {

                    if (Item.PPOID == "12146")
                    {

                    }

                    decimal calculatedAmount = 0;
                    int familypension = 0, PensionRound = 0, matchPPO = 0;
                    string PensionerName = string.Empty, _BankName = string.Empty, AccountNo = string.Empty, PanNo = string.Empty, IFSCCODe = string.Empty;
                    if (!string.IsNullOrEmpty(ppono))
                    {
                        if (ppono.Contains(Item.PPOID))
                            matchPPO = 1;
                    }
                    if (matchPPO == 1 || ppono == string.Empty)
                    {
                        if (string.IsNullOrEmpty(Item.RelativeName))
                        {
                            if (Item.POC == 3 && _Date > Item.BasicPensionEndDate)
                                calculatedAmount = Item.NetFamilyPension.Value;
                            else
                                calculatedAmount = Item.NetPension.Value;

                            familypension = Item.POC == 3 ? 1 : 0;

                            PensionerName = Item.POC == 3 ? Item.WifeName : Item.Name;

                            _BankName = Item.BankName;
                            AccountNo = Convert.ToString(Item.AccountNo) == string.Empty ? string.Empty : "`" + Item.AccountNo;
                            PanNo = Item.POC == 3 ? Item.WifePanNumber : Item.PanNo;
                            IFSCCODe = Item.IFSCCODE;
                            PensionRound = Item.BasicPensionStatus.Value > 1 ? 0 : 1;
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

                            PensionRound = Item.BasicPensionStatus.Value > 1 ? 0 : 1;
                        }

                        if (Item.Status == 1)
                        {
                            PensionerName = Item.RelativeName;
                            _BankName = Item.RBankName;
                            AccountNo = Item.RAccountNo;
                            PanNo = Item.RPanno;
                            IFSCCODe = Item.RIFSCCODE;
                        }

                        // This Code create for Life Certificate Get Month
                        int LifeCertificateMonth = 0;
                        if (Item.BasicPensionStatus.Value == 2)
                        {
                            if (Item.LifeStartDate != null && Item.LifeEndDate != null && Item.LifeEndDate > Item.LifeStartDate)
                                LifeCertificateMonth = (Item.LifeEndDate.Value.Year - Item.LifeStartDate.Value.Year) * 12 + (Item.LifeEndDate.Value.Month - Item.LifeStartDate.Value.Month);

                            if (LifeCertificateMonth > 0)
                                PensionRound = PensionRound + LifeCertificateMonth;
                        }

                        int Extramonth = 0, Totalmonth = 0;
                        string _RetireDate = "04-01" + "-" + _Date.Year;
                        int CommtationNo = 0;
                        string _CommutationDate = "03-31" + "-" + _Date.AddYears(1).Year;
                        DateTime dateCommutation = Convert.ToDateTime(_CommutationDate);
                        decimal _comutationmonthly = 0, _tax = 0;
                        int Age = DateTime.Today.Year - Item.DOB.Value.Year;
                        string ComutationCountdate1 = string.Empty;
                        string ComutationCountdate2 = string.Empty;
                        DateTime d1 = DateTime.MinValue;
                        DateTime d2 = DateTime.MinValue;

                        int TestMonthValue = ((_Date.Year - Item.DOIPPO.Value.Year) * 12 + _Date.Month - Item.DOIPPO.Value.Month) - 1;
                        if (Item.BasicPensionStatus == 1)
                        {
                            if ((_Date.Month == 1 || _Date.Month == 2 || _Date.Month == 3) && (_Date.Year - Item.DOIPPO.Value.Year) == 0)
                            {
                                ComutationCountdate1 = "03-01" + "-" + _Date.AddYears(-1).Year;
                                ComutationCountdate2 = "02-28" + "-" + _Date.Year;
                                d1 = Convert.ToDateTime(ComutationCountdate1);
                                d2 = Convert.ToDateTime(ComutationCountdate2);
                                CommtationNo = (d2.Year - Item.DOIPPO.Value.Year) * 12 + d2.Month - GetNextNoOfMonthPension(Item.DOIPPO.Value); // For Get Next Remaining Month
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
                        }

                        if (_Date > Item.CommutationStartDate && Item.IsCumatationPension == 1)
                            _comutationmonthly = Math.Round(Convert.ToDecimal(Item.CommutationPensionMonthly), MidpointRounding.AwayFromZero);

                        if (Item.ISBankPPO == 1)
                            _comutationmonthly = Math.Round(Convert.ToDecimal(Item.CommutationPensionMonthly), MidpointRounding.AwayFromZero);

                        if (Item.BasicPensionStatus == 1 && Item.POC != 3) // if month is more then 2 then ppo pension status will be 1
                        {
                            // Jis month PPO issue hota hai us month tak previous count hoga. ye manoj sir ke kahne pe change kiya hai.
                            DateTime dateRetire = Convert.ToDateTime(_RetireDate);
                            DateTime retirebutnotppoissuedate = Item.RetireButNotPPoIssue.Value;

                            if (retirebutnotppoissuedate.Year == dateRetire.Year && retirebutnotppoissuedate.Month < dateRetire.Month && Item.BasicPensionStatus.Value == 1)
                                Extramonth = GetPreviousNoOfMonth(Item.DOIPPO.Value, Item.RetireButNotPPoIssue.Value);
                            else if (retirebutnotppoissuedate.Year == dateRetire.Year && retirebutnotppoissuedate.Month <= dateRetire.Month && Item.BasicPensionStatus.Value == 1)
                                Extramonth = GetPreviousNoOfMonth(Item.DOIPPO.Value, Item.RetireButNotPPoIssue.Value);
                            else if (retirebutnotppoissuedate.Year == dateRetire.Year && retirebutnotppoissuedate.Month > dateRetire.Month && Item.BasicPensionStatus.Value == 1)
                                Extramonth = GetPreviousNoOfMonth(Item.DOIPPO.Value, Item.RetireButNotPPoIssue.Value);
                            else if (retirebutnotppoissuedate.Year < dateRetire.Year && retirebutnotppoissuedate.Month <= dateRetire.Month && Item.BasicPensionStatus.Value == 1)
                                Extramonth = GetPreviousNoOfMonth(Item.DOIPPO.Value, Item.RetireButNotPPoIssue.Value);
                            else if (retirebutnotppoissuedate.Year < dateRetire.Year && retirebutnotppoissuedate.Month > dateRetire.Month && Item.BasicPensionStatus.Value == 1)
                                Extramonth = GetPreviousNoOfMonth(Item.DOIPPO.Value, Item.RetireButNotPPoIssue.Value);

                            if (Extramonth > 0)
                            {
                                Totalmonth = Extramonth + CommtationNo;
                                decimal TotalAmountNextMonth = Math.Round(Convert.ToDecimal(((calculatedAmount + (calculatedAmount * Item.LastDa) / 100) + Item.MedicalAllowence))) * CommtationNo;
                                if (Item.TaxEndDate != null)
                                    _tax = Item.TaxRate.Value;
                                else
                                    _tax = GetTaxValuePrevious(calculatedAmount, Convert.ToDecimal(Item.MedicalAllowence.Value), Age, Totalmonth, Item.RetireButNotPPoIssue.Value, Item.DOIPPO.Value, _comutationmonthly * CommtationNo, TotalAmountNextMonth, Item.PPOID, Item.IsRevised.Value, PensionerName);
                            }
                        }
                        String NetPen = string.Empty;
                        decimal YearlyPension = 0;
                        decimal Amount = 0;
                        if (Item.TaxDate != null)// if Taxtable contains some tax for current ppo then it will be executed.
                        {
                            if (_Date < Item.TaxDate.Value)
                                _tax = Item.Tax.Value;
                        }
                        NetPen = Convert.ToString((calculatedAmount + (calculatedAmount * Item.LastDa) / 100) + Item.MedicalAllowence); // this will calculate tax if more then 21000
                        if (Convert.ToDecimal(NetPen) >= 21000)
                        {
                            if (_tax == 0 && (Item.BasicPensionStatus == 0 || Item.BasicPensionStatus == 1) && Item.POC != 3) // jab pension stop karni hai tab basic pension status 1 hota hai.
                            {
                                int dividevalue = 0;
                                int noofmonth = 0;
                                if (_Date.AddMonths(-1).Month == 1 || _Date.AddMonths(-1).Month == 2)
                                    noofmonth = (12 + _Date.AddMonths(-1).Month) - (CommtationNo + 2);
                                else if (_Date.AddMonths(-1).Month > 3 && _Date.AddMonths(-1).Month <= 12)
                                    noofmonth = _Date.AddMonths(-1).Month - (CommtationNo + 2);
                                else
                                    noofmonth = 13;

                                int TotalNoofmonthcommutation = noofmonth;
                                // Da Portion
                                if ((DateTime.Today.Year - Item.DOIPPO.Value.Year <= 1) && TotalNoofmonthcommutation <= 12)
                                {
                                    NetPen = Convert.ToString((calculatedAmount + (calculatedAmount * Item.LastDa) / 100) + Item.MedicalAllowence - Item.CommutationPensionMonthly);
                                    YearlyPension = (Convert.ToDecimal(NetPen) * TotalNoofmonthcommutation);
                                    dividevalue = TotalNoofmonthcommutation;
                                }
                                else
                                {
                                    NetPen = Convert.ToString((calculatedAmount + (calculatedAmount * Item.LastDa) / 100) + Item.MedicalAllowence - Item.CommutationPensionMonthly);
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

                                    if (YearlyPension <= 350000)
                                        _tax = _tax - 2500;

                                    _tax = _tax + _tax * CCTax / 100;

                                    if (_tax > 0)
                                        _tax = _tax / 12;
                                    else
                                        _tax = 0;
                                }
                            }
                        }
                        int ADANEW2 = 0, PensionMonth = 0, ADAmonth = 0, Changeadaarrear = 0, TotalDays = 0, days = 0;
                        DateTime _dor2 = DateTime.MinValue;

                        // This is for if pension retire but not ppo issue date is greator then 1 and less then 30 .

                        if (Item.BasicPensionStatus.Value == 1)
                        {
                            days = DateTime.DaysInMonth(Item.RetireButNotPPoIssue.Value.Year, Item.RetireButNotPPoIssue.Value.Month);
                            TotalDays = days - Item.RetireButNotPPoIssue.Value.Day;
                            if (TotalDays > 0)
                            {
                                PensionMonth = (12 * (Item.DOIPPO.Value.Year - Item.RetireButNotPPoIssue.Value.Year) + Item.DOIPPO.Value.Month - Item.RetireButNotPPoIssue.Value.Month);
                                _dor2 = Convert.ToDateTime(Item.RetireButNotPPoIssue.Value);
                            }
                            else
                            {
                                PensionMonth = (12 * (Item.DOIPPO.Value.Year - Item.RetireButNotPPoIssue.Value.Year) + Item.DOIPPO.Value.Month - Item.RetireButNotPPoIssue.Value.Month) - 1;
                                DateTime firstDayOfTheMonth = new DateTime(Item.RetireButNotPPoIssue.Value.Year, Item.RetireButNotPPoIssue.Value.Month, 1);
                                _dor2 = Convert.ToDateTime(firstDayOfTheMonth).AddMonths(1);
                            }
                        }
                        else
                            _dor2 = Convert.ToDateTime(Item.RetireButNotPPoIssue.Value);


                        decimal CALCamount = Convert.ToDecimal(calculatedAmount.ToString());
                        Decimal TotalArrear = 0;
                        string str = string.Empty;
                        if (Item.IsRevised == 1)
                        {

                            if (Item.LastDa != currentdaRevised)
                            {
                                if (LifeCertificateMonth > 0)
                                    ADAmonth = (currentdadateRevised.Year - Item.LastDADate.Value.Year) * 12 + currentdadateRevised.Month - Item.LastDADate.Value.Month;
                                else
                                {
                                    str += "a";
                                    if (Item.RetireButNotPPoIssue.Value.Month <= 6)
                                        ADAmonth = Item.RetireButNotPPoIssue.Value.Month;
                                    else
                                        ADAmonth = Item.RetireButNotPPoIssue.Value.Month - 6;
                                }
                                if (currentdaRevised > Item.LastDa.Value)
                                    Changeadaarrear = currentdaRevised - Item.LastDa.Value;
                                else
                                    Changeadaarrear = currentdaRevised;

                                TotalArrear = Math.Round(Convert.ToDecimal((CALCamount * Changeadaarrear) / 100), MidpointRounding.AwayFromZero) * ADAmonth;

                                str += "Ada Month " + ADAmonth + "Calc Amount" + CALCamount + "Changead aarrear" + Changeadaarrear + "Total Arrear" + TotalArrear + "Life Certificate Month" + LifeCertificateMonth;
                            }
                        }
                        else
                        {
                            if (Item.LastDa != currentda)
                            {
                                if (LifeCertificateMonth > 0)
                                    ADAmonth = (currentdadate.Year - Item.LastDADate.Value.Year) * 12 + currentdadate.Month - Item.LastDADate.Value.Month;
                                else
                                {
                                    if (Item.RetireButNotPPoIssue.Value.Month <= 6)
                                        ADAmonth = Item.RetireButNotPPoIssue.Value.Month;
                                    else
                                        ADAmonth = Item.RetireButNotPPoIssue.Value.Month - 6;
                                }
                                TotalArrear = Math.Round(Convert.ToDecimal((CALCamount * Changeadaarrear) / 100), MidpointRounding.AwayFromZero) * ADAmonth;
                            }
                        }
                        ViewBag.DOr = str;
                        int counter = 0;
                        string CurPPovalue = string.Empty;
                        int PPOExist = 0;
                        if (month > 0)
                        {
                            //for (int m = 0; m < PensionRound; m++)
                            //{
                            if (PensionMonth == 0 && LifeCertificateMonth > 0)
                                PensionMonth = LifeCertificateMonth;
                            else if (PensionRound > 0 && PensionMonth == 0)
                                PensionMonth = PensionRound;


                            decimal _taxValue = _tax;
                            for (int j = 0; j < PensionMonth; j++)
                            {
                                if (LifeCertificateMonth > 0)
                                    _dor2 = Item.LifeStartDate.Value.AddMonths(j);

                                string dastartdate = "01/01/" + _dor2.Year;
                                string dasMiddate = "07/01/" + _dor2.Year;
                                DateTime _dastartdate = Convert.ToDateTime(dastartdate);
                                DateTime _dasMiddate = Convert.ToDateTime(dasMiddate);
                                DateTime ADADate = DateTime.MinValue;

                                if (Item.IsRevised == 1)
                                {


                                    var DA = CF.GetRevisedda(_dor2, Convert.ToInt32(Item.BasicPensionStatus));
                                    var DAOLD = CF.GetDA(_dor2, Convert.ToInt32(Item.BasicPensionStatus));

                                    int i = 0;
                                    if (DA.Count() > 0)
                                    {
                                        // if Date of retire after may 2018 then da will get from tbldarevised
                                        if (_dor2 >= RevisedDaDateDA)
                                        {
                                            foreach (var item in DA)
                                            {
                                                if (DA.Count() > 1)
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
                                        else
                                        {
                                            // date of retire is back of may 2018
                                            foreach (var item in DAOLD)
                                            {
                                                if (DA.Count() > 1)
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
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    var DA = from daitem in PE.tblDas
                                             where LifeCertificateMonth > 0 ? daitem.Active == 1 : daitem.DateOfRate.Value.Year == _dor2.Year
                                             select daitem;

                                    if (LifeCertificateMonth > 0)
                                        _dor2 = Item.LifeStartDate.Value.AddMonths(j);


                                    int i = 0;
                                    if (DA.Count() > 0)
                                    {
                                        foreach (var item in DA)
                                        {
                                            if (DA.Count() > 1)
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

                                if (Item.IsRevised != 1)
                                {
                                    if (ADANEW2 == 0)
                                        ADANEW2 = Item.LastDa.Value;
                                }
                                PensionRollModel PRMNEW2 = new PensionRollModel();
                                if (Item.IsRevised == 1)
                                {
                                    if (Item.POC != 3)
                                    {
                                        if (_dor2 >= RevisedDaDateDA)
                                            calculatedAmount = Item.RevisedPension.Value;
                                        else
                                            calculatedAmount = Item.BasicPension.Value;

                                        familypension = 0;
                                    }
                                    else
                                    {
                                        if (_dor2 >= RevisedDaDateDA && _dor2 < Item.BasicPensionEndDate)
                                        {
                                            calculatedAmount = Item.RevisedPension.Value;
                                            familypension = 1;
                                        }
                                        else if (_dor2 < Item.BasicPensionEndDate)
                                        {
                                            calculatedAmount = Item.BasicPension.Value;
                                            familypension = 1;
                                        }
                                        else if (_dor2 < RevisedDaDateDA && _dor2 > Item.BasicPensionEndDate)
                                        {
                                            calculatedAmount = Item.FamilyPension.Value;
                                            familypension = 1;
                                        }
                                        else
                                        {
                                            calculatedAmount = Item.FamilyPensionRevised.Value;
                                            familypension = 1;
                                        }
                                    }
                                }
                                if (TotalDays > 0)
                                {
                                    decimal calc = (calculatedAmount * TotalDays) / days;
                                    PRMNEW2.ADAAmount = Convert.ToString(Math.Round((calc * ADANEW2) / 100, MidpointRounding.AwayFromZero));
                                }
                                else
                                    PRMNEW2.ADAAmount = Convert.ToString(Math.Round((calculatedAmount * ADANEW2) / 100, MidpointRounding.AwayFromZero));
                                string adarrear = "0";
                                if (j == PensionMonth - 1)
                                {
                                    PRMNEW2.ADAArrear = "0";
                                    adarrear = TotalArrear.ToString();
                                }
                                else
                                    PRMNEW2.ADAArrear = "0";

                                PRMNEW2.Revised = Item.IsRevised == 1 ? "Revised" : "Not Revised";
                                if (TotalDays > 0)
                                {
                                    PRMNEW2.BasicPension = familypension == 0 ? Convert.ToString(Math.Round(Convert.ToDecimal((calculatedAmount * TotalDays) / days), MidpointRounding.AwayFromZero)) : "0";
                                    PRMNEW2.familyPension = familypension == 1 ? Convert.ToString(Math.Round(Convert.ToDecimal((calculatedAmount * TotalDays) / days), MidpointRounding.AwayFromZero)) : "0";
                                }
                                else
                                {
                                    PRMNEW2.BasicPension = familypension == 0 ? Convert.ToString(Math.Round(Convert.ToDecimal(calculatedAmount), MidpointRounding.AwayFromZero)) : "0";
                                    PRMNEW2.familyPension = familypension == 1 ? Convert.ToString(Math.Round(Convert.ToDecimal(calculatedAmount), MidpointRounding.AwayFromZero)) : "0";
                                }

                                if (PPOExist == 0)
                                {
                                    CurPPovalue = PPOExistInpensionRole(Item.PPOID);
                                    PRMNEW2.CurrentPPO = PPOExistInpensionRole(Item.PPOID);
                                    PPOExist = 1;
                                }
                                else if (CurPPovalue == "5")
                                    PRMNEW2.CurrentPPO = "5";

                                if (Item.Relation > 0)
                                    PRMNEW2.designation = CommanFunction.Relation(Item.Relation) + " of " + Item.Name;
                                else
                                    PRMNEW2.designation = Item.POC == 3 ? "wife/Husband Of :" + Item.Name : Item.Designation;

                                PRMNEW2.DCRGArrear = PRMNEW2.DCRG = PRMNEW2.TotalCommutation = PRMNEW2.LTCAmount = "0";
                                PRMNEW2.DCOconcern = Item.DDOConcern;
                                PRMNEW2.Reminder = Item.Reminder;
                                decimal MedicalAllowence = 0;
                                if (Item.ISMedicalAllowence == 1)
                                {
                                    if (Convert.ToInt32(Item.MedicalAllowence) > 0)
                                        MedicalAllowence = Convert.ToInt32(Item.MedicalAllowence);
                                    else if (_dor2 >= validamay)
                                        MedicalAllowence = 1000;
                                    else
                                        MedicalAllowence = 500;

                                }

                                if (Item.Share > 0)
                                {
                                    Decimal TotalAmount = (Convert.ToDecimal(MedicalAllowence) * Convert.ToDecimal(Item.Share)) / 100;
                                    PRMNEW2.MedicalAllowence = TotalDays > 0 ? Convert.ToString(Math.Round((TotalAmount * TotalDays / days), MidpointRounding.AwayFromZero)) : Convert.ToString(Math.Round(TotalAmount, MidpointRounding.AwayFromZero));
                                }
                                else
                                    PRMNEW2.MedicalAllowence = TotalDays > 0 ? Convert.ToString(Math.Round((Convert.ToDecimal(MedicalAllowence * TotalDays) / days), MidpointRounding.AwayFromZero)) : Convert.ToString(Math.Round(Convert.ToDecimal(MedicalAllowence), MidpointRounding.AwayFromZero));

                                PRMNEW2.Name = PensionerName;
                                //if (TotalDays > 0)
                                //    PRMNEW2.Netpension = Convert.ToString(Math.Round(((calculatedAmount * TotalDays) / days + ((calculatedAmount * TotalDays) / days * ADANEW2) / 100), MidpointRounding.AwayFromZero) + Convert.ToDecimal(PRMNEW2.MedicalAllowence) + Convert.ToDecimal(PRMNEW2.DCRG) + Convert.ToDecimal(PRMNEW2.TotalCommutation) + Convert.ToDecimal(PRMNEW2.LTCAmount) + Convert.ToDecimal(PRMNEW2.OtherArrear) + Convert.ToDecimal(PRMNEW2.DCRGArrear) + Convert.ToDecimal(PRMNEW2.ADAArrear));                            
                                //else
                                //    PRMNEW2.Netpension = Convert.ToString(Math.Round((calculatedAmount + (calculatedAmount * ADANEW2) / 100), MidpointRounding.AwayFromZero) + Convert.ToDecimal(PRMNEW2.MedicalAllowence) + Convert.ToDecimal(PRMNEW2.DCRG) + Convert.ToDecimal(PRMNEW2.TotalCommutation) + Convert.ToDecimal(PRMNEW2.LTCAmount) + Convert.ToDecimal(PRMNEW2.OtherArrear) + Convert.ToDecimal(PRMNEW2.DCRGArrear) + Convert.ToDecimal(PRMNEW2.ADAArrear));


                                if (TotalDays > 0)
                                    PRMNEW2.Netpension = Convert.ToString(Math.Round(((calculatedAmount * TotalDays) / days + ((calculatedAmount * TotalDays) / days * ADANEW2) / 100), MidpointRounding.AwayFromZero) + Convert.ToDecimal(PRMNEW2.MedicalAllowence) + Convert.ToDecimal(PRMNEW2.DCRG) + Convert.ToDecimal(PRMNEW2.TotalCommutation) + Convert.ToDecimal(PRMNEW2.LTCAmount) + Convert.ToDecimal(PRMNEW2.OtherArrear) + Convert.ToDecimal(PRMNEW2.DCRGArrear) + Convert.ToDecimal(adarrear));
                                else
                                    PRMNEW2.Netpension = Convert.ToString(Math.Round((calculatedAmount + (calculatedAmount * ADANEW2) / 100), MidpointRounding.AwayFromZero) + Convert.ToDecimal(PRMNEW2.MedicalAllowence) + Convert.ToDecimal(PRMNEW2.DCRG) + Convert.ToDecimal(PRMNEW2.TotalCommutation) + Convert.ToDecimal(PRMNEW2.LTCAmount) + Convert.ToDecimal(PRMNEW2.OtherArrear) + Convert.ToDecimal(PRMNEW2.DCRGArrear) + Convert.ToDecimal(adarrear));


                                PRMNEW2.PPONumber = Item.PPOID.ToString();
                                PRMNEW2.RecoveryAmount = Convert.ToString(Math.Round(Convert.ToDecimal(Item.RecoveryAmount == null ? 0 : Item.RecoveryAmount), MidpointRounding.AwayFromZero));
                                PRMNEW2.Taxamount = Math.Round(_tax, MidpointRounding.AwayFromZero).ToString();

                                if (LifeCertificateMonth > 0)
                                    PRMNEW2.commutationAmount = Convert.ToString(Item.CommutationPensionMonthly);
                                else
                                {
                                    PRMNEW2.commutationAmount = "0";
                                    if (Item.ISBankPPO == 1 && _Date > Item.CommutationStartDate)
                                        PRMNEW2.commutationAmount = Convert.ToString(Item.CommutationPensionMonthly);
                                }

                                PRMNEW2.DOR = CommanFunction.CheckNullDate(Convert.ToDateTime(Item.DOR));
                                PRMNEW2.DOE = CommanFunction.CheckNullDate(Convert.ToDateTime(Item.DOE));
                                PRMNEW2.VoluntaryDate = CommanFunction.CheckNullDate(Convert.ToDateTime(Item.VoluntaryRetirementdate));
                                PRMNEW2.Compulsorydate = CommanFunction.CheckNullDate(Convert.ToDateTime(Item.RetirementTypedate));
                                PRMNEW2.OtherArrear = "0";
                                PRMNEW2.BankName = _BankName;
                                PRMNEW2.BasicPensionStatus = Item.BasicPensionStatus.Value;
                                PRMNEW2.AccountNO = "`" + AccountNo;
                                DateTime LifeStartDate = DateTime.MinValue;
                                // 1-Regular Pension
                                // 2-Ltc Pension
                                // 4- Life Certificate
                                // 5- DCRG
                                // 6- Commutation
                                // 7-Previous
                                int _pensionStatus = 7;
                                if (j == PensionMonth - 1)
                                {
                                    if (TotalDays > 0)
                                        RemarksNew = _dor2.AddDays(1).ToString("dd/MM/yyyy") + " To " + days + "/" + _dor2.Month + "/" + _dor2.Year;
                                    else
                                    {
                                        if (LifeCertificateMonth > 0)
                                        {
                                            LifeStartDate = Item.LifeStartDate.Value.AddMonths(j);
                                            RemarksNew = LifeStartDate.ToString("MMM") + " - " + LifeStartDate.Year + " Month Pension Reason Life Certificate";
                                            _pensionStatus = 4;
                                        }
                                        else
                                        {
                                            RemarksNew = _dor2.ToString("MMM") + " - " + _dor2.Year;
                                            //   _pensionStatus = 1;
                                        }
                                    }
                                }
                                else
                                {
                                    if (LifeCertificateMonth > 0)
                                    {
                                        LifeStartDate = Item.LifeStartDate.Value.AddMonths(j);
                                        RemarksNew = LifeStartDate.ToString("MMM") + " - " + LifeStartDate.Year + " Month Pension Reason Life Certificate";
                                        _pensionStatus = 4;
                                    }
                                    else
                                    {
                                        if (TotalDays > 0)
                                            RemarksNew = _dor2.AddDays(1).ToString("dd/MM/yyyy") + " To " + days + "/" + _dor2.Month + "/" + _dor2.Year;
                                        else
                                            RemarksNew = _dor2.ToString("MMM") + " - " + _dor2.Year;
                                    }
                                }
                                PRMNEW2.Revised = Item.IsRevised == 1 ? "Revised" : "Not Revised";
                                PRMNEW2.Remarks = RemarksNew + ", with " + ADANEW2 + " DA";
                                PRMNEW2.TotalAmount = Convert.ToString(Convert.ToDecimal(PRMNEW2.Netpension) - (Convert.ToDecimal(PRMNEW2.Taxamount) + Convert.ToDecimal(PRMNEW2.RecoveryAmount) + Convert.ToDecimal(PRMNEW2.commutationAmount)));
                                PRMNEW2.IFSCCode = IFSCCODe;
                                PRMNEW2.PensionStatus = _pensionStatus;
                                PRMNEW2.Month = _pensionStatus == 4 ? LifeStartDate.Month : _dor2.Month;
                                PRMNEW2.year = _pensionStatus == 4 ? LifeStartDate.Year : _dor2.Year;
                                PRMNEW2.Srno = srno + "-" + ChangeRoman.ToRoman(j + 1);
                                PRMNEW2.BasicPensionEndDate = Item.POC == 3 ? Convert.ToString(Item.BasicPensionEndDate) : string.Empty;
                                PRMNEW2.panNo = Item.POC == 3 ? Item.WifePanNumber : Item.PanNo;
                                PRMNEW2.POC = Item.POC.Value;
                                PRMNEW2.DOB = CommanFunction.CheckNullDate(Item.DOB.Value);
                                if (Item.POC == 3)
                                {
                                    PRMNEW2.WifePanNo = Item.WifePanNumber;
                                    PRMNEW2.WifeDOB = CommanFunction.CheckNullDate(Item.DOBWife);
                                }
                                _PensionRollModel.Add(PRMNEW2);
                                _dor2 = _dor2.AddMonths(1);
                                counter++;
                                TotalDays = 0;
                            }
                        }
                        srno++;
                    }
                }
                //ViewData["PensionRoll"] = _PensionRollModel;
                //TempData["PensionRoll"] = _PensionRollModel;
                return _PensionRollModel;
            }
            #endregion
            #region LTC
            else if (InsertType == 2)
            {

                var _PensionRoll = from _pension in PE.tbluserdetails
                                   from rt in PE.tblLtcs.Where(l => l.PPONumber == _pension.PPOID).DefaultIfEmpty()
                                   from Re in PE.tblRelativeDetails.Where(m => m.PPONUMBER == _pension.PPOID).DefaultIfEmpty()
                                   where rt.LTCDate.Value.Month == month && rt.LTCDate.Value.Year == year2 && rt.Status == 1 && _pension.IsPensionallow == 1 && _pension.DOIPPO < _Date && _pension.BankName == (Bankname == "0" ? _pension.BankName : Bankname)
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
                                       LTCStatus = rt.Status,
                                       LTCDate = rt.CreatedDate,
                                       LTCPeriod = rt.LTCPeriod,
                                       LTCTax = rt.LTCTax,
                                       _pension.DOB,
                                       _pension.DOR,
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
                                       _pension.DateOfRestoration,
                                       _pension.BankName,
                                       _pension.AccountNo,
                                       _pension.CommutationStatus,
                                       _pension.IFSCCODE,
                                       _pension.PanNo,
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
                                       _pension.IsRevised,
                                       _pension.Reminder
                                   };

              //  List<PensionRollModel> _PensionRollModel = new List<PensionRollModel>();
                PensionNewSystemEntities PR = new PensionNewSystemEntities();
                int srno = 1;
                foreach (var Item in _PensionRoll)
                {
                    decimal calculatedAmount = 0;
                    int familypension = 0;
                    string PensionerName = string.Empty, _BankName = string.Empty, AccountNo = string.Empty, PanNo = string.Empty, IFSCCODe = string.Empty;
                    if (String.IsNullOrEmpty(Item.RelativeName))
                    {
                        if (Item.POC == 3 && _Date > Item.BasicPensionEndDate)
                        {
                            calculatedAmount = Item.NetFamilyPension.Value;
                            familypension = 1;
                        }
                        else
                            calculatedAmount = Item.NetPension.Value;

                        PensionerName = Item.POC == 3 ? Item.WifeName : Item.Name;

                        _BankName = Item.BankName;
                        AccountNo = Convert.ToString(Item.AccountNo) == string.Empty ? string.Empty : "`" + Item.AccountNo;
                        PanNo = Item.PanNo;
                        IFSCCODe = Item.IFSCCODE;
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
                    }

                    if (Item.Status == 1)
                    {
                        PensionerName = Item.RelativeName;
                        _BankName = Item.RBankName;
                        AccountNo = Item.RAccountNo;
                        PanNo = Item.RPanno;
                        IFSCCODe = Item.RIFSCCODE;
                    }

                    String NetPen = string.Empty;
                    PensionRollModel PRM = new PensionRollModel();
                    decimal LastDa = CF.Getlastda(Convert.ToInt32(Item.IsRevised));
                    PRM.ADAAmount = Convert.ToString(Math.Round(Convert.ToDecimal((calculatedAmount * LastDa) / 100), MidpointRounding.AwayFromZero));
                    PRM.Revised = Item.IsRevised == 1 ? "Revised" : "Not Revised";
                    PRM.BasicPension = Item.POC == 3 ? "0" : calculatedAmount.ToString();
                    PRM.familyPension = Item.POC == 3 ? calculatedAmount.ToString() : "0";
                    PRM.Reminder = Item.Reminder;
                    PRM.Taxamount = Convert.ToString(Item.LTCTax);
                    PRM.CurrentPPO = CommanFunction.GetCurrentPPOValue(Item.DOIPPO.Value, _Date);
                    if (Item.Relation > 0)
                        PRM.designation = CommanFunction.Relation(Item.Relation) + " of " + Item.Name;
                    else
                        PRM.designation = Item.POC == 3 ? "wife/Husband Of :" + Item.Name : Item.Designation;

                    PRM.DCOconcern = Item.DDOConcern;
                    PRM.DOR = CommanFunction.CheckNullDate(Convert.ToDateTime(Item.DOR));
                    PRM.DOE = CommanFunction.CheckNullDate(Convert.ToDateTime(Item.DOE));
                    PRM.VoluntaryDate = CommanFunction.CheckNullDate(Convert.ToDateTime(Item.VoluntaryRetirementdate));
                    PRM.Compulsorydate = CommanFunction.CheckNullDate(Convert.ToDateTime(Item.RetirementTypedate));
                    PRM.Name = PensionerName;
                    PRM.Netpension = Convert.ToString(Math.Round(Convert.ToDecimal(((calculatedAmount + (calculatedAmount * LastDa) / 100)))));//+ Convert.ToDecimal(PRM.MedicalAllowence) + Convert.ToDecimal(PRM.DCRG) + Convert.ToDecimal(PRM.TotalCommutation) + Convert.ToDecimal(PRM.LTCAmount) + Convert.ToDecimal(PRM.OtherArrear) + Convert.ToDecimal(PRM.DCRGArrear) + Convert.ToDecimal(PRM.ADAArrear))), MidpointRounding.AwayFromZero));
                    PRM.PPONumber = Item.PPOID.ToString();
                    PRM.ADAArrear = PRM.DCRG = PRM.DCRGArrear = PRM.TotalCommutation = PRM.LTCAmount = PRM.MedicalAllowence = PRM.OtherArrear = PRM.commutationAmount = PRM.RecoveryAmount = "0";// Convert.ToString(Math.Round(Convert.ToDecimal(Item.RecoveryAmount == null ? 0 : Item.RecoveryAmount), MidpointRounding.AwayFromZero));                                
                    PRM.BankName = _BankName;
                    PRM.AccountNO = AccountNo;
                    PRM.TotalAmount = Convert.ToString(Convert.ToDecimal(PRM.Netpension) - (Convert.ToDecimal(PRM.Taxamount) + Convert.ToDecimal(PRM.RecoveryAmount) + Convert.ToDecimal(PRM.commutationAmount)));
                    int _pensionStatus = 0;
                    PRM.Remarks = "LTC Period - " + Convert.ToString(Item.LTCPeriod) + "With da - " + LastDa;
                    PRM.Month = month;
                    PRM.year = year2;
                    PRM.BasicPensionStatus = Item.BasicPensionStatus.Value;
                    PRM.IFSCCode = IFSCCODe;
                    PRM.panNo = PanNo;
                    PRM.PensionStatus = _pensionStatus;
                    PRM.BasicPensionEndDate = Item.POC == 3 ? Convert.ToString(Item.BasicPensionEndDate) : string.Empty;
                    PRM.Srno = srno.ToString();
                    _PensionRollModel.Add(PRM);

                    srno++;
                }

                ViewData["PensionRoll"] = _PensionRollModel;
                TempData["PensionRoll"] = _PensionRollModel;
            }
            #endregion
            #region Other Arrear
            else if (InsertType == 3)
            {

                var _PensionRoll = from _pension in PE.tbluserdetails
                                   from OT in PE.tblOtherArrears.Where(x => x.PPONumber == _pension.PPOID).DefaultIfEmpty()
                                   where OT.Status == 1 && OT.ArrearDate.Value.Month == month && OT.ArrearDate.Value.Year == year2 && _pension.IsPensionallow == 1 && _pension.DOIPPO < _Date && _pension.BankName == (Bankname == "0" ? _pension.BankName : Bankname)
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
                                       OtherArrearstatus = OT.Status,
                                       Otherarrear = OT.ArrearAmount,
                                       OtherArrearDate = OT.ArrearDate,
                                       ArrearTax = OT.ArrearTax,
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
                                       _pension.ISBankPPO,
                                       _pension.IsCumatationPension,
                                       _pension.IsRevised,
                                       _pension.Reminder
                                   };

               // List<PensionRollModel> _PensionRollModel = new List<PensionRollModel>();
                PensionNewSystemEntities PR = new PensionNewSystemEntities();
                int srno = 1;
                foreach (var Item in _PensionRoll)
                {
                    int familypension = 0;
                    if (Item.OtherArrearstatus == 1)
                    {
                        String NetPen = string.Empty, PensionerName = string.Empty, AccountNo = string.Empty;
                        if (Item.POC == 3 && _Date > Item.BasicPensionEndDate)
                            familypension = 1;

                        PensionerName = Item.POC == 3 ? Item.WifeName : Item.Name;
                        AccountNo = Convert.ToString(Item.AccountNo) == string.Empty ? string.Empty : "`" + Item.AccountNo;

                        PensionRollModel PRM = new PensionRollModel();
                        PRM.OtherArrear = Item.Otherarrear.Value.ToString();

                        //if (Item.DOIPPO.Value.Month == _Date.AddMonths(-1).Month && Item.DOIPPO.Value.Year == _Date.AddMonths(-1).Year)
                        //    PRM.CurrentPPO = "1";
                        //else
                        //    PRM.CurrentPPO = "0";

                        PRM.CurrentPPO = CommanFunction.GetCurrentPPOValue(Item.DOIPPO.Value, _Date);

                        PRM.ADAArrear = PRM.ADAAmount = PRM.familyPension = PRM.BasicPension = PRM.RecoveryAmount = PRM.DCRGArrear = PRM.DCRG = PRM.TotalCommutation = PRM.LTCAmount = PRM.commutationAmount = PRM.MedicalAllowence = "0";
                        PRM.designation = Item.POC == 3 ? "wife/Husband Of :" + Item.Name : Item.Designation;
                        PRM.DCOconcern = Item.DDOConcern;

                        PRM.DOR = CommanFunction.CheckNullDate(Item.DOR.Value); //Convert.ToDateTime(Item.DOR).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.DOR).ToString("dd/MM/yyyy");
                        PRM.DOE = CommanFunction.CheckNullDate(Item.DOE.Value);// Convert.ToDateTime(Item.DOE).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.DOE).ToString("dd/MM/yyyy");
                        PRM.VoluntaryDate = CommanFunction.CheckNullDate(Item.VoluntaryRetirementdate.Value);// Convert.ToDateTime(Item.VoluntaryRetirementdate).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.VoluntaryRetirementdate).ToString("dd/MM/yyyy");
                        PRM.Compulsorydate = CommanFunction.CheckNullDate(Item.RetirementTypedate.Value);// Convert.ToDateTime(Item.RetirementTypedate).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.RetirementTypedate).ToString("dd/MM/yyyy");

                        PRM.Name = PensionerName;
                        PRM.Netpension = Item.Otherarrear.Value.ToString();

                        PRM.PPONumber = Item.PPOID.ToString();
                        PRM.Taxamount = (Math.Round(Item.ArrearTax.Value, MidpointRounding.AwayFromZero)).ToString();

                        PRM.BankName = Item.BankName;
                        PRM.AccountNO = AccountNo;
                        PRM.TotalAmount = Convert.ToString(Convert.ToDecimal(PRM.Netpension) - (Convert.ToDecimal(PRM.Taxamount)));
                        int _pensionStatus = 0;
                        PRM.Remarks = "Arrear Date - " + Item.OtherArrearDate.ToString();
                        PRM.Month = month;
                        PRM.year = year2;
                        PRM.BasicPensionStatus = Item.BasicPensionStatus.Value;
                        PRM.IFSCCode = Item.IFSCCODE;
                        PRM.panNo = Item.PanNo;
                        PRM.PensionStatus = _pensionStatus;
                        PRM.Reminder = Item.Reminder;
                        PRM.BasicPensionEndDate = Item.POC == 3 ? Convert.ToString(Item.BasicPensionEndDate) : string.Empty;
                        PRM.Srno = srno.ToString();
                        _PensionRollModel.Add(PRM);
                    }
                    srno++;
                }
                //ViewData["PensionRoll"] = _PensionRollModel;
                //TempData["PensionRoll"] = _PensionRollModel;
                GetPreviosPPO();
                FillBank();
               
            }
            #endregion
            return _PensionRollModel;
           
        }



        [HttpPost]
        [ValidateInput(false)]
        public FileResult Export(string GridHtml)
        {
            return File(Encoding.ASCII.GetBytes(GridHtml), "application/vnd.ms-excel", "Grid.xls");
        }

         public ActionResult ExportToExcel(string Date, string Bankname, int InsertType, string ppono)
        {
            //var Pensionrole = this.GetYourData(Date, Bankname, InsertType, ppono);

            //var grid = new GridView();
            //grid.DataSource = from p in Pensionrole
            //          select new
            //          {
            //              Id = p.AccountNO,
            //              ppono=p.PPONumber,
            //              Name = p.Name,
            //              Designation=p.designation,
            //              DDOCONCERN=p.DCOconcern,
            //              BasicPension=p.BasicPension

            //          };
            //grid.DataBind();

            //Response.ClearContent();
            //Response.Buffer = true;
            //Response.AddHeader("content-disposition", "attachment; filename=MyExcelFile.xls");
            //Response.ContentType = "application/ms-excel";

            //Response.Charset = "";
            //StringWriter sw = new StringWriter();
            //HtmlTextWriter htw = new HtmlTextWriter(sw);

            //grid.RenderControl(htw);

            //Response.Output.Write(sw.ToString());
            //Response.Flush();
            //Response.End();

             //==========================================================================
            var collection = this.GetYourData(Date, Bankname, InsertType, ppono);
           // ExcelPackage Ep = new ExcelPackage();
             using(var package=new ExcelPackage())
             {
                 //ExcelWorksheet Sheet = package.Workbook.Worksheets.Add("Report");
                 //Sheet.Cells["A1"].Value = "Name";
                 //Sheet.Cells["B1"].Value = "PPONumber";
                 //Sheet.Cells["C1"].Value = "AccountNO";
                 //Sheet.Cells["D1"].Value = "designation";
                 //Sheet.Cells["E1"].Value = "BasicPension";

                 DataTable dtPensionRoll = new DataTable();
                 DataColumn dc1 = new DataColumn("Name");
                 DataColumn dc2 = new DataColumn("PPONumber");
                 DataColumn dc3 = new DataColumn("AccountNO");
                 DataColumn dc4 = new DataColumn("designation");
                 DataColumn dc5 = new DataColumn("BasicPension");
                 dtPensionRoll.Columns.Add(dc1);
                 dtPensionRoll.Columns.Add(dc2);
                 dtPensionRoll.Columns.Add(dc3);
                 dtPensionRoll.Columns.Add(dc4);
                 dtPensionRoll.Columns.Add(dc5);
                 int row = 2;
                 foreach (var item in collection)
                 {
                     DataRow dr = dtPensionRoll.NewRow();
                     dr["Name"] = item.Name;
                     dr["PPONumber"] = item.PPONumber;
                     dr["AccountNO"] = item.AccountNO;
                     dr["designation"] = item.designation;
                     dr["BasicPension"] = item.BasicPension;
                     //Sheet.Cells[string.Format("A{0}", row)].Value = item.Name;
                     //Sheet.Cells[string.Format("B{0}", row)].Value = item.PPONumber;
                     //Sheet.Cells[string.Format("C{0}", row)].Value = item.AccountNO;
                     //Sheet.Cells[string.Format("D{0}", row)].Value = item.designation;
                     //Sheet.Cells[string.Format("E{0}", row)].Value = item.BasicPension;
                     //row++;
                     dtPensionRoll.Rows.Add(dr);
                 }
                 CreateExcelFile(dtPensionRoll);
                // Sheet.Cells["A:AZ"].AutoFitColumns();

                // Response.Clear();
                // Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                // Response.AddHeader("content-disposition", "attachment: filename=" + "Report.xlsx");
                // string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                //// Response.BinaryWrite(package.GetAsByteArray());
                // string fileName = "PensionRole.xlsx";
                // byte[] fileContents = package.GetAsByteArray();
                // //package.Save();
                // // Assuming 'Ep' is an ExcelPackage instance from EPPlus
                // //using (MemoryStream ms = new MemoryStream())
                // //{
                // //     Save the ExcelPackage content to the MemoryStream
                // //    package.SaveAs(ms);
                // //    ms.WriteTo(Response.OutputStream);
                // //     Get the byte array from the MemoryStream
                // //    fileContents = ms.ToArray();

                // //}
                // //Response.Clear();
                // Response.Flush();
                // Response.End();

                 return View(); //File(fileContents, contentType, fileName);
             }
           
        }

         public void CreateExcelFile(DataTable Excel)
         {
             //Clears all content output from the buffer stream.
             Response.ClearContent();
             //Adds HTTP header to the output stream
             Response.AddHeader("content-disposition", string.Format("attachment; filename=C#cornerVithalWadje.xls"));
             // Gets or sets the HTTP MIME type of the output stream
             Response.ContentType = "application/vnd.ms-excel";
             string space = "";
             foreach (DataColumn dcolumn in Excel.Columns)
             {
                 Response.Write(space + dcolumn.ColumnName);
                 space = "\t";
             }
             Response.Write("\n");
             int countcolumn;
             foreach (DataRow dr in Excel.Rows)
             {
                 space = "";
                 for (countcolumn = 0; countcolumn < Excel.Columns.Count; countcolumn++)
                 {
                     Response.Write(space + dr[countcolumn].ToString());
                     space = "\t";
                 }
                 Response.Write("\n");
             }
             Response.End();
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
            if (_Date.Month == 1 && InsertType==0)
            {
                month = 12;
                year2 = _Date.Year - 1;                
                Remarks = _Date.AddMonths(-1).ToString("MMM") + " - " + year2 + bank;                
            }
            else if (_Date.Month > 1 && InsertType==0)
            {
                month = _Date.Month - 1;
                //month = _Date.Month;
                year2 = _Date.Year;                
                Remarks = _Date.AddMonths(-0).ToString("MMM") + " - " + year2 + bank;                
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
                ViewBag.Currentda = currentda+"%";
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
                ViewBag.month = month;
                ViewBag.year2 = year2;
                ViewBag.InsertType = InsertType;
                if (checkRecordExist(month, year2, InsertType) == 0)
                {
                    // Call Last Month Previous PPO
                    GetLastMonthPPOList(month - 1, year2);
                    GetPPOLastMonthDiffBPADAFP(month - 1, year2);
                    ViewBag.Month = month - 1;
                    //ViewBag.year = month - 1;
                    ViewBag.year = year2;

                 

                    var _PensionRoll = from _pension in PE.tbluserdetails
                                       //from rt in PE.tblLtcs.Where(l => l.LTCDate.Value.Month == month && l.LTCDate.Value.Year == year2 && l.PPONumber == _pension.PPOID).DefaultIfEmpty()
                                       from OT in PE.tblOtherArrears.Where(x => x.ArrearDate.Value.Month == month && x.ArrearDate.Value.Year == year2 && x.PPONumber == _pension.PPOID && x.Status==1).DefaultIfEmpty()
                                       //from LP in PE.tblPensionRoleLastMonths.Where(x => x.PPONumber == _pension.PPOID).DefaultIfEmpty()
                                       //from PRM in PE.tblPensionRoles.Where(x => x.CreatedDate.Value.Month != LastMonth && x.CreatedDate.Value.Year != Lastyear && x.PPONumber == _pension.PPOID).DefaultIfEmpty()
                                       from R in PE.tblRecoveries.Where(y => y.RecoveryStatus == 1 && (y.RecoveryAmount.Value - y.BalanceAmount) > 0 && y.RecoveryDate < _Date && y.PPONumber == _pension.PPOID).DefaultIfEmpty()
                                       from t in PE.tblNextmonthTaxes.Where(m => m.PPONUMBER == _pension.PPOID && m.TaxDate >_Date).DefaultIfEmpty()
                                       from Re in PE.tblRelativeDetails.Where(m => m.PPONUMBER == _pension.PPOID).DefaultIfEmpty()
                                       from P in PE.tblPensionStops.Where(s => s.PPOID == _pension.PPOID && s.Status == 0 && s.EndDate < _Date).DefaultIfEmpty()
                                       from A in PE.tblAdditionalIncomes.Where(s => s.PPONumber == _pension.PPOID && _Date <= s.TaxEndDate).DefaultIfEmpty()
                                       where _pension.IsPensionallow == 1 && _pension.DOIPPO < _Date && _pension.BankName == (Bankname == "0" ? _pension.BankName : Bankname) //&& _pension.PPOID == "4654"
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
                                           Reltivebirthdate= Re.DOB,
                                           Re.IsMarried,
                                           Re.PendingPensionPeriod,
                                           Re.NextLastPensionDate,
                                           _pension.IsCumatationPension,
                                           LifeStartDate= P.StartDate,
                                           LifeEndDate=P.EndDate,
                                           _pension.IsRevised,
                                           A.TaxRate,
                                        A.TaxEndDate,
                                        _pension.WifePanNumber,
                                        _pension.DOBWife,
                                        _pension.Reminder                                        
                                       };

                    List<PensionRollModel> _PensionRollModel = new List<PensionRollModel>();
                    PensionNewSystemEntities PR = new PensionNewSystemEntities();
                    int srno = 1;
                    foreach (var Item in _PensionRoll)
                    {


                        if (Item.PPOID == "55")
                        {
                            var msg = "";
                        }
                        decimal calculatedAmount=0;
                        int familypension = 0, PensionRound = 0,LifeCertificateMonth = 0,Extramonth = 0,Totalmonth = 0,CommtationNo = 0;                        
                        string PensionerName = string.Empty, _BankName = string.Empty,AccountNo = string.Empty,PanNo = string.Empty,IFSCCODe = string.Empty;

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
                        else if (Item.Status == 1 && (DateTime.Today.Year - Item.Reltivebirthdate.Value.Year) <= 25 && _Date<= Item.NextLastPensionDate && (Item.Relation == 4 || Item.Relation == 5) && Item.IsMarried == 0)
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
                            decimal BasicPensiono=0;
                            decimal FAMILYPensiono=0;
                                BasicPensiono = Math.Round(Convert.ToDecimal((Item.NetPension.Value / days) * BasicDays), MidpointRounding.AwayFromZero);
                                FAMILYPensiono = Math.Round(Convert.ToDecimal((Item.NetFamilyPension.Value / days) * FamilyDays), MidpointRounding.AwayFromZero);
                                calculatedAmount = BasicPensiono + FAMILYPensiono;
                        }
                        // This Code create for Life Certificate Get Month
                        
                        if (Item.LifeStartDate != null && Item.LifeEndDate !=null && Item.LifeEndDate > Item.LifeStartDate)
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

                        int TestMonthValue=((_Date.Year - Item.DOIPPO.Value.Year) * 12 + _Date.Month - Item.DOIPPO.Value.Month)-1;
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
                                _tax = GetTaxValue(calculatedAmount, Convert.ToDecimal(Item.MedicalAllowence.Value), Age, Totalmonth, Item.RetireButNotPPoIssue.Value, Item.DOIPPO.Value, _comutationmonthly * CommtationNo, TotalAmountNextMonth, Item.PPOID,Item.IsRevised.Value,PensionerName);
                            }
                        }
                       
                        String NetPen = string.Empty;
                        decimal Amount ,YearlyPension = 0;
                        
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
                                                 where Age >= tax.FromAge && Age < tax.TOAge && tax.Status==1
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
                        if (Item.RetireButNotPPoIssue!=null)
                        {
                            if (_Date.Year == Item.RetireButNotPPoIssue.Value.Year)
                                Diffmonth = _Date.Month - Item.RetireButNotPPoIssue.Value.Month;
                            else if (_Date.Year > Item.RetireButNotPPoIssue.Value.Year)
                                Diffmonth = _Date.Month + (_Date.Year - Item.RetireButNotPPoIssue.Value.Year) * 12 - Item.RetireButNotPPoIssue.Value.Month;
                        }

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
                                    //if (Item.DOIPPO.Value.Month == _Date.AddMonths(-1).Month && Item.DOIPPO.Value.Year == _Date.AddMonths(-1).Year)
                                    //    PRM.CurrentPPO = "1";                                    
                                    //else
                                    //    PRM.CurrentPPO = "0";

                                   // PRM.CurrentPPO = CommanFunction.GetCurrentPPOValue(Item.DOIPPO.Value, _Date);  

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
                                        else if (PPONolistDiffBPFP.Contains(Item.PPOID) && PRM.CurrentPPO=="8")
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
                                    if (m == PensionRound-1)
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
                                    PRM.panNo = Item.POC == 3 ? Item.WifePanNumber : Item.PanNo;
                                    PRM.POC = Item.POC.Value;
                                    PRM.DOB = CommanFunction.CheckNullDate(Item.DOB.Value);
                                    if (Item.POC == 3)
                                    {
                                        PRM.WifePanNo = Item.WifePanNumber;
                                        PRM.WifeDOB = CommanFunction.CheckNullDate(Item.DOBWife);
                                    }
                                    _PensionRollModel.Add(PRM);
                                    int ADANEW = 0;
                                    DateTime _dor = DateTime.MinValue;

                                    string CurPPovalue = string.Empty;
                                    int PPOExist = 0;
                                    #region This Section create Previous Month pension
                                    if (Item.BasicPensionStatus == 1)
                                    {
                                        _dor = Item.RetireButNotPPoIssue.Value;                                     
                                        int basicpensionmonth = (Item.DOIPPO.Value.Month - _dor.Month + 12 * (Item.DOIPPO.Value.Year - _dor.Year)) ;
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
                                                PRMNEW.familyPension = Item.POC == 3? calculatedAmount.ToString():"0";
                                                                                                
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

                                                PRMNEW.OtherArrear=PRMNEW.LTCAmount = PRMNEW.DCRG = PRMNEW.TotalCommutation = PRMNEW.DCRGArrear = "0";                                                 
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
                                                PRMNEW.panNo = Item.POC == 3 ? Item.WifePanNumber : Item.PanNo;
                                                PRMNEW.PensionStatus = 0;
                                                PRMNEW.BasicPensionEndDate = Item.POC == 3 ? Convert.ToString(Item.BasicPensionEndDate) : "";
                                                PRMNEW.Srno = srno + " - " + ChangeRoman.ToRoman(j + 1);                                                
                                                PRMNEW.POC = Item.POC.Value;
                                                PRMNEW.DOB = CommanFunction.CheckNullDate(Item.DOB.Value);
                                                if (Item.POC == 3)
                                                {
                                                    PRMNEW.WifePanNo = Item.WifePanNumber;
                                                    PRMNEW.WifeDOB = CommanFunction.CheckNullDate(Item.DOBWife);
                                                }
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
                                   // PRM.ADAArrear = Math.Round(AdaArrear, MidpointRounding.AwayFromZero).ToString();
                                    PRM.ADAArrear = "0.00";
                                    string adarreaer = Math.Round(AdaArrear, MidpointRounding.AwayFromZero).ToString();

                                    if (adarreaer!="0")
                                    {
                                        string abc = "0";
                                    }


                                        PRM.BasicPension = Item.POC == 3 ? "0" : calculatedAmount.ToString();
                                        PRM.familyPension = Item.POC == 3 ? calculatedAmount.ToString():"0";                                   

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

                                    ViewBag.DOr = "a";
                                    decimal MedicalAllowence8 = 0;
                                    if (Item.ISMedicalAllowence == 1)   
                                    {                                     
                                        if (Item.MedicalAllowence < 1000 && Item.MedicalAllowence > 0)                                        
                                            MedicalAllowence8 = Item.MedicalAllowence.Value;                                        
                                        else                                        
                                            MedicalAllowence8 = 1000;                                        
                                    }
                                       //  = Item.MedicalAllowence<1000 ? Item.MedicalAllowence.Value: 1000;                                                                         
                                    ViewBag.DOr = "B";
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
                                    if (Item.POC !=3 && _Date > Item.CommutationStartDate && (Item.CommutationStatus == 0 || Item.CommutationStatus == 2 || Item.ISBankPPO == 1))
                                        PRM.commutationAmount = Convert.ToString(Math.Round(Convert.ToDecimal(Item.CommutationPensionMonthly), MidpointRounding.AwayFromZero));                                    
                                    else
                                        PRM.commutationAmount = "0";                                                                       

                                    PRM.TotalAmount = Convert.ToString(Convert.ToDecimal(PRM.Netpension) - (Convert.ToDecimal(PRM.Taxamount) + Convert.ToDecimal(PRM.RecoveryAmount) + Convert.ToDecimal(PRM.commutationAmount)));
                                    PRM.DOR = CommanFunction.CheckNullDate(Item.DOR.Value);// Convert.ToDateTime(Item.DOR).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.DOR).ToString("dd/MM/yyyy");
                                    PRM.DOE = CommanFunction.CheckNullDate(Item.DOE.Value);//).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.DOE).ToString("dd/MM/yyyy");
                                    PRM.VoluntaryDate = CommanFunction.CheckNullDate(Item.VoluntaryRetirementdate.Value);//;).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.VoluntaryRetirementdate).ToString("dd/MM/yyyy");
                                    PRM.Compulsorydate =CommanFunction.CheckNullDate(Item.RetirementTypedate.Value);//).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.RetirementTypedate).ToString("dd/MM/yyyy");
                                                                        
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
                                    PRM.panNo = Item.POC == 3 ? Item.WifePanNumber: PanNo;
                                    PRM.PensionStatus = _pensionStatus;
                                    PRM.Srno = srno.ToString();
                                    PRM.panNo = Item.PanNo;
                                    PRM.POC = Item.POC.Value;
                                    PRM.DOB = CommanFunction.CheckNullDate(Item.DOB.Value);
                                    if (Item.POC == 3)
                                    {
                                        PRM.WifePanNo = Item.WifePanNumber;
                                        PRM.WifeDOB = CommanFunction.CheckNullDate(Item.DOBWife);
                                    }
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
                                                //PRMNEW2.ADAAmount = Convert.ToString(Math.Round((calculatedAmount) / 100, MidpointRounding.AwayFromZero));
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
                                                //PRMNEW2.Netpension = Convert.ToString(Math.Round((calculatedAmount + (calculatedAmount * ADANEW2) / 100), MidpointRounding.AwayFromZero) + Convert.ToDecimal(PRMNEW2.MedicalAllowence) + Convert.ToDecimal(PRMNEW2.DCRG) + Convert.ToDecimal(PRMNEW2.TotalCommutation) + Convert.ToDecimal(PRMNEW2.LTCAmount) + Convert.ToDecimal(PRMNEW2.OtherArrear) + Convert.ToDecimal(PRMNEW2.DCRGArrear) + Convert.ToDecimal(PRMNEW2.ADAArrear));
                                                PRMNEW2.Netpension = Convert.ToString(Math.Round((calculatedAmount + (calculatedAmount * ADANEW2) / 100), MidpointRounding.AwayFromZero) + Convert.ToDecimal(PRMNEW2.MedicalAllowence) + Convert.ToDecimal(PRMNEW2.DCRG) + Convert.ToDecimal(PRMNEW2.TotalCommutation) + Convert.ToDecimal(PRMNEW2.LTCAmount) + Convert.ToDecimal(PRMNEW2.OtherArrear) + Convert.ToDecimal(PRMNEW2.DCRGArrear) + Convert.ToDecimal(adarreaer));

                                                PRMNEW2.PPONumber = Item.PPOID.ToString();

                                                PRMNEW2.Taxamount = Math.Round(MonthlyTax, MidpointRounding.AwayFromZero).ToString();///adarreaer
                                                PRMNEW2.RecoveryAmount=PRMNEW2.OtherArrear = PRMNEW2.commutationAmount = "0";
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
                                                PRM.panNo = Item.POC==3 ? Item.WifePanNumber: Item.PanNo;
                                                PRM.POC = Item.POC.Value;
                                                PRM.DOB = CommanFunction.CheckNullDate(Item.DOB.Value);
                                                if (Item.POC == 3)
                                                {
                                                    PRM.WifePanNo = Item.WifePanNumber;
                                                    PRM.WifeDOB = CommanFunction.CheckNullDate(Item.DOBWife);
                                                }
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
                                    PRM.familyPension =Item.POC == 3? calculatedAmount.ToString():"0";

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
                                                                        
                                        decimal MedicalAllowence3 = 0;
                                        if (Item.ISMedicalAllowence == 1)
                                        {                                            
                                            if (Item.MedicalAllowence < 1000 && Item.MedicalAllowence > 0)                                                                                            
                                                MedicalAllowence3  = Item.MedicalAllowence.Value;                                            
                                            else                                            
                                                MedicalAllowence3  = 1000;                                            
                                        }                                         
                                    if (Item.Share > 0)
                                    {
                                        Decimal TotalAmount = (Convert.ToDecimal(MedicalAllowence3) * Convert.ToDecimal(Item.Share)) / 100;
                                        PRM.MedicalAllowence = Convert.ToString(Math.Round(TotalAmount, MidpointRounding.AwayFromZero));                                        
                                    }
                                    else
                                        PRM.MedicalAllowence = Convert.ToString(Math.Round(Convert.ToDecimal(MedicalAllowence3), MidpointRounding.AwayFromZero));                                   
                                                                       
                                    PRM.Name = PensionerName;
                                    //PRM.Netpension = Convert.ToString(Math.Round(Convert.ToDecimal(((calculatedAmount + (calculatedAmount * Item.LastDa) / 100) + Convert.ToDecimal(PRM.MedicalAllowence) + Convert.ToDecimal(PRM.DCRG) + Convert.ToDecimal(PRM.TotalCommutation) + Convert.ToDecimal(PRM.LTCAmount) + Convert.ToDecimal(PRM.OtherArrear) + Convert.ToDecimal(PRM.DCRGArrear) + Convert.ToDecimal(PRM.ADAArrear))), MidpointRounding.AwayFromZero));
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
                                    PRM.PensionStatus = _pensionStatus;
                                    PRM.BasicPensionEndDate = Item.POC == 3 ? Convert.ToString(Item.BasicPensionEndDate) : "";
                                    PRM.Srno = srno.ToString();

                                    PRM.panNo = Item.POC == 3 ? Item.WifePanNumber : Item.PanNo;
                                    PRM.POC = Item.POC.Value;
                                    PRM.DOB = CommanFunction.CheckNullDate(Item.DOB.Value);
                                    if (Item.POC == 3)
                                    {
                                        PRM.WifePanNo = Item.WifePanNumber;
                                        PRM.WifeDOB = CommanFunction.CheckNullDate(Item.DOBWife);
                                    }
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
                                                PRMNEW.familyPension = Item.POC == 3 ? "0":calculatedAmount.ToString();                                                
                                                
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
                                                
                                                PRMNEW.Name = PensionerName;
                                               // PRMNEW.Netpension = Convert.ToString(Math.Round(Convert.ToDecimal((calculatedAmount + (calculatedAmount * ADANEW) / 100) + Convert.ToDecimal(PRMNEW.MedicalAllowence) + Convert.ToDecimal(PRMNEW.DCRG) + Convert.ToDecimal(PRMNEW.TotalCommutation) + Convert.ToDecimal(PRMNEW.LTCAmount) + Convert.ToDecimal(PRMNEW.OtherArrear) + Convert.ToDecimal(PRMNEW.DCRGArrear) + Convert.ToDecimal(PRM.ADAArrear)), MidpointRounding.AwayFromZero));
                                                PRMNEW.Netpension = Convert.ToString(Math.Round(Convert.ToDecimal((calculatedAmount + (calculatedAmount * ADANEW) / 100) + Convert.ToDecimal(PRMNEW.MedicalAllowence) + Convert.ToDecimal(PRMNEW.DCRG) + Convert.ToDecimal(PRMNEW.TotalCommutation) + Convert.ToDecimal(PRMNEW.LTCAmount) + Convert.ToDecimal(PRMNEW.OtherArrear) + Convert.ToDecimal(PRMNEW.DCRGArrear) + Convert.ToDecimal(PRM.ADAArrear)), MidpointRounding.AwayFromZero));

                                                PRMNEW.PPONumber = Item.PPOID.ToString();
                                                PRMNEW.RecoveryAmount = Convert.ToString(Math.Round(Convert.ToDecimal(Item.RecoveryAmount == null ? 0 : Item.RecoveryAmount), MidpointRounding.AwayFromZero));
                                                PRMNEW.Taxamount = (Math.Round(_taxMon, MidpointRounding.AwayFromZero)).ToString();

                                                if (Item.POC!=3 && Item.ISBankPPO == 1 && _Date > Item.CommutationStartDate)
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
                                                PRMNEW.PensionStatus = 0;
                                                PRMNEW.panNo = Item.POC == 3 ? Item.WifePanNumber : Item.PanNo;
                                                PRMNEW.BasicPensionEndDate = Item.POC == 3 ? Convert.ToString(Item.BasicPensionEndDate) : string.Empty ;
                                                PRMNEW.Srno = srno + " - " + ChangeRoman.ToRoman(j + 1);


                                                if (Item.POC == 3)
                                                {
                                                    PRMNEW.WifePanNo = Item.WifePanNumber;
                                                    PRMNEW.WifeDOB = CommanFunction.CheckNullDate(Item.DOBWife);
                                                }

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
                                    string adarrear = Math.Round(AdaArrear, MidpointRounding.AwayFromZero).ToString();
                                    PRM.ADAArrear = "0.00";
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
                                  //  PRM.Netpension = Convert.ToString(Math.Round((calculatedAmount + (calculatedAmount * currentda) / 100), MidpointRounding.AwayFromZero) + Convert.ToDecimal(PRM.MedicalAllowence) + Convert.ToDecimal(PRM.DCRG) + Convert.ToDecimal(PRM.TotalCommutation) + Convert.ToDecimal(PRM.LTCAmount) + Convert.ToDecimal(PRM.OtherArrear) + Convert.ToDecimal(PRM.DCRGArrear) + Convert.ToDecimal(PRM.ADAArrear));
                                    PRM.Netpension = Convert.ToString(Math.Round((calculatedAmount + (calculatedAmount * currentda) / 100), MidpointRounding.AwayFromZero) + Convert.ToDecimal(PRM.MedicalAllowence) + Convert.ToDecimal(PRM.DCRG) + Convert.ToDecimal(PRM.TotalCommutation) + Convert.ToDecimal(PRM.LTCAmount) + Convert.ToDecimal(PRM.OtherArrear) + Convert.ToDecimal(PRM.DCRGArrear) + Convert.ToDecimal(adarrear));

                                    PRM.PPONumber = Item.PPOID.ToString();//adarrear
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
                                    PRM.PensionStatus = 1;
                                    PRM.Srno = srno.ToString();

                                    PRM.panNo = Item.POC == 3 ? Item.WifePanNumber: Item.PanNo;
                                    PRM.POC = Item.POC.Value;
                                    PRM.DOB = CommanFunction.CheckNullDate(Item.DOB.Value);
                                    if (Item.POC == 3)
                                    {
                                        PRM.WifePanNo = Item.WifePanNumber;
                                        PRM.WifeDOB = CommanFunction.CheckNullDate(Item.DOBWife);
                                    }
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
                                    
                                                PRMNEW2.PensionStatus = _pensionStatus;
                                                PRMNEW2.BasicPensionEndDate = Item.POC == 3 ? Convert.ToString(Item.BasicPensionEndDate) : "";
                                                PRMNEW2.Srno = srno + " - " + ChangeRoman.ToRoman(j + 1);
                                                PRMNEW2.panNo = Item.POC == 3 ? Item.WifePanNumber : Item.PanNo;
                                                PRMNEW2.POC = Item.POC.Value;
                                                PRMNEW2.DOB = CommanFunction.CheckNullDate(Item.DOB.Value);

                                                if (Item.POC == 3)
                                                {
                                                    PRMNEW2.WifePanNo = Item.WifePanNumber;
                                                    PRMNEW2.WifeDOB = CommanFunction.CheckNullDate(Item.DOBWife);
                                                }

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
                    ViewData["PensionRoll"] = _PensionRollModel;
                    TempData["PensionRoll"] = _PensionRollModel;
                }
                else
                {
                    ViewBag.Message = "This Month Pension Roll has been already Generated";
                }
            }
            #endregion
            #region Previous
            else if (InsertType == 1)
            {
                var _PensionRoll = from _pension in PE.tbluserdetails
                                   //from rt in PE.tblLtcs.Where(x => x.LTCDate.Value.Month == month && x.LTCDate.Value.Year == year2 && x.PPONumber == _pension.PPOID).DefaultIfEmpty()
                                   //from OT in PE.tblOtherArrears.Where(x => x.ArrearDate.Value.Month + 1 == month && x.ArrearDate.Value.Year == year2 && x.PPONumber == _pension.PPOID).DefaultIfEmpty()
                                   from R in PE.tblRecoveries.Where(y => y.RecoveryStatus == 1 && (y.RecoveryAmount.Value - y.BalanceAmount) > 0 && y.RecoveryDate < _Date && y.PPONumber == _pension.PPOID).DefaultIfEmpty()
                                   from t in PE.tblNextmonthTaxes.Where(m => m.PPONUMBER == _pension.PPOID && m.TaxDate > _Date).DefaultIfEmpty()
                                   from Re in PE.tblRelativeDetails.Where(m => m.PPONUMBER == _pension.PPOID).DefaultIfEmpty()                                   
                                   from P in PE.tblPensionStops.Where(s => s.PPOID == _pension.PPOID && s.Status == 0 && s.EndDate < _Date).DefaultIfEmpty()
                                   from A in PE.tblAdditionalIncomes.Where(s => s.PPONumber == _pension.PPOID && _Date<=s.TaxEndDate).DefaultIfEmpty()
                                   where (_pension.BasicPensionStatus.Value == 1 && _pension.IsPensionallow == 1 && _pension.DOIPPO < _Date 
                                   && _pension.BankName == (Bankname == "0" ? _pension.BankName : Bankname)) || (P.Status==0 && _pension.BasicPensionStatus.Value>1)
                                   orderby _pension.PPOID
                                   select new
                                   {
                                       _pension.PPOID,
                                       Name = _pension.Name,
                                       _pension.WifeName,
                                       _pension.Designation,
                                       _pension.DDOConcern,
                                       _pension.NetPension,
                                       _pension.BasicPension,
                                       _pension.RevisedPension,
                                       _pension.FamilyPension,
                                       _pension.FamilyPensionRevised,
                                       _pension.LastDa,
                                       _pension.LastDADate,
                                       _pension.MedicalAllowence,
                                       _pension.ISMedicalAllowence,
                                       _pension.DCRG,
                                       _pension.DCRGStatus,
                                       //LTCStatus = rt.Status,
                                       //LTCDate = rt.CreatedDate,
                                       _pension.LastPay,
                                       _pension.Halfyearly,
                                       _pension.DOB,
                                       _pension.IsSavingAllow,
                                       _pension.SavingAmount,
                                       _pension.SavingTodate,
                                       _pension.DOR,
                                       _pension.CurrentDa,
                                       //OtherArrearstatus = OT.Status,
                                       //Otherarrear = OT.ArrearAmount,
                                       //OtherArrearDate = OT.ArrearDate,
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
                                       LifeCertificateStatus = P.Status,
                                       _pension.IsRevised,
                                       A.TaxRate,
                                       A.TaxEndDate,
                                       _pension.WifePanNumber,
                                       _pension.Reminder,
                                       _pension.DOBWife
                                   };

                List<PensionRollModel> _PensionRollModel = new List<PensionRollModel>();
                PensionNewSystemEntities PR = new PensionNewSystemEntities();
                int srno = 1;
                foreach (var Item in _PensionRoll)
                {

                    if (Item.PPOID == "12146")
                    { 
                    
                    }

                    decimal calculatedAmount = 0 ;
                    int familypension = 0, PensionRound = 0, matchPPO = 0;
                    string PensionerName = string.Empty, _BankName = string.Empty, AccountNo = string.Empty,PanNo = string.Empty,IFSCCODe = string.Empty;                    
                    if (!string.IsNullOrEmpty(ppono))
                    {
                        if (ppono.Contains(Item.PPOID))                        
                            matchPPO=1;                                                                       
                    }
                    if(matchPPO==1 || ppono==string.Empty)
                    {
                            if (string.IsNullOrEmpty(Item.RelativeName))
                            {
                                if (Item.POC == 3 && _Date > Item.BasicPensionEndDate)                                
                                    calculatedAmount = Item.NetFamilyPension.Value;                                                                    
                                else
                                    calculatedAmount = Item.NetPension.Value;

                                familypension = Item.POC == 3?1:0;

                                PensionerName = Item.POC == 3 ? Item.WifeName : Item.Name;

                                _BankName = Item.BankName;
                                AccountNo = Convert.ToString(Item.AccountNo) == string.Empty ? string.Empty : "`" + Item.AccountNo;
                                PanNo = Item.POC==3 ? Item.WifePanNumber: Item.PanNo;
                                IFSCCODe = Item.IFSCCODE;
                                PensionRound = Item.BasicPensionStatus.Value > 1 ? 0 : 1;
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
                                
                                PensionRound = Item.BasicPensionStatus.Value > 1 ? 0 : 1;
                            }

                            if (Item.Status == 1)
                            {
                                PensionerName = Item.RelativeName;
                                _BankName = Item.RBankName;
                                AccountNo = Item.RAccountNo;
                                PanNo = Item.RPanno;
                                IFSCCODe = Item.RIFSCCODE;
                            }

                    // This Code create for Life Certificate Get Month
                    int LifeCertificateMonth = 0 ;
                    if (Item.BasicPensionStatus.Value == 2)
                    {                     
                        if (Item.LifeStartDate != null && Item.LifeEndDate != null && Item.LifeEndDate > Item.LifeStartDate)
                            LifeCertificateMonth = (Item.LifeEndDate.Value.Year - Item.LifeStartDate.Value.Year) * 12 + (Item.LifeEndDate.Value.Month - Item.LifeStartDate.Value.Month);

                        if (LifeCertificateMonth > 0)
                            PensionRound = PensionRound + LifeCertificateMonth;
                    }

                    int Extramonth = 0, Totalmonth = 0;                    
                    string _RetireDate = "04-01" + "-" + _Date.Year;
                    int CommtationNo = 0;
                    string _CommutationDate = "03-31" + "-" + _Date.AddYears(1).Year;
                    DateTime dateCommutation = Convert.ToDateTime(_CommutationDate);
                    decimal _comutationmonthly = 0, _tax = 0;                    
                    int Age = DateTime.Today.Year - Item.DOB.Value.Year;
                    string ComutationCountdate1 = string.Empty;
                        string ComutationCountdate2 = string.Empty;
                        DateTime d1 = DateTime.MinValue;
                        DateTime d2 = DateTime.MinValue;                    

                    int TestMonthValue=((_Date.Year - Item.DOIPPO.Value.Year) * 12 + _Date.Month - Item.DOIPPO.Value.Month)-1;
                    if (Item.BasicPensionStatus == 1)
                    {
                        if ((_Date.Month == 1 || _Date.Month == 2 || _Date.Month == 3) && (_Date.Year - Item.DOIPPO.Value.Year) == 0)
                        {
                            ComutationCountdate1 = "03-01" + "-" + _Date.AddYears(-1).Year;
                            ComutationCountdate2 = "02-28" + "-" + _Date.Year;
                            d1 = Convert.ToDateTime(ComutationCountdate1);
                            d2 = Convert.ToDateTime(ComutationCountdate2);
                            CommtationNo = (d2.Year - Item.DOIPPO.Value.Year) * 12 + d2.Month - GetNextNoOfMonthPension(Item.DOIPPO.Value); // For Get Next Remaining Month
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
                    }

                    if (_Date > Item.CommutationStartDate && Item.IsCumatationPension == 1 )
                        _comutationmonthly = Math.Round(Convert.ToDecimal(Item.CommutationPensionMonthly), MidpointRounding.AwayFromZero);
                    
                    if (Item.ISBankPPO == 1)
                        _comutationmonthly = Math.Round(Convert.ToDecimal(Item.CommutationPensionMonthly), MidpointRounding.AwayFromZero);
                    
                    if (Item.BasicPensionStatus == 1 && Item.POC != 3) // if month is more then 2 then ppo pension status will be 1
                    {                       
                        // Jis month PPO issue hota hai us month tak previous count hoga. ye manoj sir ke kahne pe change kiya hai.
                            DateTime dateRetire = Convert.ToDateTime(_RetireDate);
                            DateTime retirebutnotppoissuedate = Item.RetireButNotPPoIssue.Value;

                            if (retirebutnotppoissuedate.Year == dateRetire.Year && retirebutnotppoissuedate.Month < dateRetire.Month && Item.BasicPensionStatus.Value == 1)                            
                                Extramonth = GetPreviousNoOfMonth(Item.DOIPPO.Value, Item.RetireButNotPPoIssue.Value);                            
                            else if (retirebutnotppoissuedate.Year == dateRetire.Year && retirebutnotppoissuedate.Month <= dateRetire.Month && Item.BasicPensionStatus.Value == 1)                            
                                Extramonth = GetPreviousNoOfMonth(Item.DOIPPO.Value, Item.RetireButNotPPoIssue.Value);                            
                            else if (retirebutnotppoissuedate.Year == dateRetire.Year && retirebutnotppoissuedate.Month > dateRetire.Month && Item.BasicPensionStatus.Value == 1)                            
                                Extramonth = GetPreviousNoOfMonth(Item.DOIPPO.Value, Item.RetireButNotPPoIssue.Value);                            
                            else if (retirebutnotppoissuedate.Year < dateRetire.Year && retirebutnotppoissuedate.Month <= dateRetire.Month && Item.BasicPensionStatus.Value == 1)                            
                                Extramonth = GetPreviousNoOfMonth(Item.DOIPPO.Value, Item.RetireButNotPPoIssue.Value);                            
                            else if (retirebutnotppoissuedate.Year < dateRetire.Year && retirebutnotppoissuedate.Month > dateRetire.Month && Item.BasicPensionStatus.Value == 1)
                                Extramonth = GetPreviousNoOfMonth(Item.DOIPPO.Value, Item.RetireButNotPPoIssue.Value);                                                       
                                                
                        if (Extramonth > 0)
                        {
                            Totalmonth = Extramonth + CommtationNo;
                            decimal TotalAmountNextMonth = Math.Round(Convert.ToDecimal(((calculatedAmount + (calculatedAmount * Item.LastDa) / 100) + Item.MedicalAllowence))) * CommtationNo;
                            if (Item.TaxEndDate != null)
                                _tax = Item.TaxRate.Value;
                            else
                            _tax = GetTaxValuePrevious(calculatedAmount, Convert.ToDecimal(Item.MedicalAllowence.Value), Age, Totalmonth, Item.RetireButNotPPoIssue.Value, Item.DOIPPO.Value, _comutationmonthly * CommtationNo, TotalAmountNextMonth, Item.PPOID, Item.IsRevised.Value, PensionerName);
                        }
                    }
                    String NetPen = string.Empty;
                    decimal YearlyPension = 0;
                    decimal Amount = 0;
                    if (Item.TaxDate != null)// if Taxtable contains some tax for current ppo then it will be executed.
                    {
                        if (_Date < Item.TaxDate.Value)
                            _tax = Item.Tax.Value;                        
                    }
                    NetPen = Convert.ToString((calculatedAmount + (calculatedAmount * Item.LastDa) / 100) + Item.MedicalAllowence); // this will calculate tax if more then 21000
                    if (Convert.ToDecimal(NetPen) >= 21000)
                    {
                        if (_tax == 0 && (Item.BasicPensionStatus == 0 || Item.BasicPensionStatus == 1) && Item.POC !=3) // jab pension stop karni hai tab basic pension status 1 hota hai.
                        {                            
                            int dividevalue = 0;
                            int noofmonth = 0;
                            if (_Date.AddMonths(-1).Month == 1 || _Date.AddMonths(-1).Month == 2)
                                noofmonth = (12 + _Date.AddMonths(-1).Month) - (CommtationNo + 2);                            
                            else if (_Date.AddMonths(-1).Month > 3 && _Date.AddMonths(-1).Month <= 12)
                                noofmonth = _Date.AddMonths(-1).Month - (CommtationNo + 2);                            
                            else
                                noofmonth = 13;
                            
                            int TotalNoofmonthcommutation = noofmonth;
                            // Da Portion
                            if ((DateTime.Today.Year - Item.DOIPPO.Value.Year <= 1) && TotalNoofmonthcommutation <= 12)
                            {
                                NetPen = Convert.ToString((calculatedAmount + (calculatedAmount * Item.LastDa) / 100) + Item.MedicalAllowence - Item.CommutationPensionMonthly);
                                YearlyPension = (Convert.ToDecimal(NetPen) * TotalNoofmonthcommutation);
                                dividevalue = TotalNoofmonthcommutation;
                            }
                            else
                            {
                                NetPen = Convert.ToString((calculatedAmount + (calculatedAmount * Item.LastDa) / 100) + Item.MedicalAllowence - Item.CommutationPensionMonthly);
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

                                if (YearlyPension <= 350000)
                                    _tax = _tax - 2500;
                                
                                _tax = _tax + _tax * CCTax / 100;

                                if (_tax > 0)
                                    _tax = _tax / 12;
                                else
                                    _tax = 0;
                            }
                        }
                    }
                    int ADANEW2 = 0, PensionMonth = 0, ADAmonth = 0, Changeadaarrear = 0, TotalDays = 0, days = 0;  
                    DateTime _dor2 = DateTime.MinValue;
                    
                    // This is for if pension retire but not ppo issue date is greator then 1 and less then 30 .
                    
                    if (Item.BasicPensionStatus.Value == 1)
                    {
                        days = DateTime.DaysInMonth(Item.RetireButNotPPoIssue.Value.Year, Item.RetireButNotPPoIssue.Value.Month);
                        TotalDays = days - Item.RetireButNotPPoIssue.Value.Day;
                        if (TotalDays > 0)
                        {
                            PensionMonth = (12 * (Item.DOIPPO.Value.Year - Item.RetireButNotPPoIssue.Value.Year) + Item.DOIPPO.Value.Month - Item.RetireButNotPPoIssue.Value.Month);
                            _dor2 = Convert.ToDateTime(Item.RetireButNotPPoIssue.Value);
                        }
                        else
                        {
                            PensionMonth = (12 * (Item.DOIPPO.Value.Year - Item.RetireButNotPPoIssue.Value.Year) + Item.DOIPPO.Value.Month - Item.RetireButNotPPoIssue.Value.Month) - 1;
                            DateTime firstDayOfTheMonth = new DateTime(Item.RetireButNotPPoIssue.Value.Year, Item.RetireButNotPPoIssue.Value.Month, 1);
                            _dor2 = Convert.ToDateTime(firstDayOfTheMonth).AddMonths(1);
                        }
                    }
                    else
                        _dor2 = Convert.ToDateTime(Item.RetireButNotPPoIssue.Value);
                    
                                        
                    decimal CALCamount = Convert.ToDecimal(calculatedAmount.ToString());                                                            
                    Decimal TotalArrear = 0;
                    string str = string.Empty;
                    if (Item.IsRevised == 1)
                    {
                        
                        if (Item.LastDa != currentdaRevised)
                        {
                            if (LifeCertificateMonth > 0)
                                ADAmonth = (currentdadateRevised.Year - Item.LastDADate.Value.Year) * 12 + currentdadateRevised.Month - Item.LastDADate.Value.Month;
                            else
                            {
                                str += "a";
                                if (Item.RetireButNotPPoIssue.Value.Month <= 6)
                                    ADAmonth = Item.RetireButNotPPoIssue.Value.Month;
                                else
                                    ADAmonth = Item.RetireButNotPPoIssue.Value.Month - 6;
                            }
                            if (currentdaRevised > Item.LastDa.Value)
                                Changeadaarrear = currentdaRevised - Item.LastDa.Value;
                            else
                                Changeadaarrear = currentdaRevised;

                            TotalArrear = Math.Round(Convert.ToDecimal((CALCamount * Changeadaarrear) / 100), MidpointRounding.AwayFromZero) * ADAmonth;

                            str += "Ada Month " + ADAmonth + "Calc Amount" + CALCamount + "Changead aarrear" + Changeadaarrear + "Total Arrear" + TotalArrear + "Life Certificate Month" + LifeCertificateMonth;
                        }
                    }
                    else
                    {
                        if (Item.LastDa != currentda)
                        {
                            if (LifeCertificateMonth > 0)
                                ADAmonth = (currentdadate.Year - Item.LastDADate.Value.Year) * 12 + currentdadate.Month - Item.LastDADate.Value.Month;
                            else
                            {
                                if (Item.RetireButNotPPoIssue.Value.Month <= 6)                                
                                    ADAmonth = Item.RetireButNotPPoIssue.Value.Month;                                
                                else                                
                                    ADAmonth = Item.RetireButNotPPoIssue.Value.Month - 6;                                    
                            }
                            TotalArrear = Math.Round(Convert.ToDecimal((CALCamount * Changeadaarrear) / 100), MidpointRounding.AwayFromZero) * ADAmonth;
                        }
                    }
                    ViewBag.DOr = str;
                    int counter = 0;
                    string CurPPovalue = string.Empty;
                    int PPOExist = 0;
                    if (month > 0)
                    {
                        //for (int m = 0; m < PensionRound; m++)
                        //{
                        if (PensionMonth == 0 && LifeCertificateMonth > 0)
                            PensionMonth = LifeCertificateMonth;
                        else if (PensionRound > 0 && PensionMonth == 0)
                            PensionMonth = PensionRound;


                        decimal _taxValue = _tax;
                        for (int j = 0; j < PensionMonth; j++)
                        {
                            if (LifeCertificateMonth > 0)
                                _dor2 = Item.LifeStartDate.Value.AddMonths(j);

                            string dastartdate = "01/01/" + _dor2.Year;
                            string dasMiddate = "07/01/" + _dor2.Year;
                            DateTime _dastartdate = Convert.ToDateTime(dastartdate);
                            DateTime _dasMiddate = Convert.ToDateTime(dasMiddate);
                            DateTime ADADate = DateTime.MinValue;

                            if (Item.IsRevised == 1)
                            {
                                
                                                            
                                var DA = CF.GetRevisedda(_dor2, Convert.ToInt32(Item.BasicPensionStatus));
                                var DAOLD = CF.GetDA(_dor2, Convert.ToInt32(Item.BasicPensionStatus));

                                int i = 0;                                
                                if (DA.Count() > 0)
                                {
                                    // if Date of retire after may 2018 then da will get from tbldarevised
                                    if (_dor2 >= RevisedDaDateDA)
                                    {
                                        foreach (var item in DA)
                                        {
                                            if (DA.Count() > 1)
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
                                    else
                                    {
                                        // date of retire is back of may 2018
                                        foreach (var item in DAOLD)
                                        {
                                            if (DA.Count() > 1)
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
                                        }
                                    }
                                }
                            }
                            else
                            {
                                var DA = from daitem in PE.tblDas
                                         where LifeCertificateMonth>0?daitem.Active == 1: daitem.DateOfRate.Value.Year == _dor2.Year
                                         select daitem;

                                if (LifeCertificateMonth > 0)
                                    _dor2 = Item.LifeStartDate.Value.AddMonths(j);


                                int i = 0;
                                if (DA.Count() > 0)
                                {
                                    foreach (var item in DA)
                                    {
                                        if (DA.Count() > 1)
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

                            if (Item.IsRevised != 1) {
                                if (ADANEW2 == 0)
                                    ADANEW2 = Item.LastDa.Value;                                
                            }                                                     
                            PensionRollModel PRMNEW2 = new PensionRollModel();                            
                            if (Item.IsRevised == 1)
                            {
                                if (Item.POC != 3)
                                {
                                    if (_dor2 >= RevisedDaDateDA)                                    
                                        calculatedAmount = Item.RevisedPension.Value;                                    
                                    else                                    
                                        calculatedAmount = Item.BasicPension.Value;

                                    familypension = 0;
                                }
                                else
                                {
                                    if (_dor2 >= RevisedDaDateDA && _dor2 < Item.BasicPensionEndDate)
                                    {
                                        calculatedAmount = Item.RevisedPension.Value;
                                        familypension = 1;
                                    }
                                    else if (_dor2 < Item.BasicPensionEndDate)
                                    {
                                        calculatedAmount = Item.BasicPension.Value;
                                        familypension = 1;
                                    }
                                    else if (_dor2 < RevisedDaDateDA && _dor2>Item.BasicPensionEndDate)
                                    {
                                        calculatedAmount = Item.FamilyPension.Value;
                                        familypension = 1;
                                    }
                                    else
                                    {
                                        calculatedAmount = Item.FamilyPensionRevised.Value;
                                        familypension = 1;
                                    }
                                }
                            }
                            if (TotalDays > 0)
                            {
                                decimal calc = (calculatedAmount * TotalDays) / days;
                                PRMNEW2.ADAAmount = Convert.ToString(Math.Round((calc * ADANEW2) / 100, MidpointRounding.AwayFromZero));
                            }
                            else
                                PRMNEW2.ADAAmount = Convert.ToString(Math.Round((calculatedAmount * ADANEW2) / 100, MidpointRounding.AwayFromZero));
                            string adarrear = "0";
                            if (j == PensionMonth - 1)
                            {
                                PRMNEW2.ADAArrear = "0";
                                adarrear = TotalArrear.ToString();
                            }
                            else
                                PRMNEW2.ADAArrear = "0";

                            PRMNEW2.Revised = Item.IsRevised == 1 ? "Revised" : "Not Revised";
                            if (TotalDays > 0)
                            {
                                PRMNEW2.BasicPension = familypension == 0 ? Convert.ToString(Math.Round(Convert.ToDecimal((calculatedAmount * TotalDays) / days), MidpointRounding.AwayFromZero)) : "0";
                                PRMNEW2.familyPension = familypension == 1 ? Convert.ToString(Math.Round(Convert.ToDecimal((calculatedAmount * TotalDays) / days), MidpointRounding.AwayFromZero)) : "0";
                            }
                            else {
                                PRMNEW2.BasicPension = familypension == 0 ? Convert.ToString(Math.Round(Convert.ToDecimal(calculatedAmount), MidpointRounding.AwayFromZero)) : "0";
                                PRMNEW2.familyPension = familypension == 1 ? Convert.ToString(Math.Round(Convert.ToDecimal(calculatedAmount), MidpointRounding.AwayFromZero)) : "0";
                            }
                            
                            if(PPOExist==0)
                            {
                                CurPPovalue = PPOExistInpensionRole(Item.PPOID);
                                PRMNEW2.CurrentPPO= PPOExistInpensionRole(Item.PPOID);
                                PPOExist=1;
                            }
                            else if (CurPPovalue=="5")
                                PRMNEW2.CurrentPPO = "5";
                            
                            if (Item.Relation > 0)
                                PRMNEW2.designation = CommanFunction.Relation(Item.Relation) + " of " + Item.Name;                            
                            else
                                PRMNEW2.designation = Item.POC == 3 ? "wife/Husband Of :" + Item.Name : Item.Designation;
                            
                            PRMNEW2.DCRGArrear = PRMNEW2.DCRG=PRMNEW2.TotalCommutation=PRMNEW2.LTCAmount= "0";                            
                            PRMNEW2.DCOconcern = Item.DDOConcern;
                            PRMNEW2.Reminder = Item.Reminder;
                            decimal MedicalAllowence = 0;
                            if (Item.ISMedicalAllowence == 1)
                            {
                                if (Convert.ToInt32(Item.MedicalAllowence) > 0)
                                    MedicalAllowence = Convert.ToInt32(Item.MedicalAllowence);
                                else if (_dor2 >= validamay)
                                    MedicalAllowence = 1000;
                                else
                                    MedicalAllowence = 500;
                                
                            }

                            if (Item.Share > 0)
                            {
                                Decimal TotalAmount = (Convert.ToDecimal(MedicalAllowence) * Convert.ToDecimal(Item.Share)) / 100;
                                PRMNEW2.MedicalAllowence = TotalDays > 0 ? Convert.ToString(Math.Round((TotalAmount * TotalDays / days), MidpointRounding.AwayFromZero)) : Convert.ToString(Math.Round(TotalAmount, MidpointRounding.AwayFromZero));
                            }
                            else
                                PRMNEW2.MedicalAllowence = TotalDays > 0 ? Convert.ToString(Math.Round((Convert.ToDecimal(MedicalAllowence * TotalDays) / days), MidpointRounding.AwayFromZero)) : Convert.ToString(Math.Round(Convert.ToDecimal(MedicalAllowence), MidpointRounding.AwayFromZero));
                            
                            PRMNEW2.Name = PensionerName;
                            //if (TotalDays > 0)
                            //    PRMNEW2.Netpension = Convert.ToString(Math.Round(((calculatedAmount * TotalDays) / days + ((calculatedAmount * TotalDays) / days * ADANEW2) / 100), MidpointRounding.AwayFromZero) + Convert.ToDecimal(PRMNEW2.MedicalAllowence) + Convert.ToDecimal(PRMNEW2.DCRG) + Convert.ToDecimal(PRMNEW2.TotalCommutation) + Convert.ToDecimal(PRMNEW2.LTCAmount) + Convert.ToDecimal(PRMNEW2.OtherArrear) + Convert.ToDecimal(PRMNEW2.DCRGArrear) + Convert.ToDecimal(PRMNEW2.ADAArrear));                            
                            //else
                            //    PRMNEW2.Netpension = Convert.ToString(Math.Round((calculatedAmount + (calculatedAmount * ADANEW2) / 100), MidpointRounding.AwayFromZero) + Convert.ToDecimal(PRMNEW2.MedicalAllowence) + Convert.ToDecimal(PRMNEW2.DCRG) + Convert.ToDecimal(PRMNEW2.TotalCommutation) + Convert.ToDecimal(PRMNEW2.LTCAmount) + Convert.ToDecimal(PRMNEW2.OtherArrear) + Convert.ToDecimal(PRMNEW2.DCRGArrear) + Convert.ToDecimal(PRMNEW2.ADAArrear));


                            if (TotalDays > 0)
                                PRMNEW2.Netpension = Convert.ToString(Math.Round(((calculatedAmount * TotalDays) / days + ((calculatedAmount * TotalDays) / days * ADANEW2) / 100), MidpointRounding.AwayFromZero) + Convert.ToDecimal(PRMNEW2.MedicalAllowence) + Convert.ToDecimal(PRMNEW2.DCRG) + Convert.ToDecimal(PRMNEW2.TotalCommutation) + Convert.ToDecimal(PRMNEW2.LTCAmount) + Convert.ToDecimal(PRMNEW2.OtherArrear) + Convert.ToDecimal(PRMNEW2.DCRGArrear) + Convert.ToDecimal(adarrear));
                            else
                                PRMNEW2.Netpension = Convert.ToString(Math.Round((calculatedAmount + (calculatedAmount * ADANEW2) / 100), MidpointRounding.AwayFromZero) + Convert.ToDecimal(PRMNEW2.MedicalAllowence) + Convert.ToDecimal(PRMNEW2.DCRG) + Convert.ToDecimal(PRMNEW2.TotalCommutation) + Convert.ToDecimal(PRMNEW2.LTCAmount) + Convert.ToDecimal(PRMNEW2.OtherArrear) + Convert.ToDecimal(PRMNEW2.DCRGArrear) + Convert.ToDecimal(adarrear));


                            PRMNEW2.PPONumber = Item.PPOID.ToString();
                            PRMNEW2.RecoveryAmount = Convert.ToString(Math.Round(Convert.ToDecimal(Item.RecoveryAmount == null ? 0 : Item.RecoveryAmount), MidpointRounding.AwayFromZero));
                            PRMNEW2.Taxamount = Math.Round(_tax, MidpointRounding.AwayFromZero).ToString();

                            if (LifeCertificateMonth > 0)                            
                                PRMNEW2.commutationAmount = Convert.ToString(Item.CommutationPensionMonthly);                            
                            else
                            {
                                PRMNEW2.commutationAmount = "0";
                                if (Item.ISBankPPO == 1 && _Date > Item.CommutationStartDate)
                                    PRMNEW2.commutationAmount = Convert.ToString(Item.CommutationPensionMonthly);
                            }

                            PRMNEW2.DOR = CommanFunction.CheckNullDate(Convert.ToDateTime(Item.DOR));
                            PRMNEW2.DOE = CommanFunction.CheckNullDate(Convert.ToDateTime(Item.DOE));
                            PRMNEW2.VoluntaryDate = CommanFunction.CheckNullDate(Convert.ToDateTime(Item.VoluntaryRetirementdate));
                            PRMNEW2.Compulsorydate = CommanFunction.CheckNullDate(Convert.ToDateTime(Item.RetirementTypedate));
                            PRMNEW2.OtherArrear = "0";
                            PRMNEW2.BankName = _BankName;
                            PRMNEW2.BasicPensionStatus = Item.BasicPensionStatus.Value;
                            PRMNEW2.AccountNO =  "`" + AccountNo;                            
                            DateTime LifeStartDate = DateTime.MinValue;
                            // 1-Regular Pension
                            // 2-Ltc Pension
                            // 4- Life Certificate
                            // 5- DCRG
                            // 6- Commutation
                            // 7-Previous
                            int _pensionStatus = 7;
                            if (j == PensionMonth - 1)
                            {
                                if (TotalDays > 0)                                
                                    RemarksNew = _dor2.AddDays(1).ToString("dd/MM/yyyy") + " To " + days + "/" + _dor2.Month + "/" + _dor2.Year;                                                                    
                                else
                                {
                                    if (LifeCertificateMonth > 0)
                                    {
                                        LifeStartDate = Item.LifeStartDate.Value.AddMonths(j);
                                        RemarksNew = LifeStartDate.ToString("MMM") + " - " + LifeStartDate.Year + " Month Pension Reason Life Certificate";
                                        _pensionStatus = 4;
                                    }
                                    else
                                    {
                                        RemarksNew = _dor2.ToString("MMM") + " - " + _dor2.Year;
                                     //   _pensionStatus = 1;
                                    }
                                }                                                                                                    
                            }
                            else
                            {
                                if (LifeCertificateMonth > 0)
                                {
                                    LifeStartDate = Item.LifeStartDate.Value.AddMonths(j);
                                    RemarksNew = LifeStartDate.ToString("MMM") + " - " + LifeStartDate.Year + " Month Pension Reason Life Certificate";
                                    _pensionStatus = 4;
                                }
                                else
                                {
                                    if (TotalDays > 0)                                    
                                        RemarksNew = _dor2.AddDays(1).ToString("dd/MM/yyyy") + " To " + days + "/" + _dor2.Month + "/" + _dor2.Year;                                    
                                    else                                    
                                        RemarksNew = _dor2.ToString("MMM") + " - " + _dor2.Year;                                     
                                }                                
                            }
                            PRMNEW2.Revised = Item.IsRevised == 1 ? "Revised" : "Not Revised";
                            PRMNEW2.Remarks = RemarksNew + ", with " + ADANEW2 + " DA";                            
                            PRMNEW2.TotalAmount = Convert.ToString(Convert.ToDecimal(PRMNEW2.Netpension) - (Convert.ToDecimal(PRMNEW2.Taxamount) + Convert.ToDecimal(PRMNEW2.RecoveryAmount) + Convert.ToDecimal(PRMNEW2.commutationAmount)));
                            PRMNEW2.IFSCCode = IFSCCODe;
                            PRMNEW2.PensionStatus = _pensionStatus;
                            PRMNEW2.Month = _pensionStatus == 4 ? LifeStartDate.Month : _dor2.Month;
                            PRMNEW2.year = _pensionStatus == 4 ? LifeStartDate.Year : _dor2.Year;                                                        
                            PRMNEW2.Srno = srno + "-" + ChangeRoman.ToRoman(j + 1);
                            PRMNEW2.BasicPensionEndDate = Item.POC == 3 ? Convert.ToString(Item.BasicPensionEndDate) : string.Empty;
                            PRMNEW2.panNo = Item.POC == 3 ? Item.WifePanNumber: Item.PanNo;
                            PRMNEW2.POC =  Item.POC.Value;
                            PRMNEW2.DOB = CommanFunction.CheckNullDate(Item.DOB.Value);
                            if (Item.POC == 3)
                            {
                                PRMNEW2.WifePanNo = Item.WifePanNumber;
                                PRMNEW2.WifeDOB = CommanFunction.CheckNullDate(Item.DOBWife);
                            }
                            _PensionRollModel.Add(PRMNEW2);
                            _dor2 = _dor2.AddMonths(1);
                            counter++;
                            TotalDays = 0;
                        }                    
                    }
                    srno++;
                }
            }
                ViewData["PensionRoll"] = _PensionRollModel;
                TempData["PensionRoll"] = _PensionRollModel;
            }
            #endregion 
            #region LTC
            else if (InsertType == 2)
            {
                
                    var _PensionRoll = from _pension in PE.tbluserdetails
                                       from rt in PE.tblLtcs.Where(l => l.PPONumber == _pension.PPOID ).DefaultIfEmpty()                                      
                                       from Re in PE.tblRelativeDetails.Where(m => m.PPONUMBER == _pension.PPOID).DefaultIfEmpty()
                                       where rt.LTCDate.Value.Month == month && rt.LTCDate.Value.Year == year2 && rt.Status == 1 && _pension.IsPensionallow == 1 && _pension.DOIPPO < _Date && _pension.BankName == (Bankname == "0" ? _pension.BankName : Bankname)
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
                                           LTCStatus = rt.Status,
                                           LTCDate = rt.CreatedDate,
                                           LTCPeriod=rt.LTCPeriod,
                                           LTCTax = rt.LTCTax,                                           
                                           _pension.DOB,                                                                                                                                 
                                           _pension.DOR,                                           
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
                                           _pension.DateOfRestoration,
                                           _pension.BankName,
                                           _pension.AccountNo,
                                           _pension.CommutationStatus,
                                           _pension.IFSCCODE,
                                           _pension.PanNo,                                           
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
                                           _pension.IsRevised,
                                           _pension.Reminder
                                       };

                    List<PensionRollModel> _PensionRollModel = new List<PensionRollModel>();
                    PensionNewSystemEntities PR = new PensionNewSystemEntities();
                    int srno = 1;
                    foreach (var Item in _PensionRoll)
                    {                        
                            decimal calculatedAmount = 0;
                            int familypension = 0;
                            string PensionerName = string.Empty, _BankName = string.Empty, AccountNo = string.Empty, PanNo = string.Empty, IFSCCODe = string.Empty;                            
                            if (String.IsNullOrEmpty(Item.RelativeName))
                            {
                                if (Item.POC == 3 && _Date > Item.BasicPensionEndDate)
                                {
                                    calculatedAmount = Item.NetFamilyPension.Value;                                    
                                    familypension = 1;
                                }
                                else                                
                                    calculatedAmount = Item.NetPension.Value;                                    
                                
                                PensionerName = Item.POC == 3 ? Item.WifeName : Item.Name;

                                _BankName = Item.BankName;
                                AccountNo = Convert.ToString(Item.AccountNo) == string.Empty ? string.Empty : "`" + Item.AccountNo;
                                PanNo = Item.PanNo;
                                IFSCCODe = Item.IFSCCODE;                                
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
                            }

                            if (Item.Status == 1)
                            {
                                PensionerName = Item.RelativeName;
                                _BankName = Item.RBankName;
                                AccountNo = Item.RAccountNo;
                                PanNo = Item.RPanno;
                                IFSCCODe = Item.RIFSCCODE;                                
                            }

                            String NetPen = string.Empty;                                                                                                                
                                PensionRollModel PRM = new PensionRollModel();                                
                            decimal LastDa=CF.Getlastda(Convert.ToInt32(Item.IsRevised));
                            PRM.ADAAmount = Convert.ToString(Math.Round(Convert.ToDecimal((calculatedAmount * LastDa) / 100), MidpointRounding.AwayFromZero));
                            PRM.Revised = Item.IsRevised == 1 ? "Revised" : "Not Revised";
                                PRM.BasicPension = Item.POC == 3 ? "0" : calculatedAmount.ToString();
                                PRM.familyPension = Item.POC == 3 ? calculatedAmount.ToString() : "0";
                                PRM.Reminder = Item.Reminder;
                                PRM.Taxamount = Convert.ToString(Item.LTCTax);
                                PRM.CurrentPPO = CommanFunction.GetCurrentPPOValue(Item.DOIPPO.Value, _Date);                                
                                if (Item.Relation > 0)                                
                                    PRM.designation = CommanFunction.Relation(Item.Relation) + " of " + Item.Name;                                
                                else
                                    PRM.designation = Item.POC == 3 ? "wife/Husband Of :" + Item.Name : Item.Designation;
                                 
                                PRM.DCOconcern = Item.DDOConcern;
                                PRM.DOR = CommanFunction.CheckNullDate(Convert.ToDateTime(Item.DOR));
                                PRM.DOE = CommanFunction.CheckNullDate(Convert.ToDateTime(Item.DOE));
                                PRM.VoluntaryDate = CommanFunction.CheckNullDate(Convert.ToDateTime(Item.VoluntaryRetirementdate));
                                PRM.Compulsorydate = CommanFunction.CheckNullDate(Convert.ToDateTime(Item.RetirementTypedate));
                                PRM.Name = PensionerName;
                                PRM.Netpension = Convert.ToString(Math.Round(Convert.ToDecimal(((calculatedAmount + (calculatedAmount * LastDa) / 100)))));//+ Convert.ToDecimal(PRM.MedicalAllowence) + Convert.ToDecimal(PRM.DCRG) + Convert.ToDecimal(PRM.TotalCommutation) + Convert.ToDecimal(PRM.LTCAmount) + Convert.ToDecimal(PRM.OtherArrear) + Convert.ToDecimal(PRM.DCRGArrear) + Convert.ToDecimal(PRM.ADAArrear))), MidpointRounding.AwayFromZero));
                                PRM.PPONumber = Item.PPOID.ToString();
                                PRM.ADAArrear = PRM.DCRG = PRM.DCRGArrear = PRM.TotalCommutation = PRM.LTCAmount = PRM.MedicalAllowence = PRM.OtherArrear = PRM.commutationAmount = PRM.RecoveryAmount = "0";// Convert.ToString(Math.Round(Convert.ToDecimal(Item.RecoveryAmount == null ? 0 : Item.RecoveryAmount), MidpointRounding.AwayFromZero));                                
                                PRM.BankName = _BankName;
                                PRM.AccountNO = AccountNo;
                                PRM.TotalAmount = Convert.ToString(Convert.ToDecimal(PRM.Netpension) - (Convert.ToDecimal(PRM.Taxamount) + Convert.ToDecimal(PRM.RecoveryAmount) + Convert.ToDecimal(PRM.commutationAmount)));
                                int _pensionStatus = 0;
                                PRM.Remarks = "LTC Period - " + Convert.ToString(Item.LTCPeriod) + "With da - " + LastDa;
                                PRM.Month = month;
                                PRM.year = year2;
                                PRM.BasicPensionStatus = Item.BasicPensionStatus.Value;
                                PRM.IFSCCode = IFSCCODe;
                                PRM.panNo = PanNo;
                                PRM.PensionStatus = _pensionStatus;
                                PRM.BasicPensionEndDate = Item.POC == 3 ? Convert.ToString(Item.BasicPensionEndDate) : string.Empty;
                                PRM.Srno = srno.ToString();
                                _PensionRollModel.Add(PRM);                                                            
                        
                        srno++;                    
                    }
                        
                    ViewData["PensionRoll"] = _PensionRollModel;
                    TempData["PensionRoll"] = _PensionRollModel;
            }
            #endregion            
            #region Other Arrear
            else if (InsertType == 3)
            {

                var _PensionRoll = from _pension in PE.tbluserdetails                                   
                                   from OT in PE.tblOtherArrears.Where(x =>  x.PPONumber == _pension.PPOID ).DefaultIfEmpty()
                                   where OT.Status == 1 && OT.ArrearDate.Value.Month == month && OT.ArrearDate.Value.Year == year2 && _pension.IsPensionallow == 1 && _pension.DOIPPO < _Date && _pension.BankName == (Bankname == "0" ? _pension.BankName : Bankname)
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
                                       OtherArrearstatus = OT.Status,
                                       Otherarrear = OT.ArrearAmount,
                                       OtherArrearDate = OT.ArrearDate,                                       
                                       ArrearTax=OT.ArrearTax,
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
                                       _pension.ISBankPPO,                                                                                                                                                                                                                                          
                                       _pension.IsCumatationPension,                                       
                                       _pension.IsRevised,
                                       _pension.Reminder
                                   };

                List<PensionRollModel> _PensionRollModel = new List<PensionRollModel>();
                PensionNewSystemEntities PR = new PensionNewSystemEntities();
                int srno = 1;
                foreach (var Item in _PensionRoll)
                {
                    int familypension = 0; 
                    if (Item.OtherArrearstatus == 1)
                    {                                                
                        String NetPen = string.Empty,PensionerName = string.Empty,AccountNo = string.Empty;                         
                            if (Item.POC == 3 && _Date > Item.BasicPensionEndDate)                                                        
                                familypension = 1;                                
                        
                            PensionerName = Item.POC == 3 ? Item.WifeName : Item.Name;
                            AccountNo = Convert.ToString(Item.AccountNo) == string.Empty ? string.Empty : "`" + Item.AccountNo;
                            
                        PensionRollModel PRM = new PensionRollModel();                                               
                        PRM.OtherArrear = Item.Otherarrear.Value.ToString();
                                                
                        //if (Item.DOIPPO.Value.Month == _Date.AddMonths(-1).Month && Item.DOIPPO.Value.Year == _Date.AddMonths(-1).Year)
                        //    PRM.CurrentPPO = "1";
                        //else
                        //    PRM.CurrentPPO = "0";

                        PRM.CurrentPPO = CommanFunction.GetCurrentPPOValue(Item.DOIPPO.Value, _Date);

                        PRM.ADAArrear = PRM.ADAAmount = PRM.familyPension = PRM.BasicPension = PRM.RecoveryAmount = PRM.DCRGArrear = PRM.DCRG = PRM.TotalCommutation = PRM.LTCAmount = PRM.commutationAmount = PRM.MedicalAllowence = "0";                        
                        PRM.designation = Item.POC == 3 ? "wife/Husband Of :" + Item.Name : Item.Designation;                        
                        PRM.DCOconcern = Item.DDOConcern;

                        PRM.DOR = CommanFunction.CheckNullDate(Item.DOR.Value); //Convert.ToDateTime(Item.DOR).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.DOR).ToString("dd/MM/yyyy");
                        PRM.DOE = CommanFunction.CheckNullDate(Item.DOE.Value);// Convert.ToDateTime(Item.DOE).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.DOE).ToString("dd/MM/yyyy");
                        PRM.VoluntaryDate = CommanFunction.CheckNullDate(Item.VoluntaryRetirementdate.Value);// Convert.ToDateTime(Item.VoluntaryRetirementdate).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.VoluntaryRetirementdate).ToString("dd/MM/yyyy");
                        PRM.Compulsorydate = CommanFunction.CheckNullDate(Item.RetirementTypedate.Value);// Convert.ToDateTime(Item.RetirementTypedate).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.RetirementTypedate).ToString("dd/MM/yyyy");
                                                
                        PRM.Name = PensionerName;
                        PRM.Netpension = Item.Otherarrear.Value.ToString();

                        PRM.PPONumber = Item.PPOID.ToString();                         
                        PRM.Taxamount =  (Math.Round(Item.ArrearTax.Value, MidpointRounding.AwayFromZero)).ToString();

                        PRM.BankName = Item.BankName;
                        PRM.AccountNO = AccountNo;
                        PRM.TotalAmount = Convert.ToString(Convert.ToDecimal(PRM.Netpension) - (Convert.ToDecimal(PRM.Taxamount)));
                        int _pensionStatus = 0;
                        PRM.Remarks = "Arrear Date - " + Item.OtherArrearDate.ToString();
                        PRM.Month = month;
                        PRM.year = year2;
                        PRM.BasicPensionStatus = Item.BasicPensionStatus.Value;
                        PRM.IFSCCode = Item.IFSCCODE;
                        PRM.panNo = Item.PanNo;
                        PRM.PensionStatus = _pensionStatus;
                        PRM.Reminder = Item.Reminder;
                        PRM.BasicPensionEndDate = Item.POC == 3 ? Convert.ToString(Item.BasicPensionEndDate) : string.Empty;
                        PRM.Srno = srno.ToString();
                        _PensionRollModel.Add(PRM);                              
                    }
                    srno++;
                }
                ViewData["PensionRoll"] = _PensionRollModel;
                TempData["PensionRoll"] = _PensionRollModel;
            }
            #endregion
            GetPreviosPPO();
            FillBank();   
            return View();
        }

        void FillBank()
        {
            var Bank = PE.BankMasters.ToList();
            ViewBag.Bank = Bank;
        }

        void FillPPOStatus(string itemValue)
        {
            List<SelectListItem> items = new List<SelectListItem>();
            var Bank = PE.App_Settings.ToList().Where(x => x.AppKey == "PPO_Status").FirstOrDefault().Value;
            string[] ppoarr = Bank.ToString().Split(',');
            foreach (var item in ppoarr)
            {
                if (itemValue == item.ToString().Split(':')[0].ToString())
                {
                    items.Add(new SelectListItem { Text = item.ToString().Split(':')[1].ToString(), Value = item.ToString().Split(':')[0].ToString(), Selected = true });
                }
                else
                {
                    items.Add(new SelectListItem { Text = item.ToString().Split(':')[1].ToString(), Value = item.ToString().Split(':')[0].ToString() });
                }
                
            }
            ViewBag.PPOStatus = items;
        }

        public int saving(String PPONumber, decimal SavingAmount, string FromDate, string Todate)
        {            
            Int32 save = 0;
            if (!String.IsNullOrEmpty(PPONumber))
            {
                DateTime _fromdate = CommanFunction.GetDate(FromDate);// Convert.ToDateTime(DateTime.ParseExact(FromDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
                DateTime _Todate = CommanFunction.GetDate(Todate);// Convert.ToDateTime(DateTime.ParseExact(Todate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));

                tbluserdetail ud = CF.GetPPODetailByPPONo(PPONumber);
                ud.SavingAmount = SavingAmount;
                ud.SavingFromdate = _fromdate;
                ud.SavingTodate = _Todate;
                ud.IsSavingAllow = 1;
                PE.SaveChanges();
                save = 1;
            }
            return save;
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

        public int FinalSave(String Date,string BankName, int InsertType)
        {
            DateTime _Date = Convert.ToDateTime(DateTime.ParseExact(Date, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            int month = 0;
            int year = 0;
            int returnvalue = 0;
            if (InsertType < 2)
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
                        nmt.Name = li.name;
                        nmt.CreatedDate = li.CreatedDate;
                        nmt.NetAmount = li.Netamount;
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
                    int count = 0, count2 = 0;                    
                    tblPensionRoleSaveMonth _tblPensionRoleSaveMonth = new tblPensionRoleSaveMonth();
                    _tblPensionRoleSaveMonth.InsertYear = year;
                    _tblPensionRoleSaveMonth.InsertMonth = month;
                    _tblPensionRoleSaveMonth.InsertType = InsertType;
                    PE.AddTotblPensionRoleSaveMonths(_tblPensionRoleSaveMonth);
                    PE.SaveChanges();

                    CompletePensionRoll();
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
                        PRM.FamilyPension = Convert.ToDecimal(Item.familyPension==""?"0":Item.familyPension);
                        PRM.PanNO = Item.panNo;
                        PRM.POC = Item.POC;
                        PRM.DOB = Item.DOB;
                        if (Item.POC == 3)
                        {
                         
                            PRM.WifeDOB = CommanFunction.ConvertStringToDate(Item.WifeDOB);
                            PRM.WifePanNo = Item.WifePanNo;
                        }
                        PE.AddTotblPensionRoles(PRM);

                        if (month == 6 || month == 12)
                        {
                            if (count2 == 0)                            
                                UPdatelastDaDate(month, year);
                            
                            count2++;
                        }
                        if (Convert.ToDecimal(Item.RecoveryAmount) > 0)
                            UPdateRecovery(Convert.ToString(Item.PPONumber), Convert.ToDecimal(Item.RecoveryAmount));

                        if (Item.BasicPensionStatus == 1)
                            UpdateBasicPensionStatus(Convert.ToString(Item.PPONumber));

                        if (Item.PensionStatus == 4 && Item.BasicPensionStatus != 1)
                        {
                            con = new SqlConnection(str);
                            try
                            {
                                if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                                    con.Open();

                                cmd = new SqlCommand("Proc_UPdatePensionStop", con);
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.CommandTimeout = Int32.MaxValue;
                                cmd.Parameters.AddWithValue("@PPO", Item.PPONumber);
                                cmd.Parameters.AddWithValue("@PensionStop", Item.PensionStatus);
                                object obj = cmd.ExecuteScalar();
                            }
                            catch (Exception ex)
                            {

                            }
                            finally
                            {
                                con.Close();
                            }
                        }
                    }
                    PE.SaveChanges();
                    returnvalue = 1;
                }
            }
            else if (InsertType >1)
            {
                string PPONumber = string.Empty;
                var _P = TempData["PensionRoll"] as List<PensionRollModel>;
                foreach (var Item in _P)
                {
                    decimal LTCAmount = Convert.ToDecimal(Item.BasicPension == "0" ? Item.familyPension : Item.BasicPension) + Convert.ToDecimal(Item.ADAAmount);
                    tblPensionRole PRM = new tblPensionRole();
                    PRM.AdaAmount = 0;
                    PRM.AdaArrear = Convert.ToDecimal(Item.ADAArrear);
                    PRM.BasicPension = 0;
                    PRM.CreatedDate = DateTime.Now;
                    PRM.DCRGArrear = Convert.ToDecimal(Item.DCRGArrear);
                    PRM.FatherName = Item.designation;
                    PRM.LtcAmount = Convert.ToDecimal(LTCAmount);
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
                    PPONumber = PPONumber + "'"+Item.PPONumber +"'"+ ',';

                    if (InsertType == 2)
                        UpdateLTCStatus(Item.PPONumber);
                    else
                        UpdateOtherArrearStatus(Item.PPONumber);
                }
                PE.SaveChanges();
                
                returnvalue = 1;
            }            
            return returnvalue;
        }

        protected void UpdateLTCStatus(string PPO)
        {
            try
            {
                con = new SqlConnection(str);
                if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                    con.Open();

                cmd = new SqlCommand("Proc_UPdateLTCStop", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = Int32.MaxValue;
                cmd.Parameters.AddWithValue("@PPO", PPO);
                object obj = cmd.ExecuteScalar();
            }
            catch { }
            finally {
                con.Close();
            }
        }

        #region GetlastMonth DRG ,Previous Pension,Life Certificate PPO no
        protected void GetLastMonthPPOList(int month,int Year)
        {
            string ReturnValue=string.Empty;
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
                    PPONolistPrevious=ds.Tables[0].Rows[0][0].ToString().Split(',');

                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0][1].ToString()))
                    PPONolistLIfe=ds.Tables[0].Rows[0][1].ToString().Split(',');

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
                        PPONolistDiffBPFP =  ds.Tables[0].Rows[0][0].ToString().Split(',');
                    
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

        #endregion

        protected void UpdateOtherArrearStatus(string PPO)
        {
            try
            {
            con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();

            cmd = new SqlCommand("Proc_UPdateOtherStop", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            cmd.Parameters.AddWithValue("@PPO", PPO);
            object obj = cmd.ExecuteScalar();
            }
            catch { }
            finally {
                con.Close();
            }
        }

        protected void UPdateDCRGArrearStatus(String PPONumber)
        {
            tbluserdetail R = CF.GetPPODetailByPPONo(PPONumber);
            R.DCRGARREARSTATUS = 1;// 0 by Default and 1 means Amount have been paid.            
            PE.SaveChanges();
        }

        public int CompletePensionRoll()
        {
            int returnstatus = 0;
                var _P = TempData["PensionRoll"] as List<PensionRollModel>;
                foreach (var Item in _P)
                {
                    tblFullPensionRole PRM = new tblFullPensionRole();
                    PRM.AdaAmount = Convert.ToDecimal(Item.ADAAmount);
                    PRM.AdaArrear = Convert.ToDecimal(Item.ADAArrear);
                    PRM.BasicPension = Convert.ToDecimal(Item.BasicPension == "0" ? Item.familyPension : Item.BasicPension);
                    PRM.CreatedDate = DateTime.Now;
                    PRM.DCRGArrear = Convert.ToDecimal(Item.DCRGArrear);
                    PRM.DDOConcern = Item.DCOconcern;
                    PRM.Designation = Item.designation;
                    PRM.DOE = Item.DOE;
                    PRM.DOR = Item.DOR;
                    PRM.IFSC = Item.IFSCCode;
                    PRM.Name = Item.Name;
                    PRM.LtcAmount = Convert.ToDecimal(Item.LTCAmount);
                    PRM.MedicalAllowence = Convert.ToDecimal(Item.MedicalAllowence);
                    PRM.Name = Item.Name;
                    PRM.PanNo = Item.panNo;                    
                    PRM.NetPension = Convert.ToDecimal(Item.Netpension);
                    PRM.OtherArrear = Convert.ToDecimal(Item.OtherArrear);
                    PRM.PaidDate = DateTime.Today.ToString();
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
                    PE.AddTotblFullPensionRoles(PRM);
                }                                
                PE.SaveChanges();
                returnstatus = 1;
                return returnstatus;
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
            tbluserdetail tu = (from _user in PE.tbluserdetails
                                where _user.PPOID == PPONumber
                                select _user).FirstOrDefault();

            tu.BasicPensionStatus = 2;
            PE.SaveChanges();
        }        

        protected void UPdatelastDaDate(int month,int year)
        {
            DateTime Lastdate=DateTime.MinValue;
            if(month==6)            
            Lastdate=Convert.ToDateTime("07/01/"+DateTime.Now.Year);            
            else if(month==12) {
                year = year + 1;
                Lastdate = Convert.ToDateTime("01/01/" + year);
            }
            else if(month==1)            
            Lastdate=Convert.ToDateTime("01/01/"+DateTime.Now.Year);
                        
            foreach(var list in PE.tbluserdetails.Where(x=>x.LastDaStatus==0).ToList())
            {
            list.LastDaStatus=1;
                list.LastDADate=Lastdate;
            }
            PE.SaveChanges();
        }

        protected void UpdateDaAndLastdate(string Da,string Lastdadate)
        {
            foreach (var list in PE.tbluserdetails.ToList())
            {
                list.LastDaStatus = 0;
                list.LastDADate = Convert.ToDateTime(Lastdadate);
                list.LastDa = Convert.ToInt32(Da);
            }
            PE.SaveChanges();
        }

        protected int GetQualifyingServiceOnExpiredate(string DOR, string DOJ,int Slab)
        {
            int qualifyingservice = 0;
            if (!string.IsNullOrEmpty(DOJ) && !string.IsNullOrEmpty(DOR))
            {
                DateTime _DOJ = CommanFunction.ConvertStringToDate(DOJ);// Convert.ToDateTime(DateTime.ParseExact(DOJ, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
                DateTime _DOR = CommanFunction.ConvertStringToDate(DOR); //Convert.ToDateTime(DateTime.ParseExact(DOR, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
                string Checkdate1 = "04-17-2009";
                string Checkdate2 = "08-25-2014";
                DateTime date1 = Convert.ToDateTime(Checkdate1);
                DateTime date2 = Convert.ToDateTime(Checkdate2);
                string[] DOJdate = DOJ.Split('/');
                string[] DORdate = DOR.Split('/');
                int year = 0, Month = 0, day = 0, year2 = 0;                                
                if ((Convert.ToInt32(DORdate[0]) >= Convert.ToInt32(DOJdate[0])) && (Convert.ToInt32(DORdate[1]) >= Convert.ToInt32(DOJdate[1])))
                {
                    year = Convert.ToInt32(DORdate[2]) - Convert.ToInt32(DOJdate[2]);
                    Month = Convert.ToInt32(DORdate[1]) - Convert.ToInt32(DOJdate[1]);
                    day = Convert.ToInt32(DORdate[0]) - Convert.ToInt32(DOJdate[0]);
                }
                else if ((Convert.ToInt32(DORdate[0]) > Convert.ToInt32(DOJdate[0])) && (Convert.ToInt32(DORdate[1]) < Convert.ToInt32(DOJdate[1])))
                {
                    day = Convert.ToInt32(DORdate[0]) - Convert.ToInt32(DOJdate[0]);
                    year = (Convert.ToInt32(DORdate[2]) - 1) - Convert.ToInt32(DOJdate[2]);
                    Month = (Convert.ToInt32(DORdate[1]) + 12) - Convert.ToInt32(DOJdate[1]);
                }
                else if ((Convert.ToInt32(DORdate[0]) < Convert.ToInt32(DOJdate[0])) && (Convert.ToInt32(DORdate[1]) > Convert.ToInt32(DOJdate[1])))
                {
                    year = Convert.ToInt32(DORdate[2]) - Convert.ToInt32(DOJdate[2]);
                    Month = (Convert.ToInt32(DORdate[1]) - 1) - Convert.ToInt32(DOJdate[1]);
                    day = (Convert.ToInt32(DORdate[0]) + 30) - Convert.ToInt32(DOJdate[0]);
                }
                else if ((Convert.ToInt32(DORdate[0]) <= Convert.ToInt32(DOJdate[0])) && (Convert.ToInt32(DORdate[1]) < Convert.ToInt32(DOJdate[1])))
                {
                    if ((Convert.ToInt32(DORdate[0]) == Convert.ToInt32(DOJdate[0])))
                    {
                        day = Convert.ToInt32(DORdate[0]) - Convert.ToInt32(DOJdate[0]);
                    }
                    else
                    {
                        Month = (Convert.ToInt32(DORdate[1]) - 1);
                        day = (Convert.ToInt32(DORdate[0]) + 30) - Convert.ToInt32(DOJdate[0]);
                    }
                    year = (Convert.ToInt32(DORdate[2]) - 1) - Convert.ToInt32(DOJdate[2]);
                    Month = Month + 12 - Convert.ToInt32(DOJdate[1]);
                }

                if (Slab==1)
                {
                    if (year >= 33)
                    {
                        qualifyingservice = 33 * 2;
                        year2 = year * 2;
                    }
                    else if (Month >= 3 && Month <= 8)
                    {
                        year2 = year * 2 + 1;
                        qualifyingservice = year2;
                    }
                    else if (Month >= 9 && Month <= 12)
                    {
                        if (year < 32)
                        {
                            year2 = year * 2 + 2;
                            qualifyingservice = year2;
                        }
                        else
                        {
                            year2 = year * 2 + 1;
                            qualifyingservice = year2;
                        }
                    }
                    else
                    {
                        year2 = year * 2;
                        qualifyingservice = year2;
                    }
                    
                }
                else if (Slab == 2)
                {
                    if (year >= 28)
                    {
                        qualifyingservice = 28 * 2;
                        if (Month >= 3 && Month <= 8)                        
                            year2 = year * 2 + 1;                        
                        else if (Month >= 9 && Month <= 12)                        
                            year2 = year * 2 + 2;                        
                        else                        
                            year2 = year * 2;                        
                    }
                    else if (Month >= 3 && Month <= 8)
                    {
                        year2 = year * 2 + 1;
                        qualifyingservice = year2;
                    }
                    else if (Month >= 9 && Month <= 12)
                    {
                        if (year * 2 + 2 <= 56)
                        {
                            year2 = year * 2 + 2;
                            qualifyingservice = year2;
                        }

                    }
                    else
                    {
                        year2 = year * 2;
                        qualifyingservice = year2;
                    }
                    
                }
                else if (Slab == 3)
                {
                    if (year >= 20)
                    {
                        qualifyingservice = 20 * 2;

                        if (Month >= 3 && Month <= 8)
                        {
                            year2 = year * 2 + 1;
                        }
                        else if (Month >= 9 && Month <= 12)
                        {
                            year2 = year * 2 + 2;
                        }
                        else
                        {
                            year2 = year * 2;
                        }

                    }
                    else if (Month >= 3 && Month <= 8)
                    {
                        year2 = year * 2 + 1;
                        qualifyingservice = year2;
                    }
                    else if (Month >= 9 && Month <= 12)
                    {
                        if (year < 19)
                        {
                            year2 = year * 2 + 2;
                            qualifyingservice = year2;
                        }
                        else
                        {
                            year2 = year * 2 + 2;
                            qualifyingservice = year2;
                        }
                    }
                    else
                    {
                        year2 = year * 2;
                        qualifyingservice = year2;
                    }
                    
                }

            }
            return qualifyingservice;
        }

        public String CalculateQualifyingServiceOnAddservice(string QAFService, string AddService)
        {
            int year = 0;           
            int Month = 0;
            int day = 0;
            string finalQualifyingservice = string.Empty;
            if (!string.IsNullOrEmpty(QAFService) && !string.IsNullOrEmpty(AddService))
            {
                
                string[] _QAFService = QAFService.Split('-');
                string[] _AddService = AddService.Split('-');

                year = Convert.ToInt32(_QAFService[0].ToString()) + Convert.ToInt32(_AddService[0].ToString());
                Month = Convert.ToInt32(_QAFService[1].ToString()) + Convert.ToInt32(_AddService[1].ToString());
                day = Convert.ToInt32(_QAFService[2].ToString()) + Convert.ToInt32(_AddService[2].ToString());

                if (Month > 12 && day > 31)
                {
                    day = day - 31;
                    Month = Month + 1;
                    Month = Month - 12;
                    year = year + 1;
                }
                else if (Month > 12 && day <= 31)
                {
                    Month = Month - 12;
                    year = year + 1;
                }
                else if (day > 31)
                {
                    day = day - 31;
                    Month = Month + 1;
                }
                finalQualifyingservice = year + "-" + Month + "-" + day;                
            }
            return finalQualifyingservice;
        }

        public String CalculationPensionOnVoluntary(string DOJ, string DOV, decimal lastPay, string QFS, string DORiteriment, int ClassType)
        {
            TempData["DCRGStatus"] = null;
            int QualifyingDifference = 0, ADa = 0;                       
            string TotalAmount = string.Empty, Qualifyingservicesss = string.Empty,HalfYearly = string.Empty,DCRG = string.Empty;

            decimal familyPension = 0, RevisedPension = 0, FamilyRevisedPension = 0;                        
            
            if (!string.IsNullOrEmpty(DOJ) && !string.IsNullOrEmpty(DOV))
            {
                DateTime _DOJ = CommanFunction.ConvertStringToDate(DOJ);
                DateTime _DOV = CommanFunction.ConvertStringToDate(DOV);
                DateTime _DODORiteriment = CommanFunction.ConvertStringToDate(DORiteriment);

                if ((_DODORiteriment.Year - _DOV.Year) > 5)
                {
                    int differenceyear = _DODORiteriment.Year - _DOV.Year;
                    differenceyear = differenceyear - 5;
                    string[] _QAFService = QFS.Split('-');
                    QualifyingDifference = Convert.ToInt32(_QAFService[0].ToString()) - differenceyear;
                }                
                string Checkdate1 = "04-17-2009";
                string Checkdate2 = "08-25-2014";
                DateTime date1 = Convert.ToDateTime(Checkdate1);
                DateTime date2 = Convert.ToDateTime(Checkdate2);
                string[] DOJdate = DOJ.Split('/');
                string[] DORdate = DOV.Split('/');
                int year = 0,Month = 0,day = 0;                
                decimal Basicamount = 0;
                if ((Convert.ToInt32(DORdate[0]) >= Convert.ToInt32(DOJdate[0])) && (Convert.ToInt32(DORdate[1]) >= Convert.ToInt32(DOJdate[1])))
                {
                    year = Convert.ToInt32(DORdate[2]) - Convert.ToInt32(DOJdate[2]);
                    Month = Convert.ToInt32(DORdate[1]) - Convert.ToInt32(DOJdate[1]);
                    day = Convert.ToInt32(DORdate[0]) - Convert.ToInt32(DOJdate[0]);
                }
                else if ((Convert.ToInt32(DORdate[0]) > Convert.ToInt32(DOJdate[0])) && (Convert.ToInt32(DORdate[1]) < Convert.ToInt32(DOJdate[1])))
                {
                    day = Convert.ToInt32(DORdate[0]) - Convert.ToInt32(DOJdate[0]);
                    year = (Convert.ToInt32(DORdate[2]) - 1) - Convert.ToInt32(DOJdate[2]);
                    Month = (Convert.ToInt32(DORdate[1]) + 12) - Convert.ToInt32(DOJdate[1]);
                }
                else if ((Convert.ToInt32(DORdate[0]) < Convert.ToInt32(DOJdate[0])) && (Convert.ToInt32(DORdate[1]) > Convert.ToInt32(DOJdate[1])))
                {
                    year = Convert.ToInt32(DORdate[2]) - Convert.ToInt32(DOJdate[2]);
                    Month = (Convert.ToInt32(DORdate[1]) - 1) - Convert.ToInt32(DOJdate[1]);
                    day = (Convert.ToInt32(DORdate[0]) + 30) - Convert.ToInt32(DOJdate[0]);
                }
                else if ((Convert.ToInt32(DORdate[0]) <= Convert.ToInt32(DOJdate[0])) && (Convert.ToInt32(DORdate[1]) < Convert.ToInt32(DOJdate[1])))
                {
                    if ((Convert.ToInt32(DORdate[0]) == Convert.ToInt32(DOJdate[0])))
                    {
                        day = Convert.ToInt32(DORdate[0]) - Convert.ToInt32(DOJdate[0]);
                    }
                    else
                    {
                        Month = (Convert.ToInt32(DORdate[1]) - 1);
                        day = (Convert.ToInt32(DORdate[0]) + 30) - Convert.ToInt32(DOJdate[0]);
                    }
                    year = (Convert.ToInt32(DORdate[2]) - 1) - Convert.ToInt32(DOJdate[2]);
                    Month = Month + 12 - Convert.ToInt32(DOJdate[1]);
                }

                if (_DOV < date1)                
                    Basicamount = (lastPay * QualifyingDifference * 2) / 132;                
                else if (_DOV > date1 && _DOV <= date2)                
                    Basicamount = (lastPay * QualifyingDifference * 2) / 112;                
                else if (_DOV > date2)                
                    Basicamount = (lastPay * QualifyingDifference * 2) / 80;                


                int dcrgstatus = 0;
                string dastartdate = "01/01/" + _DOV.Year;
                string dasMiddate = "07/01/" + _DOV.Year;
                DateTime _dastartdate = Convert.ToDateTime(dastartdate);
                DateTime _dasMiddate = Convert.ToDateTime(dasMiddate);
                DateTime ADADate = DateTime.MinValue;

                var DA = from daitem in PE.tblDas
                         where daitem.DateOfRate.Value.Year == _DOV.Year
                         select daitem;

                int i = 0;
                int _DaCount = DA.Count();
                if (_DaCount > 0)
                {
                    foreach (var item in DA)
                    {
                        if (_DaCount > 1)
                        {
                            if (_DOV >= _dastartdate && _DOV < _dasMiddate)
                            {
                                ADa = item.DaRate.Value;
                                ADADate = item.DateOfRate.Value;
                                break;
                            }
                            if (i == 1)
                            {
                                if (_DOV >= _dasMiddate)
                                {
                                    ADa = item.DaRate.Value;
                                    ADADate = item.DateOfRate.Value;
                                    break;
                                }
                            }
                            i = 1;
                        }
                        else
                        {
                            if (_DOV >= _dastartdate && _DOV < _dasMiddate)
                            {
                                ADa = item.DaRate.Value;
                                ADADate = item.DateOfRate.Value;
                                break;
                            }
                            else
                            {
                                ADa = item.DaRate.Value;
                                ADADate = item.DateOfRate.Value;
                                dcrgstatus = 1;
                                TempData["DCRGStatus"] = dcrgstatus;
                            }                           
                            break;
                        }
                    }
                }
                else
                {
                    int lastyear = _DOV.Year - 1;
                    var DAlast = (from daitem in PE.tblDas
                                  where daitem.DateOfRate.Value.Year == lastyear
                                  orderby daitem.DateOfRate descending
                                  select daitem).Take(1);

                    foreach (var itemNew in DAlast)
                    {
                        ADa = itemNew.DaRate.Value;
                        ADADate = itemNew.DateOfRate.Value;
                        dcrgstatus = 1;
                        TempData["DCRGStatus"] = dcrgstatus;
                    }
                }

                if (ClassType < 3)
                {
                    if ((QualifyingDifference * 2) > 66)
                    {
                        HalfYearly = QualifyingDifference * 2 + "/" + 66;
                        DCRG = Convert.ToString(((lastPay + ((lastPay * ADa) / 100)) * 66) / 4);
                    }
                    else
                    {
                        HalfYearly = QualifyingDifference * 2 + "/" + QualifyingDifference * 2;
                        DCRG = Convert.ToString(((lastPay + ((lastPay * ADa) / 100)) * (QualifyingDifference * 2)) / 4);
                    }    
                }
                else
                {
                    if ((QualifyingDifference * 2) > 70)
                    {
                        HalfYearly = QualifyingDifference * 2 + "/" + 70;
                        DCRG = Convert.ToString(((lastPay + ((lastPay * ADa) / 100)) * 70) / 4);
                    }
                    else
                    {
                        HalfYearly = QualifyingDifference * 2 + "/" + QualifyingDifference * 2;
                        DCRG = Convert.ToString(((lastPay + ((lastPay * ADa) / 100)) * (QualifyingDifference * 2)) / 4);
                    }  
                }

                familyPension = (lastPay * 30) / 100;

                TotalAmount = Convert.ToString(Math.Ceiling(Basicamount));
                TempData["Qualifyingservice"] = QualifyingDifference + "-" + Month + "-" + day;
                TempData["ADA"] = ADa;
                TempData["ADADATE"] = ADADate;

                string Startdate1 = "04-01-2004";
                string EndDate2 = "12-31-2005";
                DateTime Che1 = Convert.ToDateTime(Startdate1);
                DateTime Che2 = Convert.ToDateTime(EndDate2);
                if (_DOV >= Che1 && _DOV <= Che2)
                {
                    RevisedPension = Convert.ToDecimal(TotalAmount) * Convert.ToDecimal(1.506);
                    FamilyRevisedPension = familyPension * Convert.ToDecimal(1.506);
                }
                else if (_DOV < Che1)
                {
                    RevisedPension = Convert.ToDecimal(TotalAmount) * Convert.ToDecimal(2.26);
                    FamilyRevisedPension = familyPension * Convert.ToDecimal(2.26);
                }
                else
                {
                    RevisedPension = 0;
                    FamilyRevisedPension = 0;
                }                
            }
            return TotalAmount + "_" + Convert.ToString(TempData["Qualifyingservice"]) + "_" + HalfYearly + "_" + Math.Round(Convert.ToDecimal(DCRG), MidpointRounding.AwayFromZero).ToString() + "_" + ADa + "_" + Math.Ceiling(familyPension) + "_" + Math.Ceiling(RevisedPension) + "_" + FamilyRevisedPension;
        }

        public String CalculationPensionOnMedicalAndcompulsory(string DOJ, string DORiterementdate, decimal lastPay, int ClassType)
        {
            TempData["DCRGStatus"] = null;

            int ADa = 0,year = 0,qualifyingservice = 0,day = 0,Month = 0;;
            string TotalAmount = string.Empty,Qualifyingservicesss = string.Empty,HalfYearly = string.Empty,DCRG = string.Empty;
            decimal familyPension = 0, FamilyRevisedPension = 0, RevisedPension = 0;            
            if (!string.IsNullOrEmpty(DOJ) && !string.IsNullOrEmpty(DORiterementdate))
            {
                DateTime _DOJ = CommanFunction.ConvertStringToDate(DOJ);//, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
                DateTime _DOR = CommanFunction.ConvertStringToDate(DORiterementdate);//, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
                string Checkdate1 = "04-17-2009";
                string Checkdate2 = "08-25-2014";
                DateTime date1 = Convert.ToDateTime(Checkdate1);
                DateTime date2 = Convert.ToDateTime(Checkdate2);
                string[] DOJdate = DOJ.Split('/');
                string[] DORdate = DORiterementdate.Split('/');                
                decimal Basicamount = 0;
                if ((Convert.ToInt32(DORdate[0]) >= Convert.ToInt32(DOJdate[0])) && (Convert.ToInt32(DORdate[1]) >= Convert.ToInt32(DOJdate[1])))
                {
                    year = Convert.ToInt32(DORdate[2]) - Convert.ToInt32(DOJdate[2]);
                    Month = Convert.ToInt32(DORdate[1]) - Convert.ToInt32(DOJdate[1]);
                    day = Convert.ToInt32(DORdate[0]) - Convert.ToInt32(DOJdate[0]);
                }
                else if ((Convert.ToInt32(DORdate[0]) > Convert.ToInt32(DOJdate[0])) && (Convert.ToInt32(DORdate[1]) < Convert.ToInt32(DOJdate[1])))
                {
                    day = Convert.ToInt32(DORdate[0]) - Convert.ToInt32(DOJdate[0]);
                    year = (Convert.ToInt32(DORdate[2]) - 1) - Convert.ToInt32(DOJdate[2]);
                    Month = (Convert.ToInt32(DORdate[1]) + 12) - Convert.ToInt32(DOJdate[1]);
                }
                else if ((Convert.ToInt32(DORdate[0]) < Convert.ToInt32(DOJdate[0])) && (Convert.ToInt32(DORdate[1]) > Convert.ToInt32(DOJdate[1])))
                {
                    year = Convert.ToInt32(DORdate[2]) - Convert.ToInt32(DOJdate[2]);
                    Month = (Convert.ToInt32(DORdate[1]) - 1) - Convert.ToInt32(DOJdate[1]);
                    day = (Convert.ToInt32(DORdate[0]) + 30) - Convert.ToInt32(DOJdate[0]);
                }
                else if ((Convert.ToInt32(DORdate[0]) <= Convert.ToInt32(DOJdate[0])) && (Convert.ToInt32(DORdate[1]) < Convert.ToInt32(DOJdate[1])))
                {
                    if ((Convert.ToInt32(DORdate[0]) == Convert.ToInt32(DOJdate[0])))
                    {
                        day = Convert.ToInt32(DORdate[0]) - Convert.ToInt32(DOJdate[0]);
                    }
                    else
                    {
                        Month = (Convert.ToInt32(DORdate[1]) - 1);
                        day = (Convert.ToInt32(DORdate[0]) + 30) - Convert.ToInt32(DOJdate[0]);
                    }
                    year = (Convert.ToInt32(DORdate[2]) - 1) - Convert.ToInt32(DOJdate[2]);
                    Month = Month + 12 - Convert.ToInt32(DOJdate[1]);
                }

                if (_DOR < date1)
                {
                    if (year >= 33)                    
                        qualifyingservice = 33;                    
                    else                    
                        qualifyingservice = year;
                    
                    Basicamount = (lastPay * qualifyingservice * 2) / 132;
                }
                else if (_DOR > date1 && _DOR <= date2)
                {
                    if (year >= 28)                    
                        qualifyingservice = 28;                    
                    else                    
                        qualifyingservice = year;
                    
                    Basicamount = (lastPay * qualifyingservice * 2) / 112;
                }
                else if (_DOR > date2)
                {
                    if (year >= 20)                    
                        qualifyingservice = 20;                    
                    else                    
                        qualifyingservice = year;
                    
                    Basicamount = (lastPay * qualifyingservice * 2) / 80;
                }


                int dcrgstatus = 0;
                string dastartdate = "01/01/" + _DOR.Year;
                string dasMiddate = "07/01/" + _DOR.Year;
                DateTime _dastartdate = Convert.ToDateTime(dastartdate);
                DateTime _dasMiddate = Convert.ToDateTime(dasMiddate);
                DateTime ADADate = DateTime.MinValue;

                var DA = from daitem in PE.tblDas
                         where daitem.DateOfRate.Value.Year == _DOR.Year
                         select daitem;

                int i = 0;
                int _DaCount = DA.Count();
                if (_DaCount > 0)
                {
                    foreach (var item in DA)
                    {
                        if (_DaCount > 1)
                        {
                            if (_DOR >= _dastartdate && _DOR < _dasMiddate)
                            {
                                ADa = item.DaRate.Value;
                                ADADate = item.DateOfRate.Value;
                                break;
                            }
                            if (i == 1)
                            {
                                if (_DOR >= _dasMiddate)
                                {
                                    ADa = item.DaRate.Value;
                                    ADADate = item.DateOfRate.Value;
                                    break;
                                }
                            }
                            i = 1;
                        }
                        else
                        {
                            if (_DOR >= _dastartdate && _DOR < _dasMiddate)
                            {
                                ADa = item.DaRate.Value;
                                ADADate = item.DateOfRate.Value;
                                break;
                            }
                            else
                            {
                                ADa = item.DaRate.Value;
                                ADADate = item.DateOfRate.Value;
                                dcrgstatus = 1;
                                TempData["DCRGStatus"] = dcrgstatus;
                            }
                            break;
                        }
                    }
                }
                else
                {
                    int lastyear = _DOR.Year - 1;
                    var DAlast = (from daitem in PE.tblDas
                                  where daitem.DateOfRate.Value.Year == lastyear
                                  orderby daitem.DateOfRate descending
                                  select daitem).Take(1);

                    foreach (var itemNew in DAlast)
                    {
                        ADa = itemNew.DaRate.Value;
                        ADADate = itemNew.DateOfRate.Value;
                        dcrgstatus = 1;
                        TempData["DCRGStatus"] = dcrgstatus;
                    }
                }

                if (ClassType < 3)
                {
                    if ((year * 2) > 66)
                    {
                        HalfYearly = qualifyingservice * 2 + "/" + 66;
                        DCRG = Convert.ToString(((lastPay + ((lastPay * ADa) / 100)) * 66) / 4);
                    }
                    else
                    {
                        HalfYearly = qualifyingservice * 2 + "/" + year * 2;
                        DCRG = Convert.ToString(((lastPay + ((lastPay * ADa) / 100)) * (year * 2)) / 4);
                    }
                }
                else {
                    if ((year * 2) > 70)
                    {
                        HalfYearly = qualifyingservice * 2 + "/" + 70;
                        DCRG = Convert.ToString(((lastPay + ((lastPay * ADa) / 100)) * 70) / 4);
                    }
                    else
                    {
                        HalfYearly = qualifyingservice * 2 + "/" + year * 2;
                        DCRG = Convert.ToString(((lastPay + ((lastPay * ADa) / 100)) * (year * 2)) / 4);
                    }
                }
                familyPension = (lastPay * 30) / 100;


                TotalAmount = Convert.ToString(Math.Ceiling(Basicamount));
                TempData["Qualifyingservice"] = year + "-" + Month + "-" + day;
                TempData["ADA"] = ADa;
                TempData["ADADATE"] = ADADate;

                string Startdate1 = "04-01-2004";
                string EndDate2 = "12-31-2005";
                DateTime Che1 = Convert.ToDateTime(Startdate1);
                DateTime Che2 = Convert.ToDateTime(EndDate2);
                if (_DOR >= Che1 && _DOR <= Che2)
                {
                    RevisedPension = Convert.ToDecimal(TotalAmount) * Convert.ToDecimal(1.506);
                    FamilyRevisedPension = familyPension * Convert.ToDecimal(1.506);
                }
                else if (_DOR < Che1)
                {
                    RevisedPension = Convert.ToDecimal(TotalAmount) * Convert.ToDecimal(2.26);
                    FamilyRevisedPension = familyPension * Convert.ToDecimal(2.26);
                }
                else
                {
                    RevisedPension = 0;
                    FamilyRevisedPension = 0;
                }                 
            }
            return TotalAmount + "_" + Convert.ToString(TempData["Qualifyingservice"]) + "_" + HalfYearly + "_" + Math.Ceiling(Convert.ToDecimal(DCRG)).ToString() + "_" + ADa + "_" + Math.Ceiling(familyPension) + "_" + Math.Ceiling(RevisedPension) + "_" + FamilyRevisedPension;
        }

        protected Decimal GetTaxValue(decimal NetPension,decimal Medicalamount,int Age,int Month,DateTime RetireButNotPPOIssue,DateTime PPOISSUEDate,decimal nextmonthcommutation,decimal nextmonthTotalPension,String PPO,int Isrevised,string Name)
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
                     else {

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
                     taxableamount = taxableamount+ NetPension + (NetPension * ADANEW) / 100 + Medicalamount;                    
                 }
             }

            //nextmonthTotalPension
             decimal ActualAmount = 0;
            decimal Amount = taxableamount-nextmonthcommutation;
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
           _nmts.month=Month;           
           _nmts.ppo = PPO;
           _nmts.name = Name;
           _nmts.Netamount = _taxAmount;
           _nmts.CreatedDate = DateTime.Now;
            _nm.Add(_nmts);                    

            TempData["saveTax"] = _nm;
            return _tax;
        }

        protected Decimal GetTaxValuePrevious(decimal NetPension, decimal Medicalamount, int Age, int Month, DateTime RetireButNotPPOIssue, DateTime PPOISSUEDate, decimal nextmonthcommutation, decimal nextmonthTotalPension, String PPO, int Isrevised,string Name)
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
                        if (_DaCount == 0)
                        {
                            DA = from daitem in PE.tblDas
                                 where daitem.Active==1
                                 select daitem;

                            _DaCount = DA.Count();
                        }
                        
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
                    else
                    {
                        var DA = from daitem in PE.tblDaReviseds
                                 where daitem.DateOfRate.Value.Year == _dor2.Year
                                 select daitem;

                        int i = 0;
                        int _DaCount = DA.Count();
                        if (_DaCount == 0)
                        {
                         DA = from daitem in PE.tblDaReviseds
                                     where daitem.Active==1
                                     select daitem;
                         _DaCount = DA.Count();
                        }                        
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
                }
            }

            // nextmonthTotalPension
            decimal ActualAmount = 0;
            decimal Amount = taxableamount - nextmonthcommutation;
            decimal _taxAmount=Amount;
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

        protected void CreateHistory(UserModel UM)
        {             
            string Remarks=string.Empty;

            tbluserdetail udM=(from item in PE.tbluserdetails
                               where item.UserId == UM.UserID
                             select item).FirstOrDefault();


            if (udM.BasicPension != UM.BasicPension)            
                Remarks = "Basic Pension Change ,";                            

            if (udM.FamilyPension != Convert.ToDecimal(UM.FamilyPension))            
                Remarks = Remarks + "Family Pension Change ,";                
            
            if (udM.MedicalAllowence != Convert.ToDecimal(UM.medicalallowence))            
                Remarks = Remarks + "Medic Alallowence Change ,";                
            
            if (udM.CommutationPensionMonthly != Convert.ToDecimal(UM.CummatativePension))            
                Remarks = Remarks + "Commutation Change ,";                
            
            if (udM.MobileNo != UM.MobileNo)            
                Remarks = Remarks + "Mobile Change ,";                
            
            if (udM.AccountNo != UM.AccountNo)            
                Remarks = Remarks + "Account NO Change ,";                            

            if (udM.BankName != UM.BankName)            
                Remarks = Remarks + "Bank Name Change ,";                
            
            if (!string.IsNullOrEmpty(Remarks))
            {
                con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();

            SqlCommand cmd = new SqlCommand("InsertRecordInHistory", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            cmd.Parameters.AddWithValue("@PPO", UM.PPONumber);
            cmd.Parameters.AddWithValue("@remarks", Remarks.TrimEnd(','));
            object obj = cmd.ExecuteScalar();            

            }            
        }

        protected void CreateLogin(UserModel UM)
        {
            if (UM.UserID > 0)
            {
                tbl_Login L = (from item in PE.tbl_Login
                               where item.UserId == UM.UserID
                               select item).FirstOrDefault();

                if (L != null)
                {
                    L.Name = UM.Name;
                    L.FatherName = UM.FatherName;
                    L.Address = UM.Address;
                    L.City = "";
                    L.EmailID = "";
                    L.Gender = 1;
                    L.HighestQualification = "";
                    L.MobileNo = UM.MobileNo;
                    L.Password = UM.PPONumber;
                    L.PinCode = "";
                    L.RelativePhoneNo = "";
                    L.Salary = "0";
                    L.Status = 1;
                    L.Type = 3;
                    L.UserName = UM.PPONumber;
                    L.DOJ = DateTime.Now;
                    L.DOL = DateTime.Now;
                    PE.SaveChanges();
                }
                else
                {
                    tbl_Login LM = new tbl_Login();
                    LM.Name = UM.Name;
                    LM.FatherName = UM.FatherName;
                    LM.Address = UM.Address;
                    LM.City = "";
                    LM.EmailID = "";
                    LM.Gender = 1;
                    LM.HighestQualification = "";
                    LM.MobileNo = UM.MobileNo;
                    LM.Password = UM.PPONumber;
                    LM.PinCode = "";
                    LM.RelativePhoneNo = "";
                    LM.Salary = "0";
                    LM.Status = 1;
                    LM.Type = 3;
                    LM.UserName = UM.PPONumber;
                    LM.DOJ = DateTime.Now;
                    LM.DOL = DateTime.Now;
                    PE.AddTotbl_Login(LM);
                    PE.SaveChanges();                
                }
            }
            else
            {
                tbl_Login L = new tbl_Login();
                L.Name = UM.Name;
                L.FatherName = UM.FatherName;
                L.Address = UM.Address;
                L.City = "";
                L.EmailID = "";
                L.Gender = 1;
                L.HighestQualification = "";
                L.MobileNo = UM.MobileNo;
                L.Password = UM.PPONumber;
                L.PinCode = "";
                L.RelativePhoneNo = "";
                L.Salary = "0";
                L.Status = 1;
                L.Type = 3;
                L.UserName = UM.PPONumber;
                L.DOJ = DateTime.Now;
                L.DOL = DateTime.Now;

                PE.AddTotbl_Login(L);
                PE.SaveChanges();                
            }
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

        public ActionResult UpdateUserInfo()
        {
            return View();
        }

        [HttpPost]
        public ActionResult UpdateUserInfo(String PPONumber, string BasicPensionStatus, string CommutationStatus, string lastDa, string RetireButNotPPOIssueDate, string DOIPPO, string LastDaDate, string DCRGSTATUS, bool IsBankPPO, string BasicPensionEndDate)
        {
            tbluserdetail ud = (from it in PE.tbluserdetails
                                where it.PPOID == PPONumber
                                select it
                                      ).FirstOrDefault();

            if(BasicPensionStatus != ud.BasicPensionStatus.ToString())
                ud.BasicPensionStatus = BasicPensionStatus==""?0: Convert.ToInt32(BasicPensionStatus);
            
            if (CommutationStatus != ud.CommutationStatus.ToString())
                ud.CommutationStatus =CommutationStatus ==""?0: Convert.ToInt16(CommutationStatus);
            
            if (lastDa != ud.LastDa.ToString())
                ud.LastDa = Convert.ToInt16(lastDa);
            
            if (RetireButNotPPOIssueDate != Convert.ToDateTime(ud.RetireButNotPPoIssue).ToString("dd/MM/yyyy"))
            {
                DateTime _RetireButNotPPOIssueDate = CommanFunction.GetDate(RetireButNotPPOIssueDate);// Convert.ToDateTime(DateTime.ParseExact(RetireButNotPPOIssueDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
                ud.RetireButNotPPoIssue = _RetireButNotPPOIssueDate;                
            }
            if (DOIPPO != Convert.ToDateTime(ud.DOIPPO).ToString("dd/MM/yyyy"))
            {
                DateTime _DOIPPO = CommanFunction.GetDate(DOIPPO);// Convert.ToDateTime(DateTime.ParseExact(DOIPPO, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
                ud.DOIPPO = _DOIPPO;
            }
            if (LastDaDate != Convert.ToDateTime(ud.LastDADate).ToString("dd/MM/yyyy"))
            {
                DateTime _LastDaDate = CommanFunction.GetDate(LastDaDate);// Convert.ToDateTime(DateTime.ParseExact(LastDaDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
                ud.LastDADate = _LastDaDate;
            }
            if (BasicPensionEndDate != Convert.ToDateTime(ud.BasicPensionEndDate).ToString("dd/MM/yyyy"))
            {
                DateTime _BasicPensionEndDate = CommanFunction.GetDate(BasicPensionEndDate);// Convert.ToDateTime(DateTime.ParseExact(BasicPensionEndDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
                ud.BasicPensionEndDate = _BasicPensionEndDate;
            }           
            if (DCRGSTATUS != ud.DCRGStatus.ToString())
                ud.DCRGStatus = DCRGSTATUS==string.Empty?0: Convert.ToInt32(DCRGSTATUS);
            
            if (IsBankPPO != Convert.ToBoolean(ud.ISBankPPO))
                ud.ISBankPPO = IsBankPPO == true ? 1 : 0;
        
            PE.SaveChanges();
            return View();

        }


        public ActionResult RelativeDetail(int? id)
        {            
            List<RelativeModel> _RecoveryModel = new List<RelativeModel>();
            var _list = from it in PE.tblRelativeDetails                        
                        select it;

            foreach (var item in _list)
            {
                RelativeModel RM = new RelativeModel();
                RM.RelativeName = item.RelativeName;
                RM.RelativeID = item.RelationId;
                RM.Relation = Convert.ToString(item.Relation);                
                RM.RelationName = CommanFunction.Relation(item.Relation);
                RM.Share = Convert.ToString(item.Share);
                RM.Remarks = Convert.ToString(item.Remarks);
                RM.PPONUMBER = item.PPONUMBER.ToString();
                RM.Birthdate = Convert.ToDateTime(item.DOB).ToString("dd/MM/yyyy");
                RM.NextPensionDate = Convert.ToDateTime(item.NextLastPensionDate).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(item.NextLastPensionDate).ToString("dd/MM/yyyy");                
                _RecoveryModel.Add(RM);
            }
            ViewData["Relative"] = _RecoveryModel;
            if (id != null && id > 0)
            {
                var relativeDetail = from _LTCITEm in PE.tblRelativeDetails
                                     from rt in PE.tbluserdetails.Where(x => x.PPOID == _LTCITEm.PPONUMBER).DefaultIfEmpty()
                                     where _LTCITEm.RelationId == id
                                     select new {
                                         _LTCITEm.CreatedDate,
                                         _LTCITEm.DOB,
                                         _LTCITEm.IsMarried,
                                         _LTCITEm.NextLastPensionDate,
                                         _LTCITEm.PendingPensionPeriod,
                                         _LTCITEm.PPONUMBER,
                                         _LTCITEm.RAccountNo,
                                         _LTCITEm.RBankName,
                                         _LTCITEm.Relation,
                                         _LTCITEm.RelationId,
                                         _LTCITEm.RelativeName,
                                         _LTCITEm.Remarks,
                                         _LTCITEm.RIFSCCODE,
                                         _LTCITEm.RPanno,
                                         _LTCITEm.Share,
                                         _LTCITEm.Status,
                                         rt.Name
                                     };

                RelativeModel RMU = new RelativeModel();
                foreach (var RD in relativeDetail)
                {
                    RMU.PPONUMBER = RD.PPONUMBER.ToString();
                    RMU.RelativeName = RD.RelativeName.ToString();
                    RMU.Relation = RD.Relation.ToString();
                    RMU.Share = Convert.ToString(RD.Share);
                    RMU.RelativeID = RD.RelationId;
                    RMU.Remarks = Convert.ToString(RD.Remarks);
                    RMU.AccountNo = RD.RAccountNo;
                    RMU.BankName = RD.RBankName;
                    RMU.IFSCCodE = RD.RIFSCCODE;
                    RMU.PanNo = RD.RPanno;
                    RMU.Birthdate = Convert.ToDateTime(RD.DOB).ToString("dd/MM/yyyy");
                    RMU.NextPensionDate = Convert.ToDateTime(RD.NextLastPensionDate).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(RD.NextLastPensionDate).ToString("dd/MM/yyyy");
                    RMU.Status = RD.Status.ToString();
                    ViewBag.PPONumber = Convert.ToString(RD.PPONUMBER) + " - " + Convert.ToString(RD.Name);
                }
                return View(RMU);
            }           
            return View();
        }

        [HttpPost]
        public ActionResult RelativeDetail(RelativeModel RM)
        {
            try
            {
                DateTime _BirthDate = CommanFunction.ConvertStringToDate(RM.Birthdate);//, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
                DateTime _NextPensionDate = CommanFunction.ConvertStringToDate(RM.NextPensionDate);// == null ? "01/01/1900" : RM.NextPensionDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));

                if (RM.RelativeID > 0)
                {
                    tblRelativeDetail R = (from item in PE.tblRelativeDetails
                                           where item.RelationId == RM.RelativeID
                                           select item
                                         ).FirstOrDefault();

                    R.RelativeName = RM.RelativeName;
                    R.PPONUMBER = Convert.ToString(RM.PPONUMBER);
                    R.Relation = Convert.ToInt32(RM.Relation);
                    R.Share = Convert.ToDecimal(RM.Share);
                    R.Remarks = RM.Remarks == null ? string.Empty : RM.Remarks;
                    R.RAccountNo = RM.AccountNo;
                    R.RBankName = RM.BankName;
                    R.RIFSCCODE = RM.IFSCCodE;
                    R.RPanno = RM.PanNo;
                    R.Status = Convert.ToInt32(RM.Status);
                    R.DOB = _BirthDate;
                    R.NextLastPensionDate = _NextPensionDate;
                    PE.SaveChanges();
                }
                else
                {
                    tblRelativeDetail R = new tblRelativeDetail();
                    R.PPONUMBER = RM.PPONUMBER;
                    R.CreatedDate = DateTime.Now;
                    R.RelativeName = Convert.ToString(RM.RelativeName);
                    R.Relation = Convert.ToInt32(RM.Relation);
                    R.Share = Convert.ToDecimal(RM.Share);
                    R.Remarks = RM.Remarks == null ? string.Empty : RM.Remarks;
                    R.RAccountNo = RM.AccountNo;
                    R.RBankName = RM.BankName;
                    R.RIFSCCODE = RM.IFSCCodE;
                    R.RPanno = RM.PanNo;
                    R.Status = Convert.ToInt32(RM.Status);
                    R.DOB = _BirthDate;
                    R.NextLastPensionDate = _NextPensionDate;
                    R.IsMarried = 0;
                    PE.AddTotblRelativeDetails(R);
                    PE.SaveChanges();
                }
            }
            catch (Exception ex)
            { 
            
            }
            return RedirectPermanent("RelativeDetail");

        }

        public int SaveCertificate(int RelativeID, string nextPensionLastDate, string IsMarried, string Remarks)
        {
            int ReturnStatus = 0;
            DateTime _NextPensionDate = CommanFunction.ConvertStringToDate(nextPensionLastDate);            
            tblRelativeDetail RTD = (from _item in PE.tblRelativeDetails
                               where _item.RelationId == RelativeID
                               select _item).FirstOrDefault();

            if (RTD != null)
            {
                RTD.PendingPensionPeriod = (DateTime.Today.Year - RTD.NextLastPensionDate.Value.Year) * 12 + (DateTime.Today.AddMonths(-1).Month - RTD.NextLastPensionDate.Value.Month);
                RTD.NextLastPensionDate = _NextPensionDate;
                RTD.Remarks = Remarks;
                RTD.IsMarried = Convert.ToInt32(IsMarried);
                PE.SaveChanges();
                ReturnStatus = 1;
            }
            return ReturnStatus;
        }

        void FillPPONumber()
        {
            var PPONumber = from PPO in PE.tbluserdetails
                            orderby PPO.PPOID
                            select new { PPO.PPOID };
            ViewBag.PPONo = PPONumber;
        }

        public JsonResult FillPPONUMBER()
        {
            try
            {
                var _PPONumber = from c in PE.tbluserdetails
                                 orderby c.PPOID ascending
                                 select new { c.PPOID,c.Name };

                return Json(new SelectList(_PPONumber.ToArray(), "PPOID", "Name"), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {

            }
            return Json(null);
        }

        public string GetbasicPensionDate(string POC, string Voluntarydate, bool IsWifeAlive, string RetirementType, string RetirementTypedate, string DOE, String DOR, string DOB,string PensionWithEffectDate)
        {
            DateTime basicPensionStartdate = Convert.ToDateTime("01/01/1900");
            DateTime basicPensionENDDate = Convert.ToDateTime("01/01/1900");
            
            string BasicPensionDate = string.Empty;
            if (POC == "1")
            {
                DateTime _DOR = CommanFunction.GetDate(DOB);
                DateTime firstDayOfTheMonth = _DOR;// new DateTime(_DOR.Year, _DOR.Month, 1);
                basicPensionStartdate = _DOR;// Convert.ToDateTime(_DOR).AddMonths(1);
                basicPensionENDDate = Convert.ToDateTime(IsWifeAlive == false ? Convert.ToDateTime(firstDayOfTheMonth).AddYears(70).AddDays(-1) : Convert.ToDateTime(firstDayOfTheMonth).AddYears(65).AddDays(-1));                
            }
            else if (POC == "2")
            {
                DateTime _Voluntarydate = CommanFunction.GetDate(Voluntarydate);
                DateTime firstDayOfTheMonth = _Voluntarydate;// new DateTime(_Voluntarydate.Year, _Voluntarydate.Month, 1);
                basicPensionStartdate = Convert.ToDateTime(firstDayOfTheMonth).AddMonths(1);
                basicPensionENDDate = Convert.ToDateTime(IsWifeAlive == false ? Convert.ToDateTime(firstDayOfTheMonth).AddYears(70).AddDays(-1) : Convert.ToDateTime(firstDayOfTheMonth).AddYears(7));                
            }
            else if (POC == "3")
            {
                
                    
                     
                DateTime _Voluntarydate = CommanFunction.GetDate(Voluntarydate);
                DateTime _DOR = CommanFunction.GetDate(DOR);
                DateTime _DOE = CommanFunction.GetDate(DOE);
                if (_DOE < _Voluntarydate && _Voluntarydate.ToString("dd/MM/yyyy") !="01/01/1900")
                {
                    DateTime _PensionWithEffectDate = CommanFunction.GetDate(PensionWithEffectDate);
                    DateTime firstDayOfTheMonth = _PensionWithEffectDate;// new DateTime(_Voluntarydate.Year, _Voluntarydate.Month, 1);
                    basicPensionStartdate = Convert.ToDateTime(firstDayOfTheMonth).AddMonths(1);
                    basicPensionENDDate = Convert.ToDateTime(IsWifeAlive == false ? Convert.ToDateTime(firstDayOfTheMonth).AddYears(70).AddDays(-1) : Convert.ToDateTime(firstDayOfTheMonth).AddYears(10));
                }
                else if (_DOE < _DOR)
                {
                    DateTime _PensionWithEffectDate = CommanFunction.GetDate(PensionWithEffectDate);
                    DateTime firstDayOfTheMonth = _PensionWithEffectDate;// new DateTime(_Voluntarydate.Year, _Voluntarydate.Month, 1);
                    basicPensionStartdate = Convert.ToDateTime(firstDayOfTheMonth).AddMonths(1);
                    basicPensionENDDate = Convert.ToDateTime(IsWifeAlive == false ? Convert.ToDateTime(firstDayOfTheMonth).AddYears(70).AddDays(-1) : Convert.ToDateTime(firstDayOfTheMonth).AddYears(10));
                }
                else {
                    if (_Voluntarydate.ToString("dd/MM/yyyy") != "01/01/1900")
                    {
                        DateTime firstDayOfTheMonth = _Voluntarydate;// new DateTime(_Voluntarydate.Year, _Voluntarydate.Month, 1);
                        basicPensionStartdate = Convert.ToDateTime(firstDayOfTheMonth).AddMonths(1);
                        basicPensionENDDate = Convert.ToDateTime(IsWifeAlive == false ? Convert.ToDateTime(firstDayOfTheMonth).AddYears(70).AddDays(-1) : Convert.ToDateTime(firstDayOfTheMonth).AddYears(10));
                    }
                    else
                    {

                        DateTime firstDayOfTheMonth = CommanFunction.GetDate(DOB);// new DateTime(_Voluntarydate.Year, _Voluntarydate.Month, 1);
                        basicPensionStartdate = Convert.ToDateTime(firstDayOfTheMonth).AddMonths(1);
                        basicPensionENDDate = Convert.ToDateTime(IsWifeAlive == false ? Convert.ToDateTime(firstDayOfTheMonth).AddYears(70).AddDays(-1) : Convert.ToDateTime(firstDayOfTheMonth).AddYears(65).AddDays(-1));                
                    }
                    
                }
                //DateTime firstDayOfTheMonth = _Voluntarydate;// new DateTime(_Voluntarydate.Year, _Voluntarydate.Month, 1);
                //basicPensionStartdate = Convert.ToDateTime(firstDayOfTheMonth).AddMonths(1);
                //basicPensionENDDate = Convert.ToDateTime(IsWifeAlive == false ? Convert.ToDateTime(firstDayOfTheMonth).AddYears(70).AddDays(-1) : Convert.ToDateTime(firstDayOfTheMonth).AddYears(7));
            }
            else if (RetirementType != "1")
            {
                DateTime _RetirementTypedate = CommanFunction.GetDate(RetirementTypedate);
                DateTime firstDayOfTheMonth = _RetirementTypedate;// new DateTime(_RetirementTypedate.Year, _RetirementTypedate.Month, 1);
                basicPensionStartdate = Convert.ToDateTime(firstDayOfTheMonth).AddMonths(1);
                basicPensionENDDate = Convert.ToDateTime(IsWifeAlive == false ? Convert.ToDateTime(firstDayOfTheMonth).AddYears(70).AddDays(-1) : Convert.ToDateTime(firstDayOfTheMonth).AddYears(7).AddDays(-1));
            }
            else if (!string.IsNullOrEmpty(DOE) && DOE != "01/01/1900")
            {
                DateTime _DOR = CommanFunction.GetDate(DOR); //Convert.ToDateTime(DateTime.ParseExact(DOR, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
                DateTime _DOE = CommanFunction.GetDate(DOE); //Convert.ToDateTime(DateTime.ParseExact(DOE, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
                DateTime firstDayOfTheMonth = _DOE;// new DateTime(_DOE.Year, _DOE.Month, 1);
                DateTime firstDayOfTheMonthDOR = _DOR;// new DateTime(_DOR.Year, _DOR.Month, 1);
                basicPensionStartdate = Convert.ToDateTime(firstDayOfTheMonth).AddMonths(1);
                if (_DOE < _DOR)
                    basicPensionENDDate = Convert.ToDateTime(IsWifeAlive == false ? Convert.ToDateTime(firstDayOfTheMonthDOR).AddYears(70).AddDays(-1) : Convert.ToDateTime(firstDayOfTheMonthDOR).AddYears(10).AddDays(-1));                
                else
                    basicPensionENDDate = Convert.ToDateTime(IsWifeAlive == false ? Convert.ToDateTime(firstDayOfTheMonthDOR).AddYears(70).AddDays(-1) : Convert.ToDateTime(firstDayOfTheMonthDOR).AddYears(7).AddDays(-1));                
            }
            else
            {
                //DateTime _DOR = CommanFunction.GetDate(DOR);// Convert.ToDateTime(DateTime.ParseExact(DOR, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
                DateTime _DOR = CommanFunction.GetDate(DOB);                
                DateTime firstDayOfTheMonth = _DOR;// new DateTime(_DOR.Year, _DOR.Month, 1);
                basicPensionStartdate = _DOR;// Convert.ToDateTime(_DOR).AddMonths(1);
                basicPensionENDDate = Convert.ToDateTime(IsWifeAlive == false ? Convert.ToDateTime(firstDayOfTheMonth).AddYears(70).AddDays(-1) : Convert.ToDateTime(firstDayOfTheMonth).AddYears(65).AddDays(-1));                
            }

            return basicPensionENDDate.ToString("dd/MM/yyyy");
        }

        public int DeleteRelative(int? RelativeId)
        {
            Int32 DeleteStatus = 0;
            if (RelativeId > 0)
            {
                tblRelativeDetail DA = (from _item in PE.tblRelativeDetails
                                  where _item.RelationId == RelativeId
                                  select _item).FirstOrDefault();

                PE.DeleteObject(DA);
                PE.SaveChanges();
            }
            return DeleteStatus;
        }


        public int GetSumShare(String PPONO,int share)
        {
            Int32 ShareStatus = 0;
            if (!String.IsNullOrEmpty(PPONO))
            {
                decimal? _Share = (from _item in PE.tblRelativeDetails
                                        where _item.PPONUMBER == PPONO
                                        select _item).Sum(x=>x.Share);
                if (_Share == null)               
                    _Share = 0;                

                if (_Share < 100)
                {
                    if (Convert.ToInt32(_Share) + share <= 100)                    
                        ShareStatus = 1;                    
                    else
                        ShareStatus = 2;                    
                }                                          
            }
            return ShareStatus;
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
        public int SaveDCRGOtherValue(String EPF, Int32 ISEPFValue,String PanelR,Int32 ISPanelRentvalue,string ShortangeAmount,Int32 IsShortageValue,String OtherAmountT,Int32 IsOtherValue,String REvisedRecovery,Int32 ISRevisedRecovery,String PPOID)
        {
            int Returnstutus = 0;                       
            if (!string.IsNullOrEmpty(PPOID))
            {
                
                decimal Recovery = 0,withheld = 0;                
                // For Check how much amount paid to ppo
                var lis = (from ite in PE.tblDCRGAmounts
                           where ite.PPONumber == PPOID
                           select ite).Sum(x => x.NetAmountDcrg);

                 decimal TotalAmountpaid=  Convert.ToDecimal(lis); // Already Paid

                tbluserdetail _ud = (from item in PE.tbluserdetails
                                     where item.PPOID == PPOID
                                     select item).FirstOrDefault();

                if (_ud.Recovery > 0)
                    Recovery = Convert.ToDecimal(_ud.Recovery);
                
                if (_ud.WithHeld >= 0 && _ud.ISWithHeldRelease == 1)
                    withheld = Convert.ToDecimal(_ud.WithHeld);

                decimal totalpayamount = TotalAmountpaid + withheld + Convert.ToDecimal(EPF == string.Empty ? "0" : EPF) + Convert.ToDecimal(PanelR == string.Empty ? "0" : PanelR) + Convert.ToDecimal(ShortangeAmount == string.Empty ? "0" : ShortangeAmount) + Convert.ToDecimal(OtherAmountT == string.Empty ? "0" : OtherAmountT);
                decimal FinalDcrg = Convert.ToDecimal(_ud.DCRG) + Convert.ToDecimal(_ud.DCRGARREAR);

                if (totalpayamount <= FinalDcrg)
                {
                    _ud.EPFShare =  Convert.ToDecimal(EPF == string.Empty ? "0" : EPF);
                    _ud.IsEPF = ISEPFValue;
                    _ud.PanelRent = Convert.ToDecimal(PanelR == string.Empty ? "0" : PanelR);
                    _ud.IsPanelRent = ISPanelRentvalue;
                    _ud.Shortageamount = Convert.ToDecimal(ShortangeAmount == string.Empty ? "0" : ShortangeAmount);
                    _ud.IsShortage = IsShortageValue;
                    _ud.OtherAmount = Convert.ToDecimal(OtherAmountT == string.Empty ? "0" : OtherAmountT);
                    _ud.IsOther = IsOtherValue;
                    _ud.RevisedRecovery = Convert.ToDecimal(REvisedRecovery);
                    _ud.RevisedRecoveryStatus = ISRevisedRecovery;

                    PE.SaveChanges();
                    Returnstutus = 1;
                }                
                
            }
            return Returnstutus;
        }

        public int CheckAccountNo(String AccountNo)
        {
            int checkstatus = 0;
            if (PE.tbluserdetails.Count(m => m.AccountNo == AccountNo) > 0)
                checkstatus = 1;
            
            return checkstatus;
        }

        public int CheckPanNo(String PanNo)
        {
            int checkstatus = 0;
            if (PE.tbluserdetails.Count(m => m.PanNo == PanNo) > 0)
                checkstatus = 1;
            
            return checkstatus;
        }

        public String GetuserInfo(string PPONumber)
        {
            string Detail = string.Empty;
            tbluserdetail ud = CF.GetPPODetailByPPONo(PPONumber);
            if(ud != null)
                Detail = ud.BasicPensionStatus + "_" + ud.CommutationStatus + "_" + ud.LastDa + "_" + ud.ISBankPPO + "_" + ud.DCRGStatus + "_" + Convert.ToDateTime(ud.RetireButNotPPoIssue).ToString("dd/MM/yyyy") + "_" + Convert.ToDateTime(ud.DOIPPO).ToString("dd/MM/yyyy") + "_" + Convert.ToDateTime(ud.LastDADate).ToString("dd/MM/yyyy") + "_" + Convert.ToDateTime(ud.BasicPensionEndDate).ToString("dd/MM/yyyy");
            
            return Detail;
        }

        private int GetPreviousNoOfMonth(DateTime doiPpo,DateTime retireButNotPPOIssuedate)
        {
            int NoOfMonth = 0;
            if (doiPpo.Day > 0 && doiPpo.Day < 30)
                NoOfMonth = (doiPpo.Month - retireButNotPPOIssuedate.Month + 12 * (doiPpo.Year - retireButNotPPOIssuedate.Year)) - 1; //year + dateRetire.Month + 12 - retirebutnotppoissuedate.Month - 1;                    
            else
                NoOfMonth = (doiPpo.Month - retireButNotPPOIssuedate.Month + 12 * (doiPpo.Year - retireButNotPPOIssuedate.Year));

            return NoOfMonth;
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

    }            

    class NextMonthTaxSaving
    {
        public string Tax { get; set; }
        public DateTime date { get; set; }
        public int month { get; set; }
        public string ppo { get; set; }
        public DateTime CreatedDate { get; set; }
        public string name { get; set; }
        public decimal Netamount { get; set; }
    }

}
