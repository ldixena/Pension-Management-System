using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PensionCalculate.Models;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Globalization;
using System.Web.Security;
using System.Web.Script.Serialization;
using System.Web.UI.WebControls;
using System.IO;
using System.Web.UI;
using SelectPdf;
using OfficeOpenXml;

namespace PensionCalculate.Controllers
{
    public class MatchBankStatementController : Controller
    {
        //
        // GET: /MatchBankStatement/
        string str = ConfigurationManager.ConnectionStrings["PensionConnection"].ConnectionString;
        SqlConnection con = null;
        SqlCommand cmd = null;
        DataSet ds = new DataSet();
        PensionNewSystemEntities PE = new PensionNewSystemEntities();      
        public ActionResult BankStatementMatch()
        {
            List<BankMatchStatement> _BankMatchStatement = new List<BankMatchStatement>();

            con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();

            cmd = new SqlCommand("MatchReport", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;           
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    BankMatchStatement BM = new BankMatchStatement();
                    BM.BankbasicPension = ds.Tables[0].Rows[i]["BankBasicPension"].ToString();
                    BM.BankPPONumber=ds.Tables[0].Rows[i]["BankPPONumber"].ToString();
                    BM.Name = ds.Tables[0].Rows[i]["Name"].ToString();
                    BM.WifeName = ds.Tables[0].Rows[i]["WifeName"].ToString();
                    BM.BankName = ds.Tables[0].Rows[i]["BankName"].ToString();
                    BM.AccountNo = ds.Tables[0].Rows[i]["AccountNo"].ToString() == "" ? "" : "`" + ds.Tables[0].Rows[i]["AccountNo"].ToString();
                    BM.BasicPension=ds.Tables[0].Rows[i]["BasicPension"].ToString();
                    BM.PPONumber=ds.Tables[0].Rows[i]["PPOID"].ToString();
                    BM.MEDICalAmount = ds.Tables[0].Rows[i]["MedicalAmount"].ToString();
                    BM.BankNameNew = ds.Tables[0].Rows[i]["BBankName"].ToString();
                    BM.PensionerName = ds.Tables[0].Rows[i]["PensionerName"].ToString();
                    BM.BankAccountNo = ds.Tables[0].Rows[i]["BAccountNo"].ToString() == "" ? "" : "`" + ds.Tables[0].Rows[i]["BAccountNo"].ToString();  
                    _BankMatchStatement.Add(BM);
                }
            }

            ViewData["BankStatement"] = _BankMatchStatement;
            return View();        
        }

        public ViewResult AllUserDetailWithBank()
        {
            return View();
        }

        [HttpPost]
        public ViewResult AllUserDetailWithBank(string Bankname, int Month, int Year)
        {
            List<AllUserDetailWithBank> _AllUserDetailWithBank = new List<AllUserDetailWithBank>();

            SqlConnection con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();


            SqlCommand cmd = new SqlCommand("getAllListMatchOrUnmatchfromUserDetailAndBankStatement", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
           
            cmd.Parameters.AddWithValue("@Month", Month);
            cmd.Parameters.AddWithValue("@year", Year);
            cmd.Parameters.AddWithValue("@bankname", Bankname);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {                    
                    AllUserDetailWithBank BM = new AllUserDetailWithBank();
                    BM.Bankname = ds.Tables[0].Rows[i]["BAnkname"].ToString();
                    BM.BankNameT = ds.Tables[0].Rows[i]["BankNamet"].ToString();
                    BM.BankPension = ds.Tables[0].Rows[i]["BankPension"].ToString();
                    BM.BankPPOID = ds.Tables[0].Rows[i]["BankPPONumber"].ToString();
                    BM.AccountNo = ds.Tables[0].Rows[i]["AccountNo"].ToString() == "" ? "" : "`" + ds.Tables[0].Rows[i]["AccountNo"].ToString();  
                    BM.FileNo = ds.Tables[0].Rows[i]["FileNo"].ToString();
                    BM.DOB =Convert.ToDateTime(ds.Tables[0].Rows[i]["DOB"].ToString()).ToString("dd/MM/yyyy");
                    BM.DOR = Convert.ToDateTime(ds.Tables[0].Rows[i]["DOR"].ToString()).ToString("dd/MM/yyyy");
                    BM.FamilyPension = ds.Tables[0].Rows[i]["NetFamilyPension"].ToString();
                    BM.Name = ds.Tables[0].Rows[i]["Name"].ToString();
                    BM.WifeName = ds.Tables[0].Rows[i]["WifeName"].ToString();
                    BM.NetPension = ds.Tables[0].Rows[i]["NetPension"].ToString();
                    BM.PensionerName = ds.Tables[0].Rows[i]["BankPensionarName"].ToString();
                    BM.PPONumber = ds.Tables[0].Rows[i]["PPOID"].ToString();
                    BM.BankAccountNo = ds.Tables[0].Rows[i]["BankAccountNo"].ToString() == "" ? "" : "`" + ds.Tables[0].Rows[i]["BankAccountNo"].ToString();  
                    BM.DPAY = ds.Tables[0].Rows[i]["DPAY"].ToString();
                    BM.OtherAmount = ds.Tables[0].Rows[i]["OtherAmount"].ToString();
                    BM.OLDAge = ds.Tables[0].Rows[i]["OLDAge"].ToString();
                    BM.LTC = ds.Tables[0].Rows[i]["LTC"].ToString();
                    BM.AdaAmount = ds.Tables[0].Rows[i]["AdaAmount"].ToString();
                    BM.MedicalAmount = ds.Tables[0].Rows[i]["MedicalAmount"].ToString();
                    BM.CommutateAmount = ds.Tables[0].Rows[i]["CommutateAmount"].ToString();
                    BM.RecorveryAmount = ds.Tables[0].Rows[i]["RecorveryAmount"].ToString();
                    BM.ArrearAmount = ds.Tables[0].Rows[i]["ArrearAmount"].ToString();
                    BM.GrossAmount = ds.Tables[0].Rows[i]["GrossAmount"].ToString();
                    BM.Tax = ds.Tables[0].Rows[i]["Tax"].ToString();
                    BM.Netamount = ds.Tables[0].Rows[i]["Netamount"].ToString();                    
                    _AllUserDetailWithBank.Add(BM);
                }
            }

            ViewData["AllUserDetailWithBank"] = _AllUserDetailWithBank;
            return View();             
        }

