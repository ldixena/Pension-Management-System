using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PensionCalculate.Models;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;
using System.Globalization;
using SelectPdf;
using System.Text;




namespace PensionCalculate.Controllers
{
    public class ArrearDetailController : Controller
    {
        //
        // GET: /ArrearDetail/
        string str = ConfigurationManager.ConnectionStrings["PensionConnection"].ConnectionString;
        SqlConnection con = null;
        SqlCommand cmd = null;
        DataSet ds;

        PensionNewSystemEntities PE = new PensionNewSystemEntities();
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(ArrearDetail AD, string PPO, int Calculate, int? LastDA)
        {
            List<PensionRollModel> _PensionRollModel = new List<PensionRollModel>();
            DateTime _StartDate = Convert.ToDateTime(DateTime.ParseExact(AD.StartDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            DateTime _Enddate = Convert.ToDateTime(DateTime.ParseExact(AD.EndDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));

            decimal  DTotalIncome = 0,TotalIncome = 0, NextRemainingMonthPension = 0, ArrearAmount=0, LastTax = 0,BasicPension=0,DAAmount=0,TotalIncomeEarn=0,NewBasicPension=0,NewDAAmount=0,NEWBASICPENSIONDA=0,NEWTOTALPENSION=0;
            int nextmonth = AD.NetMonth==""?1: Convert.ToInt32(AD.NetMonth);
            ViewBag.NextMonth = nextmonth;
            DateTime EndDate = _Enddate.AddMonths(nextmonth);
            DateTime FromDate = Convert.ToDateTime("03/03/" + "2017");
            ViewBag.From = FromDate;
            ViewBag.End = EndDate;
            ViewBag.StartDae = _StartDate;
            decimal CommutationAmount=0;
            con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();

            cmd = new SqlCommand("GetArreardetailWithPensionRoledetail", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            cmd.Parameters.AddWithValue("@Da", Convert.ToInt32(AD.Da == "" ? "0" : AD.Da));
            cmd.Parameters.AddWithValue("@StartDate", _StartDate);
            cmd.Parameters.AddWithValue("@EndDate", _Enddate);
            cmd.Parameters.AddWithValue("@PPO", AD.PPONumber);
            cmd.Parameters.AddWithValue("@NetPension", AD.BasicPension);
            cmd.Parameters.AddWithValue("@Calculate", Calculate);
            cmd.Parameters.AddWithValue("@LastdaC", LastDA == null ? 0 : LastDA);
            
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    string[] MonthYearArrary = ds.Tables[0].Rows[i]["MonthYear"].ToString().Split('-');
                    int month = DateTime.ParseExact(MonthYearArrary[0].ToString(), "MMM", CultureInfo.CurrentCulture).Month;
                    DateTime MonthYeardate = Convert.ToDateTime(month + "/" + "01" + "/" + MonthYearArrary[1].ToString());
                    PensionRollModel PRM = new PensionRollModel();
                    PRM.VoluntaryDate = ds.Tables[0].Rows[i]["ArrearId"].ToString();
                    PRM.BasicPension = ds.Tables[0].Rows[i]["DNetPension"].ToString();
                    PRM.LastDa = ds.Tables[0].Rows[i]["DDaRate"].ToString();
                    PRM.ADAAmount = ds.Tables[0].Rows[i]["DDA"].ToString();
                    PRM.DCOconcern = ds.Tables[0].Rows[i]["DTotal"].ToString();
                    PRM.Netpension = ds.Tables[0].Rows[i]["OldBasicPension"].ToString();                    
                    PRM.OtherArrear = ds.Tables[0].Rows[i]["DaRate"].ToString();
                    PRM.RecoveryAmount = ds.Tables[0].Rows[i]["DA"].ToString();
                    PRM.AccountNO = ds.Tables[0].Rows[i]["Total"].ToString();
                    PRM.BankName = ds.Tables[0].Rows[i]["Arrear"].ToString();
                    PRM.commutationAmount = ds.Tables[0].Rows[i]["MonthYear"].ToString();
                    PRM.PPONumber = ds.Tables[0].Rows[i]["PPONumber"].ToString();// 
                    PRM.ADAArrear = (Convert.ToDecimal(ds.Tables[0].Rows[i]["DTotal"].ToString())-Convert.ToDecimal(ds.Tables[0].Rows[i]["CommutationAmount"].ToString())).ToString();// 
                    PRM.Srno = ds.Tables[0].Rows[i]["Tax"].ToString();//                    
                    PRM.BasicPensionEndDate = ds.Tables[0].Rows[i]["Paiddate"].ToString();//
                    PRM.Compulsorydate = MonthYeardate.ToString();
                    
                    
                    ArrearAmount = ArrearAmount + Convert.ToDecimal(ds.Tables[0].Rows[i]["Arrear"].ToString());
                    BasicPension = BasicPension + Convert.ToDecimal(ds.Tables[0].Rows[i]["DNetPension"].ToString());
                    DAAmount = DAAmount + Convert.ToDecimal(ds.Tables[0].Rows[i]["DDA"].ToString());
                    if (Convert.ToDateTime(ds.Tables[0].Rows[i]["Paiddate"].ToString()) > FromDate)
                    {
                        decimal Netpension = ((Convert.ToDecimal(ds.Tables[0].Rows[i]["DTotal"].ToString()) + Convert.ToDecimal(ds.Tables[1].Rows[0]["MedicalAllowence"].ToString())) - (Convert.ToDecimal(ds.Tables[0].Rows[i]["CommutationAmount"].ToString()) + Convert.ToDecimal(ds.Tables[0].Rows[i]["Tax"].ToString())));
                        TotalIncome = TotalIncome + (Netpension + Convert.ToDecimal(ds.Tables[0].Rows[i]["Tax"].ToString()));
                        LastTax = LastTax + Convert.ToDecimal(ds.Tables[0].Rows[i]["Tax"].ToString());
                    }
                    DTotalIncome = DTotalIncome + Convert.ToDecimal(ds.Tables[0].Rows[i]["DTotal"].ToString());
                    NextRemainingMonthPension= Convert.ToDecimal(ds.Tables[0].Rows[i]["OldBasicPension"].ToString());
                    NewBasicPension = NewBasicPension + Convert.ToDecimal(ds.Tables[0].Rows[i]["OldBasicPension"].ToString());
                    NewDAAmount = NewDAAmount + Convert.ToDecimal(ds.Tables[0].Rows[i]["DA"].ToString());
                    NEWBASICPENSIONDA = NEWBASICPENSIONDA + Convert.ToDecimal(ds.Tables[0].Rows[i]["Total"].ToString());
                    ViewBag.Commutation = Convert.ToDecimal(ds.Tables[0].Rows[i]["CommutationAmount"].ToString());
                    CommutationAmount=Convert.ToDecimal(ds.Tables[0].Rows[i]["CommutationAmount"].ToString());
                    _PensionRollModel.Add(PRM);                    
                }
            }
            DateTime FinancialYeardate = Convert.ToDateTime("03/31/"+EndDate.Year.ToString()) ;
            String Age = CommanFunction.calculateAge(Convert.ToDateTime(ds.Tables[1].Rows[0]["Age"].ToString()), FinancialYeardate);
            decimal NextMonthAmount = Convert.ToDecimal(ds.Tables[1].Rows[0]["MedicalAllowence"].ToString())+ NextRemainingMonthPension * nextmonth;
            NextMonthAmount = NextMonthAmount + (NextMonthAmount * Convert.ToInt32(ds.Tables[1].Rows[0]["LastDA"].ToString()) / 100);
            NextMonthAmount = NextMonthAmount - CommutationAmount * nextmonth;
            decimal Tax1 = CalculateTax(AD.PPONumber, TotalIncome + NextMonthAmount, Convert.ToInt32(Age));
            decimal tax2 = CalculateTax(AD.PPONumber, TotalIncome + ArrearAmount + NextMonthAmount, Convert.ToInt32(Age));

            decimal nextmonthtt = Tax1 - LastTax;
            decimal Arreartax = tax2 - Tax1;
            ViewBag.BasicPension = BasicPension;
            ViewBag.DAAmount = DAAmount;
            ViewBag.TotalIncome = DTotalIncome;
            ViewBag.NewBasicPension = NewBasicPension;
            ViewBag.NewDAAmount = NewDAAmount;
            ViewBag.NEWBASICPENSIONDA = NEWBASICPENSIONDA;
            ViewBag.ArrearAmount = ArrearAmount;
            ViewBag.Arreartax = Arreartax;
            ViewBag.LastTakenTax = LastTax;
            ViewBag.CurrentTax = nextmonthtt;
            ViewBag.MedicalAllowance = Convert.ToDecimal(ds.Tables[1].Rows[0]["MedicalAllowence"].ToString());
            ViewBag.LastDA = Convert.ToInt32(ds.Tables[1].Rows[0]["LastDA"].ToString()); 
            ViewBag.Name = PPO;
            ViewData["ArrearList"] = _PensionRollModel;
            ViewBag.NextMonthPension = NextRemainingMonthPension;
            
            return View();                        
        }


        protected decimal CalculateTax(string PPO, decimal AdditionIncome, int Age)
        {
            decimal _tax = 0, TotalTax = 0, NextRemaingTax = 0;
            decimal _taxAmount = 0;
            if ((Age < 60 && AdditionIncome <= 300000) || (Age > 60 && Age <= 80 && AdditionIncome <= 350000) || (Age > 80 && AdditionIncome <= 500000))
            {
                _tax = 0;
            }
            else
            {
                con = new SqlConnection(str);
                if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                    con.Open();

                decimal ActualAmount = 0;
                int CCTax = CommanFunction.GetccValue();
                decimal Amount = AdditionIncome;
                _taxAmount = Amount;
                ActualAmount = Amount;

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
                        if (ActualAmount <= 350000)
                            _tax = _tax - 2500;                       
                    }                    
                }
            }
            return _tax;
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult ConvertHTML(string HTML = null, string Name=null)
        {
            // read parameters from the webpage
            string HtmlString = HTML;
            string baseurl = string.Empty;

            string pdf_page_size = "A4";
            PdfPageSize pageSize = (PdfPageSize)Enum.Parse(typeof(PdfPageSize), pdf_page_size, true);

            string pdf_orientation = "Portrait";
            PdfPageOrientation pdfOrientation = (PdfPageOrientation)Enum.Parse(
                typeof(PdfPageOrientation), pdf_orientation, true);

            int webPageWidth = 1024;
            try
            {
                webPageWidth = Convert.ToInt32(1024);
            }
            catch { }

            int webPageHeight = 0;
            try
            {
                webPageHeight = Convert.ToInt32(0);
            }
            catch { }

            // instantiate a html to pdf converter object
            HtmlToPdf converter = new HtmlToPdf();

            // set converter options
            converter.Options.PdfPageSize = pageSize;
            converter.Options.PdfPageOrientation = pdfOrientation;
            converter.Options.WebPageWidth = webPageWidth;
            converter.Options.WebPageHeight = webPageHeight;

            // create a new pdf document converting an url
            PdfDocument doc = converter.ConvertHtmlString(HtmlString);

            // save pdf document
            byte[] pdf = doc.Save();

            // close pdf document
            doc.Close();

            // return resulted pdf document
            FileResult fileResult = new FileContentResult(pdf, "application/pdf");
            fileResult.FileDownloadName =Name+ ".pdf";
            return fileResult;
        }

