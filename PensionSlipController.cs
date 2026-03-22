using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PensionCalculate.Models;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;

namespace PensionCalculate.Controllers
{
    public class PensionSlipController : Controller
    {
        //
        // GET: /PensionSlip/
        string str = ConfigurationManager.ConnectionStrings["PensionConnection"].ConnectionString;
        SqlConnection con = null;
        SqlCommand cmd = null;
        PensionNewSystemEntities PE = new PensionNewSystemEntities();
        public ActionResult Slip()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Slip(int Month, int Year)
        {            
            string date = Month + "/" + 01 + "/" + Year;
            DateTime tempdate = Convert.ToDateTime(date);

            ViewBag.PaidMONTHYEAR = tempdate.ToString("MMMM") + " " + tempdate.Year;    
            if (Session["UserID"] != null)
            {
                try
                {
                    String PPO = Convert.ToString(Session["Username"]);
                    con = new SqlConnection(str);
                    if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                        con.Open();

                    cmd = new SqlCommand("GetpensionSlip", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = Int32.MaxValue;
                    cmd.Parameters.AddWithValue("@PPOnumber", PPO);
                    cmd.Parameters.AddWithValue("@Month", Month);
                    cmd.Parameters.AddWithValue("@year", Year);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);                                 
                    if (ds != null)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            ViewBag.Name = ds.Tables[0].Rows[0]["Name"];
                            ViewBag.PPONUMBER = ds.Tables[0].Rows[0]["PPONumber"];
                            ViewBag.AccountNO = ds.Tables[0].Rows[0]["AccountNo"];
                            ViewBag.AdaAmount = ds.Tables[0].Rows[0]["AdaAmount"];
                            ViewBag.ADAArrear = ds.Tables[0].Rows[0]["AdaArrear"];
                            ViewBag.BankName = ds.Tables[0].Rows[0]["BankName"];
                            ViewBag.BasicPension = ds.Tables[0].Rows[0]["BasicPension"];
                            ViewBag.CommutationAmount = ds.Tables[0].Rows[0]["CommutationAmount"];
                            ViewBag.DCRGArrear = ds.Tables[0].Rows[0]["DCRGArrear"];
                            ViewBag.LTCAMount = ds.Tables[0].Rows[0]["LtcAmount"];
                            ViewBag.MedicalAllowence = ds.Tables[0].Rows[0]["MedicalAllowence"];
                                                        
                            ViewBag.OtherArrear = ds.Tables[0].Rows[0]["OtherArrear"];
                            ViewBag.RecoveryAmount = ds.Tables[0].Rows[0]["RecoveryAmount"];
                            ViewBag.Tax = ds.Tables[0].Rows[0]["TaxAmount"];
                            ViewBag.total = ds.Tables[0].Rows[0]["TotalAmount"];
                            ViewBag.PaidDate = Convert.ToDateTime(ds.Tables[0].Rows[0]["PaidDate"]).ToString("dd/MM/yyyy");
                            ViewBag.FatherName = ds.Tables[0].Rows[0]["FatherName"];
                            var DCRG = Convert.ToDecimal(ds.Tables[0].Rows[0]["DCRGAmount"]) == 0 ? 0 : ds.Tables[0].Rows[0]["DCRGAmount"];
                            ViewBag.DCRG = Convert.ToInt32(DCRG);
                            var COmm = Convert.ToInt32(ds.Tables[0].Rows[0]["TotalCommutaion"]) == 0 ? ds.Tables[0].Rows[0]["DcommutationAmount"] : ds.Tables[0].Rows[0]["TotalCommutaion"];
                            ViewBag.TotalCommutation = Convert.ToInt32(COmm);
                            ViewBag.NetPension = Convert.ToString(Convert.ToDecimal(ds.Tables[0].Rows[0]["BasicPension"]) + Convert.ToDecimal(ds.Tables[0].Rows[0]["MedicalAllowence"]) + Convert.ToDecimal(DCRG) + Convert.ToDecimal(COmm)+ Convert.ToDecimal(ds.Tables[0].Rows[0]["AdaAmount"]));
                            decimal netpension = Convert.ToDecimal(ds.Tables[0].Rows[0]["BasicPension"]) + Convert.ToDecimal(ds.Tables[0].Rows[0]["MedicalAllowence"]) + Convert.ToDecimal(DCRG) + Convert.ToDecimal(COmm) + Convert.ToDecimal(ds.Tables[0].Rows[0]["AdaAmount"]) + Convert.ToDecimal(ds.Tables[0].Rows[0]["AdaArrear"]) + Convert.ToDecimal(ds.Tables[0].Rows[0]["DCRGArrear"]) + Convert.ToDecimal(ds.Tables[0].Rows[0]["LtcAmount"]) + Convert.ToDecimal(ds.Tables[0].Rows[0]["OtherArrear"]);
                            decimal total = netpension - (Convert.ToDecimal(ds.Tables[0].Rows[0]["RecoveryAmount"]) + Convert.ToDecimal(ds.Tables[0].Rows[0]["TaxAmount"]) + Convert.ToDecimal(ds.Tables[0].Rows[0]["CommutationAmount"]));
                            ViewBag.total = Convert.ToString(total);

                        }
                        else
                        {
                            var PR = from Item in PE.tblDCRGAmounts
                                     where Item.PPONumber == PPO && Item.PaidDate.Value.Month == Month && Item.PaidDate.Value.Year == Year
                                                select new { Item.Name,
                                                    Item.PPONumber,                                                    
                                                    Item.BankName,                                                    
                                                    Item.CommutationAmount,                                                   
                                                    Item.PaidDate,
                                                    Item.NetAmountDcrg,
                                                    Item.AccountNO
                                                };
                            if (PR != null)
                            {
                                foreach (var IT in PR)
                                {
                                    ViewBag.Name = IT.Name;
                                    ViewBag.PPONUMBER = IT.PPONumber;
                                    ViewBag.AccountNO = IT.AccountNO;
                                    ViewBag.AdaAmount = "0";
                                    ViewBag.ADAArrear = "0";
                                    ViewBag.BankName = IT.BankName;
                                    ViewBag.BasicPension = "0";
                                    ViewBag.CommutationAmount = "0";
                                    ViewBag.DCRGArrear = "0";
                                    ViewBag.LTCAMount = "0";
                                    ViewBag.MedicalAllowence = "0";
                                    ViewBag.NetPension = "0";
                                    ViewBag.OtherArrear = "0";
                                    ViewBag.RecoveryAmount = "0";
                                    ViewBag.Tax = "0";
                                    ViewBag.total = Convert.ToString(Convert.ToDecimal(IT.NetAmountDcrg) + Convert.ToDecimal(IT.CommutationAmount));
                                    ViewBag.PaidDate = Convert.ToDateTime(IT.PaidDate).ToString("dd/MM/yyyy");
                                    ViewBag.FatherName = "0";
                                    ViewBag.DCRG = IT.NetAmountDcrg;
                                    ViewBag.TotalCommutation = IT.CommutationAmount;
                                }
                            }
                        }
                    }
                    else
                    {
                        ModelState.AddModelError("", "This user not contain this month Data");
                    }
                }
                catch (NullReferenceException EX)
                {
                    ModelState.AddModelError("", EX.ToString());
                }
                catch (FormatException Fx)
                {
                    ModelState.AddModelError("", Fx.ToString());
                }                
                return View("Slip");
            }
            else
            {
                return RedirectToAction("Login", "Account");
            }
        }

        public ActionResult Profile()
        {
            try
            {
                if (Session["UserID"] != null)
                {

                    tbluserdetail d = new tbluserdetail();


                    String PPOID = Convert.ToString(Session["Username"]);
                    tbluserdetail Detail = (from item in PE.tbluserdetails
                                            where item.PPOID == PPOID
                                            select item).FirstOrDefault();

                    ViewBag.PPoNo = Detail.PPOID;
                    ViewBag.FileNO = Detail.FileNo;
                    ViewBag.Name = Detail.Name;
                    ViewBag.FatherName = Detail.FatherName;
                    ViewBag.WifeName = Detail.WifeName;

                    ViewBag.MobileNO = Detail.MobileNo == null ? "Na" : Detail.MobileNo.Trim();
                    ViewBag.EmailId = Detail.EmailID == null ? "Na" : Detail.EmailID.Trim();
                    ViewBag.Address = Detail.PermanentAddress == null ? "Na" : Detail.PermanentAddress.Trim();
                    ViewBag.PIM = Detail.PIM == null ? "Na" : Detail.PIM.Trim();
                    ViewBag.Payscale = Detail.PayScale == null ? "Na" : Detail.PayScale.Trim();

                    ViewBag.PanNo = Detail.PanNo == null ? "Na" : Detail.PanNo.Trim();
                    ViewBag.MedicalAllowence = Detail.MedicalAllowence == 0 ? 0 : Detail.MedicalAllowence;
                    ViewBag.BasicPension = Detail.NetPension == 0 ? 0 : Detail.NetPension;

                    ViewBag.FamilyPension = Detail.NetFamilyPension == 0 ? 0 : Detail.NetFamilyPension;

                    ViewBag.DOB = Convert.ToDateTime(Detail.DOB).ToString("dd/MM/yyyy");
                    ViewBag.DOJ = Convert.ToDateTime(Detail.DOJ).ToString("dd/MM/yyyy");
                    ViewBag.DOR = Convert.ToDateTime(Detail.DOR).ToString("dd/MM/yyyy");
                    ViewBag.DOC = Convert.ToDateTime(Detail.RetirementTypedate).ToString("dd/MM/yyyy");

                    ViewBag.DOV = Convert.ToDateTime(Detail.VoluntaryRetirementdate).ToString("dd/MM/yyyy");
                    ViewBag.Designation = Detail.Designation == "0" ? "Na" : Detail.Designation.Trim();
                    ViewBag.BankName = Detail.BankName == null ? "Na" : Detail.BankName.Trim();
                    ViewBag.AccountNo = Detail.AccountNo == null ? "Na" : Detail.AccountNo;
                    ViewBag.LastPay = Detail.LastPay == 0 ? 0 : Detail.LastPay;
                }
                else
                {
                    return RedirectToAction("Login", "Account");
                }
            }
            catch (Exception ex)
            { 
            
            }
            return View();
        }

    }
}