        public ViewResult RestorationDateReport()
        {
            return View();
        }
        [HttpPost]
        public ViewResult RestorationDateReport(string date)
        {
            DateTime _Date = Convert.ToDateTime(DateTime.ParseExact(date, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            DateTime enddate = _Date.AddMonths(12);
            var _userlist = from list in PE.tbluserdetails
                            where list.DateOfRestoration > _Date && list.DateOfRestoration < enddate
                            select new { 
                            list.PPOID,
                            list.FileNo,
                            list.Name,
                            list.NetFamilyPension,
                            list.AccountNo,
                            list.BankName,
                            list.CommutationPensionMonthly,                                
                            list.CommutationStartDate,
                            list.DateOfRestoration,
                            list.DOB,
                            list.DOR,
                            list.FatherName,
                            list.LastPay,
                            list.NetPension                            
                            };
            List<UserModel> _user = new List<UserModel>();
            foreach (var item in _userlist)
            {
                UserModel um = new UserModel();
                um.PPONumber = item.PPOID;
                um.Name = item.Name;
                um.FileNo = item.FileNo;
                um.FamilyPensionRevised = Convert.ToDecimal(item.NetFamilyPension);
                um.AccountNo = Convert.ToString(item.AccountNo) == "" ? "" : "`" + item.AccountNo;  
                um.BankName = item.BankName;
                um.CommutaionPension = Convert.ToString(item.CommutationPensionMonthly);
                um.DOCommutaion = Convert.ToDateTime(item.CommutationStartDate).ToString("dd/MM/yyyy");
                um.RestorationDate = Convert.ToDateTime(item.DateOfRestoration).ToString("dd/MM/yyyy");
                um.DOB = Convert.ToDateTime(item.DOB).ToString("dd/MM/yyyy");
                um.DOR =Convert.ToDateTime(item.DOR).ToString("dd/MM/yyyy");
                um.FatherName = item.FatherName;
                um.LastPay =Convert.ToString(item.LastPay.Value);
                um.RevisedPension = Convert.ToDecimal(item.NetPension);
                _user.Add(um);
            }
            ViewData["user"] = _user;
            return View();
        }

        public ViewResult MatchReportWithPPOAndBPFP()
        {
            return View();
        }

        [HttpPost]
        public ViewResult MatchReportWithPPOAndBPFP(string Bankname,int Month,int Year)
        {
           
            var _userlist = from list in PE.tbluserdetails
                            join ba in PE.tblBankStatements on list.PPOID equals ba.PPOID
                            where (list.NetPension == ba.BasicPension || list.NetFamilyPension == ba.BasicPension) && list.BankName == (Bankname == "0" ? list.BankName : Bankname) && ba.UPloadMonth == Month && ba.Uploadyear == Year
                            select new
                            {
                                list.PPOID,
                                list.FileNo,
                                list.Name,
                                list.WifeName,
                                list.NetPension,
                                list.NetFamilyPension,
                                list.FatherName,
                                list.DOR,
                                list.DOB,
                                list.AccountNo,
                                list.BankName,
                                BankPPONumber= ba.PPOID,
                                PensionerName=ba.PensionerName,
                                BankbasicPension=ba.BasicPension,                              
                                BankNameNew=ba.BankName,
                                BankAccountNo= ba.AccountNo
                                
                            };
            List<AllUserDetailWithBank> _AllUserDetailWithBank = new List<AllUserDetailWithBank>();
            foreach (var item in _userlist)
            {
                AllUserDetailWithBank um = new AllUserDetailWithBank();
                um.Bankname = item.BankName;
                um.BankNameT = item.BankNameNew;
                um.BankPension = Convert.ToString(item.BankbasicPension);
                um.BankPPOID = Convert.ToString(item.BankPPONumber);
                um.FileNo = item.FileNo;
                um.DOB = Convert.ToDateTime(item.DOB).ToString("dd/MM/yyyy");
                um.DOR = Convert.ToDateTime(item.DOR).ToString("dd/MM/yyyy");

                if (item.BankbasicPension == item.NetPension)
                {
                    um.FamilyPension = "0";
                    um.NetPension = Convert.ToString(item.NetPension);
                }
                else
                {
                    um.FamilyPension = Convert.ToString(item.NetFamilyPension);
                    um.NetPension = "0";
                }
                um.Name = item.Name;
                um.PensionerName = item.PensionerName;
                um.PPONumber = Convert.ToString(item.PPOID);
                um.AccountNo = item.AccountNo == "" ? "" : "`" + item.AccountNo;  
                um.WifeName = item.WifeName;
                um.BankAccountNo = item.BankAccountNo == "" ? "" : "`" + item.BankAccountNo;  
                _AllUserDetailWithBank.Add(um);
            }
            ViewData["_AllUserDetailWithBank"] = _AllUserDetailWithBank;


            return View();
        }

        public ViewResult PPOMatchButBPFBNotMatch()
        {
            return View();
        }

        [HttpPost]
        public ViewResult PPOMatchButBPFBNotMatch(string Bankname, int Month, int Year)
        {
            var _userlist = from list in PE.tbluserdetails
                            join ba in PE.tblBankStatements on list.PPOID equals ba.PPOID
                            where list.NetPension != ba.BasicPension && list.NetFamilyPension != ba.BasicPension && list.BankName == (Bankname == "0" ? list.BankName : Bankname) && ba.UPloadMonth == Month && ba.Uploadyear == Year
                            select new
                            {
                                list.PPOID,list.FileNo,list.Name,list.WifeName,list.NetPension,list.NetFamilyPension,list.FatherName,list.DOR,
                                list.DOB,list.AccountNo,list.BankName,
                                BankPPONumber = ba.PPOID,
                                PensionerName = ba.PensionerName,
                                BankbasicPension = ba.BasicPension,
                                BankNameNew = ba.BankName,
                                BankAccNo=ba.AccountNo
                            };
            List<AllUserDetailWithBank> _AllUserDetailWithBank = new List<AllUserDetailWithBank>();
            foreach (var item in _userlist)
            {
                AllUserDetailWithBank um = new AllUserDetailWithBank();
                um.Bankname = item.BankName;
                um.BankNameT = item.BankNameNew;
                um.BankPension = Convert.ToString(item.BankbasicPension);
                um.BankPPOID = Convert.ToString(item.BankPPONumber);
                um.DOB = Convert.ToDateTime(item.DOB).ToString("dd/MM/yyyy");
                um.DOR = Convert.ToDateTime(item.DOR).ToString("dd/MM/yyyy");
                um.FamilyPension = Convert.ToString(item.NetFamilyPension);
                um.NetPension = Convert.ToString(item.NetPension);
                um.Name = item.Name;
                um.WifeName = item.WifeName;
                um.PensionerName = item.PensionerName;
                um.PPONumber = Convert.ToString(item.PPOID);
                um.FileNo = item.FileNo;
                um.AccountNo = item.AccountNo == "" ? "" : "`" + item.AccountNo;
                um.BankAccountNo = item.BankAccNo == "" ? "" : "`" + item.BankAccNo;  
                _AllUserDetailWithBank.Add(um);
            }
            ViewData["_AllUserDetailWithBank"] = _AllUserDetailWithBank;

            return View();
        }

        public string GetReconcileDetail(string DOE,int FromMonth,int FromYear,int ToMonth,int ToYear,int ISCurrent,string Date)
        {
            List<ReconcileReport> _AllUserDetailWithBank = new List<ReconcileReport>();
            DateTime _Date = Convert.ToDateTime(DateTime.ParseExact(Date, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            DateTime _DOE = Convert.ToDateTime(DateTime.ParseExact(DOE.Replace('-','/'), "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));

            SqlConnection con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();

            SqlCommand cmd = new SqlCommand("ReconcileDataDetail", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            cmd.Parameters.AddWithValue("@FromMonth", FromMonth);
            cmd.Parameters.AddWithValue("@Fromyear", FromYear);
            cmd.Parameters.AddWithValue("@toMonth", ToMonth);
            cmd.Parameters.AddWithValue("@Toyear", ToYear);
            cmd.Parameters.AddWithValue("@IsCurrent", ISCurrent);
            cmd.Parameters.AddWithValue("@DateN", _Date);
            cmd.Parameters.AddWithValue("@DetailDate", _DOE);
            
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);            
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    ReconcileReport BM = new ReconcileReport();
                    BM.CreatedDate = ds.Tables[0].Rows[i]["CreatedDate"].ToString();
                    BM.PPONumber = ds.Tables[0].Rows[i]["PPONumber"].ToString();
                    BM.BasicPension = ds.Tables[0].Rows[i]["BasicPension"].ToString();
                    BM.AdaAmount = ds.Tables[0].Rows[i]["AdaAmount"].ToString();
                    BM.MedicalAmount = ds.Tables[0].Rows[i]["MedicalAmount"].ToString();
                    BM.AdaArrear = ds.Tables[0].Rows[i]["AdaArrear"].ToString();
                    BM.OtherArrear = ds.Tables[0].Rows[i]["OtherArrear"].ToString();
                    BM.NetPension = ds.Tables[0].Rows[i]["Net_Pension"].ToString();
                    BM.TaxAmount = ds.Tables[0].Rows[i]["TaxAmount"].ToString();
                    BM.RecoveryAmount = ds.Tables[0].Rows[i]["RecoveryAmount"].ToString();
                    BM.CommutationAmount = ds.Tables[0].Rows[i]["CommutationAmount"].ToString();
                    BM.GrossAmount = ds.Tables[0].Rows[i]["NetPension"].ToString();
                    BM.FamilyPension = ds.Tables[0].Rows[i]["FamilyPension"].ToString();
                    _AllUserDetailWithBank.Add(BM);
                }
            }
            //return _AllUserDetailWithBank;
            string a = new JavaScriptSerializer().Serialize(_AllUserDetailWithBank);
            return a;
        }

        public ViewResult ReconcileReport()
        {
            return View();
        }

        [HttpPost]
        public ViewResult ReconcileReport(int? FromMonth, int? FromYear, int? ToMonth, int? ToYear, int? ISCurrent, string date)
        {
            ViewBag.FromMonth = FromMonth;
            ViewBag.FromYear = FromYear;
            ViewBag.ToMonth = ToMonth;
            ViewBag.ToYear = ToYear;
            ViewBag.ISCurrent = ISCurrent;

            DateTime _Date = Convert.ToDateTime(DateTime.ParseExact(date, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            decimal BasicPension = 0, FamilyPension = 0, Ada = 0, Medical = 0, AdaArrear = 0, OtrArrear = 0, Total = 0, Tax = 0, Recov = 0, Comm = 0, Net = 0;
            ViewBag.FromMonth = FromMonth;
            ViewBag.FromYear = FromYear;
            ViewBag.ToMonth = ToMonth;
            ViewBag.ToYear = ToYear;
            ViewBag.ISCurrent = ISCurrent;
            ViewBag.Date = date;

            List<AllUserDetailWithBank> _AllUserDetailWithBank = new List<AllUserDetailWithBank>();
            List<OtherArrearModel> _AllOtherArrearModel = new List<OtherArrearModel>();

            SqlConnection con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();


            SqlCommand cmd = new SqlCommand("ReconcileData", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            cmd.Parameters.AddWithValue("@FromMonth", FromMonth);
            cmd.Parameters.AddWithValue("@Fromyear", FromYear);
            cmd.Parameters.AddWithValue("@toMonth", ToMonth);
            cmd.Parameters.AddWithValue("@Toyear", ToYear);
            cmd.Parameters.AddWithValue("@IsCurrent", ISCurrent);
            cmd.Parameters.AddWithValue("@DateN", _Date);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            int j = 1;
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int k = 0; k < ds.Tables[1].Rows.Count; k++)
                {
                    if (ds.Tables[1].Rows.Count > 0)
                    {
                        OtherArrearModel OAM = new OtherArrearModel();
                        OAM.PPONumber = ds.Tables[1].Rows[k]["PPONO"].ToString();
                        OAM.ArrearDate = ds.Tables[1].Rows[k]["Name"].ToString();
                        OAM.ArrearAmount = ds.Tables[1].Rows[k]["LastName"].ToString();
                        OAM.Status = ds.Tables[1].Rows[k]["WifeName"].ToString();
                        _AllOtherArrearModel.Add(OAM);
                    }
                }




                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        



                        AllUserDetailWithBank BM = new AllUserDetailWithBank();
                        if (ds.Tables[0].Rows[i]["CreatedDate"].ToString() == "C")
                        {
                            BM.DOE = j.ToString();
                            BM.PPONumber = ds.Tables[0].Rows[i]["PPONumber"].ToString();
                            BM.Netamount = ds.Tables[0].Rows[i]["BasicPension"].ToString();
                            BM.ArrearAmount = ds.Tables[0].Rows[i]["AdaAmount"].ToString();
                            BM.MedicalAmount = ds.Tables[0].Rows[i]["MedicalAmount"].ToString();
                            BM.AdaAmount = ds.Tables[0].Rows[i]["AdaArrear"].ToString();
                            BM.OtherAmount = ds.Tables[0].Rows[i]["OtherArrear"].ToString();
                            BM.NetPension = ds.Tables[0].Rows[i]["Net_Pension"].ToString();
                            BM.Tax = ds.Tables[0].Rows[i]["TaxAmount"].ToString();
                            BM.RecorveryAmount = ds.Tables[0].Rows[i]["RecoveryAmount"].ToString();
                            BM.CommutateAmount = ds.Tables[0].Rows[i]["CommutationAmount"].ToString();
                            BM.GrossAmount = ds.Tables[0].Rows[i]["NetPension"].ToString();
                            BM.FamilyPension = ds.Tables[0].Rows[i]["FamilyPension"].ToString();
                            BasicPension = BasicPension + Convert.ToDecimal(ds.Tables[0].Rows[i]["BasicPension"].ToString());
                            Ada = Ada + Convert.ToDecimal(ds.Tables[0].Rows[i]["AdaAmount"].ToString());
                            Medical = Medical + Convert.ToDecimal(ds.Tables[0].Rows[i]["MedicalAmount"].ToString());
                            AdaArrear = AdaArrear + Convert.ToDecimal(ds.Tables[0].Rows[i]["AdaArrear"].ToString());
                            OtrArrear = OtrArrear + Convert.ToDecimal(ds.Tables[0].Rows[i]["OtherArrear"].ToString());
                            Total = Total + Convert.ToDecimal(ds.Tables[0].Rows[i]["Net_Pension"].ToString());
                            Tax = Tax + Convert.ToDecimal(ds.Tables[0].Rows[i]["TaxAmount"].ToString());
                            Recov = Recov + Convert.ToDecimal(ds.Tables[0].Rows[i]["RecoveryAmount"].ToString());
                            Comm = Comm + Convert.ToDecimal(ds.Tables[0].Rows[i]["CommutationAmount"].ToString());
                            Net = Net + Convert.ToDecimal(ds.Tables[0].Rows[i]["NetPension"].ToString());
                            FamilyPension = FamilyPension + Convert.ToDecimal(ds.Tables[0].Rows[i]["FamilyPension"].ToString());
                            j++;
                        }
                        else if (ds.Tables[0].Rows[i]["CreatedDate"].ToString() == "D")
                        {
                            BM.DOE = j.ToString();
                            BM.PPONumber = ds.Tables[0].Rows[i]["PPONumber"].ToString();
                            BM.Netamount = "-" + ds.Tables[0].Rows[i]["BasicPension"].ToString();
                            BM.ArrearAmount = "-" + ds.Tables[0].Rows[i]["AdaAmount"].ToString();
                            BM.MedicalAmount = "-" + ds.Tables[0].Rows[i]["MedicalAmount"].ToString();
                            BM.AdaAmount = "-" + ds.Tables[0].Rows[i]["AdaArrear"].ToString();
                            BM.OtherAmount = "-" + ds.Tables[0].Rows[i]["OtherArrear"].ToString();

                            BM.Tax = "-" + ds.Tables[0].Rows[i]["TaxAmount"].ToString();
                            BM.RecorveryAmount = "-" + ds.Tables[0].Rows[i]["RecoveryAmount"].ToString();
                            BM.CommutateAmount = "-" + ds.Tables[0].Rows[i]["CommutationAmount"].ToString();
                            BM.GrossAmount = "-" + ds.Tables[0].Rows[i]["NetPension"].ToString();
                            BM.FamilyPension = "-" + ds.Tables[0].Rows[i]["FamilyPension"].ToString();
                            BasicPension = BasicPension - Convert.ToDecimal(ds.Tables[0].Rows[i]["BasicPension"].ToString());
                            Ada = Ada - Convert.ToDecimal(ds.Tables[0].Rows[i]["AdaAmount"].ToString());
                            Medical = Medical - Convert.ToDecimal(ds.Tables[0].Rows[i]["MedicalAmount"].ToString());
                            AdaArrear = AdaArrear - Convert.ToDecimal(ds.Tables[0].Rows[i]["AdaArrear"].ToString());
                            OtrArrear = OtrArrear - Convert.ToDecimal(ds.Tables[0].Rows[i]["OtherArrear"].ToString());
                            //if (Total > 0)
                            //{
                            //    Total = Total - Convert.ToDecimal(ds.Tables[0].Rows[i]["Net_Pension"].ToString());
                            //    BM.NetPension = "-" + ds.Tables[0].Rows[i]["Net_Pension"].ToString();
                            //}
                            //else
                            //{
                            Total = Total + Convert.ToDecimal(ds.Tables[0].Rows[i]["Net_Pension"].ToString());
                            BM.NetPension = "-" + ds.Tables[0].Rows[i]["Net_Pension"].ToString();
                            // }
                            Tax = Tax - Convert.ToDecimal(ds.Tables[0].Rows[i]["TaxAmount"].ToString());
                            Recov = Recov - Convert.ToDecimal(ds.Tables[0].Rows[i]["RecoveryAmount"].ToString());
                            Comm = Comm - Convert.ToDecimal(ds.Tables[0].Rows[i]["CommutationAmount"].ToString());
                            Net = Net - Convert.ToDecimal(ds.Tables[0].Rows[i]["NetPension"].ToString());
                            FamilyPension = FamilyPension - Convert.ToDecimal(ds.Tables[0].Rows[i]["FamilyPension"].ToString());
                            j++;



                        }
                        else
                        {
                            BM.DOE = ds.Tables[0].Rows[i]["CreatedDate"].ToString();
                            BM.PPONumber = ds.Tables[0].Rows[i]["PPONumber"].ToString();
                            BM.Netamount = ds.Tables[0].Rows[i]["BasicPension"].ToString();
                            BM.ArrearAmount = ds.Tables[0].Rows[i]["AdaAmount"].ToString();
                            BM.MedicalAmount = ds.Tables[0].Rows[i]["MedicalAmount"].ToString();
                            BM.AdaAmount = ds.Tables[0].Rows[i]["AdaArrear"].ToString();
                            BM.OtherAmount = ds.Tables[0].Rows[i]["OtherArrear"].ToString();
                            BM.NetPension = ds.Tables[0].Rows[i]["Net_Pension"].ToString();
                            BM.Tax = ds.Tables[0].Rows[i]["TaxAmount"].ToString();
                            BM.RecorveryAmount = ds.Tables[0].Rows[i]["RecoveryAmount"].ToString();
                            BM.CommutateAmount = ds.Tables[0].Rows[i]["CommutationAmount"].ToString();
                            BM.GrossAmount = ds.Tables[0].Rows[i]["NetPension"].ToString();
                            BM.FamilyPension = ds.Tables[0].Rows[i]["FamilyPension"].ToString();
                        }
                        _AllUserDetailWithBank.Add(BM);
                    }
            }

            ViewData["_AllUserDetailWithBank"] = _AllUserDetailWithBank;
            ViewData["_AllOtherArrearModel"] = _AllOtherArrearModel;
            ViewBag.BasicPension = BasicPension;
            ViewBag.FamilyPension = FamilyPension;
            ViewBag.ADA = Ada;
            ViewBag.Medical = Medical;
            ViewBag.AdaArrear = AdaArrear;
            ViewBag.OtherArrear = OtrArrear;
            ViewBag.Total = Total;
            ViewBag.Tax = Tax;
            ViewBag.Recov = Recov;
            ViewBag.comm = Comm;
            ViewBag.Net = Net;
            return View();
        }



        public ViewResult PPONotMatchWithbank()
        {
            return View();
        }

        [HttpPost]
        public ViewResult PPONotMatchWithbank(int Month, int Year)
        {
            List<AllUserDetailWithBank> _AllUserDetailWithBank = new List<AllUserDetailWithBank>();

            SqlConnection con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();

            SqlCommand cmd = new SqlCommand("PPONumberNotMatch", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            cmd.Parameters.AddWithValue("@Month", Month);
            cmd.Parameters.AddWithValue("@year", Year);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    AllUserDetailWithBank BM = new AllUserDetailWithBank();
                    BM.Bankname = ds.Tables[0].Rows[i]["BAnkname"].ToString();                    
                    BM.DOB = ds.Tables[0].Rows[i]["DOB"].ToString();
                    BM.DOR = ds.Tables[0].Rows[i]["DOR"].ToString();
                    BM.WifeName = ds.Tables[0].Rows[i]["WifeName"].ToString();
                    BM.FamilyPension = ds.Tables[0].Rows[i]["NetFamilyPension"].ToString();
                    BM.Name = ds.Tables[0].Rows[i]["Name"].ToString();
                    BM.NetPension = ds.Tables[0].Rows[i]["NetPension"].ToString();                   
                    BM.PPONumber = ds.Tables[0].Rows[i]["PPOID"].ToString();
                    BM.FileNo = ds.Tables[0].Rows[i]["FileNO"].ToString();
                    BM.AccountNo = ds.Tables[0].Rows[i]["accno"].ToString() == "" ? "" : "`" + ds.Tables[0].Rows[i]["accno"].ToString();
                    BM.BankPPOID = ds.Tables[0].Rows[i]["BankPPONO"].ToString();
                    BM.BankAccountNo = ds.Tables[0].Rows[i]["BankAccount"].ToString();
                    BM.PensionerName = ds.Tables[0].Rows[i]["Pensionername"].ToString();
                    BM.recordStatus = Convert.ToInt32(ds.Tables[0].Rows[i]["RecordStatus"].ToString());
                    _AllUserDetailWithBank.Add(BM);
                }
            }

            ViewData["_AllUserDetailWithBank"] = _AllUserDetailWithBank;
            return View(); 
        }


        public ViewResult PPONotMatchWithuserDetail()
        {
            return View();
        }

        [HttpPost]
        public ViewResult PPONotMatchWithuserDetail(int Month, int Year,string Bankname)
        {
            List<AllUserDetailWithBank> _AllUserDetailWithBank = new List<AllUserDetailWithBank>();

            SqlConnection con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();


            SqlCommand cmd = new SqlCommand("PPONumberNotMatchWithuserDetail", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            cmd.Parameters.AddWithValue("@Month", Month);
            cmd.Parameters.AddWithValue("@year", Year);
            cmd.Parameters.AddWithValue("@bankname", Bankname);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    AllUserDetailWithBank BM = new AllUserDetailWithBank();
                    BM.BankNameT = ds.Tables[0].Rows[i]["BankName"].ToString();
                    BM.PensionerName = ds.Tables[0].Rows[i]["PensionerName"].ToString();
                    BM.BankPension = ds.Tables[0].Rows[i]["BasicPension"].ToString();
                    BM.BankPPOID = ds.Tables[0].Rows[i]["PPOID"].ToString();
                    BM.AccountNo = ds.Tables[0].Rows[i]["AccountNo"].ToString() == "" ? "" : "`" + ds.Tables[0].Rows[i]["AccountNo"].ToString();  
                    _AllUserDetailWithBank.Add(BM);
                }
            }

            ViewData["_AllUserDetailWithBank"] = _AllUserDetailWithBank;
            return View();
        }

        public ViewResult ExceptionReport()
        {
            return View();
        }

        [HttpPost]
        public ViewResult ExceptionReport(string Bankname, int Month, int Year, string FromAmount, string ToAmount)
        {
            Int32 fromamt = 0;
            Int32 TOamt = 10;
            if (FromAmount != "" && FromAmount != "0")
            {
                 fromamt = Convert.ToInt32(FromAmount);
            }
            if (ToAmount != "" && ToAmount != "0")
            {
                 TOamt = Convert.ToInt32(ToAmount);
            }


            var _userlist = from list in PE.tbluserdetails
                            join ba in PE.tblBankStatements on list.PPOID equals ba.PPOID
                            where ((ba.BasicPension - list.NetPension > fromamt && ba.BasicPension - list.NetPension < TOamt) || (ba.BasicPension - list.NetFamilyPension > fromamt && ba.BasicPension - list.NetFamilyPension < TOamt)) && list.BankName == (Bankname == "0" ? list.BankName : Bankname) && ba.UPloadMonth == Month && ba.Uploadyear == Year
                            select new
                            {
                                list.PPOID,
                                list.FileNo,
                                list.AccountNo,
                                list.Name,
                                list.NetPension,
                                list.NetFamilyPension,
                                list.FatherName,
                                list.DOR,
                                list.DOB,                               
                                list.BankName,
                                BankPPONumber = ba.PPOID,
                                PensionerName = ba.PensionerName,
                                BankbasicPension = ba.BasicPension,
                                BankNameNew = ba.BankName
                            };
            List<AllUserDetailWithBank> _AllUserDetailWithBank = new List<AllUserDetailWithBank>();
            foreach (var item in _userlist)
            {
                AllUserDetailWithBank um = new AllUserDetailWithBank();
                um.Bankname = item.BankName;
                um.BankNameT = item.BankNameNew;
                um.BankPension = Convert.ToString(item.BankbasicPension);
                um.BankPPOID = Convert.ToString(item.BankPPONumber);
                um.DOB = Convert.ToDateTime(item.DOB).ToString("dd/MM/yyyy");
                um.DOR = Convert.ToDateTime(item.DOR).ToString("dd/MM/yyyy");
                um.FamilyPension = Convert.ToString(item.NetFamilyPension);
                um.NetPension = Convert.ToString(item.NetPension);
                um.Name = item.Name;
                um.PensionerName = item.PensionerName;
                um.PPONumber = Convert.ToString(item.PPOID);
                um.AccountNo = item.AccountNo == "" ? "" : "`" + item.AccountNo;  
                um.FileNo = item.FileNo;
                _AllUserDetailWithBank.Add(um);
                
            }
            ViewData["_AllUserDetailWithBank"] = _AllUserDetailWithBank;

            return View();
        }

        public ViewResult GetFPButTakeBP()
        {
            return View();
        }
        
        [HttpPost]
        public ViewResult GetFPButTakeBP(string Bankname, string date)
        {
            DateTime _Date = Convert.ToDateTime(DateTime.ParseExact(date, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            var _userlist = from list in PE.tbluserdetails
                            join ba in PE.tblBankStatements on list.PPOID equals ba.PPOID
                            where list.POC == 3 && list.BasicPensionEndDate.Value < _Date && list.NetPension == ba.BasicPension && list.BankName == (Bankname == "0" ? list.BankName : Bankname) && ba.UPloadMonth == _Date.Month && ba.Uploadyear == _Date.Year
                            select new
                            {
                                list.PPOID,
                                list.FileNo,
                                list.Name,
                                list.NetPension,
                                list.NetFamilyPension,
                                list.FatherName,
                                list.DOR,
                                list.DOB,
                                list.AccountNo,
                                list.BankName,
                                BankPPONumber = ba.PPOID,
                                PensionerName = ba.PensionerName,
                                BankbasicPension = ba.BasicPension,
                                BankNameNew = ba.BankName,
                                list.DOE,
                                list.BasicPensionStartDate,
                                list.BasicPensionEndDate
                            };
            List<AllUserDetailWithBank> _AllUserDetailWithBank = new List<AllUserDetailWithBank>();
            foreach (var item in _userlist)
            {
                AllUserDetailWithBank um = new AllUserDetailWithBank();
                um.Bankname = item.BankName;
                um.BankNameT = item.BankNameNew;
                um.BankPension = Convert.ToString(item.BankbasicPension);
                um.BankPPOID = Convert.ToString(item.BankPPONumber);
                um.DOB = Convert.ToDateTime(item.DOB).ToString("dd/MM/yyyy");
                um.DOR = Convert.ToDateTime(item.DOR).ToString("dd/MM/yyyy");
                um.FamilyPension = Convert.ToString(item.NetFamilyPension);
                um.NetPension = Convert.ToString(item.NetPension);
                um.Name = item.Name;
                um.PensionerName = item.PensionerName;
                um.PPONumber = Convert.ToString(item.PPOID);
                um.DOE = Convert.ToDateTime(item.DOE).ToString("dd/MM/yyyy");
                um.BasicPensionstartdate = Convert.ToDateTime(item.BasicPensionStartDate).ToString("dd/MM/yyyy");
                um.BasicPensionEnddate = Convert.ToDateTime(item.BasicPensionEndDate).ToString("dd/MM/yyyy");
                um.FileNo = item.FileNo;
                um.AccountNo = item.AccountNo == "" ? "" : "`" + item.AccountNo;  
                _AllUserDetailWithBank.Add(um);
            }
            ViewData["_AllUserDetailWithBank"] = _AllUserDetailWithBank;
            return View();
        }



        public ViewResult BPFPNotMatchWithBank()
        {
            return View();
        }

        [HttpPost]
        public ViewResult BPFPNotMatchWithBank(string Bankname, string date)
        {
            DateTime _Date = Convert.ToDateTime(DateTime.ParseExact(date, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));

            var _userlist = from list in PE.tbluserdetails
                            join ba in PE.tblBankStatements on list.PPOID equals ba.PPOID
                            where list.POC == 3 && list.BasicPensionEndDate.Value < _Date && ba.BasicPension != list.NetPension && ba.BasicPension != list.NetFamilyPension && list.BankName == (Bankname == "0" ? list.BankName : Bankname) && ba.UPloadMonth == _Date.Month && ba.Uploadyear == _Date.Year
                            select new
                            {
                                list.PPOID,
                                list.FileNo,
                                list.Name,
                                list.WifeName,
                                list.NetPension,
                                list.NetFamilyPension,
                                list.FatherName,
                                list.DOR,
                                list.DOB,
                                list.AccountNo,
                                list.BankName,
                                BankPPONumber = ba.PPOID,
                                PensionerName = ba.PensionerName,
                                BankbasicPension = ba.BasicPension,
                                BankNameNew = ba.BankName,
                                list.DOE,
                                list.BasicPensionStartDate,
                                list.BasicPensionEndDate
                            };
            List<AllUserDetailWithBank> _AllUserDetailWithBank = new List<AllUserDetailWithBank>();
            foreach (var item in _userlist)
            {
                AllUserDetailWithBank um = new AllUserDetailWithBank();
                um.Bankname = item.BankName;
                um.BankNameT = item.BankNameNew;
                um.BankPension = Convert.ToString(item.BankbasicPension);
                um.BankPPOID = Convert.ToString(item.BankPPONumber);
                um.DOB = Convert.ToDateTime(item.DOB).ToString("dd/MM/yyyy");
                um.DOR = Convert.ToDateTime(item.DOR).ToString("dd/MM/yyyy");
                um.FamilyPension = Convert.ToString(item.NetFamilyPension);
                um.NetPension = Convert.ToString(item.NetPension);
                um.Name = item.Name;
                um.WifeName = item.WifeName;
                um.PensionerName = item.PensionerName;
                um.PPONumber = Convert.ToString(item.PPOID);
                um.DOE = Convert.ToDateTime(item.DOE).ToString("dd/MM/yyyy");
                um.BasicPensionstartdate = Convert.ToDateTime(item.BasicPensionStartDate).ToString("dd/MM/yyyy");
                um.BasicPensionEnddate = Convert.ToDateTime(item.BasicPensionEndDate).ToString("dd/MM/yyyy");
                um.FileNo = item.FileNo;
                um.AccountNo = item.AccountNo == "" ? "" : "`" + item.AccountNo;  
                _AllUserDetailWithBank.Add(um);
            }
            ViewData["_AllUserDetailWithBank"] = _AllUserDetailWithBank;

            return View();
        }


        public ViewResult ComparisionPensioner()
        {
            return View();
        }

        [HttpPost]
        public ViewResult ComparisionPensioner(string Bankname, int? FromMonth, int? FromYear, int? ToMonth, int? ToYear)
        {

            List<AllUserDetailWithBank> _AllUserDetailWithBank = new List<AllUserDetailWithBank>();

            SqlConnection con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();


            SqlCommand cmd = new SqlCommand("ComparisionOldandNewPensioner", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            cmd.Parameters.AddWithValue("@BankName", Bankname);
            cmd.Parameters.AddWithValue("@FromMonth", FromMonth);
            cmd.Parameters.AddWithValue("@fromYear", FromYear);
            cmd.Parameters.AddWithValue("@Toyear", ToYear);
            cmd.Parameters.AddWithValue("@ToMonth", ToMonth);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    AllUserDetailWithBank BM = new AllUserDetailWithBank();
                    BM.PensionerName = ds.Tables[0].Rows[i]["PensionerName"].ToString();
                    BM.BankNameT = ds.Tables[0].Rows[i]["BankName"].ToString();
                    BM.BankPension = ds.Tables[0].Rows[i]["BasicPension"].ToString();
                    BM.BankPPOID = ds.Tables[0].Rows[i]["PPOID"].ToString();
                    BM.Name = ds.Tables[0].Rows[i]["OldPension"].ToString();                    
                    _AllUserDetailWithBank.Add(BM);
                }
            }

            ViewData["AllUserDetailWithBank"] = _AllUserDetailWithBank;
            return View();  
        }

        public ViewResult PensionerNameReport()
        {
            return View();
        }

        [HttpPost]
        public ViewResult PensionerNameReport(string Bankname, int Month, int Year)
        {

            var _userlist = from list in PE.tbluserdetails
                            join ba in PE.tblBankStatements on list.PPOID equals ba.PPOID
                            where !list.Name.ToUpper().Equals(ba.PensionerName.ToUpper()) && list.BankName == (Bankname == "0" ? list.BankName : Bankname) && ba.UPloadMonth == Month && ba.Uploadyear == Year
                            select new
                            {
                                list.PPOID,
                                list.Name,
                                list.WifeName,
                                list.NetPension,
                                list.NetFamilyPension,
                                list.FatherName,
                                list.DOR,
                                list.DOB,
                                list.AccountNo,
                                list.BankName,
                                list.FileNo,
                                BankPPONumber = ba.PPOID,
                                PensionerName = ba.PensionerName,
                                BankbasicPension = ba.BasicPension,
                                BankNameNew = ba.BankName
                            };
            List<AllUserDetailWithBank> _AllUserDetailWithBank = new List<AllUserDetailWithBank>();
            foreach (var item in _userlist)
            {
                AllUserDetailWithBank um = new AllUserDetailWithBank();
                um.Bankname = item.BankName;
                um.BankNameT = item.BankNameNew;
                um.BankPension = Convert.ToString(item.BankbasicPension);
                um.BankPPOID = Convert.ToString(item.BankPPONumber);
                um.DOB = Convert.ToDateTime(item.DOB).ToString("dd/MM/yyyy");
                um.DOR = Convert.ToDateTime(item.DOR).ToString("dd/MM/yyyy");
                um.FamilyPension = Convert.ToString(item.NetFamilyPension);
                um.NetPension = Convert.ToString(item.NetPension);
                um.Name = item.Name;
                um.PensionerName = item.PensionerName;
                um.PPONumber = Convert.ToString(item.PPOID);
                um.FileNo = item.FileNo;
                um.AccountNo = item.AccountNo == "" ? "" : "`" + item.AccountNo;  
                um.WifeName = item.WifeName;
                _AllUserDetailWithBank.Add(um);
            }
            ViewData["_AllUserDetailWithBank"] = _AllUserDetailWithBank;


            return View();
        }

        public ViewResult AbstractPensionReport()
        {
            return View();
        }

        [HttpPost]
        public ViewResult AbstractPensionReport(int Month, int Year, string Bankname)
        {           
           string Remarks = new DateTime(Year,Month,1).ToString("MMM") + " , " + Year;
            ViewBag.MonthYear = Remarks;  

            List<AbstractReport> _AbstractReport = new List<AbstractReport>();

            SqlConnection con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();


            SqlCommand cmd = new SqlCommand("AbstractPensionReport", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            cmd.Parameters.AddWithValue("@Month", Month);
            cmd.Parameters.AddWithValue("@year", Year);
            cmd.Parameters.AddWithValue("@BankName", Bankname);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    AbstractReport AR = new AbstractReport();
                    AR.PPO = ds.Tables[0].Rows[i]["PPONumber"].ToString();
                    AR.PensionCount = ds.Tables[0].Rows[i]["netPension"].ToString();
                    AR.DCRG = ds.Tables[0].Rows[i]["DCRG"].ToString();
                    AR.Commutation = ds.Tables[0].Rows[i]["TotalComutation"].ToString();
                    AR.Total = Convert.ToString(Convert.ToInt32(ds.Tables[0].Rows[i]["netPension"].ToString()) + Convert.ToInt32(ds.Tables[0].Rows[i]["DCRG"].ToString()) + Convert.ToInt32(ds.Tables[0].Rows[i]["TotalComutation"].ToString()));
                    _AbstractReport.Add(AR);
                }
            }

            ViewData["AbstractReport"] = _AbstractReport;
            return View();
        }

        public ViewResult BankPensionReport()
        {
            return View();
        }

        [HttpPost]
        public ViewResult BankPensionReport(int Month, int Year, string Bankname)
        {
            List<BankPensionReport> _BankPensionReport = new List<BankPensionReport>();

            SqlConnection con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();

            SqlCommand cmd = new SqlCommand("BankPensionReport", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            cmd.Parameters.AddWithValue("@Month", Month);
            cmd.Parameters.AddWithValue("@year", Year);
            cmd.Parameters.AddWithValue("@BankName", Bankname);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    BankPensionReport AR = new BankPensionReport();
                    AR.PPO = ds.Tables[0].Rows[i]["PPONumber"].ToString();
                    AR.Name = ds.Tables[0].Rows[i]["Name"].ToString();
                    AR.Designation = ds.Tables[0].Rows[i]["Designation"].ToString();                    
                    AR.NetPension = Math.Round(Convert.ToDecimal(ds.Tables[0].Rows[i]["NetPension"].ToString())).ToString();
                    AR.BasicPension = Math.Round(Convert.ToDecimal(ds.Tables[0].Rows[i]["BasicPension"].ToString())).ToString();
                    AR.BankName = ds.Tables[0].Rows[i]["BankName"].ToString();
                    AR.AccountNo = ds.Tables[0].Rows[i]["AccountNo"].ToString() == "" ? "" : "`" + ds.Tables[0].Rows[i]["AccountNo"].ToString();  
                    AR.IFSCCode = ds.Tables[0].Rows[i]["IFSCCODE"].ToString();
                    _BankPensionReport.Add(AR);
                }
            }
            ViewData["BankPensionReport"] = _BankPensionReport;
            return View();
        }

        public ViewResult PPoPensionReport()
        {
            return View();
        }

        [HttpPost]
        public ViewResult PPoPensionReport(string PPO)
        {
            List<PensionRollModel> _PensionRollModel = new List<PensionRollModel>();

            SqlConnection con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();

            ViewBag.Message = "Pension payment detail for PPO Number " + PPO;
            SqlCommand cmd = new SqlCommand("Pension_GetDetailofPPONumber", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            cmd.Parameters.AddWithValue("@PPonumber", PPO);            
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    PensionRollModel PRM = new PensionRollModel();
                    PRM.Name = ds.Tables[0].Rows[i]["Name"].ToString();
                    PRM.Netpension = ds.Tables[0].Rows[i]["NetPension"].ToString();
                    PRM.BasicPension = ds.Tables[0].Rows[i]["BasicPension"].ToString();
                    PRM.AccountNO = ds.Tables[0].Rows[i]["AccountNo"].ToString() == "" ? "" : "`" + ds.Tables[0].Rows[i]["AccountNo"].ToString();
                    PRM.ADAAmount = ds.Tables[0].Rows[i]["AdaAmount"].ToString();
                    PRM.ADAArrear = ds.Tables[0].Rows[i]["AdaArrear"].ToString();
                    PRM.commutationAmount = ds.Tables[0].Rows[i]["CommutationAmount"].ToString() == string.Empty ? "0" : ds.Tables[0].Rows[i]["CommutationAmount"].ToString();
                    PRM.DCRG = ds.Tables[0].Rows[i]["DCRG"].ToString() == string.Empty ? "0" : ds.Tables[0].Rows[i]["DCRG"].ToString();
                    PRM.DCRGArrear = ds.Tables[0].Rows[i]["DCRGArrear"].ToString();
                    PRM.LTCAmount = ds.Tables[0].Rows[i]["LtcAmount"].ToString();
                    PRM.MedicalAllowence = ds.Tables[0].Rows[i]["MedicalAllowence"].ToString();
                    PRM.OtherArrear = ds.Tables[0].Rows[i]["OtherArrear"].ToString();
                    PRM.RecoveryAmount = ds.Tables[0].Rows[i]["RecoveryAmount"].ToString();
                    PRM.Taxamount = ds.Tables[0].Rows[i]["TaxAmount"].ToString();
                    PRM.TotalAmount = ds.Tables[0].Rows[i]["TotalAmount"].ToString();
                    PRM.TotalCommutation = ds.Tables[0].Rows[i]["TotalCommutaion"].ToString() == string.Empty ? "0" : ds.Tables[0].Rows[i]["TotalCommutaion"].ToString();
                    PRM.BankName = ds.Tables[0].Rows[i]["BankName"].ToString();
                    PRM.PaidDate = Convert.ToDateTime(ds.Tables[0].Rows[i]["date"]).ToString("dd/MM/yyyy");
                    PRM.Compulsorydate = Convert.ToDateTime(ds.Tables[0].Rows[i]["PaidDate"]).ToString("dd/MM/yyyy");
                    PRM.BasicPensionEndDate = Convert.ToDateTime(ds.Tables[0].Rows[i]["DCRGDate"]).ToString("dd/MM/yyyy");
                    PRM.Remarks = ds.Tables[0].Rows[i]["Remarks"].ToString();
                    _PensionRollModel.Add(PRM);
                }
            }
            ViewData["PPOPensionReport"] = _PensionRollModel;
            return View();
        }
        