        [HttpPost]
        [ValidateInput(false)]
        public FileResult Export(string GridExportHtml, string Name = null)
        {
            return File(Encoding.ASCII.GetBytes(GridExportHtml), "application/vnd.ms-excel", Name+".xls");          
        }

        public int SaveArrearDetail(string PPO,string BasicPension,string StartDate,string Enddate,string LastTakenTax,string ArrearTax,string CurrentMonthTax,int NextMont)
        {
            int status = 0;
            try
            {            
                DateTime _StartDate = Convert.ToDateTime(DateTime.ParseExact(StartDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
                DateTime _Enddate = Convert.ToDateTime(DateTime.ParseExact(Enddate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
                con = new SqlConnection(str);
                if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                    con.Open();

                cmd = new SqlCommand("saveArrearDetail", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = Int32.MaxValue;
                cmd.Parameters.AddWithValue("@PPONO", PPO);
                cmd.Parameters.AddWithValue("@BasicPension", Convert.ToDecimal(BasicPension));
                cmd.Parameters.AddWithValue("@NextMonthNo", NextMont);
                cmd.Parameters.AddWithValue("@StartDate", _StartDate);
                cmd.Parameters.AddWithValue("@EndDate", _Enddate);
                cmd.Parameters.AddWithValue("@LastTakentax", Convert.ToDecimal(LastTakenTax));
                cmd.Parameters.AddWithValue("@Arreartax", Convert.ToDecimal(ArrearTax));
                cmd.Parameters.AddWithValue("@CurrentNextMonthTax", Convert.ToDecimal(CurrentMonthTax));
                object obj = cmd.ExecuteNonQuery();
                if (obj != null)
                    status = Convert.ToInt32(obj);
            }
            catch (Exception ex)
            { 
            
            }
            return status;
        }


        public int UpdateTempArrearDetail(int? ArrearId, string BasicPension, int? DaRate, string DAAmount, string TotalAmount, string Newbasicpension, int? NewDaRate, string NewDaAmount, string TotalAmountNew, string Arrear)
        {
            int Status = 0;
            try
            {
                if (ArrearId > 0)
                {
                    tbl_PPO_Arrear_Temp PRM = (from item in PE.tbl_PPO_Arrear_Temp
                                            where item.ArrearId == ArrearId
                                            select item).FirstOrDefault();

                    PRM.Arrear = Convert.ToDecimal(Arrear);
                    PRM.DNetPension = Convert.ToDecimal(BasicPension);
                    PRM.DDaRate = DaRate;
                    PRM.DDA = Convert.ToDecimal(DAAmount);
                    PRM.DTotal = Convert.ToDecimal(TotalAmount);
                    PRM.OldBasicPension = Convert.ToDecimal(Newbasicpension);
                    PRM.DaRate = NewDaRate;
                    PRM.DA = Convert.ToDecimal(NewDaAmount);
                    PRM.Total = Convert.ToDecimal(TotalAmountNew);                                        
                    PE.SaveChanges();
                    Status = 1;
                }
            }
            catch (Exception ex)
            {
                Status = 0;
            }

            return Status;
        }

    }
}