        public ViewResult PensionPPOReport()
        {
            
                List<PensionRollModel> _PensionRollModel = new List<PensionRollModel>();

                SqlConnection con = new SqlConnection(str);
                if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                    con.Open();
                if (Session["Username"] != null)
                {
                    SqlCommand cmd = new SqlCommand("Pension_GetDetailofPPONumber", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = Int32.MaxValue;
                    cmd.Parameters.AddWithValue("@PPonumber", Convert.ToInt32(Session["Username"].ToString()));
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            PensionRollModel PRM = new PensionRollModel();
                            ViewBag.PPO = Session["Username"].ToString();
                            ViewBag.Name = ds.Tables[0].Rows[i]["Name"].ToString();
                            PRM.Netpension = ds.Tables[0].Rows[i]["NetPension"].ToString();
                            PRM.BasicPension = ds.Tables[0].Rows[i]["BasicPension"].ToString();
                            ViewBag.AccountNO = ds.Tables[0].Rows[i]["AccountNo"].ToString();
                            PRM.ADAAmount = ds.Tables[0].Rows[i]["AdaAmount"].ToString();
                            PRM.ADAArrear = ds.Tables[0].Rows[i]["AdaArrear"].ToString();
                            PRM.commutationAmount = ds.Tables[0].Rows[i]["CommutationAmount"].ToString() == string.Empty ? "0" : ds.Tables[0].Rows[i]["CommutationAmount"].ToString();
                            PRM.DCRG = ds.Tables[0].Rows[i]["DCRG"].ToString() == string.Empty ? "0" : ds.Tables[0].Rows[i]["DCRG"].ToString();
                            PRM.DCRGArrear = ds.Tables[0].Rows[i]["DCRGArrear"].ToString();
                            PRM.LTCAmount = ds.Tables[0].Rows[i]["LtcAmount"].ToString();
                            PRM.MedicalAllowence = ds.Tables[0].Rows[i]["MedicalAllowence"].ToString();
                            PRM.OtherArrear = ds.Tables[0].Rows[i]["OtherArrear"].ToString();
                            PRM.RecoveryAmount = ds.Tables[0].Rows[i]["RecoveryAmount"].ToString();
                            PRM.Taxamount = ds.Tables[0].Rows[i]["TaxAmount"].ToString();
                            PRM.TotalAmount = ds.Tables[0].Rows[i]["TotalAmount"].ToString();
                            PRM.TotalCommutation = ds.Tables[0].Rows[i]["TotalCommutaion"].ToString() == string.Empty ? "0" : ds.Tables[0].Rows[i]["TotalCommutaion"].ToString();
                            ViewBag.BankName = ds.Tables[0].Rows[i]["BankName"].ToString();
                            PRM.PaidDate = ds.Tables[0].Rows[i]["date"].ToString();
                            PRM.AccountNO = Convert.ToDateTime(ds.Tables[0].Rows[i]["PaidDate"]).ToString("dd/MM/yyyy");
                            _PensionRollModel.Add(PRM);
                        }
                    }
                }
                else
                {
                    FormsAuthentication.SignOut();
                    FormsAuthentication.RedirectToLoginPage();
                }
                ViewData["PPOPensionReport"] = _PensionRollModel;
                //return new RazorPDF.PdfResult(_PensionRollModel,"PensionPPOReport");

                return View();
        }

      

        public ViewResult ExceptionAmountReport()
        {
            return View();
        }

        [HttpPost]
        public ViewResult ExceptionAmountReport(int Month, int Year, string Bankname)
        {
            string _month = string.Empty;
            if (Month < 10)
            {
                _month = "0" + Month;
            }
            else
            {
                _month = Month.ToString();
            }
            string _FirstDayofTheMonth = "01" + "/" + _month + "/" + Year;
            DateTime _Date = Convert.ToDateTime(DateTime.ParseExact(_FirstDayofTheMonth, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));

            List<ExceptionAmountReport> _ExceptionAmountReport = new List<ExceptionAmountReport>();

            SqlConnection con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();

            SqlCommand cmd = new SqlCommand("ExceptionReport", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            cmd.Parameters.AddWithValue("@Month", Month);
            cmd.Parameters.AddWithValue("@year", Year);
            cmd.Parameters.AddWithValue("@PreviousMonth", _Date.AddMonths(-1).Month);
            cmd.Parameters.AddWithValue("@previousyear", _Date.AddMonths(-1).Year);
            cmd.Parameters.AddWithValue("@BankName", Bankname);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    ExceptionAmountReport EA = new ExceptionAmountReport();
                    EA.PPO = ds.Tables[0].Rows[i]["PPONumber"].ToString();
                    EA.Name = ds.Tables[0].Rows[i]["Name"].ToString();
                    EA.OldMedicalAmount = ds.Tables[0].Rows[i]["oldMedicalAllowence"].ToString();
                    EA.CurrentMedicalAmount = ds.Tables[0].Rows[i]["MedicalAllowence"].ToString();
                    EA.OldBasicPension = Math.Round(Convert.ToDecimal(ds.Tables[0].Rows[i]["OldBasicPension"].ToString())).ToString();
                    EA.CurrentBasicPension = Math.Round(Convert.ToDecimal(ds.Tables[0].Rows[i]["BasicPension"].ToString())).ToString();
                    EA.OldTaxAmount = Math.Round(Convert.ToDecimal(ds.Tables[0].Rows[i]["oldTaxAmount"].ToString())).ToString();
                    EA.CurrentTaxAmount = Math.Round(Convert.ToDecimal(ds.Tables[0].Rows[i]["TaxAmount"].ToString())).ToString();
                   
                    EA.BankName = ds.Tables[0].Rows[i]["BankName"].ToString();
                    EA.AccountNo = ds.Tables[0].Rows[i]["AccountNo"].ToString() == "" ? "" : "`" + ds.Tables[0].Rows[i]["AccountNo"].ToString();  

                    _ExceptionAmountReport.Add(EA);
                }
            }
            ViewData["ExceptionAmountReport"] = _ExceptionAmountReport;
            return View();
        }

        public ViewResult DuplicatePPOSameBank()
        {
            return View();
        }


        [HttpPost]
        public ViewResult DuplicatePPOSameBank(int Month, int Year)
        {
            List<AllUserDetailWithBank> _AllUserDetailWithBank = new List<AllUserDetailWithBank>();

            SqlConnection con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();

            SqlCommand cmd = new SqlCommand("GetsameMonthDuplicatePPO", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            cmd.Parameters.AddWithValue("@Month", Month);
            cmd.Parameters.AddWithValue("@Year", Year);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    AllUserDetailWithBank BM = new AllUserDetailWithBank();
                    BM.Bankname = ds.Tables[0].Rows[i]["UBANK"].ToString();                   
                    BM.WifeName = ds.Tables[0].Rows[i]["UWifeName"].ToString();                   
                    BM.Name = ds.Tables[0].Rows[i]["UNAme"].ToString();
                    BM.NetPension = ds.Tables[0].Rows[i]["UBasicPension"].ToString();
                    BM.PPONumber = ds.Tables[0].Rows[i]["PPOID"].ToString();
                    BM.AccountNo = ds.Tables[0].Rows[i]["UAccNO"].ToString() == "" ? "" : "`" + ds.Tables[0].Rows[i]["UAccNO"].ToString();  
                    BM.PensionerName = ds.Tables[0].Rows[i]["PensionerName"].ToString();
                    BM.BankPension = ds.Tables[0].Rows[i]["BasicPension"].ToString();
                    BM.BankNameT = ds.Tables[0].Rows[i]["BankName"].ToString();
                    BM.BankAccountNo = ds.Tables[0].Rows[i]["AccNo"].ToString() == "" ? "" : "`" + ds.Tables[0].Rows[i]["AccNo"].ToString();  
                    BM.DOB = ds.Tables[0].Rows[i]["UPPONO"].ToString();
                    _AllUserDetailWithBank.Add(BM);
                }
            }

            ViewData["_AllUserDetailWithBank"] = _AllUserDetailWithBank;
            return View();
        }

        public ViewResult DuplicatePPODifferentBank()
        {
            return View();
        }

        [HttpPost]
        public ViewResult DuplicatePPODifferentBank(int Month, int Year)
        {
            List<AllUserDetailWithBank> _AllUserDetailWithBank = new List<AllUserDetailWithBank>();

            SqlConnection con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();

            SqlCommand cmd = new SqlCommand("GetDifferentBankDuplicatePPO", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            cmd.Parameters.AddWithValue("@Month", Month);
            cmd.Parameters.AddWithValue("@Year", Year);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    AllUserDetailWithBank BM = new AllUserDetailWithBank();                 
                    BM.PPONumber = ds.Tables[0].Rows[i]["PPOID"].ToString();                    
                    BM.PensionerName = ds.Tables[0].Rows[i]["PensionerName"].ToString();
                    BM.BankPension = ds.Tables[0].Rows[i]["BasicPension"].ToString();
                    BM.BankNameT = ds.Tables[0].Rows[i]["BankName"].ToString();
                    BM.BankAccountNo = ds.Tables[0].Rows[i]["AccountNo"].ToString() == "" ? "" : "`" + ds.Tables[0].Rows[i]["AccountNo"].ToString();                   
                    _AllUserDetailWithBank.Add(BM);
                }
            }

            ViewData["_AllUserDetailWithBank"] = _AllUserDetailWithBank;
            return View();
        }

        public ViewResult AllUserDetailWithBankNew()
        {
            return View();
        }

        [HttpPost]
        public ViewResult AllUserDetailWithBankNew(string Bankname, int Month, int Year)
        {
            List<AllUserDetailWithBank> _AllUserDetailWithBank = new List<AllUserDetailWithBank>();

            SqlConnection con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();

            SqlCommand cmd = new SqlCommand("getMatchOrUnmatch_UserDetailAndBankStatementNew", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;

            cmd.Parameters.AddWithValue("@Month", Month);
            cmd.Parameters.AddWithValue("@year", Year);
            cmd.Parameters.AddWithValue("@bankname", Bankname);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    AllUserDetailWithBank BM = new AllUserDetailWithBank();
                    BM.Bankname = ds.Tables[0].Rows[i]["BAnkname"].ToString();
                    BM.BankNameT = ds.Tables[0].Rows[i]["BankNamet"].ToString();
                    BM.BankPension = ds.Tables[0].Rows[i]["BankPension"].ToString();
                    BM.BankPPOID = ds.Tables[0].Rows[i]["BankPPONumber"].ToString();
                    BM.AccountNo = ds.Tables[0].Rows[i]["AccountNo"].ToString() == "" ? "" : "`" + ds.Tables[0].Rows[i]["AccountNo"].ToString();                   
                    BM.FileNo = ds.Tables[0].Rows[i]["FileNo"].ToString();
                    BM.DOB = Convert.ToDateTime(ds.Tables[0].Rows[i]["DOB"].ToString()).ToString("dd/MM/yyyy");
                    BM.DOR = Convert.ToDateTime(ds.Tables[0].Rows[i]["DOR"].ToString()).ToString("dd/MM/yyyy");
                    BM.FamilyPension = ds.Tables[0].Rows[i]["NetFamilyPension"].ToString();
                    BM.Name = ds.Tables[0].Rows[i]["Name"].ToString();
                    BM.WifeName = ds.Tables[0].Rows[i]["WifeName"].ToString();
                    BM.NetPension = ds.Tables[0].Rows[i]["NetPension"].ToString();
                    BM.PensionerName = ds.Tables[0].Rows[i]["BankPensionarName"].ToString();
                    BM.PPONumber = ds.Tables[0].Rows[i]["PPOID"].ToString();
                    BM.BankAccountNo = ds.Tables[0].Rows[i]["BankAccountNo"].ToString() == "" ? "" : "`" + ds.Tables[0].Rows[i]["BankAccountNo"].ToString();                   
                    BM.DPAY = ds.Tables[0].Rows[i]["DPAY"].ToString();
                    BM.OtherAmount = ds.Tables[0].Rows[i]["OtherAmount"].ToString();
                    BM.OLDAge = ds.Tables[0].Rows[i]["OLDAge"].ToString();
                    BM.LTC = ds.Tables[0].Rows[i]["LTC"].ToString();
                    BM.AdaAmount = Math.Round(Convert.ToDecimal(ds.Tables[0].Rows[i]["AdaAmount"].ToString())).ToString();                    
                    BM.MedicalAmount = ds.Tables[0].Rows[i]["MedicalAmount"].ToString();
                    BM.CommutateAmount = ds.Tables[0].Rows[i]["CommutateAmount"].ToString();
                    BM.RecorveryAmount = ds.Tables[0].Rows[i]["RecorveryAmount"].ToString();
                    BM.ArrearAmount = ds.Tables[0].Rows[i]["ArrearAmount"].ToString();
                    BM.GrossAmount = ds.Tables[0].Rows[i]["GrossAmount"].ToString();
                    BM.Tax = ds.Tables[0].Rows[i]["Tax"].ToString();
                    BM.Netamount = ds.Tables[0].Rows[i]["Netamount"].ToString();
                    BM.recordStatus = Convert.ToInt32(ds.Tables[0].Rows[i]["RecordStatus"]);
                    BM.DA = Math.Round(Convert.ToDecimal(ds.Tables[0].Rows[i]["DA"].ToString())).ToString();
                    BM.MedicalAllowence = ds.Tables[0].Rows[i]["MedicalAll"].ToString();
                    BM.CommutationMonthly = ds.Tables[0].Rows[i]["CommutationMonthly"].ToString();
                    BM.Narration = ds.Tables[0].Rows[i]["Narration"].ToString();
                    BM.BasicPensionEnddate = ds.Tables[0].Rows[i]["BasicPentionEndDate"].ToString() == "" ? "1900-01-01" : ds.Tables[0].Rows[i]["BasicPentionEndDate"].ToString();

                    _AllUserDetailWithBank.Add(BM);
                }
            }

            ViewData["AllUserDetailWithBank"] = _AllUserDetailWithBank;
            Session["AllUserDetailWithBank"] = _AllUserDetailWithBank;
            return View();
        }

        public void ExportDataAllUserDetailWithBankNew()
        {
            List<AllUserDetailWithBank> ab = (List<AllUserDetailWithBank>)Session["AllUserDetailWithBank"];
            int RIBMatchCount = ab.Count;

            GridView gv = new GridView();
            gv.DataSource = ab;
            gv.DataBind();
            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment; filename=UserDetailWithBank.xls");
            Response.ContentType = "application/ms-excel";
            Response.Charset = "";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);
            gv.RenderControl(htw);
            Response.Output.Write(sw.ToString());
            Response.Flush();
            Response.End();            
        }



        public ViewResult AbstractPensionRoll()
        {
            return View();
        }

        [HttpPost]
        public ViewResult AbstractPensionRoll(int Month, int Year)
        {
            List<AllUserDetailWithBank> _AllUserDetailWithBank = new List<AllUserDetailWithBank>();
            con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();

            cmd = new SqlCommand("PreviousMonthReport", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            cmd.Parameters.AddWithValue("@Month", Month);
            cmd.Parameters.AddWithValue("@year", Year);
            SqlDataAdapter da = new SqlDataAdapter(cmd);            
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    AllUserDetailWithBank BM = new AllUserDetailWithBank();
                    BM.Bankname = ds.Tables[0].Rows[i]["MonthName"].ToString();                    // Month Name
                    BM.WifeName = ds.Tables[0].Rows[i]["Count"].ToString(); // Count
                    BM.FamilyPension = ds.Tables[0].Rows[i]["BasicPension"].ToString();// BasicPension
                    BM.Name = ds.Tables[0].Rows[i]["MedicalAllowence"].ToString();
                    BM.NetPension = ds.Tables[0].Rows[i]["AdaAmoount"].ToString();                    
                    _AllUserDetailWithBank.Add(BM);
                }
            }

            ViewData["_AllUserDetailWithBank"] = _AllUserDetailWithBank;
            return View();
        }

        public ViewResult DGRGDetail()
        {
            return View();
        }

        [HttpPost]
        public ViewResult DGRGDetail(string PPOID)
        {
            List<AllUserDetailWithBank> _AllUserDetailWithBank = new List<AllUserDetailWithBank>();

            con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();

            cmd = new SqlCommand("GetDCRGdetail", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            cmd.Parameters.AddWithValue("@PPOID", PPOID);            
            SqlDataAdapter da = new SqlDataAdapter(cmd);            
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    AllUserDetailWithBank BM = new AllUserDetailWithBank();
                    BM.PPONumber = ds.Tables[0].Rows[i]["PPONumber"].ToString();
                    BM.PensionerName = ds.Tables[0].Rows[i]["Name"].ToString();                    // Month Name
                    BM.RecorveryAmount = ds.Tables[0].Rows[i]["DCRGAmount"].ToString(); // Count
                    BM.OtherAmount = ds.Tables[0].Rows[i]["CommutationAmount"].ToString();// BasicPension
                    BM.Bankname = ds.Tables[0].Rows[i]["BankName"].ToString();
                    BM.AccountNo = ds.Tables[0].Rows[i]["AccountNO"].ToString() == "" ? "" : "`" + ds.Tables[0].Rows[i]["AccountNO"].ToString();                   
                    BM.Narration = ds.Tables[0].Rows[i]["Remarks"].ToString();
                    BM.DOB = ds.Tables[0].Rows[i]["PaidDate"].ToString();
                    _AllUserDetailWithBank.Add(BM);
                }
            }

            ViewData["_AllUserDetailWithBank"] = _AllUserDetailWithBank;
            return View();
        }

        public ViewResult AllUserDetailWithCommutationMedical()
        {
            return View();
        }

        [HttpPost]
        public ViewResult AllUserDetailWithCommutationMedical(string Bankname, int Month, int Year)
        {
            List<AllUserDetailWithBank> _AllUserDetailWithBank = new List<AllUserDetailWithBank>();

            con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();
          
            cmd = new SqlCommand("getMatchOrUnmatch_userDetailmatchnotBPFP", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            cmd.Parameters.AddWithValue("@Month", Month);
            cmd.Parameters.AddWithValue("@year", Year);
            cmd.Parameters.AddWithValue("@bankname", Bankname);
            SqlDataAdapter da = new SqlDataAdapter(cmd);            
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    AllUserDetailWithBank BM = new AllUserDetailWithBank();
                    BM.Bankname = ds.Tables[0].Rows[i]["BAnkname"].ToString();
                    BM.BankNameT = ds.Tables[0].Rows[i]["BankNamet"].ToString();
                    BM.BankPension = ds.Tables[0].Rows[i]["BankPension"].ToString();
                    BM.BankPPOID = ds.Tables[0].Rows[i]["BankPPONumber"].ToString();
                    BM.AccountNo = ds.Tables[0].Rows[i]["AccountNo"].ToString() == "" ? "" : "`" + ds.Tables[0].Rows[i]["AccountNo"].ToString();                   
                    BM.FileNo = ds.Tables[0].Rows[i]["FileNo"].ToString();
                    BM.DOB = Convert.ToDateTime(ds.Tables[0].Rows[i]["DOB"].ToString()).ToString("dd/MM/yyyy");
                    BM.DOR = Convert.ToDateTime(ds.Tables[0].Rows[i]["DOR"].ToString()).ToString("dd/MM/yyyy");
                    BM.FamilyPension = ds.Tables[0].Rows[i]["NetFamilyPension"].ToString();
                    BM.Name = ds.Tables[0].Rows[i]["Name"].ToString();
                    BM.WifeName = ds.Tables[0].Rows[i]["WifeName"].ToString();
                    BM.NetPension = ds.Tables[0].Rows[i]["NetPension"].ToString();
                    BM.PensionerName = ds.Tables[0].Rows[i]["BankPensionarName"].ToString();
                    BM.PPONumber = ds.Tables[0].Rows[i]["PPOID"].ToString();
                    BM.BankAccountNo = ds.Tables[0].Rows[i]["BankAccountNo"].ToString() == "" ? "" : "`" + ds.Tables[0].Rows[i]["BankAccountNo"].ToString();                   
                    BM.DPAY = ds.Tables[0].Rows[i]["DPAY"].ToString();
                    BM.OtherAmount = ds.Tables[0].Rows[i]["OtherAmount"].ToString();
                    BM.OLDAge = ds.Tables[0].Rows[i]["OLDAge"].ToString();
                    BM.LTC = ds.Tables[0].Rows[i]["LTC"].ToString();
                    BM.AdaAmount = Math.Round(Convert.ToDecimal(ds.Tables[0].Rows[i]["AdaAmount"].ToString())).ToString();
                    BM.MedicalAmount = ds.Tables[0].Rows[i]["MedicalAmount"].ToString();
                    BM.CommutateAmount = ds.Tables[0].Rows[i]["CommutateAmount"].ToString();
                    BM.RecorveryAmount = ds.Tables[0].Rows[i]["RecorveryAmount"].ToString();
                    BM.ArrearAmount = ds.Tables[0].Rows[i]["ArrearAmount"].ToString();
                    BM.GrossAmount = ds.Tables[0].Rows[i]["GrossAmount"].ToString();
                    BM.Tax = ds.Tables[0].Rows[i]["Tax"].ToString();
                    BM.Netamount = ds.Tables[0].Rows[i]["Netamount"].ToString();
                    BM.DA = Math.Round(Convert.ToDecimal(ds.Tables[0].Rows[i]["DA"].ToString())).ToString();
                    BM.MedicalAllowence = ds.Tables[0].Rows[i]["MedicalAll"].ToString();
                    BM.CommutationMonthly = ds.Tables[0].Rows[i]["CommutationMonthly"].ToString();
                    BM.Narration = ds.Tables[0].Rows[i]["Narration"].ToString();
                    BM.BasicPensionEnddate = ds.Tables[0].Rows[i]["BasicPentionEndDate"].ToString() == "" ? "1900-01-01" : ds.Tables[0].Rows[i]["BasicPentionEndDate"].ToString();
                    BM.recordStatus = Convert.ToInt32(ds.Tables[0].Rows[i]["RecordStatus"].ToString());
                    BM.DOE = Convert.ToDateTime(ds.Tables[0].Rows[i]["DOE"].ToString()).ToString("dd/MM/yyyy");
                    BM.POC = ds.Tables[0].Rows[i]["POC"].ToString();
                    _AllUserDetailWithBank.Add(BM);
                }
            }

            ViewData["AllUserDetailWithBank"] = _AllUserDetailWithBank;
            Session["AllUserDetailWithBank"] = _AllUserDetailWithBank;
            return View();
        }

        public ViewResult IssueInBasicPensionAndFamilyBasisPOC()
        {
            return View();
        }

        [HttpPost]
        public ViewResult IssueInBasicPensionAndFamilyBasisPOC(string Bankname, int Month, int Year)
        {
            List<AllUserDetailWithBank> _AllUserDetailWithBank = new List<AllUserDetailWithBank>();

            con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();

            cmd = new SqlCommand("getMatchOrUnmatch_userDetailmatchnotBPFP1", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            cmd.Parameters.AddWithValue("@Month", Month);
            cmd.Parameters.AddWithValue("@year", Year);
            cmd.Parameters.AddWithValue("@bankname", Bankname);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    AllUserDetailWithBank BM = new AllUserDetailWithBank();
                    BM.Bankname = ds.Tables[0].Rows[i]["BAnkname"].ToString();
                    BM.BankNameT = ds.Tables[0].Rows[i]["BankNamet"].ToString();
                    BM.BankPension = ds.Tables[0].Rows[i]["BankPension"].ToString();
                    BM.BankPPOID = ds.Tables[0].Rows[i]["BankPPONumber"].ToString();
                    BM.AccountNo = ds.Tables[0].Rows[i]["AccountNo"].ToString() == "" ? "" : "`" + ds.Tables[0].Rows[i]["AccountNo"].ToString();
                    BM.FileNo = ds.Tables[0].Rows[i]["FileNo"].ToString();
                    BM.DOB = Convert.ToDateTime(ds.Tables[0].Rows[i]["DOB"].ToString()).ToString("dd/MM/yyyy");
                    BM.DOR = Convert.ToDateTime(ds.Tables[0].Rows[i]["DOR"].ToString()).ToString("dd/MM/yyyy");
                    BM.FamilyPension = ds.Tables[0].Rows[i]["NetFamilyPension"].ToString();
                    BM.Name = ds.Tables[0].Rows[i]["Name"].ToString();
                    BM.WifeName = ds.Tables[0].Rows[i]["WifeName"].ToString();
                    BM.NetPension = ds.Tables[0].Rows[i]["NetPension"].ToString();
                    BM.PensionerName = ds.Tables[0].Rows[i]["BankPensionarName"].ToString();
                    BM.PPONumber = ds.Tables[0].Rows[i]["PPOID"].ToString();
                    BM.BankAccountNo = ds.Tables[0].Rows[i]["BankAccountNo"].ToString() == "" ? "" : "`" + ds.Tables[0].Rows[i]["BankAccountNo"].ToString();
                    BM.DPAY = ds.Tables[0].Rows[i]["DPAY"].ToString();
                    BM.OtherAmount = ds.Tables[0].Rows[i]["OtherAmount"].ToString();
                    BM.OLDAge = ds.Tables[0].Rows[i]["OLDAge"].ToString();
                    BM.LTC = ds.Tables[0].Rows[i]["LTC"].ToString();
                    BM.AdaAmount = Math.Round(Convert.ToDecimal(ds.Tables[0].Rows[i]["AdaAmount"].ToString())).ToString();
                    BM.MedicalAmount = ds.Tables[0].Rows[i]["MedicalAmount"].ToString();
                    BM.CommutateAmount = ds.Tables[0].Rows[i]["CommutateAmount"].ToString();
                    BM.RecorveryAmount = ds.Tables[0].Rows[i]["RecorveryAmount"].ToString();
                    BM.ArrearAmount = ds.Tables[0].Rows[i]["ArrearAmount"].ToString();
                    BM.GrossAmount = ds.Tables[0].Rows[i]["GrossAmount"].ToString();
                    BM.Tax = ds.Tables[0].Rows[i]["Tax"].ToString();
                    BM.Netamount = ds.Tables[0].Rows[i]["Netamount"].ToString();
                    BM.DA = Math.Round(Convert.ToDecimal(ds.Tables[0].Rows[i]["DA"].ToString())).ToString();
                    BM.MedicalAllowence = ds.Tables[0].Rows[i]["MedicalAll"].ToString();
                    BM.CommutationMonthly = ds.Tables[0].Rows[i]["CommutationMonthly"].ToString();
                    BM.Narration = ds.Tables[0].Rows[i]["Narration"].ToString();
                    BM.BasicPensionEnddate = ds.Tables[0].Rows[i]["BasicPentionEndDate"].ToString() == "" ? "1900-01-01" : ds.Tables[0].Rows[i]["BasicPentionEndDate"].ToString();
                    BM.recordStatus = Convert.ToInt32(ds.Tables[0].Rows[i]["RecordStatus"].ToString());
                    BM.DOE = Convert.ToDateTime(ds.Tables[0].Rows[i]["DOE"].ToString()).ToString("dd/MM/yyyy");
                    BM.POC = ds.Tables[0].Rows[i]["POC"].ToString();
                    _AllUserDetailWithBank.Add(BM);
                }
            }

            ViewData["AllUserDetailWithBank"] = _AllUserDetailWithBank;
            Session["AllUserDetailWithBank"] = _AllUserDetailWithBank;
            return View();
        }




        public ViewResult AllUserDetailWithCommutationMedicalUnMatch()
        {
            return View();
        }

        [HttpPost]
        public ViewResult AllUserDetailWithCommutationMedicalUnMatch(string Bankname, int Month, int Year)
        {
            List<AllUserDetailWithBank> _AllUserDetailWithBank = new List<AllUserDetailWithBank>();

            con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();


            cmd = new SqlCommand("getMatchOrUnmatch_UserDetailAndBankStatementCommutationMedicalNotMatch", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            cmd.Parameters.AddWithValue("@Month", Month);
            cmd.Parameters.AddWithValue("@year", Year);
            cmd.Parameters.AddWithValue("@bankname", Bankname);
            SqlDataAdapter da = new SqlDataAdapter(cmd);            
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    AllUserDetailWithBank BM = new AllUserDetailWithBank();
                    BM.Bankname = ds.Tables[0].Rows[i]["BAnkname"].ToString();
                    BM.BankNameT = ds.Tables[0].Rows[i]["BankNamet"].ToString();
                    BM.BankPension = ds.Tables[0].Rows[i]["BankPension"].ToString();
                    BM.BankPPOID = ds.Tables[0].Rows[i]["BankPPONumber"].ToString();
                    BM.AccountNo = ds.Tables[0].Rows[i]["AccountNo"].ToString() == "" ? "" : "`" + ds.Tables[0].Rows[i]["AccountNo"].ToString();
                    BM.FileNo = ds.Tables[0].Rows[i]["FileNo"].ToString();
                    BM.DOB = Convert.ToDateTime(ds.Tables[0].Rows[i]["DOB"].ToString()).ToString("dd/MM/yyyy");
                    BM.DOR = Convert.ToDateTime(ds.Tables[0].Rows[i]["DOR"].ToString()).ToString("dd/MM/yyyy");
                    BM.FamilyPension = ds.Tables[0].Rows[i]["NetFamilyPension"].ToString();
                    BM.Name = ds.Tables[0].Rows[i]["Name"].ToString();
                    BM.WifeName = ds.Tables[0].Rows[i]["WifeName"].ToString();
                    BM.NetPension = ds.Tables[0].Rows[i]["NetPension"].ToString();
                    BM.PensionerName = ds.Tables[0].Rows[i]["BankPensionarName"].ToString();
                    BM.PPONumber = ds.Tables[0].Rows[i]["PPOID"].ToString();
                    BM.BankAccountNo = ds.Tables[0].Rows[i]["BankAccountNo"].ToString() == "" ? "" : "`" + ds.Tables[0].Rows[i]["BankAccountNo"].ToString();
                    BM.DPAY = ds.Tables[0].Rows[i]["DPAY"].ToString();
                    BM.OtherAmount = ds.Tables[0].Rows[i]["OtherAmount"].ToString();
                    BM.OLDAge = ds.Tables[0].Rows[i]["OLDAge"].ToString();
                    BM.LTC = ds.Tables[0].Rows[i]["LTC"].ToString();
                    BM.AdaAmount = Math.Round(Convert.ToDecimal(ds.Tables[0].Rows[i]["AdaAmount"].ToString())).ToString();

                    BM.MedicalAmount = ds.Tables[0].Rows[i]["MedicalAmount"].ToString();
                    BM.CommutateAmount = ds.Tables[0].Rows[i]["CommutateAmount"].ToString();
                    BM.RecorveryAmount = ds.Tables[0].Rows[i]["RecorveryAmount"].ToString();
                    BM.ArrearAmount = ds.Tables[0].Rows[i]["ArrearAmount"].ToString();
                    BM.GrossAmount = ds.Tables[0].Rows[i]["GrossAmount"].ToString();
                    BM.Tax = ds.Tables[0].Rows[i]["Tax"].ToString();
                    BM.Netamount = ds.Tables[0].Rows[i]["Netamount"].ToString();

                    BM.DA = Math.Round(Convert.ToDecimal(ds.Tables[0].Rows[i]["DA"].ToString())).ToString();
                    BM.MedicalAllowence = ds.Tables[0].Rows[i]["MedicalAll"].ToString();
                    BM.CommutationMonthly = ds.Tables[0].Rows[i]["CommutationMonthly"].ToString();
                    BM.Narration = ds.Tables[0].Rows[i]["Narration"].ToString();
                    _AllUserDetailWithBank.Add(BM);
                }
            }

            ViewData["AllUserDetailWithBank"] = _AllUserDetailWithBank;
            Session["AllUserDetailWithBank"] = _AllUserDetailWithBank;
            return View();
        }

        public ViewResult AllUserDetailWithBankBPFPNotmatchBank()
        {
            return View();
        }

        [HttpPost]
        public ViewResult AllUserDetailWithBankBPFPNotmatchBank(string Bankname, int Month, int Year)
        {
            List<AllUserDetailWithBank> _AllUserDetailWithBank = new List<AllUserDetailWithBank>();

            con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();


            cmd = new SqlCommand("UnMatchBasicFamilyWithBank", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            cmd.Parameters.AddWithValue("@Month", Month);
            cmd.Parameters.AddWithValue("@year", Year);
            cmd.Parameters.AddWithValue("@bankname", Bankname);
            SqlDataAdapter da = new SqlDataAdapter(cmd);            
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    AllUserDetailWithBank BM = new AllUserDetailWithBank();
                    BM.Bankname = ds.Tables[0].Rows[i]["BAnkname"].ToString();
                    BM.BankNameT = ds.Tables[0].Rows[i]["BankNamet"].ToString();
                    BM.BankPension = ds.Tables[0].Rows[i]["BankPension"].ToString();
                    BM.BankPPOID = ds.Tables[0].Rows[i]["BankPPONumber"].ToString();
                    BM.AccountNo = ds.Tables[0].Rows[i]["AccountNo"].ToString() == "" ? "" : "`" + ds.Tables[0].Rows[i]["AccountNo"].ToString();
                    BM.FileNo = ds.Tables[0].Rows[i]["FileNo"].ToString();
                    BM.DOB = Convert.ToDateTime(ds.Tables[0].Rows[i]["DOB"].ToString()).ToString("dd/MM/yyyy");
                    BM.DOR = Convert.ToDateTime(ds.Tables[0].Rows[i]["DOR"].ToString()).ToString("dd/MM/yyyy");
                    BM.FamilyPension = ds.Tables[0].Rows[i]["NetFamilyPension"].ToString();
                    BM.Name = ds.Tables[0].Rows[i]["Name"].ToString();
                    BM.WifeName = ds.Tables[0].Rows[i]["WifeName"].ToString();
                    BM.NetPension = ds.Tables[0].Rows[i]["NetPension"].ToString();
                    BM.PensionerName = ds.Tables[0].Rows[i]["BankPensionarName"].ToString();
                    BM.PPONumber = ds.Tables[0].Rows[i]["PPOID"].ToString();
                    BM.BankAccountNo = ds.Tables[0].Rows[i]["BankAccountNo"].ToString() == "" ? "" : "`" + ds.Tables[0].Rows[i]["BankAccountNo"].ToString();
                    BM.DPAY = ds.Tables[0].Rows[i]["DPAY"].ToString();
                    BM.OtherAmount = ds.Tables[0].Rows[i]["OtherAmount"].ToString();
                    BM.OLDAge = ds.Tables[0].Rows[i]["OLDAge"].ToString();
                    BM.LTC = ds.Tables[0].Rows[i]["LTC"].ToString();
                    BM.AdaAmount = Math.Round(Convert.ToDecimal(ds.Tables[0].Rows[i]["AdaAmount"].ToString())).ToString();

                    BM.MedicalAmount = ds.Tables[0].Rows[i]["MedicalAmount"].ToString();
                    BM.CommutateAmount = ds.Tables[0].Rows[i]["CommutateAmount"].ToString();
                    BM.RecorveryAmount = ds.Tables[0].Rows[i]["RecorveryAmount"].ToString();
                    BM.ArrearAmount = ds.Tables[0].Rows[i]["ArrearAmount"].ToString();
                    BM.GrossAmount = ds.Tables[0].Rows[i]["GrossAmount"].ToString();
                    BM.Tax = ds.Tables[0].Rows[i]["Tax"].ToString();
                    BM.Netamount = ds.Tables[0].Rows[i]["Netamount"].ToString();

                    BM.DA = Math.Round(Convert.ToDecimal(ds.Tables[0].Rows[i]["DA"].ToString())).ToString();
                    BM.MedicalAllowence = ds.Tables[0].Rows[i]["MedicalAll"].ToString();
                    BM.CommutationMonthly = ds.Tables[0].Rows[i]["CommutationMonthly"].ToString();
                    BM.Narration = ds.Tables[0].Rows[i]["Narration"].ToString();


                    _AllUserDetailWithBank.Add(BM);
                }
            }

            ViewData["AllUserDetailWithBank"] = _AllUserDetailWithBank;
            Session["AllUserDetailWithBank"] = _AllUserDetailWithBank;
            return View();
        }

        public ViewResult ComparisionReportForLastMonthPPO()
        {
            return View();
        }

        [HttpPost]
        public ViewResult ComparisionReportForLastMonthPPO(string Bankname, int Month, int Year)
        {
            List<AllUserDetailWithBank> _AllUserDetailWithBank = new List<AllUserDetailWithBank>();

            con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();


            cmd = new SqlCommand("ComparisionReportForLastMonthPPO", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;

            cmd.Parameters.AddWithValue("@Month", Month);
            cmd.Parameters.AddWithValue("@year", Year);
            cmd.Parameters.AddWithValue("@bankname", Bankname);
            SqlDataAdapter da = new SqlDataAdapter(cmd);            
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    AllUserDetailWithBank BM = new AllUserDetailWithBank();
                    BM.PPONumber = ds.Tables[0].Rows[i]["PPOID"].ToString();
                    BM.PensionerName = ds.Tables[0].Rows[i]["PensionerName"].ToString();
                    BM.BankPension = ds.Tables[0].Rows[i]["BasicPension"].ToString();

                    BM.MedicalAllowence = ds.Tables[0].Rows[i]["MedicalAmount"].ToString();
                    BM.CommutationMonthly = ds.Tables[0].Rows[i]["CommutateAmount"].ToString();
                    BM.Narration = ds.Tables[0].Rows[i]["LA"].ToString();
                    BM.Bankname = ds.Tables[0].Rows[i]["Bank"].ToString();
                    _AllUserDetailWithBank.Add(BM);
                }
            }

            ViewData["AllUserDetailWithBank"] = _AllUserDetailWithBank;
            return View();
        }

        public ViewResult LastMonthBasicPensionMedicalCommutation()
        {
            return View();
        }

        [HttpPost]
        public ViewResult LastMonthBasicPensionMedicalCommutation(string Bankname, int Month, int Year)
        {
            List<AllUserDetailWithBank> _AllUserDetailWithBank = new List<AllUserDetailWithBank>();

            con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();


            cmd = new SqlCommand("ComparisionReportToBPFPMEdicalCommutaion", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            cmd.Parameters.AddWithValue("@Month", Month);
            cmd.Parameters.AddWithValue("@year", Year);
            cmd.Parameters.AddWithValue("@BankName", Bankname);
            SqlDataAdapter da = new SqlDataAdapter(cmd);            
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    AllUserDetailWithBank BM = new AllUserDetailWithBank();
                    BM.PPONumber = ds.Tables[0].Rows[i]["LPPONUMBER"].ToString();
                    BM.PensionerName = ds.Tables[0].Rows[i]["LPensionerName"].ToString();
                    BM.BankPension = ds.Tables[0].Rows[i]["LBasicPension"].ToString();
                    BM.MedicalAllowence = ds.Tables[0].Rows[i]["LMedicalamount"].ToString();
                    BM.CommutationMonthly = ds.Tables[0].Rows[i]["LCommutationAmount"].ToString();

                    BM.BankPPOID = ds.Tables[0].Rows[i]["CPPONumber"].ToString();
                    BM.Name = ds.Tables[0].Rows[i]["CPensionerName"].ToString();
                    BM.NetPension = ds.Tables[0].Rows[i]["CBasicPension"].ToString();// Basic Pension 
                    BM.MedicalAllowence = ds.Tables[0].Rows[i]["CMedicalAmount"].ToString();
                    BM.CommutateAmount = ds.Tables[0].Rows[i]["CCommutationAmount"].ToString();                    
                    BM.Bankname = ds.Tables[0].Rows[i]["Bank"].ToString();
                    _AllUserDetailWithBank.Add(BM);
                }
            }

            ViewData["AllUserDetailWithBank"] = _AllUserDetailWithBank;
            return View();
        }

        public ViewResult PensionerHistory()
        {
            return View();
        }

        [HttpPost]
        public ViewResult PensionerHistory(int PPO)
        {
            List<BankStatement> _BankMatchStatement = new List<BankStatement>();

            con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();

            cmd = new SqlCommand("GetPensionerDetail", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            cmd.Parameters.AddWithValue("@PPO", PPO);            
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    BankStatement BM = new BankStatement();
                    BM.PPONumber = ds.Tables[0].Rows[i]["PPOID"].ToString();
                    BM.PensionerName = ds.Tables[0].Rows[i]["PensionerName"].ToString();
                    BM.BasicPension = ds.Tables[0].Rows[i]["BasicPension"].ToString();
                    BM.DPay = ds.Tables[0].Rows[i]["DPay"].ToString();
                    BM.LTC = ds.Tables[0].Rows[i]["LTC"].ToString();
                    BM.AdaAmount = ds.Tables[0].Rows[i]["AdaAmount"].ToString();
                    BM.MedicalAmount = ds.Tables[0].Rows[i]["MedicalAmount"].ToString();
                    BM.CommutateAmount = ds.Tables[0].Rows[i]["CommutateAmount"].ToString();
                    BM.RecorveryAmount = ds.Tables[0].Rows[i]["RecorveryAmount"].ToString();
                    BM.ArrearAmount = ds.Tables[0].Rows[i]["ArrearAmount"].ToString();
                    BM.GrossAmount = ds.Tables[0].Rows[i]["GrossAmount"].ToString();
                    BM.TaxAmount = ds.Tables[0].Rows[i]["TaxAmount"].ToString();
                    BM.NetAmount = ds.Tables[0].Rows[i]["NetAmount"].ToString();
                    BM.AccountNo = ds.Tables[0].Rows[i]["AccountNo"].ToString();
                    BM.BankName = ds.Tables[0].Rows[i]["BankName"].ToString();
                    BM.Narration = ds.Tables[0].Rows[i]["Narration"].ToString();
                    BM.OldAge = ds.Tables[0].Rows[i]["OrderMonth"].ToString();
                    _BankMatchStatement.Add(BM);
                }
            }

            ViewData["BankMatchStatement"] = _BankMatchStatement;
            return View();
        }

        public ViewResult BasicPensionDifference()
        {
            return View();
        }

        [HttpPost]
        public ViewResult BasicPensionDifference(string BankName, int Month, int Year)
        {
            List<BankStatement> _BankMatchStatement = new List<BankStatement>();

            con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();

            cmd = new SqlCommand("DifferentBasicPensionInMonth", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            cmd.Parameters.AddWithValue("@Month", Month);
            cmd.Parameters.AddWithValue("@Year", Year);
            cmd.Parameters.AddWithValue("@BankName", BankName);            
            SqlDataAdapter da = new SqlDataAdapter(cmd);            
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    BankStatement BM = new BankStatement();
                    BM.PPONumber = ds.Tables[0].Rows[i]["PPOID"].ToString();
                    BM.PensionerName = ds.Tables[0].Rows[i]["PensionerName"].ToString();
                    BM.BasicPension = ds.Tables[0].Rows[i]["BasicPension"].ToString();                   
                    BM.MedicalAmount = ds.Tables[0].Rows[i]["MedicalAmount"].ToString();
                    BM.CommutateAmount = ds.Tables[0].Rows[i]["CommutateAmount"].ToString();                    
                    BM.AccountNo = ds.Tables[0].Rows[i]["AccountNo"].ToString();
                    BM.BankName = ds.Tables[0].Rows[i]["BankName"].ToString();
                    BM.Narration = ds.Tables[0].Rows[i]["Narration"].ToString();
                    BM.LTC = ds.Tables[0].Rows[i]["OrderMonth"].ToString();
                    _BankMatchStatement.Add(BM);
                }
            }

            ViewData["BankMatchStatement"] = _BankMatchStatement;
            return View();
        }

        public ViewResult MonthWisePensionList()
        {
            return View();
        }

        [HttpPost]
        public ViewResult MonthWisePensionList(string BankName, int Month, int Year)
        {
            List<AllUserDetailWithBank> _AllUserDetailWithBank = new List<AllUserDetailWithBank>();

            con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();

            cmd = new SqlCommand("GetPensionerDetailMonthwise", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            cmd.Parameters.AddWithValue("@BankName", BankName);
            cmd.Parameters.AddWithValue("@Month", Month);
            cmd.Parameters.AddWithValue("@Year", Year);
            SqlDataAdapter da = new SqlDataAdapter(cmd);            
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    AllUserDetailWithBank BM = new AllUserDetailWithBank();
                    BM.PPONumber = ds.Tables[0].Rows[i]["PPOID"].ToString();
                    BM.PensionerName = ds.Tables[0].Rows[i]["Name"].ToString();
                    BM.Name = ds.Tables[0].Rows[i]["FatherName"].ToString();
                    BM.WifeName = ds.Tables[0].Rows[i]["WifeName"].ToString();
                    BM.NetPension = ds.Tables[0].Rows[i]["NetPension"].ToString();
                    BM.FamilyPension = ds.Tables[0].Rows[i]["NetFamilyPension"].ToString();
                    BM.MedicalAllowence = ds.Tables[0].Rows[i]["MedicalAllowence"].ToString();

                    BM.CommutationMonthly = ds.Tables[0].Rows[i]["CommutationPensionMonthly"].ToString();
                    BM.Bankname = ds.Tables[0].Rows[i]["BankName"].ToString();
                    BM.AccountNo = ds.Tables[0].Rows[i]["AccountNo"].ToString();// Basic Pension                     
                    BM.BankAccountNo = ds.Tables[0].Rows[i]["OrderMonth"].ToString();// Basic Pension                     
                    _AllUserDetailWithBank.Add(BM);
                }
            }

            ViewData["AllUserDetailWithBank"] = _AllUserDetailWithBank;
            return View();
        }

        public ViewResult DifferenceWithPentionRoll()
        {
            return View();
        }

        [HttpPost]
        public ViewResult DifferenceWithPentionRoll(string Bankname)
        {
            
            List<AllUserDetailWithBank> _AllUserDetailWithBank = new List<AllUserDetailWithBank>();
            con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();

            cmd = new SqlCommand("GetPPOListwhoseBPMedicaldiff", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            cmd.Parameters.AddWithValue("@BankName", Bankname);            
            SqlDataAdapter da = new SqlDataAdapter(cmd);            
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {

                    AllUserDetailWithBank BM = new AllUserDetailWithBank();
                    BM.PPONumber = ds.Tables[0].Rows[i]["PPONumber"].ToString();
                    BM.PensionerName = ds.Tables[0].Rows[i]["Name"].ToString();
                    BM.Name = ds.Tables[0].Rows[i]["BasicPension"].ToString();
                    BM.WifeName = ds.Tables[0].Rows[i]["MedicalAllowence"].ToString();
                    BM.NetPension = ds.Tables[0].Rows[i]["CommutationAmount"].ToString();
                    BM.Bankname = ds.Tables[0].Rows[i]["BankName"].ToString();
                    BM.AccountNo = ds.Tables[0].Rows[i]["AccountNo"].ToString();// Basic Pension                     

                    BM.Narration = ds.Tables[0].Rows[i]["Name"].ToString();
                    BM.FamilyPension = ds.Tables[0].Rows[i]["BasicPenion"].ToString();
                    BM.MedicalAllowence = ds.Tables[0].Rows[i]["MedicalAll"].ToString();
                    BM.CommutationMonthly = ds.Tables[0].Rows[i]["Commutation"].ToString();                    
                    BM.BankAccountNo = ds.Tables[0].Rows[i]["date"].ToString();                     
                    _AllUserDetailWithBank.Add(BM);
                }
            }
            
            ViewData["_AllUserDetailWithBank"] = _AllUserDetailWithBank;
            return View();
        }

        public ViewResult PensionRollDetailWithTax()
        {
            return View();
        }

        [HttpPost]
        public ViewResult PensionRollDetailWithTax(String StartDate, String EndDate, String BankName, String TargetDate)
        {
            List<PensionRollModel> _PensionModel = new List<PensionRollModel>();
            DateTime _StartDate = Convert.ToDateTime(DateTime.ParseExact(StartDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            DateTime _EndDate = Convert.ToDateTime(DateTime.ParseExact(EndDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            DateTime _TargetDate;
            ViewBag.TargetDate = TargetDate;
            if (!String.IsNullOrEmpty(TargetDate))
            {
                 _TargetDate = Convert.ToDateTime(DateTime.ParseExact(TargetDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));                 
            }
            else {
                _TargetDate = DateTime.Now;
                ViewBag.TargetDate = DateTime.Now.ToString("dd/MM/yyyy");
            }

            con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();

            String PensionerName = String.Empty;

            cmd = new SqlCommand("GetPensionRolewithTax", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            cmd.Parameters.AddWithValue("@StartDate", _StartDate);
            cmd.Parameters.AddWithValue("@Enddate", _EndDate);
            cmd.Parameters.AddWithValue("@PPoNo", BankName);
            cmd.Parameters.AddWithValue("@TargetDate", _TargetDate);
            SqlDataAdapter da = new SqlDataAdapter(cmd);            
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    PensionRollModel BM = new PensionRollModel();
                    BM.PPONumber = ds.Tables[0].Rows[i]["PPONumber"].ToString();
                    if (ds.Tables[0].Rows[i]["Name"].ToString() == "Total")
                    {
                        BM.Name = PensionerName + " - " + "Total"; 
                    }
                    else
                    {
                    BM.Name = ds.Tables[0].Rows[i]["Name"].ToString();
                    PensionerName = ds.Tables[0].Rows[i]["Name"].ToString();
                    }            
                    BM.BasicPension = ds.Tables[0].Rows[i]["BasicPension"].ToString();
                    BM.ADAAmount = ds.Tables[0].Rows[i]["AdaAmount"].ToString();
                    BM.MedicalAllowence = ds.Tables[0].Rows[i]["MedicalAllowence"].ToString();// Basic Pension                     
                    BM.ADAArrear = ds.Tables[0].Rows[i]["AdaArrear"].ToString();
                    BM.OtherArrear = ds.Tables[0].Rows[i]["OtherArrear"].ToString();
                    BM.RecoveryAmount = ds.Tables[0].Rows[i]["RecoveryAmount"].ToString();
                    BM.commutationAmount = ds.Tables[0].Rows[i]["CommutationAmount"].ToString();
                    BM.Netpension = ds.Tables[0].Rows[i]["Net_Pension"].ToString();
                    BM.Taxamount = ds.Tables[0].Rows[i]["TaxAmount"].ToString();
                    BM.panNo = ds.Tables[0].Rows[i]["date"].ToString();
                    BM.BankName = ds.Tables[0].Rows[i]["DOB"].ToString();
                    BM.AccountNO = ds.Tables[0].Rows[i]["Age"].ToString();
                    BM.PaidDate = ds.Tables[0].Rows[i]["crratedDate"].ToString();
                    BM.familyPension = ds.Tables[0].Rows[i]["NetPensionWithTax"].ToString();
                    
                    _PensionModel.Add(BM);
                }
            }
            ViewData["PensionRollModel"] = _PensionModel;
            return View();
        }

        public ViewResult PPOHistory()
        {
            return View();
        }

        [HttpPost]
        public ViewResult PPOHistory(int PPO)
        {
            List<PensionRollModel> _PensionRollModel = new List<PensionRollModel>();

            con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();

            cmd = new SqlCommand("GetuserHistory", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            cmd.Parameters.AddWithValue("@ppoId", PPO);
            SqlDataAdapter da = new SqlDataAdapter(cmd);            
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    PensionRollModel PRM = new PensionRollModel();
                    PRM.PPONumber = ds.Tables[0].Rows[i]["PPOID"].ToString();
                    PRM.Name = ds.Tables[0].Rows[i]["Name"].ToString();                    
                    PRM.BasicPension = ds.Tables[0].Rows[i]["BasicPension"].ToString();
                    PRM.ADAAmount = ds.Tables[0].Rows[i]["FamilyPension"].ToString();
                    PRM.MedicalAllowence = ds.Tables[0].Rows[i]["MedicalAllowence"].ToString();
                    PRM.commutationAmount = ds.Tables[0].Rows[i]["CommutationPensionMonthly"].ToString();
                    PRM.BankName = ds.Tables[0].Rows[i]["BankName"].ToString();
                    PRM.LTCAmount = ds.Tables[0].Rows[i]["IFSCCODE"].ToString();
                    PRM.AccountNO = ds.Tables[0].Rows[i]["AccountNo"].ToString();
                    PRM.DCRG = ds.Tables[0].Rows[i]["MobileNo"].ToString();                                                            
                    PRM.PaidDate = ds.Tables[0].Rows[i]["CreateDate"].ToString();
                    _PensionRollModel.Add(PRM);
                }
            }
            ViewData["PPOPensionReport"] = _PensionRollModel;
            return View();
        }


        public ViewResult PPOHistoryDetail()
        {
            return View();
        }

        [HttpPost]
        public ViewResult PPOHistoryDetail(string PPO)
        {
            List<UserModel> _PensionRollModel = new List<UserModel>();

            con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();

            cmd = new SqlCommand("GetuserHistoryDetail", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            cmd.Parameters.AddWithValue("@ppoId", PPO);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    UserModel PRM = new UserModel();
                    PRM.ProvisionalPension= Convert.ToInt32(ds.Tables[0].Rows[i]["ProvisionalPension"].ToString());
                    PRM.PPONumber = ds.Tables[0].Rows[i]["PPOID"].ToString();
                    PRM.FileNo = ds.Tables[0].Rows[i]["FileNo"].ToString();
                    PRM.Name = ds.Tables[0].Rows[i]["Name"].ToString();
                    PRM.FatherName = ds.Tables[0].Rows[i]["FatherName"].ToString();
                    PRM.Address = ds.Tables[0].Rows[i]["PermanentAddress"].ToString();
                    PRM.WifeName = ds.Tables[0].Rows[i]["WifeName"].ToString();
                    PRM.IsWifeAlive = Convert.ToInt32(ds.Tables[0].Rows[i]["WifeAlive"].ToString())==1?true:false;
                    PRM.Relation = Convert.ToInt32(ds.Tables[0].Rows[i]["Relation"].ToString());
                    PRM.MobileNo = ds.Tables[0].Rows[i]["MobileNo"].ToString();
                    PRM.AlternateNo = ds.Tables[0].Rows[i]["AlternateNo"].ToString();
                    PRM.EmailID = ds.Tables[0].Rows[i]["EmailID"].ToString();
                    PRM.ClassType = ds.Tables[0].Rows[i]["ClassType"].ToString();
                    PRM.Designation = ds.Tables[0].Rows[i]["Designation"].ToString();
                    PRM.DDOConCern = ds.Tables[0].Rows[i]["DDOConcern"].ToString();
                    PRM.DOB = ds.Tables[0].Rows[i]["DOB"].ToString();
                    PRM.DOJ = ds.Tables[0].Rows[i]["DOJ"].ToString();
                    PRM.DOR = ds.Tables[0].Rows[i]["DOR"].ToString();
                    PRM.DOE = ds.Tables[0].Rows[i]["DOE"].ToString();
                    PRM.BankName = ds.Tables[0].Rows[i]["BankName"].ToString();
                    PRM.BranchCode = ds.Tables[0].Rows[i]["BranchCode"].ToString();
                    PRM.IFSCCode = ds.Tables[0].Rows[i]["IFSCCODE"].ToString();
                    PRM.AccountNo = ds.Tables[0].Rows[i]["AccountNo"].ToString();
                    PRM.POC = ds.Tables[0].Rows[i]["POC"].ToString();
                    PRM.PaySalary = ds.Tables[0].Rows[i]["PayScale"].ToString();
                    PRM.LastPay = ds.Tables[0].Rows[i]["LastPay"].ToString();
                    PRM.BasicPension = Convert.ToDecimal(ds.Tables[0].Rows[i]["BasicPension"].ToString());
                    PRM.RevisedPension = Convert.ToDecimal(ds.Tables[0].Rows[i]["RevisedPension"].ToString());
                    PRM.Net = ds.Tables[0].Rows[i]["NetPension"].ToString();
                    PRM.DCRG = ds.Tables[0].Rows[i]["DCRG"].ToString();
                    PRM.Halfyearly = ds.Tables[0].Rows[i]["Halfyearly"].ToString();
                    PRM.HalOfPension = ds.Tables[0].Rows[i]["HalfPension"].ToString();
                    PRM.HalOfDCRG = ds.Tables[0].Rows[i]["HalfYearlyDCRG"].ToString();
                    PRM.QualifingService = ds.Tables[0].Rows[i]["Qualifyservice"].ToString();
                    PRM.AddQualifyingService = ds.Tables[0].Rows[i]["AddService"].ToString();
                    PRM.LessQualifyingService = ds.Tables[0].Rows[i]["LessQualifyingService"].ToString();
                    PRM.NetQualifyingService = ds.Tables[0].Rows[i]["NetQualifyingService"].ToString();
                    PRM.PIM = ds.Tables[0].Rows[i]["PIM"].ToString();
                    PRM.IsMedicalAllowence = Convert.ToInt32(ds.Tables[0].Rows[i]["ISMedicalAllowence"].ToString()) == 1 ? true : false;
                    PRM.medicalallowence = ds.Tables[0].Rows[i]["MedicalAllowence"].ToString();
                    PRM.IsCummuativePension = Convert.ToInt32(ds.Tables[0].Rows[i]["IsCumatationPension"].ToString()) == 1 ? true : false;
                    PRM.CummatativePension = ds.Tables[0].Rows[i]["CumatationPension"].ToString();
                    PRM.Residuary = ds.Tables[0].Rows[i]["Residuary"].ToString();
                    PRM.CommutaionPension = ds.Tables[0].Rows[i]["CommutationPensionMonthly"].ToString();
                    PRM.LTC = ds.Tables[0].Rows[i]["LTC"].ToString();
                    //PRM.PensionStartDate = ds.Tables[0].Rows[i]["LTCPeriod"].ToString();
                    //PRM = ds.Tables[0].Rows[i]["LTCDate"].ToString();
                    PRM.ADA = ds.Tables[0].Rows[i]["CurrentDa"].ToString();
                    //PRM.DailyBasis = ds.Tables[0].Rows[i]["AdaDate"].ToString();
                    //PRM.ArrearDCRG = ds.Tables[0].Rows[i]["Arrear"].ToString();
                    PRM.ArrearDCRG = ds.Tables[0].Rows[i]["DCRGARREAR"].ToString();
                    //PRM.status = ds.Tables[0].Rows[i]["DCRGStatus"].ToString();
                    PRM.DCRGCheckNo = ds.Tables[0].Rows[i]["DCRGCheckNo"].ToString();
                    PRM.Panno = ds.Tables[0].Rows[i]["PanNo"].ToString();
                    PRM.OtherAmount = ds.Tables[0].Rows[i]["OtherArrear"].ToString();
                    PRM.Recovery = ds.Tables[0].Rows[i]["RecoveryAmount"].ToString();
                    PRM.FamilyPension = ds.Tables[0].Rows[i]["FamilyPension"].ToString();
                    PRM.CommutationPensionCheckNo = ds.Tables[0].Rows[i]["CommutationCheckNo"].ToString();
                    PRM.CommutationPensionCheckDate = ds.Tables[0].Rows[i]["CommutationCheckDate"].ToString();
                    PRM.RestorationDate = ds.Tables[0].Rows[i]["DateOfRestoration"].ToString();
                    //PRM.age = ds.Tables[0].Rows[i]["CurrentAge"].ToString();
                    //PRM.create = ds.Tables[0].Rows[i]["CreateDate"].ToString();
                    //PRM.last = ds.Tables[0].Rows[i]["LastDa"].ToString();
                    //PRM.PPONumber = ds.Tables[0].Rows[i]["LastDADate"].ToString();
                    //PRM.PPONumber = ds.Tables[0].Rows[i]["LastDaStatus"].ToString();
                    //PRM.s = ds.Tables[0].Rows[i]["SavingAmount"].ToString();
                    //PRM.PPONumber = ds.Tables[0].Rows[i]["SavingFromdate"].ToString();
                    //PRM.PPONumber = ds.Tables[0].Rows[i]["SavingTodate"].ToString();
                    PRM.IsPensionAllow = Convert.ToInt32(ds.Tables[0].Rows[i]["IsPensionallow"].ToString()) == 1 ? true : false;
                    PRM.RetirementType = ds.Tables[0].Rows[i]["RetirementType"].ToString();
                    PRM.RetirementTypedate = ds.Tables[0].Rows[i]["RetirementTypedate"].ToString();
                    PRM.Voluntarydate = ds.Tables[0].Rows[i]["VoluntaryRetirementdate"].ToString();
                    PRM.Remarks = ds.Tables[0].Rows[i]["Remarks"].ToString();
                    //PRM.c = ds.Tables[0].Rows[i]["CommutationStartDate"].ToString();
                    PRM.DOIPPO = ds.Tables[0].Rows[i]["DOIPPO"].ToString();
                    //PRM.bas = ds.Tables[0].Rows[i]["BasicPensionStartDate"].ToString();
                    PRM.BasicPensionEnddate = ds.Tables[0].Rows[i]["BasicPensionEndDate"].ToString();
                    PRM.FamilyPensionRevised = Convert.ToDecimal(ds.Tables[0].Rows[i]["FamilyPensionRevised"].ToString());
                    //PRM.net = ds.Tables[0].Rows[i]["NetFamilyPension"].ToString();
                    //PRM.basic = ds.Tables[0].Rows[i]["BasicPensionStatus"].ToString();
                    //PRM.ret = ds.Tables[0].Rows[i]["RetireButNotPPoIssue"].ToString();
                    //PRM.comm = ds.Tables[0].Rows[i]["CommutationStatus"].ToString();
                    //PRM.comm = ds.Tables[0].Rows[i]["CommutaionStopDate"].ToString();
                    //PRM.com = ds.Tables[0].Rows[i]["CommutationRemarks"].ToString(); 
                    //PRM.isde = ds.Tables[0].Rows[i]["IsDepartment"].ToString();
                    //PRM.PPONumber = ds.Tables[0].Rows[i]["IsSavingAllow"].ToString();
                    PRM.BasicThree = ds.Tables[0].Rows[i]["CreatedDate"].ToString();
                    PRM.BasicTwo = ds.Tables[0].Rows[i]["Status"].ToString();


                    _PensionRollModel.Add(PRM);
                }
            }
            ViewData["UserHistory"] = _PensionRollModel;
            return View();
        }

        public ViewResult ComparePensionRollWithLastMonth()
        {
            return View();
        }

        [HttpPost]
        public ViewResult ComparePensionRollWithLastMonth(string Bankname)
        {

            List<AllUserDetailWithBank> _AllUserDetailWithBank = new List<AllUserDetailWithBank>();
            con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();

            cmd = new SqlCommand("ComparePensionRolewithLastMonth", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            cmd.Parameters.AddWithValue("@BankName", Bankname);
            SqlDataAdapter da = new SqlDataAdapter(cmd);            
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {

                    AllUserDetailWithBank BM = new AllUserDetailWithBank();
                    BM.PPONumber = ds.Tables[0].Rows[i]["PPONumber"].ToString();
                    BM.PensionerName = ds.Tables[0].Rows[i]["Name"].ToString();
                    BM.Name = ds.Tables[0].Rows[i]["BasicPension"].ToString();
                    BM.WifeName = ds.Tables[0].Rows[i]["MedicalAllowence"].ToString();
                    BM.CommutateAmount = ds.Tables[0].Rows[i]["CommutationAmount"].ToString();
                    BM.Bankname = ds.Tables[0].Rows[i]["BankName"].ToString();
                    BM.AccountNo = ds.Tables[0].Rows[i]["AccountNo"].ToString();// Basic Pension                     
                    BM.RecorveryAmount = ds.Tables[0].Rows[i]["RecoveryAmount"].ToString();
                    BM.Netamount = ds.Tables[0].Rows[i]["TotalAmount"].ToString();
                    BM.NetPension = ds.Tables[0].Rows[i]["NetPension"].ToString();
                    BM.Tax = ds.Tables[0].Rows[i]["TaxAmount"].ToString();                      
                    _AllUserDetailWithBank.Add(BM);
                }
            }

            ViewData["_AllUserDetailWithBank"] = _AllUserDetailWithBank;
            return View();
        }

        public ViewResult CompareBankStatementWithLastMonth()
        {
            return View();
        }

        [HttpPost]
        public ViewResult CompareBankStatementWithLastMonth(string Bankname)
        {

            List<AllUserDetailWithBank> _AllUserDetailWithBank = new List<AllUserDetailWithBank>();
            con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();

            cmd = new SqlCommand("CompareBankSstatementwithLastMonth", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            cmd.Parameters.AddWithValue("@BankName", Bankname);
            SqlDataAdapter da = new SqlDataAdapter(cmd);            
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {

                    AllUserDetailWithBank BM = new AllUserDetailWithBank();

                    BM.BankPPOID = ds.Tables[0].Rows[i]["PPOID"].ToString();
                    BM.BankPension = ds.Tables[0].Rows[i]["BasicPension"].ToString();
                    BM.MedicalAmount = ds.Tables[0].Rows[i]["MedicalAmount"].ToString();
                    BM.PensionerName = ds.Tables[0].Rows[i]["PensionerName"].ToString();
                    BM.Tax = ds.Tables[0].Rows[i]["TaxAmount"].ToString();
                    BM.LTC = ds.Tables[0].Rows[i]["LTC"].ToString();
                    BM.CommutateAmount = ds.Tables[0].Rows[i]["CommutateAmount"].ToString();
                    BM.AdaAmount = ds.Tables[0].Rows[i]["AdaAmount"].ToString();
                    BM.ArrearAmount = ds.Tables[0].Rows[i]["ArrearAmount"].ToString();
                    BM.OtherAmount = ds.Tables[0].Rows[i]["OtherAmount"].ToString();
                    BM.RecorveryAmount = ds.Tables[0].Rows[i]["RecorveryAmount"].ToString();
                    BM.GrossAmount = ds.Tables[0].Rows[i]["GrossAmount"].ToString();
                    BM.Netamount = ds.Tables[0].Rows[i]["NetAmount"].ToString();
                    BM.Name = ds.Tables[0].Rows[i]["Name"].ToString();
                    BM.NetPension = ds.Tables[0].Rows[i]["BasicPenion"].ToString();
                    BM.PPONumber = ds.Tables[0].Rows[i]["PPOId"].ToString();
                    BM.MedicalAllowence = ds.Tables[0].Rows[i]["MedicalAll"].ToString();
                    BM.CommutationMonthly = ds.Tables[0].Rows[i]["Commutation"].ToString();                    
                    _AllUserDetailWithBank.Add(BM);
                }
            }

            ViewData["_AllUserDetailWithBank"] = _AllUserDetailWithBank;


            return View();
        }

        public ViewResult TaxReport()
        {
            return View();
        }

        [HttpPost]
        public ViewResult TaxReport(String StartDate, String EndDate)
        {
            List<PensionRollModel> _PensionModel = new List<PensionRollModel>();
            DateTime _StartDate = Convert.ToDateTime(DateTime.ParseExact(StartDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            DateTime _EndDate = Convert.ToDateTime(DateTime.ParseExact(EndDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));

            con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();

            
            cmd = new SqlCommand("TaxReport", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            cmd.Parameters.AddWithValue("@StartDate", _StartDate);
            cmd.Parameters.AddWithValue("@Enddate", _EndDate);
            SqlDataAdapter da = new SqlDataAdapter(cmd);            
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    PensionRollModel BM = new PensionRollModel();
                    BM.PPONumber = ds.Tables[0].Rows[i]["PPONumber"].ToString();
                    BM.panNo = ds.Tables[0].Rows[i]["PanNo"].ToString();
                    BM.Name = ds.Tables[0].Rows[i]["Name"].ToString();
                    BM.designation = ds.Tables[0].Rows[i]["Designation"].ToString();
                    BM.Netpension = ds.Tables[0].Rows[i]["NetPension"].ToString();
                    BM.Taxamount = ds.Tables[0].Rows[i]["Tax"].ToString();// Basic Pension                     
                    BM.Remarks = ds.Tables[0].Rows[i]["SeniorCitizen"].ToString();                    
                    _PensionModel.Add(BM);
                }
            }

            ViewData["PensionRollModel"] = _PensionModel;           

            return View();
        }

        public ViewResult DCRGFullDetail()
        {
            return View();
        }

        [HttpPost]
        public ViewResult DCRGFullDetail(int PPO)
        {
            List<PensionRollModel> _PensionRollModel = new List<PensionRollModel>();

            con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();

            cmd = new SqlCommand("GetDCRGdetail", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            cmd.Parameters.AddWithValue("@ppoId", PPO);
            SqlDataAdapter da = new SqlDataAdapter(cmd);            
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    PensionRollModel PRM = new PensionRollModel();
                    PRM.PPONumber = ds.Tables[0].Rows[i]["PPONumber"].ToString();
                    PRM.Name = ds.Tables[0].Rows[i]["Name"].ToString();
                    PRM.DCRG = ds.Tables[0].Rows[i]["DCRGAmount"].ToString();
                    PRM.commutationAmount = ds.Tables[0].Rows[i]["CommutationAmount"].ToString();
                    PRM.BankName = ds.Tables[0].Rows[i]["BankName"].ToString();
                    PRM.AccountNO = ds.Tables[0].Rows[i]["AccountNO"].ToString();
                    PRM.ADAAmount = ds.Tables[0].Rows[i]["AlreadyPaid"].ToString(); // Already in Ada Amount
                    PRM.DCRGArrear = ds.Tables[0].Rows[i]["WithHeld"].ToString();// DCRG Arrear
                    PRM.RecoveryAmount = ds.Tables[0].Rows[i]["Recovery"].ToString();
                    PRM.Remarks = ds.Tables[0].Rows[i]["NetAmountDcrg"].ToString();
                    PRM.Srno = ds.Tables[0].Rows[i]["EPFAmount"].ToString(); 

                    PRM.Taxamount = ds.Tables[0].Rows[i]["PanelRent"].ToString();
                    PRM.TotalAmount = ds.Tables[0].Rows[i]["ShortageAmount"].ToString();
                    PRM.TotalCommutation = ds.Tables[0].Rows[i]["OtherAmount"].ToString();
                    PRM.panNo = ds.Tables[0].Rows[i]["RevisedRecovery"].ToString();

                    PRM.Netpension = ds.Tables[0].Rows[i]["NetCommutation"].ToString();
                    PRM.CommutationDiff = ds.Tables[0].Rows[i]["CommutationDiff"].ToString();
                    PRM.CommutationRecovery = ds.Tables[0].Rows[i]["CommutationRecovery"].ToString();



                    _PensionRollModel.Add(PRM);
                }
            }
            ViewData["PPOPensionReport"] = _PensionRollModel;
            return View();
        }        
        
        public ActionResult DifferencePensionRoleFromNextMonth()
        {
            return View();
        }
        
        [HttpPost]
        public ActionResult DifferencePensionRoleFromNextMonth(string BankName)
        {
            List<PensionRollModel> _PensionRollModel = new List<PensionRollModel>();

            con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();

             cmd = new SqlCommand("PROC_GetDifferenceFromLastMonthPensionRollFromNextMonth", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = Int32.MaxValue;                
                SqlDataAdapter da = new SqlDataAdapter(cmd);            
                da.Fill(ds);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        PensionRollModel PRM = new PensionRollModel();
                        PRM.PPONumber = ds.Tables[0].Rows[i]["PPONumber"].ToString();
                        PRM.Name = ds.Tables[0].Rows[i]["Name"].ToString();
                        PRM.designation = ds.Tables[0].Rows[i]["FatherName"].ToString();
                        PRM.BasicPension = ds.Tables[0].Rows[i]["BasicPension"].ToString();
                        PRM.ADAAmount = ds.Tables[0].Rows[i]["AdaAmount"].ToString();
                        PRM.MedicalAllowence = ds.Tables[0].Rows[i]["MedicalAllowence"].ToString();
                        PRM.Taxamount = ds.Tables[0].Rows[i]["TaxAmount"].ToString();
                        PRM.Netpension = ds.Tables[0].Rows[i]["NetPension"].ToString();
                        PRM.LTCAmount = ds.Tables[0].Rows[i]["LtcAmount"].ToString();
                        PRM.RecoveryAmount = ds.Tables[0].Rows[i]["RecoveryAmount"].ToString();
                        PRM.OtherArrear = ds.Tables[0].Rows[i]["OtherArrear"].ToString();
                        PRM.DCRGArrear = ds.Tables[0].Rows[i]["DCRGArrear"].ToString();
                        PRM.ADAArrear = ds.Tables[0].Rows[i]["AdaArrear"].ToString();
                        PRM.TotalAmount = ds.Tables[0].Rows[i]["TotalAmount"].ToString();

                        PRM.commutationAmount = ds.Tables[0].Rows[i]["CommutationAmount"].ToString() == string.Empty ? "0" : ds.Tables[0].Rows[i]["CommutationAmount"].ToString();
                        PRM.BankName = ds.Tables[0].Rows[i]["BankName"].ToString();
                        PRM.Remarks = ds.Tables[0].Rows[i]["Remarks"].ToString();
                        PRM.TotalCommutation = ds.Tables[0].Rows[i]["TotalCommutaion"].ToString() == string.Empty ? "0" : ds.Tables[0].Rows[i]["TotalCommutaion"].ToString();
                        PRM.DCRG = ds.Tables[0].Rows[i]["DCRG"].ToString() == string.Empty ? "0" : ds.Tables[0].Rows[i]["DCRG"].ToString();
                        PRM.AccountNO = ds.Tables[0].Rows[i]["AccountNo"].ToString();

                        PRM.CurrentPPO = ds.Tables[0].Rows[i]["Type"].ToString(); 
                        
                        _PensionRollModel.Add(PRM);
                    }
                }
                ViewData["PPOPensionReport"] = _PensionRollModel;
                return View();    

            
        }
      
        public ActionResult ReconcilePensionRoll()
        {
            return View();
        }

        [HttpPost]
        public ActionResult ReconcilePensionRoll(string BankName, string date)
        {
            List<PensionRollModel> _PensionRollModel = new List<PensionRollModel>();
            DateTime _StartDate = Convert.ToDateTime(DateTime.ParseExact(date, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();

            cmd = new SqlCommand("get_ReconcilationFile", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            cmd.Parameters.AddWithValue("@createDate", _StartDate);
            cmd.Parameters.AddWithValue("@BankName", BankName);
            SqlDataAdapter da = new SqlDataAdapter(cmd);

            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    PensionRollModel PRM = new PensionRollModel();
                    
                    PRM.PPONumber = ds.Tables[0].Rows[i]["PPONumber"].ToString();
                    PRM.Name = ds.Tables[0].Rows[i]["PensionerName"].ToString();
                    PRM.BasicPension = ds.Tables[0].Rows[i]["NetPension"].ToString();
                    PRM.ADAAmount = ds.Tables[0].Rows[i]["NetAmountDCRG"].ToString();
                    PRM.MedicalAllowence = ds.Tables[0].Rows[i]["CommutationPension"].ToString();
                    PRM.RecoveryAmount = (Convert.ToDecimal(ds.Tables[0].Rows[i]["NetPension"].ToString()) + Convert.ToDecimal(ds.Tables[0].Rows[i]["NetAmountDCRG"].ToString()) + Convert.ToDecimal(ds.Tables[0].Rows[i]["CommutationPension"].ToString())).ToString();
                    PRM.Taxamount = ds.Tables[0].Rows[i]["PPOID"].ToString();
                    PRM.designation = ds.Tables[0].Rows[i]["Name"].ToString();
                    PRM.AccountNO = ds.Tables[0].Rows[i]["AccountNo"].ToString();
                    PRM.BankName = ds.Tables[0].Rows[i]["BankName"].ToString();
                    PRM.Netpension = ds.Tables[0].Rows[i]["R_NetPension"].ToString();
                    PRM.DCRGArrear = ds.Tables[0].Rows[i]["Status"].ToString();//                    
                    
                    _PensionRollModel.Add(PRM);
                }
            }
            ViewData["PPOPensionReport"] = _PensionRollModel;
            return View();
        }

        public void ExportUserDetailCommutation()
        {
            List<AllUserDetailWithBank> ab = (List<AllUserDetailWithBank>)Session["AllUserDetailWithBank"];
            int RIBMatchCount = ab.Count;

            GridView gv = new GridView();
            gv.DataSource = ab;
            gv.DataBind();
            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment; filename=UserDetailWithCommutation.xls");
            Response.ContentType = "application/ms-excel";
            Response.Charset = "";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);
            gv.RenderControl(htw);
            Response.Output.Write(sw.ToString());
            Response.Flush();
            Response.End();
        }

        public void ExportBPFP()
        {
            List<BPFP> ab = (List<BPFP>)Session["BPFP"];
            int RIBMatchCount = ab.Count;

            GridView gv = new GridView();
            gv.DataSource = ab;
            gv.DataBind();
            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment; filename=BPFPReport.xls");
            Response.ContentType = "application/ms-excel";
            Response.Charset = "";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);
            gv.RenderControl(htw);
            Response.Output.Write(sw.ToString());
            Response.Flush();
            Response.End();
        }
        

        public void ExportUserDetailCommutationmedicalUnmatch()
        {
            List<AllUserDetailWithBank> ab = (List<AllUserDetailWithBank>)Session["AllUserDetailWithBank"];
            int RIBMatchCount = ab.Count;

            GridView gv = new GridView();
            gv.DataSource = ab;
            gv.DataBind();
            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment; filename=UserDetailWithCommutation.xls");
            Response.ContentType = "application/ms-excel";
            Response.Charset = "";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);
            gv.RenderControl(htw);
            Response.Output.Write(sw.ToString());
            Response.Flush();
            Response.End();
        }

        public void ExportUserDetailWithBankBPFPNOTMATCH()
        {
            List<AllUserDetailWithBank> ab = (List<AllUserDetailWithBank>)Session["AllUserDetailWithBank"];
            int RIBMatchCount = ab.Count;

            GridView gv = new GridView();
            gv.DataSource = ab;
            gv.DataBind();
            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment; filename=UserDetailWithBankBPFPNOTMATCH.xls");
            Response.ContentType = "application/ms-excel";
            Response.Charset = "";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);
            gv.RenderControl(htw);
            Response.Output.Write(sw.ToString());
            Response.Flush();
            Response.End();
        }


        public ViewResult PensionRollDateWiseReport()
        {
            return View();
        }

        [HttpPost]
        public ViewResult PensionRollDateWiseReport(string CreatedDate)
        {
            List<PensionRollModel> _PensionRollModel = new List<PensionRollModel>();
            DateTime _Date = Convert.ToDateTime(DateTime.ParseExact(CreatedDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            SqlConnection con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();
            
            SqlCommand cmd = new SqlCommand("PensionRollDateWise", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            cmd.Parameters.AddWithValue("@CreatedDate", _Date);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    PensionRollModel PRM = new PensionRollModel();
                    PRM.PPONumber = ds.Tables[0].Rows[i]["PPONumber"].ToString();
                    PRM.Name = ds.Tables[0].Rows[i]["Name"].ToString();
                    PRM.Netpension = ds.Tables[0].Rows[i]["NetPension"].ToString();
                    PRM.BasicPension = ds.Tables[0].Rows[i]["BasicPension"].ToString();
                    PRM.familyPension = ds.Tables[0].Rows[i]["FamilyPension"].ToString();
                    PRM.AccountNO = ds.Tables[0].Rows[i]["AccountNo"].ToString() == "" ? "" : "`" + ds.Tables[0].Rows[i]["AccountNo"].ToString();
                    PRM.ADAAmount = ds.Tables[0].Rows[i]["AdaAmount"].ToString();
                    PRM.ADAArrear = ds.Tables[0].Rows[i]["AdaArrear"].ToString();
                    PRM.commutationAmount = ds.Tables[0].Rows[i]["CommutationAmount"].ToString() == string.Empty ? "0" : ds.Tables[0].Rows[i]["CommutationAmount"].ToString();
                    PRM.DCRG = ds.Tables[0].Rows[i]["DCRG"].ToString() == string.Empty ? "0" : ds.Tables[0].Rows[i]["DCRG"].ToString();
                    PRM.DCRGArrear = ds.Tables[0].Rows[i]["DCRGArrear"].ToString();
                    PRM.LTCAmount = ds.Tables[0].Rows[i]["LtcAmount"].ToString();
                    PRM.MedicalAllowence = ds.Tables[0].Rows[i]["MedicalAllowence"].ToString();
                    PRM.OtherArrear = ds.Tables[0].Rows[i]["OtherArrear"].ToString();
                    PRM.RecoveryAmount = ds.Tables[0].Rows[i]["RecoveryAmount"].ToString();
                    PRM.Taxamount = ds.Tables[0].Rows[i]["TaxAmount"].ToString();
                    PRM.TotalAmount = ds.Tables[0].Rows[i]["TotalAmount"].ToString();
                    PRM.TotalCommutation = ds.Tables[0].Rows[i]["TotalCommutaion"].ToString() == string.Empty ? "0" : ds.Tables[0].Rows[i]["TotalCommutaion"].ToString();
                    PRM.BankName = ds.Tables[0].Rows[i]["BankName"].ToString();
                    PRM.PaidDate = Convert.ToDateTime(ds.Tables[0].Rows[i]["date"]).ToString("dd/MM/yyyy");
                    PRM.Compulsorydate = Convert.ToDateTime(ds.Tables[0].Rows[i]["PaidDate"]).ToString("dd/MM/yyyy");
                    PRM.BasicPensionEndDate = Convert.ToDateTime(ds.Tables[0].Rows[i]["DCRGDate"]).ToString("dd/MM/yyyy");
                    PRM.Remarks = ds.Tables[0].Rows[i]["Remarks"].ToString();
                    _PensionRollModel.Add(PRM);
                }
            }
            ViewData["PPOPensionReport"] = _PensionRollModel;
            return View();
        }

        public ViewResult BPFPReport()
        {
            return View();
        }

        [HttpPost]
        public ViewResult BPFPReport(string BankName, int Month, int Year)
        {
            List<BPFP> _AllUserDetailWithBank = new List<BPFP>();

            con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();

            cmd = new SqlCommand("getMatchOrUnmatch_userDetailmatchnotBPFP3test1", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            cmd.Parameters.AddWithValue("@BankName", BankName);
            cmd.Parameters.AddWithValue("@Month", Month);
            cmd.Parameters.AddWithValue("@Year", Year);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    BPFP BM = new BPFP();
                    BM.PPOId = ds.Tables[0].Rows[i]["PPOID"].ToString();
                    BM.Name = ds.Tables[0].Rows[i]["Name"].ToString();
                    BM.WifeName = ds.Tables[0].Rows[i]["WifeName"].ToString();
                    BM.NetPension = ds.Tables[0].Rows[i]["NetPension"].ToString();
                    BM.FamilyPension = ds.Tables[0].Rows[i]["NetFamilyPension"].ToString();
                    BM.DOB = ds.Tables[0].Rows[i]["DOB"].ToString();
                    BM.DOR = ds.Tables[0].Rows[i]["DOR"].ToString();
                    BM.DOE = ds.Tables[0].Rows[i]["DOE"].ToString();
                    BM.BAnkname = ds.Tables[0].Rows[i]["BAnkname"].ToString();
                    BM.FileNo = ds.Tables[0].Rows[i]["FileNo"].ToString();
                    BM.AccountNo = ds.Tables[0].Rows[i]["AccountNo"].ToString();

                    BM.BankPPONumber = ds.Tables[0].Rows[i]["BankPPONumber"].ToString();
                    BM.BankPensionarName = ds.Tables[0].Rows[i]["BankPensionarName"].ToString();
                    BM.BankPension = ds.Tables[0].Rows[i]["BankPension"].ToString();
                    BM.BankNamet = ds.Tables[0].Rows[i]["BankNamet"].ToString();

                    BM.BankAccountNo = ds.Tables[0].Rows[i]["BankAccountNo"].ToString();
                    BM.DPAY = ds.Tables[0].Rows[i]["DPAY"].ToString();
                    BM.OtherAmount  = ds.Tables[0].Rows[i]["OtherAmount"].ToString();
                    BM.OLDAge = ds.Tables[0].Rows[i]["OLDAge"].ToString();
                    BM.LTC = ds.Tables[0].Rows[i]["LTC"].ToString();
                    BM.AdaAmount = ds.Tables[0].Rows[i]["AdaAmount"].ToString();
                    BM.MedicalAmount  = ds.Tables[0].Rows[i]["MedicalAmount"].ToString();
                    BM.CommutateAmount = ds.Tables[0].Rows[i]["CommutateAmount"].ToString();

                    BM.RecorveryAmount = ds.Tables[0].Rows[i]["RecorveryAmount"].ToString();
                    BM.ArrearAmount = ds.Tables[0].Rows[i]["ArrearAmount"].ToString();
                    BM.GrossAmount = ds.Tables[0].Rows[i]["GrossAmount"].ToString();

                    BM.Tax = ds.Tables[0].Rows[i]["Tax"].ToString();
                    BM.Netamount = ds.Tables[0].Rows[i]["Netamount"].ToString();

                    BM.POC = ds.Tables[0].Rows[i]["POC"].ToString();
                    BM.MedicalAllowence = ds.Tables[0].Rows[i]["MedicalAllowence"].ToString();

                    BM.CommutationPensionMonthly = ds.Tables[0].Rows[i]["CommutationPensionMonthly"].ToString();
                    BM.Narration = ds.Tables[0].Rows[i]["Narration"].ToString();

                    BM.RecordStatus = ds.Tables[0].Rows[i]["RecordStatus"].ToString();
                    BM.CPCC = ds.Tables[0].Rows[i]["CPCC"].ToString();

                    BM.Remarks = ds.Tables[0].Rows[i]["Remarks"].ToString();
                    BM.DoRestoration = ds.Tables[0].Rows[i]["DoRestoration"].ToString();

                    BM.Remarks = ds.Tables[0].Rows[i]["Remarks"].ToString();
                    BM.Diff1 = ds.Tables[0].Rows[i]["Diff"].ToString();
                    BM.medicaldiff = ds.Tables[0].Rows[i]["MedicalDiff"].ToString();
                    BM.BasicPensionEndDate = ds.Tables[0].Rows[i]["BasicPentionEndDate"].ToString();  
                    BM.DoRestoration = ds.Tables[0].Rows[i]["DoRestoration"].ToString();
                    BM.POC = ds.Tables[0].Rows[i]["POC"].ToString();
                    BM.LastMonthStatus = ds.Tables[0].Rows[i]["LastMonthStatus"].ToString();
                    BM.LastMonthStatusSecond = ds.Tables[0].Rows[i]["LastMonthStatus2"].ToString();
                    BM.LastMonthStatusThird = ds.Tables[0].Rows[i]["LastMonthStatus3"].ToString();
                    
                    _AllUserDetailWithBank.Add(BM);
                }
            }

            ViewData["AllUserDetailWithBank"] = _AllUserDetailWithBank;
            Session["BPFP"] = _AllUserDetailWithBank;
            return View();
        }

        public ViewResult BPFPAbstractReport()
        {
            return View();
        }

        [HttpPost]
        public ViewResult BPFPAbstractReport(string BankName, int Month, int Year)
        {
            List<BPFP> _AllUserDetailWithBank = new List<BPFP>();
            ViewBag.Bankname = BankName;
            ViewBag.Year = Year;
            ViewBag.Month = CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(Month);            


            con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();

            cmd = new SqlCommand("getbpfpAbstractReport", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            cmd.Parameters.AddWithValue("@BankName", BankName);
            cmd.Parameters.AddWithValue("@Month", Month);
            cmd.Parameters.AddWithValue("@Year", Year);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(ds);

            Decimal TotalCount = Convert.ToDecimal(ds.Tables[1].Rows[0]["TotalRecordCount"].ToString());
            ViewBag.Total = TotalCount;
            int nos4 = 0;
            decimal Age = 0;
            decimal ExcessPaymentNos4A = 0;
            decimal ExcessPaymentAmount4A = 0;
            decimal lessPaymentNos4A = 0;
            decimal lessPaymentAmount4A = 0;
            decimal ExcessPaymentNos4B = 0;
            decimal ExcessPaymentAmount4B = 0;

            decimal lessPaymentNos4B = 0;
            decimal lessPaymentAmount4B = 0;

            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    if (ds.Tables[0].Rows[i]["RecordStatus"].ToString() == "All Match")
                    {
                        ViewBag.Nos1 = ds.Tables[0].Rows[i]["RecordCount"].ToString();
                        ViewBag.Age = Math.Round(((Convert.ToDecimal(ds.Tables[0].Rows[i]["RecordCount"].ToString()) / TotalCount)*100), MidpointRounding.AwayFromZero);// ds.Tables[0].Rows[i]["Remarks"].ToString();                   
                    }
                    if (ds.Tables[0].Rows[i]["RecordStatus"].ToString() == "BP or FP and Commutation Match but Medical Not Match")
                    {
                        ViewBag.Nos2 = ds.Tables[0].Rows[i]["RecordCount"].ToString();
                        ViewBag.Age2 = Math.Round(((Convert.ToDecimal(ds.Tables[0].Rows[i]["RecordCount"].ToString()) / TotalCount) * 100), MidpointRounding.AwayFromZero);
                        ViewBag.ExcessPaymentNos2 = ds.Tables[0].Rows[i]["ExxcessPaymentcount"].ToString();
                        ViewBag.ExcessPaymentAmount2 = ds.Tables[0].Rows[i]["ExxcessPaymentcountAmt"].ToString();
                        ViewBag.lessPaymentNos2 = ds.Tables[0].Rows[i]["LessPayment"].ToString();
                        ViewBag.lessPaymentAmount2 = ds.Tables[0].Rows[i]["LessPaymentAmt"].ToString();

                    }
                    if (ds.Tables[0].Rows[i]["RecordStatus"].ToString() == "BP or FP and Medical Match but Commutation Not Match")
                    {
                        ViewBag.Nos3 = ds.Tables[0].Rows[i]["RecordCount"].ToString();
                        ViewBag.Age3 = Math.Round(((Convert.ToDecimal(ds.Tables[0].Rows[i]["RecordCount"].ToString()) / TotalCount)*100), MidpointRounding.AwayFromZero);
                        ViewBag.ExcessPaymentNos3 =  ds.Tables[0].Rows[i]["ExxcessCommPaymentcount"].ToString();
                        ViewBag.ExcessPaymentAmount3 = ds.Tables[0].Rows[i]["ExxcessCommPaymentcountAmt"].ToString();
                        ViewBag.lessPaymentNos3 = ds.Tables[0].Rows[i]["lessCommPaymentcount"].ToString();
                        ViewBag.lessPaymentAmount3 =  ds.Tables[0].Rows[i]["lessCommPaymentcountAmt"].ToString();

                    }
                    
                    if (ds.Tables[0].Rows[i]["RecordStatus"].ToString() == "BP Or FP Not Match" || ds.Tables[0].Rows[i]["RecordStatus"].ToString() == "Applicatble bP but Getting FP" || ds.Tables[0].Rows[i]["RecordStatus"].ToString() == "Applicatble FP but Getting BP")
                    {
                        nos4 += Convert.ToInt32(ds.Tables[0].Rows[i]["RecordCount"].ToString());
                        Age += Math.Round(((Convert.ToDecimal(ds.Tables[0].Rows[i]["RecordCount"].ToString()) / TotalCount) * 100), MidpointRounding.AwayFromZero);
                        ExcessPaymentNos4A += Convert.ToDecimal(ds.Tables[0].Rows[i]["BPUnmatchexcess"].ToString());
                        ExcessPaymentAmount4A += Convert.ToDecimal(ds.Tables[0].Rows[i]["BPUnmatchexcessAmount"].ToString());
                        lessPaymentNos4A += Convert.ToDecimal(ds.Tables[0].Rows[i]["BPUnmatchLess"].ToString());
                        lessPaymentAmount4A += Convert.ToDecimal(ds.Tables[0].Rows[i]["BPUnmatchLessAmount"].ToString());



                        ExcessPaymentNos4B += Convert.ToDecimal(ds.Tables[0].Rows[i]["BPUnmatchPOCexcess"].ToString());
                        ExcessPaymentAmount4B += Convert.ToDecimal(ds.Tables[0].Rows[i]["BPUnmatchPOCexcessAmount"].ToString());
                        lessPaymentNos4B += Convert.ToDecimal(ds.Tables[0].Rows[i]["BPUnmatchPocLess"].ToString());
                        lessPaymentAmount4B += Convert.ToDecimal(ds.Tables[0].Rows[i]["BPUnmatchPocLessAmount"].ToString());  
                    }
                    if (ds.Tables[0].Rows[i]["RecordStatus"].ToString() == "BP or FP Match Medical and commutation not Match")
                    {
                        ViewBag.Nos5 = ds.Tables[0].Rows[i]["RecordCount"].ToString();
                        ViewBag.Age5 = Math.Round(((Convert.ToDecimal(ds.Tables[0].Rows[i]["RecordCount"].ToString()) / TotalCount) * 100), MidpointRounding.AwayFromZero);

                        ViewBag.ExcessPaymentNos5A = ds.Tables[0].Rows[i]["DMCExcessCount"].ToString();
                        ViewBag.ExcessPaymentAmount5A = ds.Tables[0].Rows[i]["DMCExcessamt"].ToString();
                        ViewBag.lessPaymentNos5A = ds.Tables[0].Rows[i]["DMCLessCount"].ToString();
                        ViewBag.lessPaymentAmount5A = ds.Tables[0].Rows[i]["DMCLessAmt"].ToString();

                        ViewBag.ExcessPaymentNos5B = ds.Tables[0].Rows[i]["DMCMedicalExcessCount"].ToString();
                        ViewBag.ExcessPaymentAmount5B = ds.Tables[0].Rows[i]["DMCMedicalExcessamt"].ToString();
                        ViewBag.lessPaymentNos5B = ds.Tables[0].Rows[i]["DMCMedicalLessCount"].ToString();
                        ViewBag.lessPaymentAmount5B = ds.Tables[0].Rows[i]["DMCMedicalLessAmt"].ToString();
                    }
                    if (ds.Tables[0].Rows[i]["RecordStatus"].ToString() == "PPO Not in System")
                    {
                        ViewBag.Nos6 = ds.Tables[0].Rows[i]["RecordCount"].ToString();
                        ViewBag.Age6 = Math.Round(((Convert.ToDecimal(ds.Tables[0].Rows[i]["RecordCount"].ToString()) / TotalCount)*100), MidpointRounding.AwayFromZero);
                        ViewBag.ExcessPaymentNos6 = ds.Tables[0].Rows[i]["RecordCount"].ToString();
                        ViewBag.ExcessPaymentAmount6 = ds.Tables[0].Rows[i]["PPONOTExcessamt"].ToString();
                        ViewBag.lessPaymentNos6 = "0";
                        ViewBag.lessPaymentAmount6 = "0";
                    }                   
                }
                ViewBag.Nos4 = nos4.ToString();
                ViewBag.Age4 = Age.ToString();

                ViewBag.ExcessPaymentNos4A = ExcessPaymentNos4A.ToString();
                ViewBag.ExcessPaymentAmount4A = ExcessPaymentAmount4A.ToString();
                ViewBag.lessPaymentNos4A = lessPaymentNos4A.ToString();
                ViewBag.lessPaymentAmount4A = lessPaymentAmount4A.ToString();

                ViewBag.ExcessPaymentNos4B = ExcessPaymentNos4B.ToString();
                ViewBag.ExcessPaymentAmount4B = ExcessPaymentAmount4B.ToString();
                ViewBag.lessPaymentNos4B = lessPaymentNos4B.ToString();
                ViewBag.lessPaymentAmount4B = lessPaymentAmount4B.ToString();    
            }            
            return View();
        }       

        public JsonResult FillDateByMonthYear(int Month,int year)
        {
            try
            {
                List<string> _li = new List<string>();
                var _PPONumber = (from c in PE.tblPensionRoles
                                  where c.CreatedDate.Value.Month== Month && c.CreatedDate.Value.Year == year
                                 select new { c.PPONumber, c.CreatedDate }).Distinct();

                foreach (var item in _PPONumber)
                { 
                    string da= Convert.ToDateTime(item.CreatedDate).ToString("dd/MM/yyyy");
                    if (!_li.Contains(da))
                    {
                        _li.Add(Convert.ToDateTime(item.CreatedDate).ToString("dd/MM/yyyy"));
                    }
                }




                return Json(new SelectList(_li), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {

            }
            return Json(null);
        }

        [HttpPost]
        [ValidateInput(false)]
        public FileResult SubmitAction(string GridData)
        {
            // read parameters from the webpage
            string htmlString = GridData;
            string baseUrl = string.Empty;

            string pdf_page_size = "A4";
            PdfPageSize pageSize = (PdfPageSize)Enum.Parse(typeof(PdfPageSize),
                pdf_page_size, true);

            string pdf_orientation = "Portrait";
            PdfPageOrientation pdfOrientation =
                (PdfPageOrientation)Enum.Parse(typeof(PdfPageOrientation),
                pdf_orientation, true);

            int webPageWidth = 1024;


            int webPageHeight = 0;
            //try
            //{
            //    webPageHeight = Convert.ToInt32(collection["TxtHeight"]);
            //}
            //catch { }

            // instantiate a html to pdf converter object
            HtmlToPdf converter = new HtmlToPdf();

            // set converter options
            converter.Options.PdfPageSize = pageSize;
            converter.Options.PdfPageOrientation = pdfOrientation;
            converter.Options.WebPageWidth = webPageWidth;
            converter.Options.WebPageHeight = webPageHeight;
            converter.Options.MaxPageLoadTime = 120;

            // create a new pdf document converting an url
            PdfDocument doc = converter.ConvertHtmlString(htmlString, baseUrl);

            // save pdf document
            byte[] pdf = doc.Save();

            // close pdf document
            doc.Close();

            // return resulted pdf document
            FileResult fileResult = new FileContentResult(pdf, "application/pdf");
            fileResult.FileDownloadName = "Document.pdf";
            return fileResult;

        }


        public int FinalSave()
        {            
            int returnvalue=0;
                            con = new SqlConnection(str);
                            try
                            {
                                if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                                    con.Open();

                                cmd = new SqlCommand("SaveBPFPFinaldata", con);
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.CommandTimeout = Int32.MaxValue;                                
                                object obj = cmd.ExecuteScalar();
                            }
                            catch (Exception ex)
                            {

                            }
                            finally
                            {
                                con.Close();
                            }                        
                    returnvalue = 1;                                        
            return returnvalue;
        }

        public ViewResult PPoSummaryReport()
        {
            return View();
        }

        [HttpPost]
        public ViewResult PPoSummaryReport(string PPO)
        {

            DataSet dsamain = new DataSet();
            SqlConnection con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();

            tbluserdetail _userDetail = (from _user in PE.tbluserdetails
                                         where _user.PPOID == PPO
                                         select _user).FirstOrDefault();


            SqlCommand cmd = new SqlCommand("GetFinalSummary", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            cmd.Parameters.AddWithValue("@PPonumber", PPO);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            ds.Tables[0].TableName = "PPO Pensoin Report";
            //dsMonth.TableName = "Month Wise";
            dsamain.Merge(ds.Tables[0]);

            ds.Tables[1].TableName = "Pensioner History";            
            dsamain.Merge(ds.Tables[1]);

            ds.Tables[2].TableName = "Bank Statement Report";
            dsamain.Merge(ds.Tables[2]);

            using (ExcelPackage xp = new ExcelPackage())
            {
                foreach (DataTable dt in dsamain.Tables)
                {
                    ExcelWorksheet ws = xp.Workbook.Worksheets.Add(dt.TableName);

                    int rowstart = 2;
                    int colstart = 2;
                    int rowend = rowstart;
                    int colend = colstart + dt.Columns.Count;

                    ws.Cells[rowstart, colstart, rowend, colend].Merge = true;
                    ws.Cells[rowstart, colstart, rowend, colend].Value = "Detail Of Pensioner" + PPO + "(" + _userDetail.Name + ")" + ",DOR=" + Convert.ToDateTime(_userDetail.DOR).ToString("dd/MM/yyyy") + " , Designation : " + _userDetail.Designation;
                    ws.Cells[rowstart, colstart, rowend, colend].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    ws.Cells[rowstart, colstart, rowend, colend].Style.Font.Bold = true;
                    ws.Cells[rowstart, colstart, rowend, colend].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    ws.Cells[rowstart, colstart, rowend, colend].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);

                    //int rowstart2 = 2;
                    //int colstart2 = 2;
                    //int rowend2 = rowstart;
                    //int colend2 = colstart2 + dt.Columns.Count;

                    //ws.Cells[rowstart2, colstart2, rowend2, colend2].Merge = true;
                    //ws.Cells[rowstart2, colstart2, rowend2, colend2].Value = "Detail Of Pensioner 7676(Anuj Agnihotri),DOR=23/12/2020,Designation:DM";
                    //ws.Cells[rowstart2, colstart2, rowend2, colend2].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    //ws.Cells[rowstart2, colstart2, rowend2, colend2].Style.Font.Bold = true;
                    //ws.Cells[rowstart2, colstart2, rowend2, colend2].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    //ws.Cells[rowstart2, colstart2, rowend2, colend2].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);

                    rowstart += 2;
                    rowend = rowstart + dt.Rows.Count;
                    ws.Cells[rowstart, colstart].LoadFromDataTable(dt, true);
                    int i = 1;
                    foreach (DataColumn dc in dt.Columns)
                    {
                        i++;
                        if (dc.DataType == typeof(decimal))
                            ws.Column(i).Style.Numberformat.Format = "#0.00";
                    }
                    ws.Cells[ws.Dimension.Address].AutoFitColumns();
                    ws.Cells[rowstart, colstart, rowend, colend].Style.Border.Top.Style =
                    ws.Cells[rowstart, colstart, rowend, colend].Style.Border.Bottom.Style =
                    ws.Cells[rowstart, colstart, rowend, colend].Style.Border.Left.Style =
                    ws.Cells[rowstart, colstart, rowend, colend].Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                }
                string FileName = PPO + ".xlsx";
                Response.AddHeader("content-disposition", "attachment;filename=" + FileName + "");
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.BinaryWrite(xp.GetAsByteArray());
                Response.End();
            }
     

            return View();
        }




    }
}
