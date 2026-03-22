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
using System.Text;
using PensionCalculate.Repository;
namespace PensionCalculate.Controllers
{
    public class PrintController : Controller
    {
        private PensionNewSystemEntities PE = new PensionNewSystemEntities();

        //public ActionResult AllDocument()
        //{
        //    StringBuilder builder = new StringBuilder();
        //    string PPO = Session["Username"].ToString();
        //    IQueryable<tblPensionerDocument> queryable = from e in this.PE.tblPensionerDocuments
        //                                                 where e.PPOID == PPO
        //                                                 select e;
        //    foreach (tblPensionerDocument document in queryable)
        //    {
        //        builder.Append("<a style='margin-left:10px;' target='_blank' class='fancybox' rel='gallery1' href='../../Document/" + document.ImageUrl + "' title='" + document.DocumentName + "'><img style='width:150px;height:150px;' src='../../Document/" + document.ImageUrl + "' alt='" + document.DocumentName + "' /></a>");
        //        ((dynamic)base.get_ViewBag()).Imageurl = builder.ToString();
        //    }
        //    return View();
        //}

       public DateTime basicpensionenddateCompare = Convert.ToDateTime("01/01/2016");
                public string CalculatePensionByDOE(string DOJ, string DOE, decimal lastPay, string DOR, int ClassType)
        {
            DateTime _DOE;
            int num = 0;
            string str3 = string.Empty;
            string str4 = string.Empty;
            decimal num4 = 0M;
            if (!string.IsNullOrEmpty(DOJ) && !string.IsNullOrEmpty(DOE))
            {
                DateTime time = CommanFunction.ConvertStringToDate(DOJ);
                _DOE = CommanFunction.ConvertStringToDate(DOE);
                string str5 = "04-17-2009";
                string str6 = "08-25-2014";
                DateTime time2 = Convert.ToDateTime(str5);
                DateTime time3 = Convert.ToDateTime(str6);
                string[] strArray = DOJ.Split(new char[] { '/' });
                string[] strArray2 = DOE.Split(new char[] { '/' });
                int num5 = 0;
                int num6 = 0;
                int num7 = 0;
                int num8 = 0;
                int num9 = 0;
                if ((Convert.ToInt32(strArray2[0]) >= Convert.ToInt32(strArray[0])) && (Convert.ToInt32(strArray2[1]) >= Convert.ToInt32(strArray[1])))
                {
                    num5 = Convert.ToInt32(strArray2[2]) - Convert.ToInt32(strArray[2]);
                    num8 = Convert.ToInt32(strArray2[1]) - Convert.ToInt32(strArray[1]);
                    num6 = Convert.ToInt32(strArray2[0]) - Convert.ToInt32(strArray[0]);
                }
                else if ((Convert.ToInt32(strArray2[0]) > Convert.ToInt32(strArray[0])) && (Convert.ToInt32(strArray2[1]) < Convert.ToInt32(strArray[1])))
                {
                    num6 = Convert.ToInt32(strArray2[0]) - Convert.ToInt32(strArray[0]);
                    num5 = (Convert.ToInt32(strArray2[2]) - 1) - Convert.ToInt32(strArray[2]);
                    num8 = (Convert.ToInt32(strArray2[1]) + 12) - Convert.ToInt32(strArray[1]);
                }
                else if ((Convert.ToInt32(strArray2[0]) < Convert.ToInt32(strArray[0])) && (Convert.ToInt32(strArray2[1]) > Convert.ToInt32(strArray[1])))
                {
                    num5 = Convert.ToInt32(strArray2[2]) - Convert.ToInt32(strArray[2]);
                    num8 = (Convert.ToInt32(strArray2[1]) - 1) - Convert.ToInt32(strArray[1]);
                    num6 = (Convert.ToInt32(strArray2[0]) + 30) - Convert.ToInt32(strArray[0]);
                }
                else if ((Convert.ToInt32(strArray2[0]) <= Convert.ToInt32(strArray[0])) && (Convert.ToInt32(strArray2[1]) < Convert.ToInt32(strArray[1])))
                {
                    if (Convert.ToInt32(strArray2[0]) == Convert.ToInt32(strArray[0]))
                    {
                        num6 = Convert.ToInt32(strArray2[0]) - Convert.ToInt32(strArray[0]);
                    }
                    else
                    {
                        num8 = Convert.ToInt32(strArray2[1]) - 1;
                        num6 = (Convert.ToInt32(strArray2[0]) + 30) - Convert.ToInt32(strArray[0]);
                    }
                    num5 = (Convert.ToInt32(strArray2[2]) - 1) - Convert.ToInt32(strArray[2]);
                    num8 = (num8 + 12) - Convert.ToInt32(strArray[1]);
                }
                if (_DOE < time2)
                {
                    if (num5 >= 0x21)
                    {
                        num7 = 0x42;
                        num9 = num5 * 2;
                    }
                    else if ((num8 >= 3) && (num8 <= 8))
                    {
                        if (num5 < 0x18)
                        {
                            num9 = 0x30;
                        }
                        else
                        {
                            num9 = (num5 * 2) + 1;
                        }
                        num7 = this.GetQualifyingServiceOnExpiredate(DOR, DOJ, 1);
                    }
                    else if ((num8 >= 9) && (num8 <= 12))
                    {
                        if (num5 < 0x20)
                        {
                            if (num5 < 0x18)
                            {
                                num9 = 0x30;
                            }
                            else
                            {
                                num9 = (num5 * 2) + 2;
                            }
                            num7 = this.GetQualifyingServiceOnExpiredate(DOR, DOJ, 1);
                        }
                        else
                        {
                            num9 = (num5 * 2) + 1;
                            num7 = this.GetQualifyingServiceOnExpiredate(DOR, DOJ, 1);
                        }
                    }
                    else
                    {
                        if (num5 < 0x18)
                        {
                            num9 = 0x30;
                        }
                        else
                        {
                            num9 = num5 * 2;
                        }
                        num7 = this.GetQualifyingServiceOnExpiredate(DOR, DOJ, 1);
                    }
                    num4 = (lastPay * num7) / 132M;
                }
                else if ((_DOE > time2) && (_DOE <= time3))
                {
                    if (num5 >= 0x1c)
                    {
                        num7 = 0x38;
                        if ((num8 >= 3) && (num8 <= 8))
                        {
                            num9 = (num5 * 2) + 1;
                        }
                        else if ((num8 >= 9) && (num8 <= 12))
                        {
                            num9 = (num5 * 2) + 2;
                        }
                        else
                        {
                            num9 = num5 * 2;
                        }
                    }
                    else if ((num8 >= 3) && (num8 <= 8))
                    {
                        if (num5 < 0x18)
                        {
                            num9 = 0x30;
                        }
                        else
                        {
                            num9 = (num5 * 2) + 1;
                        }
                        num7 = this.GetQualifyingServiceOnExpiredate(DOR, DOJ, 2);
                    }
                    else if ((num8 >= 9) && (num8 <= 12))
                    {
                        if (num5 < 0x1b)
                        {
                            if (num5 < 0x18)
                            {
                                num9 = 0x30;
                            }
                            else
                            {
                                num9 = (num5 * 2) + 2;
                            }
                            num7 = this.GetQualifyingServiceOnExpiredate(DOR, DOJ, 2);
                        }
                    }
                    else
                    {
                        if (num5 < 0x18)
                        {
                            num9 = 0x30;
                        }
                        else
                        {
                            num9 = num5 * 2;
                        }
                        num7 = this.GetQualifyingServiceOnExpiredate(DOR, DOJ, 2);
                    }
                    num4 = (lastPay * num7) / 112M;
                }
                else if (_DOE > time3)
                {
                    if (num5 >= 20)
                    {
                        num7 = 40;
                        if ((num8 >= 3) && (num8 <= 8))
                        {
                            num9 = (num5 * 2) + 1;
                        }
                        else if ((num8 >= 9) && (num8 <= 12))
                        {
                            num9 = (num5 * 2) + 2;
                        }
                        else
                        {
                            num9 = num5 * 2;
                        }
                    }
                    else if ((num8 >= 3) && (num8 <= 8))
                    {
                        if (num5 < 20)
                        {
                            num9 = 0x30;
                        }
                        else
                        {
                            num9 = (num5 * 2) + 1;
                        }
                        num7 = this.GetQualifyingServiceOnExpiredate(DOR, DOJ, 3);
                    }
                    else if ((num8 >= 9) && (num8 <= 12))
                    {
                        if (num5 < 0x13)
                        {
                            if (num5 < 20)
                            {
                                num9 = 0x30;
                            }
                            else
                            {
                                num9 = (num5 * 2) + 2;
                            }
                            num7 = this.GetQualifyingServiceOnExpiredate(DOR, DOJ, 3);
                        }
                    }
                    else
                    {
                        if (num5 < 20)
                        {
                            num9 = 0x30;
                        }
                        else
                        {
                            num9 = num5 * 2;
                        }
                        num7 = this.GetQualifyingServiceOnExpiredate(DOR, DOJ, 3);
                    }
                    num4 = (lastPay * num7) / 80M;
                }
                int num10 = 0;
                string str7 = "01/01/" + _DOE.Year;
                string str8 = "07/01/" + _DOE.Year;
                DateTime time4 = Convert.ToDateTime(str7);
                DateTime time5 = Convert.ToDateTime(str8);
                DateTime minValue = DateTime.MinValue;
                IQueryable<tblDa> source = from daitem in this.PE.tblDas
                    where daitem.DateOfRate.Value.Year == _DOE.Year
                    select daitem;
                int num11 = 0;
                int num12 = source.Count<tblDa>();
                if (num12 > 0)
                {
                    foreach (tblDa da in source)
                    {
                        if (num12 > 1)
                        {
                            if ((_DOE >= time4) && (_DOE < time5))
                            {
                                num = da.DaRate.Value;
                                minValue = da.DateOfRate.Value;
                                break;
                            }
                            if ((num11 == 1) && (_DOE >= time5))
                            {
                                num = da.DaRate.Value;
                                minValue = da.DateOfRate.Value;
                                break;
                            }
                            num11 = 1;
                        }
                        else
                        {
                            if ((_DOE >= time4) && (_DOE < time5))
                            {
                                num = da.DaRate.Value;
                                minValue = da.DateOfRate.Value;
                            }
                            else
                            {
                                num = da.DaRate.Value;
                                minValue = da.DateOfRate.Value;
                                num10 = 1;
                                TempData["DCRGStatus"]= num10;
                            }
                            break;
                        }
                    }
                }
                else
                {
                    int lastyear = _DOE.Year - 1;
                    IQueryable<tblDa> queryable2 = (from daitem in this.PE.tblDas
                        where daitem.DateOfRate.Value.Year == lastyear
                        orderby daitem.DateOfRate descending
                        select daitem).Take<tblDa>(1);
                    foreach (tblDa da2 in queryable2)
                    {
                        num = da2.DaRate.Value;
                        minValue = da2.DateOfRate.Value;
                    }
                }
                if (ClassType < 3)
                {
                    if ((num5 * 2) > 0x42)
                    {
                        str3 = num7 + "/" + 0x42;
                        str4 = Convert.ToString((decimal) (((lastPay + ((lastPay * num) / 100M)) * 66M) / 4M));
                        return str3;
                    }
                    str3 = num7 + "/" + num9;
                    str4 = Convert.ToString((decimal) (((lastPay + ((lastPay * num) / 100M)) * num9) / 4M));
                    return str3;
                }
                if ((num5 * 2) > 70)
                {
                    str3 = num7 + "/" + 70;
                    str4 = Convert.ToString((decimal) (((lastPay + ((lastPay * num) / 100M)) * 70M) / 4M));
                    return str3;
                }
                str3 = num7 + "/" + num9;
                str4 = Convert.ToString((decimal) (((lastPay + ((lastPay * num) / 100M)) * num9) / 4M));
            }
            return str3;
        }

        public ActionResult CalculationFile()
        {
            string PPO = Session["Username"].ToString();
            IQueryable<tblPensionerDocument> queryable = from e in this.PE.tblPensionerDocuments
                where (e.PPOID == PPO) && (e.DocumentType == "4")
                select e;
            foreach (tblPensionerDocument document in queryable)
            {
                ViewBag.Imageurl = "../../Document/" + document.ImageUrl;
            }
            return base.View();
        }

        public ActionResult CalculationLetter()
        {
        return base.View();
        }            
        [HttpPost]
        public ActionResult CalculationLetter(string PPO)
        {
            DateTime time5;
            tbluserdetail tbluserdetail = (from item in this.PE.tbluserdetails
                where item.PPOID == PPO
                select item).FirstOrDefault<tbluserdetail>();
            DateTime time = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.DOB).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
            DateTime time2 = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.DOR).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
            DateTime time3 = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.DOE).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
            if (tbluserdetail.POC == 2)
            {
                DateTime time4 = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.VoluntaryRetirementdate).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                time5 = new DateTime(time4.Year, time4.Month, 1);
                ViewBag.FromDate = Convert.ToDateTime(time5).AddMonths(1).ToString("dd.MM.yyyy");
                ViewBag.Todate = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "Till Date" : Convert.ToDateTime(time5).AddYears(7).AddMonths(1).AddDays(-1.0).ToString("dd.MM.yyyy");
                ViewBag.FromDatee = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "NA" : Convert.ToDateTime(time5).AddYears(7).AddMonths(1).ToString("dd/MM/yyyy");
            }
            else if (tbluserdetail.RetirementType.ToString() != "1")
            {
                DateTime time6 = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.RetirementTypedate).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                time5 = new DateTime(time6.Year, time6.Month, 1);
                ViewBag.FromDate = Convert.ToDateTime(time5).AddMonths(1).ToString("dd.MM/yyyy");
                ViewBag.Todate = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "Till Date" : Convert.ToDateTime(time5).AddYears(7).AddMonths(1).AddDays(-1.0).ToString("dd.MM.yyyy");
                ViewBag.FromDatee = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "NA" : Convert.ToDateTime(time5).AddYears(7).AddMonths(1).ToString("dd/MM/yyyy");
            }
            else if (tbluserdetail.DOE.HasValue && (Convert.ToDateTime(tbluserdetail.DOE).ToString("dd/MM/yyyy") != "01/01/1900"))
            {
                DateTime time7 = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.DOE).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                time5 = new DateTime(time7.Year, time7.Month, 1);
                ViewBag.FromDate = Convert.ToDateTime(time5).AddMonths(1).ToString("dd.MM.yyyy");
                ViewBag.Todate = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "Till Date" : Convert.ToDateTime(time5).AddYears(7).AddMonths(1).AddDays(-1.0).ToString("dd.MM.yyyy");
                ViewBag.FromDatee = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "NA" : Convert.ToDateTime(time5).AddYears(7).AddMonths(1).ToString("dd/MM/yyyy");
            }
            else
            {
                time5 = new DateTime(time2.Year, time2.Month, 1);
                ViewBag.FromDate = Convert.ToDateTime(time5).AddMonths(1).ToString("dd.MM.yyyy");
                ViewBag.Todate = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "Till Date" : Convert.ToDateTime(time5).AddYears(7).AddMonths(1).AddDays(-1.0).ToString("dd/MM/yyyy");
                ViewBag.FromDatee = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "NA" : Convert.ToDateTime(time5).AddYears(7).AddMonths(1).ToString("dd/MM/yyyy");
            }
            ViewBag.DOR = Convert.ToDateTime(tbluserdetail.DOR).ToString("dd/MM/yyyy");
            ViewBag.DOB = Convert.ToDateTime(tbluserdetail.DOB).ToString("dd/MM/yyyy");
            ViewBag.PPONo = PPO;
            ViewBag.DOIPPO = Convert.ToDateTime(tbluserdetail.DOIPPO).ToString("dd/MM/yyyy");
            ViewBag.ResiduaryPension = !tbluserdetail.Residuary.HasValue ? "NA" : tbluserdetail.Residuary.ToString();
            ViewBag.CommutasionPensionMonthly = (tbluserdetail.CommutationPensionMonthly.ToString() == null) ? "NA" : tbluserdetail.CommutationPensionMonthly.ToString();
            ViewBag.DCRG = tbluserdetail.NetAmountDCRG;
            ViewBag.cummationpansion = !tbluserdetail.CumatationPension.HasValue ? "NA" : tbluserdetail.CumatationPension.ToString();
            ViewBag.BasicPension = tbluserdetail.BasicPension;
            ViewBag.DCRGWords = NumbersToWords(Convert.ToInt32(tbluserdetail.NetAmountDCRG));
            string str = string.Empty;
            string str2 = string.Empty;
            if (tbluserdetail.Relation.ToString() == "2")
            {
                str = "Smt. " + tbluserdetail.Name + " , " + tbluserdetail.Designation;
                if (tbluserdetail.WifeAlive.ToString() == "0")
                {
                    str2 = "Lt. " + tbluserdetail.WifeName + " , Husband";
                }
                else
                {
                    str2 = "Sh. " + tbluserdetail.WifeName + " , Husband";
                }
            }
            else
            {
                str = "Sh. " + tbluserdetail.Name + " , " + tbluserdetail.Designation;
                if (tbluserdetail.WifeAlive.ToString() == "0")
                {
                    str2 = "Lt. " + tbluserdetail.WifeName;
                }
                else
                {
                    str2 = "Smt. " + tbluserdetail.WifeName;
                }
            }
            ViewBag.Name = str;
            if (tbluserdetail.Relation.ToString() == "2")
            {
                ViewBag.FatherName = "W/O " + tbluserdetail.WifeName;
            }
            else
            {
                ViewBag.FatherName = "S/O " + tbluserdetail.FatherName;
            }
            return base.View();
        }

        public ActionResult CalculationSheet() {
        return View();
        }

        [HttpPost]
        public ActionResult CalculationSheet(string PPO)
        {
            tbluserdetail tbluserdetail = (from item in this.PE.tbluserdetails
                where item.PPOID == PPO
                select item).FirstOrDefault<tbluserdetail>();
            if (tbluserdetail != null)
            {
                decimal num = (Convert.ToDecimal(tbluserdetail.LastPay) * Convert.ToInt32(tbluserdetail.CurrentDa)) / 100M;
                decimal num2 = Convert.ToDecimal(tbluserdetail.LastPay) + num;
                string str = tbluserdetail.BasicPension.ToString();
                DateTime time = Convert.ToDateTime(tbluserdetail.DOB);
                DateTime time2 = Convert.ToDateTime(tbluserdetail.DOR);
                int age = 0;
                if (Convert.ToDateTime(tbluserdetail.DOE).ToString("dd/MM/yyyy") != "01/01/1900")
                {
                    ViewBag.DOR = Convert.ToDateTime(tbluserdetail.DOE).ToString("dd/MM/yyyy");
                    age = (Convert.ToDateTime(tbluserdetail.DOE).Year - time.Year) + 1;
                }
                else if (Convert.ToDateTime(tbluserdetail.VoluntaryRetirementdate).ToString("dd/MM/yyyy") != "01/01/1900")
                {
                    ViewBag.DOR = Convert.ToDateTime(tbluserdetail.VoluntaryRetirementdate).ToString("dd/MM/yyyy");
                    age = (Convert.ToDateTime(tbluserdetail.VoluntaryRetirementdate).Year - time.Year) + 1;
                }
                else
                {
                    ViewBag.DOR = Convert.ToDateTime(tbluserdetail.DOR).ToString("dd/MM/yyyy");
                    int num3 = 0;
                    if (time.Month == 1)
                    {
                        num3 = time2.Month - (time.Month - 1);
                        if (num3 == 12)
                        {
                            age = ((time2.Year - time.Year) + 1) + 1;
                        }
                        else
                        {
                            age = (time2.Year - time.Year) + 1;
                        }
                    }
                    else
                    {
                        age = (time2.Year - time.Year) + 1;
                    }
                }
                string str2 = string.Empty;
                string str3 = string.Empty;
                if (tbluserdetail.Halfyearly != null)
                {
                    string[] strArray = tbluserdetail.Halfyearly.ToString().Split(new char[] { '/' });
                    str3 = string.Concat(new object[] { "(", tbluserdetail.LastPay, "*", strArray[0].ToString(), ") / 80" });
                    str2 = string.Concat(new object[] { tbluserdetail.LastPay, " + ((", tbluserdetail.LastPay, "*", tbluserdetail.CurrentDa, ")/100)) *", strArray[1].ToString(), ")/4)" });
                }
                string str4 = string.Concat(new object[] { "(", tbluserdetail.LastPay, "*", 30, ") / 100" });
                string str5 = string.Empty;
                str5 = tbluserdetail.Name + " , " + tbluserdetail.Designation;
                if (tbluserdetail.Relation.ToString() == "2")
                {
                    str5 = str5 + " W/O ";
                    if (tbluserdetail.WifeAlive.ToString() == "0")
                    {
                        str5 = str5 + " Lt. ";
                    }
                    str5 = str5 + tbluserdetail.WifeName.ToString();
                }
                if (tbluserdetail.WifeAlive.ToString() == "0")
                {
                    ViewBag.FamilyPension = "NA";
                }
                else
                {
                    ViewBag.FamilyPension = str4 + "=" + tbluserdetail.FamilyPension;
                }
                ViewBag.Name = str5;
                ViewBag.DOB = Convert.ToDateTime(tbluserdetail.DOB).ToString("dd/MM/yyyy");
                ViewBag.DOJ = Convert.ToDateTime(tbluserdetail.DOJ).ToString("dd/MM/yyyy");
                ViewBag.Qualifyingservice = tbluserdetail.Qualifyservice;
                ViewBag.halfyearly = tbluserdetail.HalfPension.ToString() + "/80";
                ViewBag.halfyearlyDCRG = tbluserdetail.HalfYearlyDCRG.ToString() + "/4";
                ViewBag.LastBasicPay = tbluserdetail.LastPay;
                ViewBag.Pension = str3 + " = " + tbluserdetail.NetPension;
                if (tbluserdetail.ProvisionalPension == 2)
                {
                    ViewBag.DCRG = (str2 + "=" + tbluserdetail.DCRG).Trim(new char[] { '=' });
                    ViewBag.Recovery = tbluserdetail.Recovery;
                    ViewBag.WithHeld = tbluserdetail.WithHeld;
                    ViewBag.Netpayable = tbluserdetail.NetAmountDCRG;
                }
                else
                {
                    ViewBag.DCRG = "NA";
                    ViewBag.Recovery = "NA";
                    ViewBag.WithHeld = "NA";
                    ViewBag.Netpayable = "NA";
                }
                ViewBag.ADA = tbluserdetail.CurrentDa;
                if (tbluserdetail.PayScale != null)
                {
                    string[] strArray2;
                    if (tbluserdetail.PayScale.ToString().Contains<char>('/'))
                    {
                        strArray2 = tbluserdetail.PayScale.ToString().Split(new char[] { '/' });
                        ViewBag.GradPay1 = Convert.ToString(strArray2[0]);
                        ViewBag.GradPay2 = Convert.ToString(strArray2[1]);
                    }
                    else if (tbluserdetail.PayScale.ToString().Contains<char>('-'))
                    {
                        strArray2 = tbluserdetail.PayScale.ToString().Split(new char[] { '+' });
                        ViewBag.GradPay1 = Convert.ToString(strArray2[0]);
                        ViewBag.GradPay2 = Convert.ToString(strArray2[1]);
                    }
                }
                else
                {
                    ViewBag.GradPay1 = "NA";
                    ViewBag.GradPay2 = "NA";
                }
                ViewBag.DailyWages = "N/A";
                ViewBag.WorkCharges = "N/A";
                ViewBag.Regular = "N/A";
                decimal num4 = 0M;
                var queryable = from item in this.PE.tblCommutationValues
                    where item.BirthdayNextAge == age
                    select new { CommutationValue = item.CommutationValue };
                foreach (var type in queryable)
                {
                    num4 = Convert.ToDecimal(type.CommutationValue);
                }
                string str6 = ((Convert.ToDecimal(tbluserdetail.BasicPension) * 40M) / 100M).ToString();
                decimal num5 = Math.Round((decimal) (((num4 * 12M) * (Convert.ToDecimal(tbluserdetail.BasicPension) * 40M)) / 100M), 0, MidpointRounding.AwayFromZero);
                if (Convert.ToInt32(tbluserdetail.IsCumatationPension) == 1)
                {
                    ViewBag.CommutaionBP = tbluserdetail.BasicPension;
                    ViewBag.CommutedPension = tbluserdetail.CommutationPensionMonthly;
                    ViewBag.ResiduaryPension = tbluserdetail.Residuary;
                    ViewBag.NextAge = age;
                    ViewBag.AgeFactor = string.Concat(new object[] { num4, " X ", 12, " X ", str6, " = ", num5 });
                }
                else
                {
                    ViewBag.CommutaionBP = "N/A";
                    ViewBag.CommutedPension = "N/A";
                    ViewBag.ResiduaryPension = "N/A";
                    ViewBag.NextAge = "N/A";
                    ViewBag.AgeFactor = "N/A";
                }
            }
            else
            {
                ViewBag.DOR = "N/A";
                ViewBag.Name = "N/A";
                ViewBag.DOB = "N/A";
                ViewBag.DOJ = "N/A";
                ViewBag.Qualifyingservice = "N/A";
                ViewBag.halfyearly = "N/A";
                ViewBag.halfyearlyDCRG = "N/A";
                ViewBag.LastBasicPay = "N/A";
                ViewBag.Pension = "N/A";
                ViewBag.FamilyPension = "N/A";
                ViewBag.DCRG = "N/A";
                ViewBag.ADA = "N/A";
                ViewBag.GradPay1 = "NA";
                ViewBag.GradPay2 = "NA";
                ViewBag.DailyWages = "N/A";
                ViewBag.WorkCharges = "N/A";
                ViewBag.Regular = "N/A";
                ViewBag.CommutaionBP = "N/A";
                ViewBag.CommutedPension = "N/A";
                ViewBag.ResiduaryPension = "N/A";
                ViewBag.NextAge = "N/A";
                ViewBag.AgeFactor = "N/A";
            }
            return base.View();
        }

        public ActionResult CommutaionPension() {
        return base.View();
        }

        [HttpPost]
        public ActionResult CommutaionPension(string PPO)
        {
            tbluserdetail tbluserdetail = (from item in this.PE.tbluserdetails
                where item.PPOID == PPO
                select item).FirstOrDefault<tbluserdetail>();
            if (tbluserdetail != null)
            {
                if (tbluserdetail.ProvisionalPension == 2)
                {
                    DateTime time = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.DOB).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    DateTime time2 = Convert.ToDateTime(tbluserdetail.DOR);
                    int num = 0;
                    if (Convert.ToDateTime(tbluserdetail.DOE).ToString("dd/MM/yyyy") != "01/01/1900")
                    {
                        ViewBag.DOR = Convert.ToDateTime(tbluserdetail.DOE).ToString("dd/MM/yyyy");
                        num = (Convert.ToDateTime(tbluserdetail.DOE).Year - time.Year) + 1;
                    }
                    else if (Convert.ToDateTime(tbluserdetail.VoluntaryRetirementdate).ToString("dd/MM/yyyy") != "01/01/1900")
                    {
                        ViewBag.DOR = Convert.ToDateTime(tbluserdetail.VoluntaryRetirementdate).ToString("dd/MM/yyyy");
                        num = (Convert.ToDateTime(tbluserdetail.VoluntaryRetirementdate).Year - time.Year) + 1;
                    }
                    else
                    {
                        ViewBag.DOR = Convert.ToDateTime(tbluserdetail.DOR).ToString("dd/MM/yyyy");
                        int num2 = 0;
                        if (time.Month == 1)
                        {
                            num2 = time2.Month - (time.Month - 1);
                            if (num2 == 12)
                            {
                                num = ((time2.Year - time.Year) + 1) + 1;
                            }
                            else
                            {
                                num = (time2.Year - time.Year) + 1;
                            }
                        }
                        else
                        {
                            num = (time2.Year - time.Year) + 1;
                        }
                    }
                    ViewBag.DOB = Convert.ToDateTime(tbluserdetail.DOB).ToString("dd/MM/yyyy");
                    ViewBag.PPONo = PPO;
                    ViewBag.Name = tbluserdetail.Name + " , " + tbluserdetail.Designation;
                    ViewBag.PERCommutaion = "40%";
                    ViewBag.AGE = num;
                    ViewBag.ResiduaryPension = !tbluserdetail.Residuary.HasValue ? "NA" : tbluserdetail.Residuary.ToString();
                    ViewBag.CommutasionPensionMonthly = (tbluserdetail.CommutationPensionMonthly.ToString() == null) ? "NA" : tbluserdetail.CommutationPensionMonthly.ToString();
                    ViewBag.cummationpansion = !tbluserdetail.CumatationPension.HasValue ? "NA" : tbluserdetail.CumatationPension.ToString();
                    ViewBag.cummationpansion2 = !tbluserdetail.CumatationPension.HasValue ? "NA" : (tbluserdetail.CumatationPension.ToString() + " Rs. " + NumbersToWords(Convert.ToInt32(tbluserdetail.CumatationPension)) + " Only/-");
                    ViewBag.BasicPension = tbluserdetail.BasicPension;
                }
                else
                {
                    ViewBag.Provisional = "Provisional Provide 100%";
                }
            }
            return base.View();
        }

        public ActionResult DCRGAnnexure() {
        return base.View();
        }
            

        [HttpPost]
        public ActionResult DCRGAnnexure(string PPO)
        {
            tbluserdetail tbluserdetail = (from item in this.PE.tbluserdetails
                where item.PPOID == PPO
                select item).FirstOrDefault<tbluserdetail>();
            DateTime time = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.DOB).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
            ViewBag.DOR = Convert.ToDateTime(tbluserdetail.DOR).ToString("dd/MM/yyyy");
            ViewBag.DOB = Convert.ToDateTime(tbluserdetail.DOB).ToString("dd/MM/yyyy");
            ViewBag.PPONo = PPO;
            ViewBag.Name = tbluserdetail.Name + " , " + tbluserdetail.Designation;
            ViewBag.PERCommutaion = "40%";
            ViewBag.AGE = Convert.ToString((int) (DateTime.Today.Year - time.Year));
            ViewBag.ResiduaryPension = !tbluserdetail.Residuary.HasValue ? "NA" : tbluserdetail.Residuary.ToString();
            ViewBag.CommutasionPensionMonthly = (tbluserdetail.CommutationPensionMonthly.ToString() == null) ? "NA" : tbluserdetail.CommutationPensionMonthly.ToString();
            ViewBag.DOIPPO = Convert.ToDateTime(tbluserdetail.DOIPPO).ToString("dd/MM/yyyy");
            ViewBag.cummationpansion = !tbluserdetail.CumatationPension.HasValue ? "NA" : tbluserdetail.CumatationPension.ToString();
            ViewBag.cummationpansion2 = !tbluserdetail.CumatationPension.HasValue ? "NA" : (tbluserdetail.CumatationPension.ToString() + " Rs. " + NumbersToWords(Convert.ToInt32(tbluserdetail.CumatationPension)) + " Only/-");
            ViewBag.BasicPension = tbluserdetail.BasicPension;
            return base.View();
        }

        public ActionResult DCRGLetter() {
        return base.View();
        }

        [HttpPost]
        public ActionResult DCRGLetter(string PPO)
        {
            DateTime time5;
            tbluserdetail tbluserdetail = (from item in this.PE.tbluserdetails
                where item.PPOID == PPO
                select item).FirstOrDefault<tbluserdetail>();
            DateTime time = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.DOB).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
            DateTime time2 = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.DOR).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
            DateTime time3 = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.DOE).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
            if (tbluserdetail.POC == 2)
            {
                DateTime time4 = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.VoluntaryRetirementdate).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                time5 = new DateTime(time4.Year, time4.Month, 1);
                ViewBag.FromDate = Convert.ToDateTime(time5).AddMonths(1).ToString("dd.MM.yyyy");
                ViewBag.Todate = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "Till Date" : Convert.ToDateTime(time5).AddYears(7).AddMonths(1).AddDays(-1.0).ToString("dd.MM.yyyy");
                ViewBag.FromDatee = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "NA" : Convert.ToDateTime(time5).AddYears(7).AddMonths(1).ToString("dd/MM/yyyy");
            }
            else if (tbluserdetail.RetirementType.ToString() != "1")
            {
                DateTime time6 = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.RetirementTypedate).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                time5 = new DateTime(time6.Year, time6.Month, 1);
                ViewBag.FromDate = Convert.ToDateTime(time5).AddMonths(1).ToString("dd.MM/yyyy");
                ViewBag.Todate = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "Till Date" : Convert.ToDateTime(time5).AddYears(7).AddMonths(1).AddDays(-1.0).ToString("dd.MM.yyyy");
                ViewBag.FromDatee = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "NA" : Convert.ToDateTime(time5).AddYears(7).AddMonths(1).ToString("dd/MM/yyyy");
            }
            else if (tbluserdetail.DOE.HasValue && (Convert.ToDateTime(tbluserdetail.DOE).ToString("dd/MM/yyyy") != "01/01/1900"))
            {
                DateTime time7 = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.DOE).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                time5 = new DateTime(time7.Year, time7.Month, 1);
                ViewBag.FromDate = Convert.ToDateTime(time5).AddMonths(1).ToString("dd.MM.yyyy");
                ViewBag.Todate = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "Till Date" : Convert.ToDateTime(time5).AddYears(7).AddMonths(1).AddDays(-1.0).ToString("dd.MM.yyyy");
                ViewBag.FromDatee = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "NA" : Convert.ToDateTime(time5).AddYears(7).AddMonths(1).ToString("dd/MM/yyyy");
            }
            else
            {
                time5 = new DateTime(time2.Year, time2.Month, 1);
                ViewBag.FromDate = Convert.ToDateTime(time5).AddMonths(1).ToString("dd.MM.yyyy");
                ViewBag.Todate = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "Till Date" : Convert.ToDateTime(time5).AddYears(7).AddMonths(1).AddDays(-1.0).ToString("dd/MM/yyyy");
                ViewBag.FromDatee = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "NA" : Convert.ToDateTime(time5).AddYears(7).AddMonths(1).ToString("dd/MM/yyyy");
            }
            ViewBag.DOR = Convert.ToDateTime(tbluserdetail.DOR).ToString("dd/MM/yyyy");
            ViewBag.DOB = Convert.ToDateTime(tbluserdetail.DOB).ToString("dd/MM/yyyy");
            ViewBag.PPONo = PPO;
            ViewBag.DOIPPO = Convert.ToDateTime(tbluserdetail.DOIPPO).ToString("dd/MM/yyyy");
            ViewBag.ResiduaryPension = !tbluserdetail.Residuary.HasValue ? "NA" : tbluserdetail.Residuary.ToString();
            ViewBag.CommutasionPensionMonthly = (tbluserdetail.CommutationPensionMonthly.ToString() == null) ? "NA" : tbluserdetail.CommutationPensionMonthly.ToString();
            ViewBag.DCRG = tbluserdetail.DCRG;
            ViewBag.NetAmountDCRG = tbluserdetail.NetAmountDCRG;
            ViewBag.cummationpansion = !tbluserdetail.CumatationPension.HasValue ? "NA" : tbluserdetail.CumatationPension.ToString();
            ViewBag.BasicPension = tbluserdetail.BasicPension;
            ViewBag.DCRGWords = NumbersToWords(Convert.ToInt32(tbluserdetail.NetAmountDCRG));
            string str = string.Empty;
            ViewBag.PIM = tbluserdetail.PIM;
            ViewBag.Height = tbluserdetail.Height;
            ViewBag.Recovery = tbluserdetail.Recovery;
            string str2 = string.Empty;
            if (tbluserdetail.Relation.ToString() == "2")
            {
                str = "Smt. " + tbluserdetail.Name + " , " + tbluserdetail.Designation;
                if (tbluserdetail.WifeAlive.ToString() == "0")
                {
                    str2 = "Lt. " + tbluserdetail.WifeName + " , Husband";
                }
                else
                {
                    str2 = "Sh. " + tbluserdetail.WifeName + " , Husband";
                }
            }
            else
            {
                str = "Sh. " + tbluserdetail.Name + " , " + tbluserdetail.Designation;
                if (tbluserdetail.WifeAlive.ToString() == "0")
                {
                    str2 = "Lt. " + tbluserdetail.WifeName;
                }
                else
                {
                    str2 = "Smt. " + tbluserdetail.WifeName;
                }
            }
            ViewBag.Name = str;
            if (tbluserdetail.Relation.ToString() == "2")
            {
                ViewBag.FatherName = "W/O " + tbluserdetail.WifeName;
            }
            else
            {
                ViewBag.FatherName = "S/O " + tbluserdetail.FatherName;
            }
            return base.View();
        }

        public JsonResult FillPayScale(string PPO)
        {
            List<tblPayscale> allPayScale = new PayScaleRepository().GetAllPayScale(PPO);
            return base.Json(allPayScale);
        }

        public ActionResult ForFamilyPensioner() {
        return base.View();
        }
        [HttpPost]
        public ActionResult ForFamilyPensioner(string PPO)
        {
            tbluserdetail tbluserdetail = (from item in this.PE.tbluserdetails
                where item.PPOID == PPO
                select item).FirstOrDefault<tbluserdetail>();
            if (tbluserdetail != null)
            {
                if (tbluserdetail.POC < 3)
                {
                    ViewBag.Error = "PPO No is not Family Pensioner";
                }
                else
                {
                    decimal? nullable2;
                    string str = tbluserdetail.BasicPension.ToString();
                    DateTime time = Convert.ToDateTime(tbluserdetail.DOB);
                    DateTime time2 = Convert.ToDateTime(tbluserdetail.DOR);
                    DateTime time3 = Convert.ToDateTime(tbluserdetail.VoluntaryRetirementdate);
                    DateTime time4 = Convert.ToDateTime("12/31/2005");
                    DateTime time5 = Convert.ToDateTime("11/30/2007");

                    string ACPLStr = string.Empty;
                    if (!string.IsNullOrEmpty(tbluserdetail.ACPL))                    
                        ACPLStr = "ACPL" + tbluserdetail.ACPL;

                    if (!string.IsNullOrEmpty(tbluserdetail.FPL))
                        ACPLStr = "FPL" + tbluserdetail.FPL;

                    ViewBag.ACPLStr = ACPLStr;
                    int num = 0;
                    int num2 = 0;
                    string str2 = string.Empty;
                    if (time3.ToString("dd/MM/yyyy") != "01/01/1900")
                    {
                        if (time3 > time4)
                        {
                            num = 1;
                        }
                    }
                    else if (time2 > time4)
                    {
                        num = 1;
                    }
                    if (time3.ToString("dd/MM/yyyy") != "01/01/1900")
                    {
                        if (time3 > time5)
                        {
                            num2 = 1;
                        }
                    }
                    else if (time2 > time5)
                    {
                        num2 = 1;
                    }
                    if (Convert.ToDateTime(tbluserdetail.DOE).ToString("dd/MM/yyyy") != "01/01/1900")
                    {
                        ViewBag.DOR = Convert.ToDateTime(tbluserdetail.DOE).ToString("dd/MM/yyyy");
                    }
                    else if (Convert.ToDateTime(tbluserdetail.VoluntaryRetirementdate).ToString("dd/MM/yyyy") != "01/01/1900")
                    {
                        ViewBag.DOR = Convert.ToDateTime(tbluserdetail.VoluntaryRetirementdate).ToString("dd/MM/yyyy");
                    }
                    else
                    {
                        ViewBag.DOR = Convert.ToDateTime(tbluserdetail.DOR).ToString("dd/MM/yyyy");
                    }
                    string str4 = string.Empty;
                    str4 = tbluserdetail.WifeName.ToString().ToUpper();
                    ViewBag.ACPl = tbluserdetail.ACPL;
                    ViewBag.FPL = tbluserdetail.FPL;
                    ViewBag.familyPensionType = tbluserdetail.FamilyPensionType;
                    if (tbluserdetail.EmployeeType != null)
                    {
                        if (tbluserdetail.EmployeeType == "ACP")
                        {
                            if (tbluserdetail.EmployeeValue == "1")
                            {
                                ViewBag.EMployeeTypeValu = "1st ACP";
                                ViewBag.ACP1 = tbluserdetail.Increment2;
                            }
                            if (tbluserdetail.EmployeeValue == "2")
                            {
                                ViewBag.EMployeeTypeValu = "2nd ACP";
                                ViewBag.ACP2 = tbluserdetail.Increment2;
                            }
                            if (tbluserdetail.EmployeeValue == "3")
                            {
                                ViewBag.EMployeeTypeValu = "3rd ACP";
                                ViewBag.ACP3 = tbluserdetail.Increment2;
                            }
                            ViewBag.EmployeeType = "ACP";
                        }
                        else
                        {
                            ViewBag.EMployeeTypeValu = "FPL";
                            ViewBag.EmployeeType = "NA";
                        }
                    }
                    string str5 = string.Empty;
                    if (tbluserdetail.Increment1.HasValue)
                    {
                        str5 = Convert.ToString(tbluserdetail.Increment1);
                    }
                    if (tbluserdetail.Increment2.HasValue)
                    {
                        str5 = string.Concat(new object[] { str5, "( Modifed ", tbluserdetail.Increment2, " ) " });
                    }
                    ViewBag.ACP = str5;
                    ViewBag.Name = str4;
                    ViewBag.DOE = Convert.ToDateTime(tbluserdetail.DOE).ToString("dd/MM/yyyy");
                    ViewBag.DOB = Convert.ToDateTime(tbluserdetail.DOB).ToString("dd/MM/yyyy");
                    ViewBag.DOJ = Convert.ToDateTime(tbluserdetail.DOJ).ToString("dd/MM/yyyy");
                    ViewBag.DOR = Convert.ToDateTime(tbluserdetail.DOR).ToString("dd/MM/yyyy");
                    ViewBag.DObWife = Convert.ToDateTime(tbluserdetail.DOBWife).ToString("dd/MM/yyyy");


                    string FamilyPensionQuealifyservice = string.Empty;
                    if (tbluserdetail.NetQualifyingService != null)
                    {
                        string[] strArray = tbluserdetail.NetQualifyingService.ToString().Split(new char[] { '-' });
                        FamilyPensionQuealifyservice = strArray[0] + "YY-" + strArray[1] + "MM-" + strArray[2] + "DD";
                    }                    
                    ViewBag.Qualifyingservice = FamilyPensionQuealifyservice;

                    ViewBag.AccountNo = tbluserdetail.BankName + " , " + tbluserdetail.AccountNo + " , " + tbluserdetail.IFSCCODE;
                    ViewBag.FatherName = tbluserdetail.Name;
                    ViewBag.MobileNo = tbluserdetail.MobileNo + " , " + tbluserdetail.EmailID;
                    ViewBag.ADDRESS = Convert.ToString((tbluserdetail.PermanentAddress == null) ? string.Empty : tbluserdetail.PermanentAddress).ToUpper();
                    ViewBag.RevisedPension = !tbluserdetail.RevisedPension.HasValue ? 0 : tbluserdetail.RevisedPension;
                    ViewBag.FamilyPensionRevised = !tbluserdetail.FamilyPensionRevised.HasValue ? 0 : tbluserdetail.FamilyPensionRevised;
                    if (tbluserdetail.FamilyPensionType == 1)
                    {
                        ViewBag.AveragePay = !tbluserdetail.LastPay.HasValue ? 0 : tbluserdetail.LastPay;
                    }
                    else
                    {
                        string str6 = string.Empty;
                        if (tbluserdetail.AveragePay1.HasValue && (((nullable2 = tbluserdetail.AveragePay1).GetValueOrDefault() > 0M) && nullable2.HasValue))
                        {
                            str6 = str6 + "1." + tbluserdetail.AveragePay1;
                        }
                        if (tbluserdetail.AveragePay2.HasValue && (((nullable2 = tbluserdetail.AveragePay2).GetValueOrDefault() > 0M) && nullable2.HasValue))
                        {
                            str6 = str6 + " , 2." + tbluserdetail.AveragePay2;
                        }
                        if (tbluserdetail.AveragePay3.HasValue && (((nullable2 = tbluserdetail.AveragePay3).GetValueOrDefault() > 0M) && nullable2.HasValue))
                        {
                            str6 = str6 + " , 3." + tbluserdetail.AveragePay3;
                        }
                        if (tbluserdetail.AveragePay4.HasValue && (((nullable2 = tbluserdetail.AveragePay4).GetValueOrDefault() > 0M) && nullable2.HasValue))
                        {
                            str6 = str6 + " , 4." + tbluserdetail.AveragePay4;
                        }
                        if (str6 != "")
                        {
                            str6 = str6 ?? "";
                        }
                        ViewBag.AveragePay = str6.ToString().Trim(new char[] { ',' });
                    }
                    ViewBag.payscale = (tbluserdetail.PayScale == null) ? "0" : tbluserdetail.PayScale;
                    DateTime time6 = Convert.ToDateTime("03/31/2004");
                    string TwentyFourAmount = string.Empty;
                    string TwentyFiveAmount = string.Empty;
                    if ((time3 < time6) || (time2 < time6))
                    {
                        ViewBag.Basictwo = tbluserdetail.FamilyOne;
                        TwentyFourAmount = tbluserdetail.FamilyOne.Value + "*" + "2.57" + "=" + Math.Ceiling(tbluserdetail.FamilyOne.Value * Convert.ToDecimal(2.57));
                        if (tbluserdetail.FamilyPensionType == 2)
                        {
                            ViewBag.BasicPensionOne = tbluserdetail.BasicOne;
                            TwentyFiveAmount = tbluserdetail.BasicOne.Value + "*" + "2.57" + "=" + Math.Ceiling(tbluserdetail.BasicOne.Value * Convert.ToDecimal(2.57));
                        }
                        else
                        {
                            ViewBag.BasicPensionOne = "NA";
                        }
                    }
                    else
                    {
                        ViewBag.Basictwo = tbluserdetail.FamilyTwo;
                        TwentyFourAmount = tbluserdetail.FamilyTwo.Value + "*" + "2.57" + "=" + Math.Ceiling(tbluserdetail.FamilyTwo.Value * Convert.ToDecimal(2.57));
                        if (tbluserdetail.FamilyPensionType == 2)
                        {
                            ViewBag.BasicPensionOne = tbluserdetail.Basictwo;
                            TwentyFiveAmount = tbluserdetail.Basictwo.Value + "*" + "2.57" + "=" +Math.Ceiling(tbluserdetail.Basictwo.Value * Convert.ToDecimal(2.57));
                        }
                        else
                        {
                            ViewBag.BasicPensionOne = "NA";
                        }
                    }
                    decimal num3 = 0M;
                    if (tbluserdetail.FamilyPensionType == 2)
                    {
                        //ViewBag.ColumnFifteen = tbluserdetail.BasicThree;
                        ViewBag.ColumnFifteen = TwentyFiveAmount;
                        
                        num3 = tbluserdetail.BasicThree.Value;
                    }
                    else
                    {
                        ViewBag.ColumnFifteen = "NA";
                    }
                    //ViewBag.FamilyPenstionThree = tbluserdetail.FamilyThree;
                    ViewBag.FamilyPenstionThree = TwentyFourAmount;
                    
                    if (tbluserdetail.IsPensionallow == 1)
                    {
                        ViewBag.CurrentPensionDis = "PDC Cell";
                    }
                    else
                    {
                        ViewBag.CurrentPensionDis = "Bank";
                    }
                    ViewBag.Designation = (tbluserdetail.Designation == null) ? "" : tbluserdetail.Designation;
                    ViewBag.DateOfIncrement = Convert.ToDateTime(tbluserdetail.LastIncrementDate).ToString("dd/MM/yyyy");
                    ViewBag.FileNO = tbluserdetail.FileNo;
                    ViewBag.PPONO = tbluserdetail.PPOID;
                    string str7 = string.Empty;
                    string str8 = string.Empty;
                    PayScaleRepository repository = new PayScaleRepository();
                    
                    decimal aCPLFPL = 0;
                    decimal Average1 = 0;
                    decimal Average2 = 0;
                    decimal Average3 = 0;
                    decimal Average4 = 0;
                    ViewBag.A = "Testing One";
                    if ((tbluserdetail.ACPL != null) || (tbluserdetail.FPL != null))
                    {
                        decimal num8;
                        decimal num9;
                        decimal num10;
                        if (num2 == 1)
                        {
                            num8 = 0M;
                            num8 = Math.Ceiling((decimal) ((Convert.ToDecimal(tbluserdetail.LastPay1) * Convert.ToDecimal((num == 0) ? 1.86 : 1.0)) + Convert.ToDecimal(tbluserdetail.Increment2)));
                            num9 = 0M;
                            num10 = 0M;
                            string introduced61 = num8.ToString();
                            num9 = Convert.ToDecimal(introduced61.Substring(num8.ToString().Length - 1));
                            if (num9 > 0M)
                            {
                                num10 = 10M - num9;
                            }
                            num8 += num10;
                            if (tbluserdetail.ACPL != null)
                            {
                                str8 = string.Concat(new object[] { Convert.ToDecimal(tbluserdetail.LastPay1) * Convert.ToDecimal((num == 0) ? 1.86 : 1.0), "+", tbluserdetail.Increment2.ToString(), "=", num8, "*2.57=", Math.Ceiling((decimal) (num8 * Convert.ToDecimal((double) 2.57))), " As Per ACPL No. ", tbluserdetail.ACPL, " = ", repository.GetACPLFPL(Math.Ceiling((decimal) (num8 * Convert.ToDecimal((double) 2.57))), tbluserdetail.PPOID) });
                            }
                            else
                            {
                                str8 = string.Concat(new object[] { Convert.ToDecimal(tbluserdetail.LastPay1) * Convert.ToDecimal((num == 0) ? 1.86 : 1.0), "+", tbluserdetail.Increment2.ToString(), "=", num8, "*2.57=", Math.Ceiling((decimal) (num8 * Convert.ToDecimal((double) 2.57))), " As Per FPL No. ", tbluserdetail.FPL, " = ", repository.GetACPLFPL(Math.Ceiling((decimal) (num8 * Convert.ToDecimal((double) 2.57))), tbluserdetail.PPOID) });
                            }
                            Average1 = repository.GetACPLFPL(Math.Ceiling((decimal)(num8 * Convert.ToDecimal((double)2.57))), tbluserdetail.PPOID);
                            if (((Average1 * 30) / 100) < 9000)
                            {
                                ViewBag.COlumn30lastpay = "9000";
                                ViewBag.ThirtyOneVal = "9000";
                            }
                            else
                            {
                                ViewBag.COlumn30lastpay = string.Concat(new object[] { "(", Average1, "*30 )/100=", (Average1 * 30) / 100 });
                                ViewBag.ThirtyOneVal = (Average1 * 30) / 100;
                            }
                            ViewBag.FPLAveragePay2 = str8;
                        }
                        else
                        {
                            decimal num11;
                            decimal num12;
                            decimal num13;
                            decimal AmtMultiply=0;
                            decimal AmtAveragePay2Multiply = 0;
                            decimal AmtAveragePay3Multiply = 0;
                            decimal AmtAveragePay4Multiply = 0;
                            if (tbluserdetail.AveragePay1.HasValue && (((nullable2 = tbluserdetail.AveragePay1).GetValueOrDefault() > 0M) && nullable2.HasValue))
                            {
                                if (num == 0)
                                {
                                    num11 = 0M;
                                    
                                    num12 = 0M;
                                    num13 = 0M;
                                    string introduced62 = num11.ToString();
                                    num12 = Convert.ToDecimal(introduced62.Substring(num11.ToString().Length - 1));
                                    if (num12 > 0M)
                                    {
                                        num13 = 10M - num12;
                                    }
                                    num11 += num13;

                                    AmtMultiply = Math.Ceiling(Convert.ToDecimal(tbluserdetail.AveragePay1) * Convert.ToDecimal((double)1.86));
                                    string AmountMultiplyStr = AmtMultiply.ToString();
                                    decimal LastTwoValue = Convert.ToDecimal(AmountMultiplyStr.Substring(AmountMultiplyStr.ToString().Length - 1));
                                    if (LastTwoValue > 0M)
                                    {
                                        num12 = 10 - LastTwoValue;
                                    }
                                    AmtMultiply += num12;
                                    num11 = Math.Ceiling((decimal)((AmtMultiply + Convert.ToDecimal(tbluserdetail.Increment1))));


                                    str7 = string.Concat(new object[] { tbluserdetail.AveragePay1, "*1.86=", AmtMultiply, "+", Math.Ceiling(tbluserdetail.Increment1.Value).ToString(), "=", num11 });
                                    ViewBag.ACPLAveragePay1 = str7;
                                }
                                else
                                {
                                    ViewBag.ACPLAveragePay1 = "NA";
                                    AmtMultiply = tbluserdetail.AveragePay1.Value;
                                    AmtAveragePay2Multiply = tbluserdetail.AveragePay2.Value;
                                    AmtAveragePay3Multiply = tbluserdetail.AveragePay3.Value;
                                    AmtAveragePay4Multiply = tbluserdetail.AveragePay4.Value;                                    
                                }
                                num8 = 0M;
                                num8 = Math.Ceiling((decimal) ((Convert.ToDecimal(tbluserdetail.AveragePay1) * Convert.ToDecimal((num == 0) ? 1.86 : 1.0)) + Convert.ToDecimal(tbluserdetail.Increment2)));
                                num9 = 0M;
                                num10 = 0M;
                                string introduced63 = num8.ToString();
                                num9 = Convert.ToDecimal(introduced63.Substring(num8.ToString().Length - 1));
                                if (num9 > 0M)
                                {
                                    num10 = 10M - num9;
                                }
                                num8 += num10;
                                if (tbluserdetail.ACPL != null)
                                    str8 = string.Concat(new object[] { Math.Round((decimal)(AmtMultiply)), "+",Math.Ceiling(tbluserdetail.Increment2.Value).ToString(), "=", num8, "*2.57=", Math.Ceiling((decimal)(num8 * Convert.ToDecimal((double)2.57))), " As Per ACPL No. ", tbluserdetail.ACPL, " = ", repository.GetACPLFPL(Math.Ceiling((decimal)(num8 * Convert.ToDecimal((double)2.57))), tbluserdetail.PPOID) });                                
                                else
                                    str8 = string.Concat(new object[] { Math.Round((decimal)(AmtMultiply)), "+",Math.Ceiling(tbluserdetail.Increment2.Value).ToString(), "=", num8, "*2.57=", Math.Ceiling((decimal)(num8 * Convert.ToDecimal((double)2.57))), " As Per FPL No. ", tbluserdetail.FPL, " = ", repository.GetACPLFPL(Math.Ceiling((decimal)(num8 * Convert.ToDecimal((double)2.57))), tbluserdetail.PPOID) });                                

                                Average1 = repository.GetACPLFPL(Math.Ceiling((decimal)(num8 * Convert.ToDecimal((double)2.57))), tbluserdetail.PPOID);
                                ViewBag.FPLAveragePay1 = str8;
                                if (((Average1 * 30) / 100) < 9000)
                                {
                                    ViewBag.COlumn30lastpay = "9000";
                                    ViewBag.ThirtyOneVal = "9000";
                                }
                                else
                                {
                                    ViewBag.COlumn30lastpay = string.Concat(new object[] { "(", Average1, "*30 )/100=", (Average1 * 30) / 100 });
                                    ViewBag.ThirtyOneVal = (Average1 * 30) / 100;
                                }
                            }
                            
                            if (tbluserdetail.AveragePay2.HasValue && (((nullable2 = tbluserdetail.AveragePay2).GetValueOrDefault() > 0M) && nullable2.HasValue))
                            {
                                str2 = str2 + "10";
                                if (num == 0)
                                {
                                    num11 = 0M;
                                   
                                    num12 = 0M;
                                    num13 = 0M;
                                    //string introduced64 = num11.ToString();
                                    //num12 = Convert.ToDecimal(introduced64.Substring(num11.ToString().Length - 1));
                                    //if (num12 > 0M)
                                    //{
                                    //    num13 = 10M - num12;
                                    //}
                                    //num11 += num13;


                                    AmtAveragePay2Multiply = Math.Ceiling(Convert.ToDecimal(tbluserdetail.AveragePay2) * Convert.ToDecimal((double)1.86));
                                    string AmountAveragepay2MultiplyStr = AmtAveragePay2Multiply.ToString();
                                    decimal LastTwoValue = Convert.ToDecimal(AmountAveragepay2MultiplyStr.Substring(AmountAveragepay2MultiplyStr.Length - 1));
                                    if (LastTwoValue > 0)
                                        num12 = 10M - LastTwoValue;

                                    AmtAveragePay2Multiply += num12;

                                    num11 = Math.Ceiling((decimal)((AmtAveragePay2Multiply) + Convert.ToDecimal(tbluserdetail.Increment1)));

                                    str7 = string.Concat(new object[] { tbluserdetail.AveragePay2, "*1.86=", Math.Ceiling(AmtAveragePay2Multiply), "+", Math.Ceiling(tbluserdetail.Increment1.Value), "=", num11 });
                                    ViewBag.ACPLAveragePay2 = str7;
                                }
                                num8 = 0M;
                                num8 = Math.Ceiling((decimal) ((Convert.ToDecimal(tbluserdetail.AveragePay2) * Convert.ToDecimal((num == 0) ? 1.86 : 1.0)) + Convert.ToDecimal(tbluserdetail.Increment2)));
                                num9 = 0M;
                                num10 = 0M;
                                string introduced65 = num8.ToString();
                                num9 = Convert.ToDecimal(introduced65.Substring(num8.ToString().Length - 1));
                                if (num9 > 0M)
                                {
                                    num10 = 10M - num9;
                                }
                                num8 += num10;
                                if (tbluserdetail.ACPL != null)
                                    str8 = string.Concat(new object[] {AmtAveragePay2Multiply, "+", Math.Ceiling(tbluserdetail.Increment2.Value).ToString(), "=", num8, "*2.57=", Math.Ceiling((decimal)(num8 * Convert.ToDecimal((double)2.57))), " As Per ACPL No. ", tbluserdetail.ACPL, " = ", repository.GetACPLFPL(Math.Ceiling((decimal)(num8 * Convert.ToDecimal((double)2.57))), tbluserdetail.PPOID) });                                
                                else
                                    str8 = string.Concat(new object[] { AmtAveragePay2Multiply, "+", Math.Ceiling(tbluserdetail.Increment2.Value).ToString(), "=", num8, "*2.57=", Math.Ceiling((decimal)(num8 * Convert.ToDecimal((double)2.57))), " As Per FPL No. ", tbluserdetail.FPL, " = ", repository.GetACPLFPL(Math.Ceiling((decimal)(num8 * Convert.ToDecimal((double)2.57))), tbluserdetail.PPOID) });
                                
                                Average2 = repository.GetACPLFPL(Math.Ceiling((decimal) (num8 * Convert.ToDecimal((double) 2.57))), tbluserdetail.PPOID);
                                ViewBag.FPLAveragePay2 = str8;
                            }
                            
                            if (tbluserdetail.AveragePay3.HasValue && (((nullable2 = tbluserdetail.AveragePay3).GetValueOrDefault() > 0M) && nullable2.HasValue))
                            {
                                if (num == 0)
                                {
                                    num11 = 0M;
                                    //num11 = Math.Round((decimal) ((Convert.ToDecimal(tbluserdetail.AveragePay3) * Convert.ToDecimal((double) 1.86)) + Convert.ToDecimal(tbluserdetail.Increment1)));
                                    num12 = 0M;
                                    //string introduced66 = num11.ToString();
                                    //num12 = Convert.ToDecimal(introduced66.Substring(num11.ToString().Length - 1));
                                    //if (num12 > 0M)
                                    //{
                                    //    num13 = 10M - num12;
                                    //}
                                    //num11 += num13;

                                    AmtAveragePay3Multiply = Math.Ceiling(Convert.ToDecimal(tbluserdetail.AveragePay3) * Convert.ToDecimal((double)1.86));
                                    string AmountAveragepay3MultiplyStr = AmtAveragePay3Multiply.ToString();
                                    decimal LastThreeValue = Convert.ToDecimal(AmountAveragepay3MultiplyStr.Substring(AmountAveragepay3MultiplyStr.Length - 1));
                                    if (LastThreeValue > 0)
                                        num12 = 10M - LastThreeValue;

                                    AmtAveragePay3Multiply += num12;
                                    num11 = Math.Ceiling((decimal)(AmtAveragePay3Multiply + Convert.ToDecimal(tbluserdetail.Increment1)));                                    
                                    if (tbluserdetail.ACPL != null)
                                        str7 = string.Concat(new object[] { tbluserdetail.AveragePay3, "*1.86=", Math.Ceiling(AmtAveragePay3Multiply), "+", Math.Ceiling(tbluserdetail.Increment1.Value).ToString(), "=", num11 });                                    
                                    else
                                        str7 = string.Concat(new object[] { tbluserdetail.AveragePay3, "*1.86=", Math.Ceiling(AmtAveragePay3Multiply), "+",Math.Ceiling(tbluserdetail.Increment1.Value).ToString(), "=", num11 });
                                    
                                    ViewBag.ACPLAveragePay3 = str7;
                                }
                                num8 = 0M;
                                num8 = Math.Ceiling((decimal) ((Convert.ToDecimal(tbluserdetail.AveragePay3) * Convert.ToDecimal((num == 0) ? 1.86 : 1.0)) + Convert.ToDecimal(tbluserdetail.Increment2)));
                                num9 = 0M;
                                num10 = 0M;
                                string introduced67 = num8.ToString();
                                num9 = Convert.ToDecimal(introduced67.Substring(num8.ToString().Length - 1));
                                if (num9 > 0M)
                                {
                                    num10 = 10M - num9;
                                }
                                num8 += num10;
                                if (tbluserdetail.ACPL != null)                                
                                    str8 = string.Concat(new object[] { AmtAveragePay3Multiply, "+", Math.Ceiling(tbluserdetail.Increment2.Value).ToString(), "=", num8, "*2.57=", Math.Ceiling((decimal)(num8 * Convert.ToDecimal((double)2.57))), " As Per ACPL No. ", tbluserdetail.ACPL, " = ", repository.GetACPLFPL(Math.Ceiling((decimal)(num8 * Convert.ToDecimal((double)2.57))), tbluserdetail.PPOID) });                                
                                else                                
                                    str8 = string.Concat(new object[] { AmtAveragePay3Multiply, "+", Math.Ceiling(tbluserdetail.Increment2.Value).ToString(), "=", num8, "*2.57=", Math.Ceiling((decimal)(num8 * Convert.ToDecimal((double)2.57))), " As Per FPL No. ", tbluserdetail.FPL, " = ", repository.GetACPLFPL(Math.Ceiling((decimal)(num8 * Convert.ToDecimal((double)2.57))), tbluserdetail.PPOID) });
                                
                                Average3 = repository.GetACPLFPL(Math.Ceiling((decimal) (num8 * Convert.ToDecimal((double) 2.57))), tbluserdetail.PPOID);
                                ViewBag.FPLAveragePay3 = str8;
                            }
                            
                            if (tbluserdetail.AveragePay4.HasValue && (((nullable2 = tbluserdetail.AveragePay4).GetValueOrDefault() > 0M) && nullable2.HasValue))
                            {
                                if (num == 0)
                                {
                                    num11 = 0M;
                                    num11 = Math.Round((decimal) ((Convert.ToDecimal(tbluserdetail.AveragePay4) * Convert.ToDecimal((double) 1.86)) + Convert.ToDecimal(tbluserdetail.Increment1)));
                                    num12 = 0M;
                                    num13 = 0M;
                                    //string introduced68 = num11.ToString();
                                    //num12 = Convert.ToDecimal(introduced68.Substring(num11.ToString().Length - 1));
                                    //if (num12 > 0M)
                                    //{
                                    //    num13 = 10M - num12;
                                    //}
                                    //num11 += num13;

                                    AmtAveragePay4Multiply = Math.Ceiling(Convert.ToDecimal(tbluserdetail.AveragePay4) * Convert.ToDecimal((double)1.86));
                                    string AmountAveragepay4MultiplyStr = AmtAveragePay4Multiply.ToString();
                                    decimal LastFourValue = Convert.ToDecimal(AmountAveragepay4MultiplyStr.Substring(AmountAveragepay4MultiplyStr.Length - 1));
                                    if (LastFourValue > 0)
                                        num12 = 10M - LastFourValue;

                                    AmtAveragePay4Multiply += num12;
                                    num11 = Math.Ceiling((decimal)(AmtAveragePay4Multiply + Convert.ToDecimal(tbluserdetail.Increment1)));

                                    str7 = string.Concat(new object[] { tbluserdetail.AveragePay4, "*1.86=", Math.Ceiling(AmtAveragePay4Multiply), "+", Math.Ceiling(tbluserdetail.Increment1.Value).ToString(), "=", num11 });
                                    ViewBag.ACPLAveragePay4 = str7;
                                }
                                num8 = 0M;
                                num8 = Math.Ceiling((decimal) ((Convert.ToDecimal(tbluserdetail.AveragePay4) * Convert.ToDecimal((num == 0) ? 1.86 : 1.0)) + Convert.ToDecimal(tbluserdetail.Increment2)));
                                num9 = 0M;
                                num10 = 0M;
                                string introduced69 = num8.ToString();
                                num9 = Convert.ToDecimal(introduced69.Substring(num8.ToString().Length - 1));
                                if (num9 > 0M)
                                {
                                    num10 = 10M - num9;
                                }
                                num8 += num10;
                                if (tbluserdetail.ACPL != null)
                                {
                                    str8 = string.Concat(new object[] { AmtAveragePay4Multiply, "+", Math.Ceiling(tbluserdetail.Increment2.Value).ToString(), "=", num8, "*2.57=", num8 * Convert.ToDecimal((double)2.57), " As Per ACPL No. ", tbluserdetail.ACPL, " = ", repository.GetACPLFPL(Math.Ceiling((decimal)(num8 * Convert.ToDecimal((double)2.57))), tbluserdetail.PPOID) });
                                }
                                else
                                {
                                    str8 = string.Concat(new object[] { AmtAveragePay4Multiply, "+",Math.Ceiling(tbluserdetail.Increment2.Value).ToString(), "=", num8, "*2.57=", num8 * Convert.ToDecimal((double)2.57), " As Per FPL No. ", tbluserdetail.FPL, " = ", repository.GetACPLFPL(Math.Ceiling((decimal)(num8 * Convert.ToDecimal((double)2.57))), tbluserdetail.PPOID) });
                                }
                                Average4 = repository.GetACPLFPL(Math.Ceiling((decimal)(num8 * Convert.ToDecimal((double)2.57))), tbluserdetail.PPOID);
                                ViewBag.FPLAveragePay4 = str8;
                            }
                        }
                    }
                    if (!string.IsNullOrEmpty(tbluserdetail.PayScale))
                    {
                        List<tblPayscale> averagePayScale = new PayScaleRepository().GetAveragePayScale(tbluserdetail.PayScale, tbluserdetail.PPOID);
                        if (averagePayScale != null)
                        {
                            string[] strArray;
                            decimal num14 = 0M;
                            decimal num15 = 0M;
                            decimal num16 = 0M;
                            decimal num17 = 0M;
                            decimal num18 = 0M;
                            decimal num19 = 0M;
                            decimal num220 = 0M;
                            
                            decimal num210 = 0M;
                            decimal Average3Num = 0M;
                            decimal Average4Num = 0M;
                            foreach (tblPayscale payscale in averagePayScale)
                            {
                                num14 = (Average1 == 0M) ? payscale.NextSessionValue.Value : Average1;
                                num15 = (Average2 == 0M) ? payscale.NextSessionValue2.Value : Average2;
                                Average3Num = (Average3 == 0) ? payscale.LastPay.Value : Average3;
                                Average4Num = (Average4 == 0) ? Convert.ToDecimal(payscale.PayScale) : Average4;                                
                                if (tbluserdetail.AverageMonth1.Contains("-"))
                                {
                                    strArray = tbluserdetail.AverageMonth1.Split(new char[] { '-' });
                                    num16 = num14 * Convert.ToInt32(strArray[0]);
                                    num16 += Math.Ceiling((decimal) ((num14 * Convert.ToInt32(strArray[1])) / Convert.ToInt32(strArray[2])));
                                }
                                else
                                {
                                    num16 = num14 * Convert.ToInt32(tbluserdetail.AverageMonth1);
                                }
                                if (tbluserdetail.AverageMonth2.Contains("-"))
                                {
                                    strArray = tbluserdetail.AverageMonth2.Split(new char[] { '-' });
                                    num17 = num15 * Convert.ToInt32(strArray[0]);
                                    num17 += Math.Ceiling((decimal) ((num15 * Convert.ToInt32(strArray[1])) / Convert.ToInt32(strArray[2])));
                                }
                                else
                                {
                                    num17 = num15 * Convert.ToInt32(tbluserdetail.AverageMonth2);
                                }
                                if (tbluserdetail.AverageMonth3.Contains("-"))
                                {
                                    strArray = tbluserdetail.AverageMonth3.Split(new char[] { '-' });
                                    num220 = Average3Num * Convert.ToInt32(strArray[0]);
                                    num220 += Math.Ceiling((decimal)((Average3Num * Convert.ToInt32(strArray[1])) / Convert.ToInt32(strArray[2])));
                                }
                                else
                                {
                                    num220 = Average3Num * Convert.ToInt32(tbluserdetail.AverageMonth3);
                                }
                                if (tbluserdetail.AverageMonth4.Contains("-"))
                                {
                                    strArray = tbluserdetail.AverageMonth4.Split(new char[] { '-' });
                                    num210 = (Average4Num * Convert.ToInt32(strArray[0])) + (Average4Num * (Convert.ToInt32(strArray[1]) / Convert.ToInt32(strArray[2])));
                                }
                                else
                                {
                                    num210 = Average4Num * Convert.ToInt32(tbluserdetail.AverageMonth4);
                                }
                                num18 = num16 + num17 + num220;
                                num19 = num18 / 10;
                            }
                            string str9 = "04-17-2009";
                            string str10 = "08-25-2014";
                            DateTime time7 = Convert.ToDateTime(str9);
                            DateTime time8 = Convert.ToDateTime(str10);
                            int num20 = 0;
                            if (tbluserdetail.ClassType == 2)
                            {
                                if (time3 < time7)
                                {
                                    num20 = 0x84;
                                }
                                else if ((time3 > time7) && (time3 <= time8))
                                {
                                    num20 = 0x70;
                                }
                                else if (time3 > time8)
                                {
                                    num20 = 80;
                                }
                            }
                            else if (time2 < time7)
                            {
                                num20 = 0x84;
                            }
                            else if ((time2 > time7) && (time2 <= time8))
                            {
                                num20 = 0x70;
                            }
                            else if (time2 > time8)
                            {
                                num20 = 80;
                            }
                            try
                            {
                                decimal num21 = Convert.ToDecimal(tbluserdetail.HalfPension);
                                decimal num22 = Math.Ceiling((decimal) ((num19 * num21) / num20));
                                decimal num23 = (num19 * 30M) / 100M;
                                if (num23 > 9000M)
                                {
                                    ViewBag.Column21 = num23;
                                }
                                else
                                {
                                    ViewBag.Column21 = "9000";
                                }
                                if (tbluserdetail.FamilyPensionType == 2)
                                {
                                    ViewBag.column191 = "Calculation on average Emoluments ***";
                                    if (tbluserdetail.AveragePay1.HasValue && (((nullable2 = tbluserdetail.AveragePay1).GetValueOrDefault() > 0M) && nullable2.HasValue))
                                    {
                                        if (tbluserdetail.AverageMonth1.Contains<char>('-'))
                                        {
                                            strArray = tbluserdetail.AverageMonth1.Split(new char[] { '-' });
                                            ViewBag.column192 = string.Concat(new object[] { tbluserdetail.AveragePay1, " = ", num14, " * ", strArray[0].ToString(), "+", num14, "*", strArray[1].ToString(), "/", strArray[2].ToString(), " = ", num16 });
                                        }
                                        else
                                        {
                                            ViewBag.column192 = string.Concat(new object[] { tbluserdetail.AveragePay1, " = ", num14, " * ", tbluserdetail.AverageMonth1, " = ", num16 });
                                        }
                                    }
                                    if (tbluserdetail.AveragePay2.HasValue && (((nullable2 = tbluserdetail.AveragePay2).GetValueOrDefault() > 0M) && nullable2.HasValue))
                                    {
                                        if (tbluserdetail.AverageMonth2.Contains<char>('-'))
                                        {
                                            strArray = tbluserdetail.AverageMonth2.Split(new char[] { '-' });
                                            ViewBag.column193 = string.Concat(new object[] { tbluserdetail.AveragePay2, " = ", num15, " * ", strArray[0].ToString(), "+", num15, "*", strArray[1].ToString(), "/", strArray[2].ToString(), " = ", num17 });
                                        }
                                        else
                                        {
                                            ViewBag.column193 = string.Concat(new object[] { tbluserdetail.AveragePay2, "=", num15, "*", tbluserdetail.AverageMonth2, "=", num17 });
                                        }
                                    
                                    }
                                    if (tbluserdetail.AveragePay3.HasValue && (((nullable2 = tbluserdetail.AveragePay3).GetValueOrDefault() > 0M) && nullable2.HasValue))
                                    {
                                        if (tbluserdetail.AverageMonth3.Contains<char>('-'))
                                        {
                                            strArray = tbluserdetail.AverageMonth3.Split(new char[] { '-' });
                                            ViewBag.column197 = string.Concat(new object[] { tbluserdetail.AveragePay3, " = ", Average3Num, " * ", strArray[0].ToString(), "+", Average3Num, "*", strArray[1].ToString(), "/", strArray[2].ToString(), " = ", num220 });
                                        }
                                        else
                                        {
                                            ViewBag.column197 = string.Concat(new object[] { tbluserdetail.AveragePay3, "=", Average3Num, "*", tbluserdetail.AverageMonth3, "=", num220 });
                                        }
                                    }
                                    if (tbluserdetail.AveragePay4.HasValue && (((nullable2 = tbluserdetail.AveragePay4).GetValueOrDefault() > 0M) && nullable2.HasValue))
                                    {
                                        if (tbluserdetail.AverageMonth4.Contains<char>('-'))
                                        {
                                            strArray = tbluserdetail.AverageMonth4.Split(new char[] { '-' });
                                            ViewBag.column198 = string.Concat(new object[] { tbluserdetail.AveragePay4, " = ", Average4Num, " * ", strArray[0].ToString(), "+", Average4Num, "*", strArray[1].ToString(), "/", strArray[2].ToString(), " = ", num210 });
                                        }
                                        else
                                        {
                                            ViewBag.column198 = string.Concat(new object[] { tbluserdetail.AveragePay4, "=", Average4Num, "*", tbluserdetail.AverageMonth4, "=", num210 });
                                        }
                                    }
                                    ViewBag.column194 = "Total Emoluments = " + num18;
                                    ViewBag.column195 = string.Concat(new object[] { "Average Emouluments of last 10 Months = ", num18, "/", 10, "=", num19 });
                                    ViewBag.column196 = string.Concat(new object[] { " Revised Pension =", num19, "*", num21, "/", num20, " = ", num22 });
                                    ViewBag.Column19 = num22;
                                    if (num3 > 0M)
                                    {
                                        if (num22 > num3)
                                        {
                                            ViewBag.columntwentytwo = num22;
                                        }
                                        else
                                        {
                                            ViewBag.columntwentytwo = tbluserdetail.BasicThree;
                                        }
                                    }
                                }
                                else
                                {
                                    ViewBag.Column19 = "NA";
                                }
                            }
                            catch (Exception exception)
                            {
                                ViewBag.Column19 = exception.Message.ToString();
                            }
                        }
                    }
                }
            }
            else
            {
                ViewBag.DOR = "N/A";
                ViewBag.Name = "N/A";
                ViewBag.DOB = "N/A";
                ViewBag.DOJ = "N/A";
                ViewBag.Qualifyingservice = "N/A";
                ViewBag.halfyearly = "N/A";
                ViewBag.halfyearlyDCRG = "N/A";
                ViewBag.LastBasicPay = "N/A";
                ViewBag.Pension = "N/A";
            }
            return base.View();
        }

        public ActionResult Form16()
        {
            string PPO = Session["Username"].ToString();
            List<DocumentModel> list = new List<DocumentModel>();
            IQueryable<tblPensionerDocument> queryable = from e in this.PE.tblPensionerDocuments
                where (e.PPOID == PPO) && (e.DocumentType == "5")
                select e;
            foreach (tblPensionerDocument document in queryable)
            {
                DocumentModel item = new DocumentModel {
                    Imagename = "../../Document/" + document.ImageUrl,
                    FinancialYear = document.FinanicialYear,
                    DocumentName = "<p>" + document.DocumentName + "</p>"
                };
                list.Add(item);
            }
            ViewData["Form16"] =list;
            return base.View();
        }

        public ActionResult ForPensioner() 
        {
            return View();
        }

        [HttpPost]
        public ActionResult ForPensioner(string PPO)
        {
            tbluserdetail tbluserdetail = (from item in this.PE.tbluserdetails
                where item.PPOID == PPO
                select item).FirstOrDefault<tbluserdetail>();
            if (tbluserdetail != null)
            {
                if (tbluserdetail.POC == 3)
                {
                    ViewBag.Error = "PPO No is Family Pensioner";
                }
                else
                {
                    decimal? nullable2;
                    string str = tbluserdetail.BasicPension.ToString();
                    DateTime time = Convert.ToDateTime(tbluserdetail.DOB);
                    DateTime time2 = Convert.ToDateTime(tbluserdetail.DOR);
                    DateTime time3 = Convert.ToDateTime(tbluserdetail.VoluntaryRetirementdate);
                    DateTime time4 = Convert.ToDateTime("12/31/2005");
                    DateTime time5 = Convert.ToDateTime("11/30/2007");

                    string ACPLStr = string.Empty;
                    if (!string.IsNullOrEmpty(tbluserdetail.ACPL))
                        ACPLStr = "ACPL" + tbluserdetail.ACPL;

                    if (!string.IsNullOrEmpty(tbluserdetail.FPL))
                        ACPLStr = "FPL" + tbluserdetail.FPL;

                    ViewBag.ACPLStr = ACPLStr;


                    int num = 0;
                    int num2 = 0;
                    string str2 = string.Empty;
                    if (time3.ToString("dd/MM/yyyy") != "01/01/1900")
                    {
                        if (time3 > time4)
                        {
                            num = 1;
                        }
                    }
                    else if (time2 > time4)
                    {
                        num = 1;
                    }
                    if (time3.ToString("dd/MM/yyyy") != "01/01/1900")
                    {
                        if (time3 > time5)
                        {
                            num2 = 1;
                        }
                    }
                    else if (time2 > time5)
                    {
                        num2 = 1;
                    }
                    str2 = str2 + "1";
                    if (Convert.ToDateTime(tbluserdetail.DOE).ToString("dd/MM/yyyy") != "01/01/1900")
                    {
                        ViewBag.DOR = Convert.ToDateTime(tbluserdetail.DOE).ToString("dd/MM/yyyy");
                    }
                    else if (Convert.ToDateTime(tbluserdetail.VoluntaryRetirementdate).ToString("dd/MM/yyyy") != "01/01/1900")
                    {
                        ViewBag.DOR = Convert.ToDateTime(tbluserdetail.VoluntaryRetirementdate).ToString("dd/MM/yyyy");
                    }
                    else
                    {
                        ViewBag.DOR = Convert.ToDateTime(tbluserdetail.DOR).ToString("dd/MM/yyyy");
                    }
                    if (tbluserdetail.POC == 1)
                    {
                        ViewBag.Poc = "SUP";
                    }
                    if (tbluserdetail.POC == 2)
                    {
                        ViewBag.Poc = "VR";
                    }
                    if (tbluserdetail.POC == 3)
                    {
                        ViewBag.Poc = "FP";
                    }
                    str2 = str2 + "2";
                    string str6 = string.Concat(new object[] { "(", tbluserdetail.LastPay, "*", 30, ") / 100" });
                    string str7 = string.Empty;
                    str7 = tbluserdetail.Name.ToString().ToUpper();
                    if (tbluserdetail.Relation.ToString() == "2")
                    {
                        str7 = str7 + " W/O ";
                        if (tbluserdetail.WifeAlive.ToString() == "0")
                        {
                            str7 = str7 + " Lt. ";
                        }
                        str7 = str7 + tbluserdetail.WifeName.ToString();
                    }
                    PayScaleRepository repository = new PayScaleRepository();
                    ViewBag.Name = str7;
                    ViewBag.DOB = Convert.ToDateTime(tbluserdetail.DOB).ToString("dd/MM/yyyy");
                    ViewBag.DOJ = Convert.ToDateTime(tbluserdetail.DOJ).ToString("dd/MM/yyyy");
                    str2 = str2 + "3";
                    string str8 = string.Empty;
                    if (tbluserdetail.NetQualifyingService != null)
                    {
                        string[] strArray = tbluserdetail.NetQualifyingService.ToString().Split(new char[] { '-' });
                        str8 = strArray[0] + "YY-" + strArray[1] + "MM-" + strArray[2] + "DD";
                    }
                    ViewBag.Qualifyingservice = str8;
                    ViewBag.AccountNo = tbluserdetail.BankName + " , " + tbluserdetail.AccountNo + " , " + tbluserdetail.IFSCCODE;
                    ViewBag.FatherName = tbluserdetail.FatherName;
                    ViewBag.MobileNo = tbluserdetail.MobileNo + " , " + tbluserdetail.EmailID;
                    ViewBag.ADDRESS = tbluserdetail.PermanentAddress;
                    ViewBag.RevisedPension = tbluserdetail.RevisedPension;
                    ViewBag.LastPay = tbluserdetail.LastPay1;
                    ViewBag.payscale = tbluserdetail.PayScale;
                    DateTime time6 = Convert.ToDateTime("03/31/2004");
                    string TwentyFourAmount = string.Empty;
                    string TwentyThreeAmount = string.Empty;
                    if (tbluserdetail.POC == 1 && time2 <= time6)
                    {                                                             
                        //ViewBag.Basictwo = tbluserdetail.BasicOne;
                        TwentyThreeAmount = tbluserdetail.BasicPension.Value + "*" + "2.26" + "=" + Math.Ceiling(tbluserdetail.BasicPension.Value * Convert.ToDecimal(2.26));
                        ViewBag.Basictwo = TwentyThreeAmount;
                        TwentyFourAmount = tbluserdetail.BasicOne.Value + "*" + "2.57" + "=" + Math.Ceiling(tbluserdetail.BasicOne.Value * Convert.ToDecimal(2.57));
                    }
                    else if (tbluserdetail.POC == 2 && time3 <= time6)
                    {
                        TwentyThreeAmount = tbluserdetail.BasicPension.Value + "*" + "2.26" + "=" + Math.Ceiling(tbluserdetail.BasicPension.Value * Convert.ToDecimal(2.26));
                        ViewBag.Basictwo = TwentyThreeAmount;
                        TwentyFourAmount = tbluserdetail.BasicOne.Value + "*" + "2.57" + "=" + Math.Ceiling(tbluserdetail.BasicOne.Value * Convert.ToDecimal(2.57));
                    }
                    else if (tbluserdetail.POC == 1 && time2 <= time4)
                    {
                        //ViewBag.Basictwo = tbluserdetail.BasicOne;
                        TwentyThreeAmount = tbluserdetail.BasicPension.Value + "*" + "1.5067" + "=" + Math.Ceiling(tbluserdetail.BasicPension.Value * Convert.ToDecimal(1.5067));
                        ViewBag.Basictwo = TwentyThreeAmount;
                        TwentyFourAmount = tbluserdetail.Basictwo.Value + "*" + "2.57" + "=" + Math.Ceiling(tbluserdetail.Basictwo.Value * Convert.ToDecimal(2.57));
                    }
                    else if (tbluserdetail.POC == 2 && time3 <= time4)
                    {
                        //else if ((time3 <= time4) || (time2 <= time4))
                        //{
                        //ViewBag.Basictwo = tbluserdetail.BasicOne;
                        TwentyThreeAmount = tbluserdetail.BasicPension.Value + "*" + "1.5067" + "=" + Math.Ceiling(tbluserdetail.BasicPension.Value * Convert.ToDecimal(1.5067));
                        ViewBag.Basictwo = TwentyThreeAmount;
                        TwentyFourAmount = tbluserdetail.Basictwo.Value + "*" + "2.57" + "=" + Math.Ceiling(tbluserdetail.Basictwo.Value * Convert.ToDecimal(2.57));
                    }
                    else
                    {
                        ViewBag.Basictwo = tbluserdetail.BasicPension;
                        TwentyFourAmount = tbluserdetail.BasicPension.Value + "*" + "2.57" + "=" + Math.Ceiling(tbluserdetail.BasicPension.Value * Convert.ToDecimal(2.57));
                        //TwentyFourAmount = tbluserdetail.Basictwo.Value * Convert.ToDecimal(2.57);
                    }
                    //ViewBag.BasicThree = tbluserdetail.BasicThree;
                    ViewBag.BasicThree = TwentyFourAmount;
                    ViewBag.AverageLastPay = tbluserdetail.AverageLastPay;
                    if (tbluserdetail.IsPensionallow == 1)
                    {
                        ViewBag.CurrentPensionDis = "PDC Cell";
                    }
                    else
                    {
                        ViewBag.CurrentPensionDis = "Bank";
                    }
                    ViewBag.Designation = tbluserdetail.Designation;
                    ViewBag.DateOfIncrement = Convert.ToDateTime(tbluserdetail.LastIncrementDate).ToString("dd/MM/yyyy");
                    ViewBag.FileNO = tbluserdetail.FileNo;
                    ViewBag.PPONO = tbluserdetail.PPOID;
                    DateTime time7 = Convert.ToDateTime("01/01/2016");
                    DateTime? dOE = tbluserdetail.DOE;
                    DateTime time10 = time7;
                    if (dOE.HasValue ? (dOE.GetValueOrDefault() > time10) : false)
                    {
                        ViewBag.DOE = Convert.ToDateTime(tbluserdetail.DOE).ToString("dd/MM/yyyy");
                    }
                    else
                    {
                        ViewBag.DOE = "NA";
                    }
                    string str9 = string.Empty;
                    string str10 = string.Empty;
                    str2 = str2 + "4";
                    decimal aCPLFPL = 0M;
                    decimal Average1 = 0;
                    decimal Average2 = 0;
                    decimal Average3 = 0;
                    decimal Average4 = 0;
                    str2 = str2 + "5";
                    ViewBag.A = "Testing One";
                    if ((tbluserdetail.ACPL != null) || (tbluserdetail.FPL != null))
                    {
                        decimal num7;
                        decimal num8;
                        decimal num9;
                        if (num2 == 1)
                        {
                            str2 = str2 + "7";
                            num7 = 0M;
                            num7 = Math.Ceiling((decimal) ((Convert.ToDecimal(tbluserdetail.LastPay1) * Convert.ToDecimal((num == 0) ? 1.86 : 1.0)) + Convert.ToDecimal(tbluserdetail.Increment2)));
                            num8 = 0M;
                            num9 = 0M;
                            string introduced73 = num7.ToString();
                            num8 = Convert.ToDecimal(introduced73.Substring(num7.ToString().Length - 1));
                            if (num8 > 0M)
                            {
                                num9 = 10M - num8;
                            }
                            num7 += num9;
                            if (tbluserdetail.ACPL != null)
                            {
                                str10 = string.Concat(new object[] { Convert.ToDecimal(tbluserdetail.LastPay1) * Convert.ToDecimal((num == 0) ? 1.86 : 1.0), "+", tbluserdetail.Increment2.ToString(), "=", num7, "*2.57=", Math.Ceiling((decimal) (num7 * Convert.ToDecimal((double) 2.57))), " As Per ACPL No. ", tbluserdetail.ACPL, " = ", repository.GetACPLFPL(Math.Ceiling((decimal) (num7 * Convert.ToDecimal((double) 2.57))), tbluserdetail.PPOID) });
                            }
                            else
                            {
                                str10 = string.Concat(new object[] { Convert.ToDecimal(tbluserdetail.LastPay1) * Convert.ToDecimal((num == 0) ? 1.86 : 1.0), "+", tbluserdetail.Increment2.ToString(), "=", num7, "*2.57=", Math.Ceiling((decimal) (num7 * Convert.ToDecimal((double) 2.57))), " As Per FPL No. ", tbluserdetail.FPL, " = ", repository.GetACPLFPL(Math.Ceiling((decimal) (num7 * Convert.ToDecimal((double) 2.57))), tbluserdetail.PPOID) });
                            }
                            Average1 = repository.GetACPLFPL(Math.Ceiling((decimal) (num7 * Convert.ToDecimal((double) 2.57))), tbluserdetail.PPOID);
                            str2 = str2 + "8";
                            if (((Average1 * 30) / 100) < 9000)
                            {
                                str2 = str2 + "9";
                                ViewBag.COlumn30lastpay = "9000";
                            }
                            else
                            {
                                str2 = str2 + "10";
                                ViewBag.COlumn30lastpay = string.Concat(new object[] { "(", Average1, "*30 )/100=", (Average1 * 30M) / 100M });
                            }
                            ViewBag.FPLAveragePay2 = str10;
                        }
                        else
                        {
                            decimal num10;
                            decimal num11;
                            decimal num12;
                            decimal AmtMultiply = 0;
                            decimal AmtAveragePay2Multiply = 0;
                            decimal AmtAveragePay3Multiply = 0;
                            decimal AmtAveragePay4Multiply = 0;
                            if (tbluserdetail.AveragePay1.HasValue && (((nullable2 = tbluserdetail.AveragePay1).GetValueOrDefault() > 0M) && nullable2.HasValue))
                            {                                
                                if (num == 0)
                                {                                    
                                    num10 = 0M;
                                    
                                    num11 = 0M;
                                    num12 = 0M;
                                    string introduced74 = num10.ToString();
                                    num11 = Convert.ToDecimal(introduced74.Substring(num10.ToString().Length - 1));
                                    AmtMultiply=Math.Ceiling(Convert.ToDecimal(tbluserdetail.AveragePay1) * Convert.ToDecimal((double) 1.86));
                                    string AmountMultiplyStr=AmtMultiply.ToString();
                                    decimal LastTwoValue = Convert.ToDecimal(AmountMultiplyStr.Substring(AmountMultiplyStr.ToString().Length - 1));
                                    if (LastTwoValue > 0M)
                                    {
                                        num12 = 10 - LastTwoValue;
                                    }
                                    AmtMultiply += num12;
                                    num10 = Math.Ceiling((decimal)(AmtMultiply + Convert.ToDecimal(tbluserdetail.Increment1)));
                                    str9 = string.Concat(new object[] { tbluserdetail.AveragePay1, "*1.86=", AmtMultiply, "+", Math.Ceiling(tbluserdetail.Increment1.Value).ToString(), "=", num10 });
                                 
                                    ViewBag.ACPLAveragePay1 = str9;
                                }
                                else
                                {
                                    ViewBag.ACPLAveragePay1 = "NA";
                                    AmtMultiply = tbluserdetail.AveragePay1.Value;
                                    AmtAveragePay2Multiply = tbluserdetail.AveragePay2.Value;
                                    AmtAveragePay3Multiply = tbluserdetail.AveragePay3.Value;
                                    AmtAveragePay4Multiply = tbluserdetail.AveragePay4.Value;                                    

                                }
                                str2 = str2 + "8";
                                num7 = 0M;
                                
                                num8 = 0M;
                                num9 = 0M;
                                string introduced75 = num7.ToString();
                                num8 = Convert.ToDecimal(introduced75.Substring(num7.ToString().Length - 1));
                                decimal AmtMultiplyAveragePage2 = Math.Ceiling(Convert.ToDecimal(tbluserdetail.AveragePay1) * Convert.ToDecimal((num == 0) ? 1.86 : 1.0));
                                string AmountMultiplyAverage2Str = AmtMultiplyAveragePage2.ToString();
                                decimal LastAverage2TwoValue = Convert.ToDecimal(AmountMultiplyAverage2Str.Substring(AmountMultiplyAverage2Str.ToString().Length - 1));
                                if (LastAverage2TwoValue > 0)
                                    num9 = 10 - LastAverage2TwoValue;

                                AmtMultiplyAveragePage2 += num9;

                                num7 = Math.Ceiling((decimal)(AmtMultiplyAveragePage2 + Convert.ToDecimal(tbluserdetail.Increment2)));
                                if (tbluserdetail.ACPL != null)
                                {
                                    str10 = string.Concat(new object[] { AmtMultiply, "+", Math.Ceiling(tbluserdetail.Increment2.Value).ToString(), "=", num7, "*2.57=", Math.Ceiling((decimal)(num7 * Convert.ToDecimal((double)2.57))), " As Per ACPL No. ", tbluserdetail.ACPL, " = ", repository.GetACPLFPL(Math.Ceiling((decimal)(num7 * Convert.ToDecimal((double)2.57))), tbluserdetail.PPOID) });
                                }
                                else
                                {
                                    str10 = string.Concat(new object[] { AmtMultiply, "+", Math.Ceiling(tbluserdetail.Increment2.Value).ToString(), "=", num7, "*2.57=", Math.Ceiling((decimal)(num7 * Convert.ToDecimal((double)2.57))), " As Per FPL No. ", tbluserdetail.FPL, " = ",  repository.GetACPLFPL(Math.Ceiling((decimal)(num7 * Convert.ToDecimal((double)2.57))), tbluserdetail.PPOID) });
                                }
                                Average1 = repository.GetACPLFPL(Math.Ceiling((decimal)(num7 * Convert.ToDecimal((double)2.57))), tbluserdetail.PPOID);
                                ViewBag.FPLAveragePay1 = str10;                                
                                if (((Average1 * 30M) / 100M) < 9000M)
                                {                                    
                                    ViewBag.COlumn30lastpay = "9000";
                                }
                                else
                                {                                    
                                    ViewBag.COlumn30lastpay = string.Concat(new object[] { "(", Average1, "*30 )/100=", (Average1 * 30) / 100 });
                                }
                            }
                            ViewBag.C = str2;
                            
                            if (tbluserdetail.AveragePay2.HasValue && (((nullable2 = tbluserdetail.AveragePay2).GetValueOrDefault() > 0M) && nullable2.HasValue))
                            {                                
                                if (num == 0)
                                {
                                    num10 = 0M;
                                    
                                    num11 = 0M;
                                    num12 = 0M;
                                    //string introduced76 = num10.ToString();
                                    //num11 = Convert.ToDecimal(introduced76.Substring(num10.ToString().Length - 1));
                                    //if (num11 > 0M)                                   
                                    //    num12 = 10M - num11;
                                    
                                    //num10 += num12;

                                    AmtAveragePay2Multiply = Math.Ceiling(Convert.ToDecimal(tbluserdetail.AveragePay2) * Convert.ToDecimal((double)1.86));
                                    string AmountAveragepay2MultiplyStr = AmtAveragePay2Multiply.ToString();
                                    decimal LastTwoValue = Convert.ToDecimal(AmountAveragepay2MultiplyStr.Substring(AmountAveragepay2MultiplyStr.Length - 1));
                                    if (LastTwoValue>0)
                                        num12 = 10M - LastTwoValue;

                                    AmtAveragePay2Multiply += num12;
                                    num10 = Math.Ceiling((decimal)(AmtAveragePay2Multiply + Convert.ToDecimal(tbluserdetail.Increment1)));
                                    str9 = string.Concat(new object[] { tbluserdetail.AveragePay2, "*1.86=", Math.Ceiling(AmtAveragePay2Multiply), "+", tbluserdetail.Increment1.ToString(), "=", num10 });

                                    ViewBag.ACPLAveragePay2 = str9;                                    
                                }
                                decimal averageAmount2 = Math.Ceiling((Convert.ToDecimal(tbluserdetail.AveragePay2) * Convert.ToDecimal((num == 0) ? 1.86 : 1.0)));
                                num7 = 0M;
                                
                                num8 = 0;
                                num9 = 0;

                                string stramt = string.Empty;                                
                                string introduced77 = averageAmount2.ToString();                                
                                decimal LastAverage22TwoValue = Convert.ToDecimal(averageAmount2.ToString().Substring(averageAmount2.ToString().Length - 1));                                
                                if (LastAverage22TwoValue > 0)
                                    num9 = 10 - LastAverage22TwoValue;

                                averageAmount2 += num9;


                                num7 = Math.Ceiling((decimal)(averageAmount2 + Convert.ToDecimal(tbluserdetail.Increment2)));                                
                                ViewBag.Number = stramt;
                                if (tbluserdetail.ACPL != null)
                                    str10 = string.Concat(new object[] { AmtAveragePay2Multiply, "+", Math.Ceiling(tbluserdetail.Increment2.Value).ToString(), "=", num7, "*2.57=", Math.Ceiling((decimal)(num7 * Convert.ToDecimal((double)2.57))), " As Per ACPL No. ", tbluserdetail.ACPL, " = ", repository.GetACPLFPL(Math.Ceiling((decimal)(num7 * Convert.ToDecimal((double)2.57))), tbluserdetail.PPOID) });                                
                                else
                                    str10 = string.Concat(new object[] { AmtAveragePay2Multiply, "+", Math.Ceiling(tbluserdetail.Increment2.Value).ToString(), "=", num7, "*2.57=", Math.Ceiling((decimal)(num7 * Convert.ToDecimal((double)2.57))), " As Per FPL No. ", tbluserdetail.FPL, " = ", repository.GetACPLFPL(Math.Ceiling((decimal)(num7 * Convert.ToDecimal((double)2.57))), tbluserdetail.PPOID) });                                

                                Average2 = repository.GetACPLFPL(Math.Ceiling((decimal) (num7 * Convert.ToDecimal((double) 2.57))), tbluserdetail.PPOID);
                                ViewBag.FPLAveragePay2 = str10;
                            }
                            
                            if (tbluserdetail.AveragePay3.HasValue && (((nullable2 = tbluserdetail.AveragePay3).GetValueOrDefault() > 0M) && nullable2.HasValue))
                            {                                
                                if (num == 0)
                                {
                                    num10 = 0M;
                                    //num10 = Math.Round((decimal) ((Convert.ToDecimal(tbluserdetail.AveragePay3) * Convert.ToDecimal((double) 1.86)) + Convert.ToDecimal(tbluserdetail.Increment1)));
                                    num11 = 0M;
                                    num12 = 0M;
                                    //string introduced78 = num10.ToString();
                                    //num11 = Convert.ToDecimal(introduced78.Substring(num10.ToString().Length - 1));
                                    //if (num11 > 0)                                    
                                    //    num12 = 10 - num11;
                                    
                                    //num10 += num12;

                                    AmtAveragePay3Multiply = Math.Ceiling(Convert.ToDecimal(tbluserdetail.AveragePay3) * Convert.ToDecimal((double)1.86));
                                    string AmountAveragepay3MultiplyStr = AmtAveragePay3Multiply.ToString();
                                    decimal LastThreeValue = Convert.ToDecimal(AmountAveragepay3MultiplyStr.Substring(AmountAveragepay3MultiplyStr.Length - 1));
                                    if (LastThreeValue > 0)
                                        num12 = 10M - LastThreeValue;

                                    AmtAveragePay3Multiply += num12;
                                    num10 = Math.Ceiling((decimal)(AmtAveragePay3Multiply + Convert.ToDecimal(tbluserdetail.Increment1)));                                    

                                    if (tbluserdetail.ACPL != null)
                                    {
                                        str9 = string.Concat(new object[] { tbluserdetail.AveragePay3, "*1.86=", AmtAveragePay3Multiply, "+", tbluserdetail.Increment1.ToString(), "=", num10 });
                                    }
                                    else
                                    {
                                        str9 = string.Concat(new object[] { tbluserdetail.AveragePay3, "*1.86=", AmtAveragePay3Multiply, "+", tbluserdetail.Increment1.ToString(), "=", num10 });
                                    }
                                    ViewBag.ACPLAveragePay3 = str9;
                                }
                                decimal averageAmount3 = Math.Ceiling((Convert.ToDecimal(tbluserdetail.AveragePay3) * Convert.ToDecimal((num == 0) ? 1.86 : 1.0)));
                                num7 = 0M;
                                
                                num8 = 0M;
                                num9 = 0M;
                                string introduced79 = averageAmount3.ToString();
                                num8 = Convert.ToDecimal(introduced79.Substring(introduced79.ToString().Length - 1));
                                if (num8 > 0M)
                                {
                                    num9 = 10M - num8;
                                }
                                averageAmount3 += num9;

                                num7 = Math.Ceiling((decimal)(averageAmount3 + Convert.ToDecimal(tbluserdetail.Increment2)));

                                if (tbluserdetail.ACPL != null)
                                {
                                    str10 = string.Concat(new object[] { AmtAveragePay3Multiply, "+", Math.Ceiling(tbluserdetail.Increment2.Value).ToString(), "=", num7, "*2.57=", Math.Ceiling((decimal)(num7 * Convert.ToDecimal((double)2.57))), " As Per ACPL No. ", tbluserdetail.ACPL, " = ", repository.GetACPLFPL(Math.Ceiling((decimal)(num7 * Convert.ToDecimal((double)2.57))), tbluserdetail.PPOID) });
                                }
                                else
                                {
                                    str10 = string.Concat(new object[] { AmtAveragePay3Multiply, "+", Math.Ceiling(tbluserdetail.Increment2.Value).ToString(), "=", num7, "*2.57=", Math.Ceiling((decimal)(num7 * Convert.ToDecimal((double)2.57))), " As Per FPL No. ", tbluserdetail.FPL, " = ", repository.GetACPLFPL(Math.Ceiling((decimal)(num7 * Convert.ToDecimal((double)2.57))), tbluserdetail.PPOID) });
                                }
                                Average3 = repository.GetACPLFPL(Math.Ceiling((decimal) (num7 * Convert.ToDecimal((double) 2.57))), tbluserdetail.PPOID);
                                ViewBag.FPLAveragePay3 = str10;
                            }                            
                            if (tbluserdetail.AveragePay4.HasValue && (((nullable2 = tbluserdetail.AveragePay4).GetValueOrDefault() > 0M) && nullable2.HasValue))
                            {
                                str2 = str2 + "14";
                                if (num == 0)
                                {
                                    num10 = 0M;
                                    num10 = Math.Round((decimal) ((Convert.ToDecimal(tbluserdetail.AveragePay4) * Convert.ToDecimal((double) 1.86)) + Convert.ToDecimal(tbluserdetail.Increment1)));
                                    num11 = 0M;
                                    num12 = 0M;
                                    string introduced80 = num10.ToString();
                                    num11 = Convert.ToDecimal(introduced80.Substring(num10.ToString().Length - 1));
                                    if (num11 > 0M)
                                    {
                                        num12 = 10M - num11;
                                    }
                                    num10 += num12;

                                    AmtAveragePay4Multiply = Math.Ceiling(Convert.ToDecimal(tbluserdetail.AveragePay4) * Convert.ToDecimal((double)1.86));
                                    string AmountAveragepay4MultiplyStr = AmtAveragePay4Multiply.ToString();
                                    decimal LastFourValue = Convert.ToDecimal(AmountAveragepay4MultiplyStr.Substring(AmountAveragepay4MultiplyStr.Length - 1));
                                    if (LastFourValue > 0)
                                        num12 = 10M - LastFourValue;

                                    AmtAveragePay4Multiply += num12;
                                    num10 = Math.Ceiling((decimal)(AmtAveragePay4Multiply + Convert.ToDecimal(tbluserdetail.Increment1)));

                                    str9 = string.Concat(new object[] { tbluserdetail.AveragePay4, "*1.86=", AmtAveragePay4Multiply, "+", Math.Ceiling(tbluserdetail.Increment1.Value).ToString(), "=", num10 });
                                    ViewBag.ACPLAveragePay4 = str9;
                                }
                                num7 = 0M;
                                num7 = Math.Ceiling((decimal)((Convert.ToDecimal(tbluserdetail.AveragePay4) * Convert.ToDecimal((num == 0) ? 1.86 : 1.0)) + Convert.ToDecimal(tbluserdetail.Increment2)));
                                num8 = 0M;
                                num9 = 0M;
                                string introduced81 = num7.ToString();
                                num8 = Convert.ToDecimal(introduced81.Substring(num7.ToString().Length - 1));
                                if (num8 > 0M)
                                {
                                    num9 = 10M - num8;
                                }
                                num7 += num9;
                                if (tbluserdetail.ACPL != null)
                                {
                                    str10 = string.Concat(new object[] { AmtAveragePay4Multiply, "+", Math.Ceiling(tbluserdetail.ModACP3.Value).ToString(), "=", num7, "*2.57=", num7 * Convert.ToDecimal((double)2.57), " As Per ACPL No. ", tbluserdetail.ACPL, " = ", repository.GetACPLFPL(Math.Ceiling((decimal)(num7 * Convert.ToDecimal((double)2.57))), tbluserdetail.PPOID) });
                                }
                                else
                                {
                                    str10 = string.Concat(new object[] { AmtAveragePay4Multiply, "+", Math.Ceiling(tbluserdetail.ModACP3.Value).ToString(), "=", num7, "*2.57=", num7 * Convert.ToDecimal((double)2.57), " As Per FPL No. ", tbluserdetail.FPL, " = ", repository.GetACPLFPL(Math.Ceiling((decimal)(num7 * Convert.ToDecimal((double)2.57))), tbluserdetail.PPOID) });
                                }
                                Average4 = repository.GetACPLFPL(Math.Ceiling((decimal)(num7 * Convert.ToDecimal((double)2.57))), tbluserdetail.PPOID);
                                ViewBag.FPLAveragePay4 = str10;                                
                            }
                        }
                    }
                    //nullable2 = tbluserdetail.AveragePay1;
                    //nullable2 = (nullable2.HasValue ? new decimal?(nullable2.GetValueOrDefault() * 30M) : 0) / 100M;
                    //if ((nullable2.GetValueOrDefault() < 9000M) && nullable2.HasValue)
                    //{
                    //    ViewBag.COlumn30lastpay = "9000";
                    //}
                    //else
                    //{
                    //    ViewBag.COlumn30lastpay = string.Concat(new object[] { "(", Average1, "*30 )/100=", (Average1 * 30M) / 100M });
                    //}                    
                    ViewBag.ACPl = tbluserdetail.ACPL;
                    ViewBag.FPL = tbluserdetail.FPL;
                    if (num2 == 0)
                    {
                        string str11 = string.Empty;
                        if (tbluserdetail.AveragePay1.HasValue && (((nullable2 = tbluserdetail.AveragePay1).GetValueOrDefault() > 0M) && nullable2.HasValue))
                        {
                            str11 = str11 + "1." + tbluserdetail.AveragePay1;
                        }
                        if (tbluserdetail.AveragePay2.HasValue && (((nullable2 = tbluserdetail.AveragePay2).GetValueOrDefault() > 0M) && nullable2.HasValue))
                        {
                            str11 = str11 + " , 2." + tbluserdetail.AveragePay2;
                        }
                        if (tbluserdetail.AveragePay3.HasValue && (((nullable2 = tbluserdetail.AveragePay3).GetValueOrDefault() > 0M) && nullable2.HasValue))
                        {
                            str11 = str11 + " , 3." + tbluserdetail.AveragePay3;
                        }
                        if (tbluserdetail.AveragePay4.HasValue && (((nullable2 = tbluserdetail.AveragePay4).GetValueOrDefault() > 0M) && nullable2.HasValue))
                        {
                            str11 = str11 + " , 4." + tbluserdetail.AveragePay4;
                        }
                        if (str11 != "")
                        {
                            str11 = str11 ?? "";
                        }
                        ViewBag.AveragePay = str11.ToString().Trim(new char[] { ',' });
                    }
                    else
                    {
                        ViewBag.AveragePay = tbluserdetail.LastPay.ToString();
                    }
                    decimal num13 = 0M;
                    if (tbluserdetail.AveragePay1.HasValue)
                    {
                        num13 = (Convert.ToDecimal(tbluserdetail.AveragePay1.ToString()) * 30M) / 100M;
                        ViewBag.averagePatthirtyPercent = string.Concat(new object[] { "(", tbluserdetail.AveragePay1.ToString(), "*", 30, ")/", 100, "=", num13 });
                    }
                    string str12 = string.Empty;
                    if (tbluserdetail.Increment1.HasValue)
                    {
                        str12 = Convert.ToString(tbluserdetail.Increment1);
                    }
                    if (tbluserdetail.Increment2.HasValue)
                    {
                        str12 = string.Concat(new object[] { str12, "( Modifed ", tbluserdetail.Increment2, " ) " });
                    }
                    ViewBag.ACP = str12;
                    ViewBag.ACPValue = Convert.ToString(tbluserdetail.Increment1);
                    if (tbluserdetail.EmployeeType != null)
                    {
                        if (tbluserdetail.EmployeeType == "ACP")
                        {
                            if (tbluserdetail.EmployeeValue == "1")
                            {
                                ViewBag.EMployeeTypeValu = "1st ACP";
                                ViewBag.ACP1 = tbluserdetail.Increment2;
                            }
                            if (tbluserdetail.EmployeeValue == "2")
                            {
                                ViewBag.EMployeeTypeValu = "2nd ACP";
                                ViewBag.ACP2 = tbluserdetail.Increment2;
                            }
                            if (tbluserdetail.EmployeeValue == "3")
                            {
                                ViewBag.EMployeeTypeValu = "3rd ACP";
                                ViewBag.ACP3 = tbluserdetail.Increment2;
                            }
                            ViewBag.EmployeeType = "ACP";
                        }
                        else
                        {
                            ViewBag.EMployeeTypeValu = "FPL";
                            ViewBag.EmployeeType = "NA";
                        }
                    }
                    ViewBag.payscale = (tbluserdetail.PayScale == null) ? "0" : tbluserdetail.PayScale;
                    if (!string.IsNullOrEmpty(tbluserdetail.PayScale))
                    {
                        List<tblPayscale> averagePayScale = new PayScaleRepository().GetAveragePayScale(tbluserdetail.PayScale, tbluserdetail.PPOID);
                        if (averagePayScale != null)
                        {
                            string[] strArray2;
                            decimal num14 = 0M;
                            decimal num15 = 0M;
                            decimal num16 = 0M;
                            decimal num17 = 0M;
                            decimal num18 = 0M;
                            decimal num19 = 0M;
                            decimal num20 = 0M;
                            decimal num21 = 0M;
                            decimal num22 = 0M;
                            decimal num23 = 0M;
                            if (num2 == 0)
                            {
                                foreach (tblPayscale payscale in averagePayScale)
                                {
                                    num14 = (Average1 == 0M) ? payscale.NextSessionValue.Value : Average1;
                                    num15 = (Average2 == 0M) ? payscale.NextSessionValue2.Value : Average2;
                                    num16 = (Average3 == 0M) ? payscale.LastPay.Value : Average3;
                                    num17 = (Average4 == 0M) ? Convert.ToDecimal(payscale.PayScale) : Average4;
                                    if (tbluserdetail.AverageMonth1.Contains("-"))
                                    {
                                        strArray2 = tbluserdetail.AverageMonth1.Split(new char[] { '-' });
                                        num18 = num14 * Convert.ToInt32(strArray2[0]);
                                        num18 += Math.Ceiling((decimal) ((num14 * Convert.ToInt32(strArray2[1])) / Convert.ToInt32(strArray2[2])));
                                    }
                                    else
                                    {
                                        num18 = num14 * Convert.ToInt32(tbluserdetail.AverageMonth1);
                                    }
                                    if (tbluserdetail.AverageMonth2.Contains("-"))
                                    {
                                        strArray2 = tbluserdetail.AverageMonth2.Split(new char[] { '-' });
                                        num19 = num15 * Convert.ToInt32(strArray2[0]);
                                        num19 += Math.Ceiling((decimal) ((num15 * Convert.ToInt32(strArray2[1])) / Convert.ToInt32(strArray2[2])));
                                    }
                                    else
                                    {
                                        num19 = num15 * Convert.ToInt32(tbluserdetail.AverageMonth2);
                                    }
                                    if (tbluserdetail.AverageMonth3.Contains("-"))
                                    {
                                        strArray2 = tbluserdetail.AverageMonth3.Split(new char[] { '-' });
                                        num20 = num16 * Convert.ToInt32(strArray2[0]);
                                        num20 += Math.Ceiling((decimal) ((num16 * Convert.ToInt32(strArray2[1])) / Convert.ToInt32(strArray2[2])));
                                    }
                                    else
                                    {
                                        num20 = num16 * Convert.ToInt32(tbluserdetail.AverageMonth3);
                                    }
                                    if (tbluserdetail.AverageMonth4.Contains("-"))
                                    {
                                        strArray2 = tbluserdetail.AverageMonth4.Split(new char[] { '-' });
                                        num21 = num17 * Convert.ToInt32(strArray2[0]);
                                        num21 += Math.Ceiling((decimal)((num17 * Convert.ToInt32(strArray2[1])) / Convert.ToInt32(strArray2[2])));                                        
                                    }
                                    else
                                    {
                                        num21 = num17 * Convert.ToInt32(tbluserdetail.AverageMonth4);
                                    }
                                    num22 = ((num18 + num19) + num20) + num21;
                                    num23 = num22 / 10M;
                                }
                            }
                            else
                            {
                                num23 = Average1;
                            }
                            string str13 = "04-17-2009";
                            string str14 = "08-25-2014";
                            DateTime time8 = Convert.ToDateTime(str13);
                            DateTime time9 = Convert.ToDateTime(str14);
                            int num24 = 0;
                            if (tbluserdetail.ClassType == 2)
                            {
                                if (time3 < time8)
                                {
                                    num24 = 0x84;
                                }
                                else if ((time3 > time8) && (time3 <= time9))
                                {
                                    num24 = 0x70;
                                }
                                else if (time3 > time9)
                                {
                                    num24 = 80;
                                }
                            }
                            else if (time2 < time8)
                            {
                                num24 = 0x84;
                            }
                            else if ((time2 > time8) && (time2 <= time9))
                            {
                                num24 = 0x70;
                            }
                            else if (time2 > time9)
                            {
                                num24 = 80;
                            }
                            try
                            {
                                decimal num25 = Convert.ToDecimal(tbluserdetail.HalfPension);
                                decimal num26 = Math.Ceiling((decimal) ((num23 * num25) / num24));
                                decimal num27 = (num23 * 30M) / 100M;
                                if (num27 > 9000M)
                                {
                                    ViewBag.Column21 = num27;
                                }
                                else
                                {
                                    ViewBag.Column21 = "9000";
                                }
                                if (num2 == 0)
                                {
                                    ViewBag.column191 = "Calculation on average Emoluments ***";
                                    if (tbluserdetail.AveragePay1.HasValue && (((nullable2 = tbluserdetail.AveragePay1).GetValueOrDefault() > 0M) && nullable2.HasValue))
                                    {
                                        if (tbluserdetail.AverageMonth1.Contains<char>('-'))
                                        {
                                            strArray2 = tbluserdetail.AverageMonth1.Split(new char[] { '-' });
                                            ViewBag.column192 = string.Concat(new object[] { tbluserdetail.AveragePay1, " = ", num14, " * ", strArray2[0].ToString(), "+", num14, "*", strArray2[1].ToString(), "/", strArray2[2].ToString(), " = ", num18 });
                                        }
                                        else
                                        {
                                            ViewBag.column192 = string.Concat(new object[] { tbluserdetail.AveragePay1, " = ", num14, " * ", tbluserdetail.AverageMonth1, " = ", num18 });
                                        }
                                    }
                                    if (tbluserdetail.AveragePay2.HasValue && (((nullable2 = tbluserdetail.AveragePay2).GetValueOrDefault() > 0M) && nullable2.HasValue))
                                    {
                                        if (tbluserdetail.AverageMonth2.Contains<char>('-'))
                                        {
                                            strArray2 = tbluserdetail.AverageMonth2.Split(new char[] { '-' });
                                            ViewBag.column193 = string.Concat(new object[] { tbluserdetail.AveragePay2, " = ", num15, " * ", strArray2[0].ToString(), "+", num15, "*", strArray2[1].ToString(), "/", strArray2[2].ToString(), " = ", num19 });
                                        }
                                        else
                                        {
                                            ViewBag.column193 = string.Concat(new object[] { tbluserdetail.AveragePay2, "=", num15, "*", tbluserdetail.AverageMonth2, "=", num19 });
                                        }
                                    }
                                    if (tbluserdetail.AveragePay3.HasValue && (((nullable2 = tbluserdetail.AveragePay3).GetValueOrDefault() > 0M) && nullable2.HasValue))
                                    {
                                        if (tbluserdetail.AverageMonth3.Contains<char>('-'))
                                        {
                                            strArray2 = tbluserdetail.AverageMonth3.Split(new char[] { '-' });
                                            ViewBag.column197 = string.Concat(new object[] { tbluserdetail.AveragePay3, " = ", num16, " * ", strArray2[0].ToString(), "+", num16, "*", strArray2[1].ToString(), "/", strArray2[2].ToString(), " = ", num20 });
                                        }
                                        else
                                        {
                                            ViewBag.column197 = string.Concat(new object[] { tbluserdetail.AveragePay3, "=", num16, "*", tbluserdetail.AverageMonth3, "=", num20 });
                                        }
                                    }
                                    if (tbluserdetail.AveragePay4.HasValue && (((nullable2 = tbluserdetail.AveragePay4).GetValueOrDefault() > 0M) && nullable2.HasValue))
                                    {
                                        if (tbluserdetail.AverageMonth4.Contains<char>('-'))
                                        {
                                            strArray2 = tbluserdetail.AverageMonth4.Split(new char[] { '-' });
                                            ViewBag.column198 = string.Concat(new object[] { tbluserdetail.AveragePay4, " = ", num17, " * ", strArray2[0].ToString(), "+", num17, "*", strArray2[1].ToString(), "/", strArray2[2].ToString(), " = ", num21 });
                                        }
                                        else
                                        {
                                            ViewBag.column198 = string.Concat(new object[] { tbluserdetail.AveragePay4, "=", num17, "*", tbluserdetail.AverageMonth4, "=", num21 });
                                        }
                                    }
                                    ViewBag.column194 = "Total Emoluments = " + num22;
                                    ViewBag.column195 = string.Concat(new object[] { "Average Emouluments of last 10 Months = ", num22, "/", 10, "=", num23 });
                                    ViewBag.column196 = string.Concat(new object[] { " Revised Pension =", num23, "*", num25, "/", num24, " = ", num26 });
                                }
                                else
                                {
                                    ViewBag.column196 = string.Concat(new object[] { " Revised Pension =", num23, "*", num25, "/", num24, " = ", num26 });
                                }
                                ViewBag.Column19 = num26;
                                ViewBag.GradePay1 = tbluserdetail.gradepay1;
                                ViewBag.GradePay2 = tbluserdetail.gradepay2;
                                ViewBag.GradePay3 = tbluserdetail.gradepay3;
                                ViewBag.GradePay4 = tbluserdetail.gradepay4;
                            }
                            catch (Exception exception)
                            {
                                ViewBag.Column19 = exception.Message.ToString();
                            }
                        }
                    }
                }
            }
            else
            {
                ViewBag.DOR = "N/A";
                ViewBag.Name = "N/A";
                ViewBag.DOB = "N/A";
                ViewBag.DOJ = "N/A";
                ViewBag.Qualifyingservice = "N/A";
                ViewBag.halfyearly = "N/A";
                ViewBag.halfyearlyDCRG = "N/A";
                ViewBag.LastBasicPay = "N/A";
                ViewBag.Pension = "N/A";
                ViewBag.FamilyPension = "N/A";
                ViewBag.DCRG = "N/A";
                ViewBag.ADA = "N/A";
                ViewBag.GradPay1 = "NA";
                ViewBag.GradPay2 = "NA";
                ViewBag.DailyWages = "N/A";
                ViewBag.WorkCharges = "N/A";
                ViewBag.Regular = "N/A";
                ViewBag.CommutaionBP = "N/A";
                ViewBag.CommutedPension = "N/A";
                ViewBag.ResiduaryPension = "N/A";
                ViewBag.NextAge = "N/A";
                ViewBag.AgeFactor = "N/A";
            }
            return base.View();
        }

        public JsonResult GetFamilyPayScale(string payscale, string ppo)
        {
            List<tblPayscale> familyPayScale = new PayScaleRepository().GetFamilyPayScale(payscale, ppo);
            return base.Json(familyPayScale);
        }

        public JsonResult GetPayScale(string payscale, string ppo)
        {
            List<tblPayscale> payScale = new PayScaleRepository().GetPayScale(payscale, ppo);
            return base.Json(payScale);
        }

        protected int GetQualifyingServiceOnExpiredate(string DOR, string DOJ, int Slab)
        {
            int num = 0;
            if (string.IsNullOrEmpty(DOJ) || string.IsNullOrEmpty(DOR))
            {
                return num;
            }
            DateTime time = CommanFunction.ConvertStringToDate(DOJ);
            DateTime time2 = CommanFunction.ConvertStringToDate(DOR);
            string str = "04-17-2009";
            string str2 = "08-25-2014";
            DateTime time3 = Convert.ToDateTime(str);
            DateTime time4 = Convert.ToDateTime(str2);
            string[] strArray = DOJ.Split(new char[] { '/' });
            string[] strArray2 = DOR.Split(new char[] { '/' });
            int num2 = 0;
            int num3 = 0;
            int num4 = 0;
            int num5 = 0;
            if ((Convert.ToInt32(strArray2[0]) >= Convert.ToInt32(strArray[0])) && (Convert.ToInt32(strArray2[1]) >= Convert.ToInt32(strArray[1])))
            {
                num2 = Convert.ToInt32(strArray2[2]) - Convert.ToInt32(strArray[2]);
                num3 = Convert.ToInt32(strArray2[1]) - Convert.ToInt32(strArray[1]);
                num4 = Convert.ToInt32(strArray2[0]) - Convert.ToInt32(strArray[0]);
            }
            else if ((Convert.ToInt32(strArray2[0]) > Convert.ToInt32(strArray[0])) && (Convert.ToInt32(strArray2[1]) < Convert.ToInt32(strArray[1])))
            {
                num4 = Convert.ToInt32(strArray2[0]) - Convert.ToInt32(strArray[0]);
                num2 = (Convert.ToInt32(strArray2[2]) - 1) - Convert.ToInt32(strArray[2]);
                num3 = (Convert.ToInt32(strArray2[1]) + 12) - Convert.ToInt32(strArray[1]);
            }
            else if ((Convert.ToInt32(strArray2[0]) < Convert.ToInt32(strArray[0])) && (Convert.ToInt32(strArray2[1]) > Convert.ToInt32(strArray[1])))
            {
                num2 = Convert.ToInt32(strArray2[2]) - Convert.ToInt32(strArray[2]);
                num3 = (Convert.ToInt32(strArray2[1]) - 1) - Convert.ToInt32(strArray[1]);
                num4 = (Convert.ToInt32(strArray2[0]) + 30) - Convert.ToInt32(strArray[0]);
            }
            else if ((Convert.ToInt32(strArray2[0]) <= Convert.ToInt32(strArray[0])) && (Convert.ToInt32(strArray2[1]) < Convert.ToInt32(strArray[1])))
            {
                if (Convert.ToInt32(strArray2[0]) == Convert.ToInt32(strArray[0]))
                {
                    num4 = Convert.ToInt32(strArray2[0]) - Convert.ToInt32(strArray[0]);
                }
                else
                {
                    num3 = Convert.ToInt32(strArray2[1]) - 1;
                    num4 = (Convert.ToInt32(strArray2[0]) + 30) - Convert.ToInt32(strArray[0]);
                }
                num2 = (Convert.ToInt32(strArray2[2]) - 1) - Convert.ToInt32(strArray[2]);
                num3 = (num3 + 12) - Convert.ToInt32(strArray[1]);
            }
            if (Slab == 1)
            {
                if (num2 >= 0x21)
                {
                    num = 0x42;
                    num5 = num2 * 2;
                    return num;
                }
                if ((num3 >= 3) && (num3 <= 8))
                {
                    return ((num2 * 2) + 1);
                }
                if ((num3 >= 9) && (num3 <= 12))
                {
                    if (num2 < 0x20)
                    {
                        return ((num2 * 2) + 2);
                    }
                    return ((num2 * 2) + 1);
                }
                return (num2 * 2);
            }
            if (Slab == 2)
            {
                if (num2 >= 0x1c)
                {
                    num = 0x38;
                    if ((num3 >= 3) && (num3 <= 8))
                    {
                        num5 = (num2 * 2) + 1;
                        return num;
                    }
                    if ((num3 >= 9) && (num3 <= 12))
                    {
                        num5 = (num2 * 2) + 2;
                        return num;
                    }
                    num5 = num2 * 2;
                    return num;
                }
                if ((num3 >= 3) && (num3 <= 8))
                {
                    return ((num2 * 2) + 1);
                }
                if ((num3 >= 9) && (num3 <= 12))
                {
                    if (((num2 * 2) + 2) <= 0x38)
                    {
                        num5 = (num2 * 2) + 2;
                        num = num5;
                    }
                    return num;
                }
                return (num2 * 2);
            }
            if (Slab != 3)
            {
                return num;
            }
            if (num2 >= 20)
            {
                num = 40;
                if ((num3 >= 3) && (num3 <= 8))
                {
                    num5 = (num2 * 2) + 1;
                    return num;
                }
                if ((num3 >= 9) && (num3 <= 12))
                {
                    num5 = (num2 * 2) + 2;
                    return num;
                }
                num5 = num2 * 2;
                return num;
            }
            if ((num3 >= 3) && (num3 <= 8))
            {
                return ((num2 * 2) + 1);
            }
            if ((num3 >= 9) && (num3 <= 12))
            {
                if (num2 < 0x13)
                {
                    return ((num2 * 2) + 2);
                }
                return ((num2 * 2) + 2);
            }
            return (num2 * 2);
        }

        public ActionResult NotingLetter(){
        return View();
        }
        [HttpPost]
        public ActionResult NotingLetter(string PPO)
        {
            DateTime time5;
            tbluserdetail tbluserdetail = (from item in this.PE.tbluserdetails
                where item.PPOID == PPO
                select item).FirstOrDefault<tbluserdetail>();
            DateTime time = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.DOB).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
            DateTime time2 = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.DOR).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
            DateTime time3 = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.DOE).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
            if (Convert.ToDateTime(tbluserdetail.DOE).ToString("dd/MM/yyyy") != "01/01/1900")
            {
                ViewBag.DOR = Convert.ToDateTime(tbluserdetail.DOE).ToString("dd/MM/yyyy");
            }
            else if (Convert.ToDateTime(tbluserdetail.VoluntaryRetirementdate).ToString("dd/MM/yyyy") != "01/01/1900")
            {
                ViewBag.DOR = Convert.ToDateTime(tbluserdetail.VoluntaryRetirementdate).ToString("dd/MM/yyyy");
            }
            else
            {
                ViewBag.DOR = Convert.ToDateTime(tbluserdetail.DOR).ToString("dd/MM/yyyy");
            }
            if (tbluserdetail.POC == 1)
            {
                ViewBag.ClassOfPension = "SUP";
            }
            else if (tbluserdetail.POC == 2)
            {
                ViewBag.ClassOfPension = "VR";
            }
            else
            {
                ViewBag.ClassOfPension = "FP";
            }
            ViewBag.Memono = (tbluserdetail.MemoNo == null) ? "NA" : tbluserdetail.MemoNo;
            ViewBag.PensionerName = (tbluserdetail.Name == null) ? "NA" : tbluserdetail.Name;
            ViewBag.FatherOrHusbandName = (tbluserdetail.Relation == "1") ? tbluserdetail.FatherName : tbluserdetail.WifeName;
            ViewBag.Designation = (tbluserdetail.Designation == null) ? "NA" : tbluserdetail.Designation;
            ViewBag.DOB = Convert.ToDateTime(tbluserdetail.DOB).ToString("dd/MM/yyyy");
            ViewBag.DOJ = Convert.ToDateTime(tbluserdetail.DOJ).ToString("dd/MM/yyyy");
            ViewBag.Height = (tbluserdetail.Height == null) ? "NA" : tbluserdetail.Height;
            ViewBag.LastBasicPay = !tbluserdetail.LastPay.HasValue ? 0 : tbluserdetail.LastPay;
            ViewBag.WifeName = (tbluserdetail.WifeName == null) ? "NA" : tbluserdetail.WifeName;
            ViewBag.Relation = (tbluserdetail.Relation == null) ? "NA" : ((tbluserdetail.Relation == "1") ? "Wife" : "Husband");
            ViewBag.Address = (tbluserdetail.PermanentAddress == null) ? "NA" : tbluserdetail.PermanentAddress;
            ViewBag.PersonalIdentificationmark = (tbluserdetail.MemoNo == null) ? "NA" : tbluserdetail.MemoNo;
            ViewBag.BasicPension = tbluserdetail.NetPension;
            ViewBag.FamilyPension = tbluserdetail.NetFamilyPension;
            ViewBag.DCRG = tbluserdetail.NetAmountDCRG;
            ViewBag.Commutedvalue = (tbluserdetail.CommutationPensionMonthly.ToString() == null) ? "NA" : tbluserdetail.CommutationPensionMonthly.ToString();
            ViewBag.ResiduaryValue = !tbluserdetail.Residuary.HasValue ? "NA" : tbluserdetail.Residuary.ToString();
            ViewBag.CommutationPension = !tbluserdetail.CumatationPension.HasValue ? "NA" : tbluserdetail.CumatationPension.ToString();
            if (tbluserdetail.POC == 2)
            {
                DateTime time4 = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.VoluntaryRetirementdate).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                time5 = new DateTime(time4.Year, time4.Month, 1);
                ViewBag.FromDate = Convert.ToDateTime(time5).AddMonths(1).ToString("dd.MM.yyyy");
                ViewBag.Todate = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "Till Date" : Convert.ToDateTime(time5).AddYears(7).AddMonths(1).AddDays(-1.0).ToString("dd.MM.yyyy");
                ViewBag.FromDatee = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "NA" : Convert.ToDateTime(time5).AddYears(7).AddMonths(1).ToString("dd/MM/yyyy");
            }
            else if (tbluserdetail.RetirementType.ToString() != "1")
            {
                DateTime time6 = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.RetirementTypedate).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                time5 = new DateTime(time6.Year, time6.Month, 1);
                ViewBag.FromDate = Convert.ToDateTime(time5).AddMonths(1).ToString("dd.MM/yyyy");
                ViewBag.Todate = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "Till Date" : Convert.ToDateTime(time5).AddYears(7).AddMonths(1).AddDays(-1.0).ToString("dd.MM.yyyy");
                ViewBag.FromDatee = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "NA" : Convert.ToDateTime(time5).AddYears(7).AddMonths(1).ToString("dd/MM/yyyy");
            }
            else if (tbluserdetail.DOE.HasValue && (Convert.ToDateTime(tbluserdetail.DOE).ToString("dd/MM/yyyy") != "01/01/1900"))
            {
                DateTime time7 = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.DOE).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                time5 = new DateTime(time7.Year, time7.Month, 1);
                ViewBag.FromDate = Convert.ToDateTime(time5).AddMonths(1).ToString("dd.MM.yyyy");
                ViewBag.Todate = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "Till Date" : Convert.ToDateTime(time5).AddYears(7).AddMonths(1).AddDays(-1.0).ToString("dd.MM.yyyy");
                ViewBag.FromDatee = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "NA" : Convert.ToDateTime(time5).AddYears(7).AddMonths(1).ToString("dd/MM/yyyy");
            }
            else
            {
                time5 = new DateTime(time2.Year, time2.Month, 1);
                ViewBag.FromDate = Convert.ToDateTime(time5).AddMonths(1).ToString("dd.MM.yyyy");
                ViewBag.Todate = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "Till Date" : Convert.ToDateTime(time5).AddYears(7).AddMonths(1).AddDays(-1.0).ToString("dd/MM/yyyy");
                ViewBag.FromDatee = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "NA" : Convert.ToDateTime(time5).AddYears(7).AddMonths(1).ToString("dd/MM/yyyy");
            }
            return base.View();
        }

        public static string NumbersToWords(int inputNumber)
        {
            int num6;
            int num = inputNumber;
            if (num == 0)
            {
                return "Zero";
            }
            int[] numArray = new int[4];
            int num2 = 0;
            StringBuilder builder = new StringBuilder();
            if (num < 0)
            {
                builder.Append("Minus ");
                num = -num;
            }
            string[] strArray = new string[] { "", "One ", "Two ", "Three ", "Four ", "Five ", "Six ", "Seven ", "Eight ", "Nine " };
            string[] strArray2 = new string[] { "Ten ", "Eleven ", "Twelve ", "Thirteen ", "Fourteen ", "Fifteen ", "Sixteen ", "Seventeen ", "Eighteen ", "Nineteen " };
            string[] strArray3 = new string[] { "Twenty ", "Thirty ", "Forty ", "Fifty ", "Sixty ", "Seventy ", "Eighty ", "Ninety " };
            string[] strArray4 = new string[] { "Thousand ", "Lacs ", "Crore " };
            numArray[0] = num % 0x3e8;
            numArray[1] = num / 0x3e8;
            numArray[2] = num / 0x186a0;
            numArray[1] -= 100 * numArray[2];
            numArray[3] = num / 0x989680;
            numArray[2] -= 100 * numArray[3];
            for (num6 = 3; num6 > 0; num6--)
            {
                if (numArray[num6] != 0)
                {
                    num2 = num6;
                    break;
                }
            }
            for (num6 = num2; num6 >= 0; num6--)
            {
                if (numArray[num6] != 0)
                {
                    int index = numArray[num6] % 10;
                    int num5 = numArray[num6] / 10;
                    int num4 = numArray[num6] / 100;
                    num5 -= 10 * num4;
                    if (num4 > 0)
                    {
                        builder.Append(strArray[num4] + "Hundred ");
                    }
                    if ((index > 0) || (num5 > 0))
                    {
                        if ((num4 > 0) || (num6 == 0))
                        {
                            builder.Append("and ");
                        }
                        if (num5 == 0)
                        {
                            builder.Append(strArray[index]);
                        }
                        else if (num5 == 1)
                        {
                            builder.Append(strArray2[index]);
                        }
                        else
                        {
                            builder.Append(strArray3[num5 - 2] + strArray[index]);
                        }
                    }
                    if (num6 != 0)
                    {
                        builder.Append(strArray4[num6 - 1]);
                    }
                }
            }
            return builder.ToString().TrimEnd(new char[0]);
        }

        public ActionResult PensionerDetail(){
        return View();
        }

        [HttpPost]
        public ActionResult PensionerDetail(string PPO)
        {
            tbluserdetail tbluserdetail = (from item in this.PE.tbluserdetails
                where item.PPOID == PPO
                select item).FirstOrDefault<tbluserdetail>();
            if (tbluserdetail != null)
            {
                DateTime time4;
                DateTime time = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.DOB).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                ViewBag.DOB = Convert.ToDateTime(tbluserdetail.DOB).ToString("dd.MM.yyyy");
                ViewBag.PPONo = PPO;
                ViewBag.FileNo = tbluserdetail.FileNo;

                //DateTime BasicenddateTest = Convert.ToDateTime("01/01/2016");
                if (tbluserdetail.BasicPensionEndDate > DateTime.Now)
                {
                    ViewBag.BasicTest = 1;
                    ViewBag.basicPenstionEndDate = Convert.ToDateTime(tbluserdetail.BasicPensionEndDate).ToString("dd/MM/yyyy");
                }
                else {
                    ViewBag.BasicTest = 0;
                }

                string str = string.Empty;
                string str2 = string.Empty;
                if (tbluserdetail.Relation.ToString() == "2")
                {
                    str = "Smt. " + tbluserdetail.Name + " , " + tbluserdetail.Designation;
                    if (tbluserdetail.WifeAlive.ToString() == "0")
                    {
                        str2 = "Lt. " + tbluserdetail.WifeName + " , Husband";
                    }
                    else
                    {
                        str2 = "Sh. " + tbluserdetail.WifeName + " , Husband";
                    }
                }
                else
                {
                    str = "Sh. " + tbluserdetail.Name + " , " + tbluserdetail.Designation;
                    if (tbluserdetail.WifeAlive.ToString() == "0")
                    {
                        str2 = "Lt. " + tbluserdetail.WifeName;
                    }
                    else
                    {
                        str2 = "Smt. " + tbluserdetail.WifeName;
                    }
                }
                ViewBag.Name = str;
                if (tbluserdetail.POC == 1)
                {
                    ViewBag.ClassOfPension = "SUP";
                }
                else if (tbluserdetail.POC == 2)
                {
                    ViewBag.ClassOfPension = "VR";
                }
                else
                {
                    ViewBag.ClassOfPension = "FP";
                }
                ViewBag.Address = tbluserdetail.PermanentAddress;
                ViewBag.PIM = tbluserdetail.PIM;
                ViewBag.DateOFIssue = Convert.ToDateTime(tbluserdetail.DOIPPO).ToString("dd/MM/yyyy");
                if (tbluserdetail.Relation.ToString() == "2")
                {
                    ViewBag.FatherName = "W/O " + tbluserdetail.WifeName;
                }
                else
                {
                    ViewBag.FatherName = "S/O " + tbluserdetail.FatherName;
                }
                
                ViewBag.NEtPensionDA = tbluserdetail.NetPension + "/- + D.A.";
                ViewBag.NEtFamilyPension = tbluserdetail.NetFamilyPension + "/- + D.A.";
                ViewBag.WifeName = str2;
                DateTime time2 = Convert.ToDateTime(tbluserdetail.DOR);
                if (tbluserdetail.POC == 2)
                {
                    DateTime time3 = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.VoluntaryRetirementdate).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    time4 = new DateTime(time3.Year, time3.Month, 1);
                    ViewBag.FromDate = Convert.ToDateTime(time4).AddMonths(1).ToString("dd.MM.yyyy");
                    ViewBag.Todate = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "Till Date" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).AddDays(-1.0).ToString("dd.MM.yyyy");
                    ViewBag.FromDatee = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "NA" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).ToString("dd/MM/yyyy");
                }
                else if (tbluserdetail.RetirementType.ToString() != "1")
                {
                    DateTime time5 = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.RetirementTypedate).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    time4 = new DateTime(time5.Year, time5.Month, 1);
                    ViewBag.FromDate = Convert.ToDateTime(time4).AddMonths(1).ToString("dd.MM/yyyy");
                    ViewBag.Todate = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "Till Date" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).AddDays(-1.0).ToString("dd.MM.yyyy");
                    ViewBag.FromDatee = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "NA" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).ToString("dd/MM/yyyy");
                }
                else if (tbluserdetail.DOE.HasValue && (Convert.ToDateTime(tbluserdetail.DOE).ToString("dd/MM/yyyy") != "01/01/1900"))
                {
                    DateTime time6 = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.DOE).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    time4 = new DateTime(time6.Year, time6.Month, 1);
                    ViewBag.FromDate = Convert.ToDateTime(time4).AddMonths(1).ToString("dd.MM.yyyy");
                    ViewBag.Todate = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "Till Date" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).AddDays(-1.0).ToString("dd.MM.yyyy");
                    ViewBag.FromDatee = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "NA" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).ToString("dd/MM/yyyy");
                }
                else
                {
                    time4 = new DateTime(time2.Year, time2.Month, 1);
                    ViewBag.FromDate = Convert.ToDateTime(time4).AddMonths(1).ToString("dd.MM.yyyy");
                    ViewBag.Todate = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "Till Date" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).AddDays(-1.0).ToString("dd/MM/yyyy");
                    ViewBag.FromDatee = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "NA" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).ToString("dd/MM/yyyy");
                }
                ViewBag.NEtPension = tbluserdetail.NetPension + "/- + D.A. w.e.f. 01/01/2016";
                ViewBag.CurrentDate = DateTime.Now.ToString("dd/MM/yyyy");
                string[] strArray = tbluserdetail.DDOConcern.Split(new char[] { '-' });
                ViewBag.To1 = strArray[0].ToString();
                ViewBag.To2 = strArray[1].ToString();
                ViewBag.IsWifealive = tbluserdetail.WifeAlive;
            }
            return base.View();
        }

        public ActionResult DeathRetirement5A()
        {
            return View();
        }

        [HttpPost]
        public ActionResult DeathRetirement5A(string PPO)
        {
            tbluserdetail tbluserdetail = (from item in this.PE.tbluserdetails
                                           where item.PPOID == PPO
                                           select item).FirstOrDefault<tbluserdetail>();
            if (tbluserdetail != null)
            {               
                DateTime time4;
                DateTime time = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.DOB).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                ViewBag.DOB = Convert.ToDateTime(tbluserdetail.DOB).ToString("dd.MM.yyyy");
                ViewBag.PPONo = PPO;
                ViewBag.FileNo = tbluserdetail.FileNo;
                string str = string.Empty;
                string str2 = string.Empty;
                if (tbluserdetail.DOE > tbluserdetail.DOR)
                {
                    str = "Sh. " + tbluserdetail.Name;
                }
                else
                {
                    if (tbluserdetail.Relation.ToString() == "2")
                    {
                        str = "Sh. " + tbluserdetail.WifeName + " H/O";
                        if (tbluserdetail.WifeAlive.ToString() == "0")
                        {
                            str = "Lt. " + tbluserdetail.WifeName + " , Husband";
                        }
                        else
                        {
                            str = "Sh. " + tbluserdetail.WifeName + " , Husband";
                        }
                    }
                    else
                    {
                        str = "Smt. " + tbluserdetail.WifeName + " W/O";
                        if (tbluserdetail.WifeAlive.ToString() == "0")
                        {
                            str = str + " Lt. " + tbluserdetail.Name;
                        }
                        else
                        {
                            str = str + " Lt. " + tbluserdetail.Name;
                        }
                    }
                }
                ViewBag.Name = str + " , " + tbluserdetail.Designation;
                if (tbluserdetail.POC == 3 && tbluserdetail.DOE>tbluserdetail.DOR)
                {
                    ViewBag.ClassOfPension = "SUP";
                }
                else if (tbluserdetail.POC == 1)
                {
                    ViewBag.ClassOfPension = "SUP";
                }
                else if (tbluserdetail.POC == 2)
                {
                    ViewBag.ClassOfPension = "VR";
                }
                else
                {
                    ViewBag.ClassOfPension = "FP";
                }
                ViewBag.Address = tbluserdetail.PermanentAddress;
                ViewBag.PIM = tbluserdetail.PIM;
                ViewBag.DateOFIssue = Convert.ToDateTime(tbluserdetail.DOIPPO).ToString("dd/MM/yyyy");
                if (tbluserdetail.Relation.ToString() == "2")
                {
                    ViewBag.FatherName = "W/O " + tbluserdetail.WifeName;
                }
                else
                {
                    ViewBag.FatherName = "S/O " + tbluserdetail.FatherName;
                }
                if (tbluserdetail.POC == 3 && tbluserdetail.BasicPensionEndDate < basicpensionenddateCompare)
                {
                    ViewBag.NEtPensionDA = tbluserdetail.NetFamilyPension + "/- + D.A.";
                    ViewBag.NEtPension = tbluserdetail.NetFamilyPension + "/- + D.A. w.e.f. 01/01/2016";
                }
                else if (tbluserdetail.POC == 3 && tbluserdetail.BasicPensionEndDate > basicpensionenddateCompare)
                {
                    ViewBag.NEtPensionDA = tbluserdetail.NetPension + "/- + D.A.";
                    ViewBag.NEtPension = tbluserdetail.NetPension + "/- + D.A. w.e.f. 01/01/2016";
                }                
                
                ViewBag.NEtFamilyPension = tbluserdetail.FamilyThree + "/- + D.A.";


                if (tbluserdetail.POC == 3)
                {
                    if (tbluserdetail.Relation.ToString() == "2")
                    {
                        str = "Sh. " + tbluserdetail.WifeName + " H/O";
                        if (tbluserdetail.WifeAlive.ToString() == "0")
                        {
                            str = "Lt. " + tbluserdetail.WifeName + " , Husband";
                        }
                        else
                        {
                            str = "Sh. " + tbluserdetail.WifeName + " , Husband";
                        }
                    }
                    else
                    {
                        str = "Smt. " + tbluserdetail.WifeName + " W/O";
                        if (tbluserdetail.WifeAlive.ToString() == "0")
                        {
                            str = str + " Lt. " + tbluserdetail.Name;
                        }
                        else
                        {
                            str = str + " Lt. " + tbluserdetail.Name;
                        }
                    }
                }
                else
                {
                    if (tbluserdetail.Relation.ToString() == "2")
                    {
                        str = "Sh. " + tbluserdetail.WifeName + " H/O";
                        if (tbluserdetail.WifeAlive.ToString() == "0")
                        {
                            str = "Lt. " + tbluserdetail.WifeName + " , Husband";
                        }
                        else
                        {
                            str = "Sh. " + tbluserdetail.WifeName + " , Husband";
                        }
                    }
                    else
                    {
                        str = "Smt. " + tbluserdetail.WifeName + " W/O";
                        if (tbluserdetail.WifeAlive.ToString() == "0")
                        {
                            str = str + " Lt. " + tbluserdetail.Name;
                        }
                        else
                        {
                            str = str + " Lt. " + tbluserdetail.Name;
                        }
                    }
                }
                ViewBag.WifeName = str + " , " + tbluserdetail.Designation + "(" + "Retd." + ")";                 
                DateTime time2 = Convert.ToDateTime(tbluserdetail.DOR);
                if (tbluserdetail.POC == 2)
                {
                    DateTime time3 = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.VoluntaryRetirementdate).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    time4 = new DateTime(time3.Year, time3.Month, 1);
                    ViewBag.FromDate = Convert.ToDateTime(time4).AddMonths(1).ToString("dd.MM.yyyy");
                    ViewBag.Todate = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "Till Date" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).AddDays(-1.0).ToString("dd.MM.yyyy");
                    ViewBag.FromDatee = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "NA" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).ToString("dd/MM/yyyy");
                }
                else if (tbluserdetail.RetirementType.ToString() != "1")
                {
                    DateTime time5 = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.RetirementTypedate).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    time4 = new DateTime(time5.Year, time5.Month, 1);
                    ViewBag.FromDate = Convert.ToDateTime(time4).AddMonths(1).ToString("dd.MM/yyyy");
                    ViewBag.Todate = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "Till Date" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).AddDays(-1.0).ToString("dd.MM.yyyy");
                    ViewBag.FromDatee = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "NA" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).ToString("dd/MM/yyyy");
                }
                else if (tbluserdetail.DOE.HasValue && (Convert.ToDateTime(tbluserdetail.DOE).ToString("dd/MM/yyyy") != "01/01/1900"))
                {
                    DateTime time6 = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.DOE).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    time4 = new DateTime(time6.Year, time6.Month, 1);
                    ViewBag.FromDate = Convert.ToDateTime(time4).AddMonths(1).ToString("dd.MM.yyyy");
                    ViewBag.Todate = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "Till Date" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).AddDays(-1.0).ToString("dd.MM.yyyy");
                    ViewBag.FromDatee = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "NA" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).ToString("dd/MM/yyyy");
                }
                else
                {
                    time4 = new DateTime(time2.Year, time2.Month, 1);
                    ViewBag.FromDate = Convert.ToDateTime(time4).AddMonths(1).ToString("dd.MM.yyyy");
                    ViewBag.Todate = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "Till Date" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).AddDays(-1.0).ToString("dd/MM/yyyy");
                    ViewBag.FromDatee = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "NA" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).ToString("dd/MM/yyyy");
                }
                
                ViewBag.CurrentDate = DateTime.Now.ToString("dd/MM/yyyy");
                string[] strArray = tbluserdetail.DDOConcern.Split(new char[] { '-' });
                ViewBag.To1 = strArray[0].ToString();
                ViewBag.To2 = strArray[1].ToString();
                ViewBag.IsWifealive = tbluserdetail.WifeAlive;
                if (tbluserdetail.BasicPensionEndDate > basicpensionenddateCompare)
                {
                    ViewBag.checkBasicPension = "1";
                    if (tbluserdetail.DOE > tbluserdetail.BasicPensionEndDate)
                    {
                        ViewBag.basicPensionEndDate = Convert.ToDateTime(tbluserdetail.DOE).ToString("dd/MM/yyyy");
                    }
                    else
                    {
                        ViewBag.basicPensionEndDate = Convert.ToDateTime(tbluserdetail.BasicPensionEndDate).ToString("dd/MM/yyyy");
                    }
                }
            }
            return base.View();
        }


        public ActionResult DeathRetirement5B()
        {
            return View();
        }

        [HttpPost]
        public ActionResult DeathRetirement5B(string PPO)
        {
            tbluserdetail tbluserdetail = (from item in this.PE.tbluserdetails
                                           where item.PPOID == PPO
                                           select item).FirstOrDefault<tbluserdetail>();
            if (tbluserdetail != null)
            {
                DateTime time4;
                DateTime time = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.DOB).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                ViewBag.DOB = Convert.ToDateTime(tbluserdetail.DOB).ToString("dd.MM.yyyy");
                ViewBag.PPONo = PPO;
                ViewBag.FileNo = tbluserdetail.FileNo;
                string str = string.Empty;
                string str2 = string.Empty;
                ViewBag.PensionerName = tbluserdetail.Name;
                if (tbluserdetail.Relation.ToString() == "2")
                {
                    str = "Sh. " + tbluserdetail.WifeName + " H/O";
                    if (tbluserdetail.WifeAlive.ToString() == "0")
                    {
                        str = "Lt. " + tbluserdetail.WifeName + " , Husband";
                    }
                    else
                    {
                        str = "Sh. " + tbluserdetail.WifeName + " , Husband";
                    }
                }
                else
                {
                    str = "Smt. " + tbluserdetail.WifeName + " W/O ";
                    if (tbluserdetail.WifeAlive.ToString() == "0")
                    {
                        str = str + "Lt. " + tbluserdetail.Name;
                    }
                    else
                    {
                        str = str + "Lt. " + tbluserdetail.Name;
                    }
                }
                ViewBag.Name = str + " , " + tbluserdetail.Designation;
                if (tbluserdetail.POC == 1)
                {
                    ViewBag.ClassOfPension = "SUP";
                }
                else if (tbluserdetail.POC == 2)
                {
                    ViewBag.ClassOfPension = "VR";
                }
                else
                {
                    ViewBag.ClassOfPension = "FP";
                }
                ViewBag.Address = tbluserdetail.PermanentAddress;
                ViewBag.PIM = tbluserdetail.PIM;
                ViewBag.DateOFIssue = Convert.ToDateTime(tbluserdetail.DOIPPO).ToString("dd/MM/yyyy");
                if (tbluserdetail.Relation.ToString() == "2")
                {
                    ViewBag.FatherName = "W/O " + tbluserdetail.WifeName;
                }
                else
                {
                    ViewBag.FatherName = "S/O " + tbluserdetail.FatherName;
                }
                ViewBag.NEtPensionDA = tbluserdetail.NetPension + "/- + D.A.";
                ViewBag.NEtFamilyPension = tbluserdetail.FamilyThree + "/- + D.A.";
                ViewBag.WifeName = str2;
                DateTime time2 = Convert.ToDateTime(tbluserdetail.DOR);
                if (tbluserdetail.POC == 2)
                {
                    DateTime time3 = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.VoluntaryRetirementdate).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    time4 = new DateTime(time3.Year, time3.Month, 1);
                    ViewBag.FromDate = Convert.ToDateTime(time4).AddMonths(1).ToString("dd.MM.yyyy");
                    ViewBag.Todate = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "Till Date" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).AddDays(-1.0).ToString("dd.MM.yyyy");
                    ViewBag.FromDatee = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "NA" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).ToString("dd/MM/yyyy");
                }
                else if (tbluserdetail.RetirementType.ToString() != "1")
                {
                    DateTime time5 = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.RetirementTypedate).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    time4 = new DateTime(time5.Year, time5.Month, 1);
                    ViewBag.FromDate = Convert.ToDateTime(time4).AddMonths(1).ToString("dd.MM/yyyy");
                    ViewBag.Todate = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "Till Date" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).AddDays(-1.0).ToString("dd.MM.yyyy");
                    ViewBag.FromDatee = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "NA" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).ToString("dd/MM/yyyy");
                }
                else if (tbluserdetail.DOE.HasValue && (Convert.ToDateTime(tbluserdetail.DOE).ToString("dd/MM/yyyy") != "01/01/1900"))
                {
                    DateTime time6 = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.DOE).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    time4 = new DateTime(time6.Year, time6.Month, 1);
                    ViewBag.FromDate = Convert.ToDateTime(time4).AddMonths(1).ToString("dd.MM.yyyy");
                    ViewBag.Todate = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "Till Date" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).AddDays(-1.0).ToString("dd.MM.yyyy");
                    ViewBag.FromDatee = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "NA" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).ToString("dd/MM/yyyy");
                }
                else
                {
                    time4 = new DateTime(time2.Year, time2.Month, 1);
                    ViewBag.FromDate = Convert.ToDateTime(time4).AddMonths(1).ToString("dd.MM.yyyy");
                    ViewBag.Todate = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "Till Date" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).AddDays(-1.0).ToString("dd/MM/yyyy");
                    ViewBag.FromDatee = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "NA" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).ToString("dd/MM/yyyy");
                }
                ViewBag.NEtPension = tbluserdetail.BasicThree + "/- + D.A. w.e.f. 01/01/2016";
                ViewBag.CurrentDate = DateTime.Now.ToString("dd/MM/yyyy");
                string[] strArray = tbluserdetail.DDOConcern.Split(new char[] { '-' });
                ViewBag.To1 = strArray[0].ToString();
                ViewBag.To2 = strArray[1].ToString();
                ViewBag.IsWifealive = tbluserdetail.WifeAlive;
                ViewBag.basicPensionEndDate = Convert.ToDateTime(tbluserdetail.BasicPensionEndDate).ToString("dd/MM/yyyy");
            }
            return base.View();
        }

        public ActionResult DeathRetirement5C()
        {
            return View();
        }

        [HttpPost]
        public ActionResult DeathRetirement5C(string PPO)
        {
            tbluserdetail tbluserdetail = (from item in this.PE.tbluserdetails
                                           where item.PPOID == PPO
                                           select item).FirstOrDefault<tbluserdetail>();
            if (tbluserdetail != null)
            {
                DateTime time4;
                DateTime time = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.DOB).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                ViewBag.DOB = Convert.ToDateTime(tbluserdetail.DOB).ToString("dd.MM.yyyy");
                ViewBag.PPONo = PPO;
                ViewBag.FileNo = tbluserdetail.FileNo;
                string str = string.Empty;
                string str2 = string.Empty;
                if (tbluserdetail.Relation.ToString() == "2")
                {
                    str = "Sh. " + tbluserdetail.WifeName + " H/O";
                    if (tbluserdetail.WifeAlive.ToString() == "0")
                    {
                        str = "Lt. " + tbluserdetail.WifeName + " , Husband";
                    }
                    else
                    {
                        str = "Sh. " + tbluserdetail.WifeName + " , Husband";
                    }
                }
                else
                {
                    str = "Smt. " + tbluserdetail.WifeName + " W/O ";
                    if (tbluserdetail.WifeAlive.ToString() == "0")
                    {
                        str = str + "Lt. " + tbluserdetail.Name;
                    }
                    else
                    {
                        str = str + "Lt. " + tbluserdetail.Name;
                    }
                }
                ViewBag.Name = str + " , " + tbluserdetail.Designation;
                if (tbluserdetail.POC == 1)
                {
                    ViewBag.ClassOfPension = "SUP";
                }
                else if (tbluserdetail.POC == 2)
                {
                    ViewBag.ClassOfPension = "VR";
                }
                else
                {
                    ViewBag.ClassOfPension = "FP";
                }
                
                ViewBag.Address = tbluserdetail.PermanentAddress;
                ViewBag.PIM = tbluserdetail.PIM;
                ViewBag.DateOFIssue = Convert.ToDateTime(tbluserdetail.DOIPPO).ToString("dd/MM/yyyy");
                if (tbluserdetail.Relation.ToString() == "2")                
                    ViewBag.FatherName = "W/O " + tbluserdetail.WifeName;                
                else                
                    ViewBag.FatherName = "S/O " + tbluserdetail.FatherName;

                if (tbluserdetail.BasicPensionEndDate > basicpensionenddateCompare)
                {
                    ViewBag.IsCondition = 1;
                    ViewBag.NEtPensionDA = tbluserdetail.NetPension + "/- + D.A. w.e.f. 01/01/2016";
                }
                else
                {
                    ViewBag.IsCondition = 0;
                    ViewBag.NEtPensionDA = tbluserdetail.NetFamilyPension + "/- + D.A. w.e.f. 01/01/2016";
                }


                ViewBag.NEtFamilyPension = tbluserdetail.NetFamilyPension + "/- + D.A. w.e.f. 01/01/2016";



                ViewBag.WifeName = str2;
                DateTime time2 = Convert.ToDateTime(tbluserdetail.DOR);
                if (tbluserdetail.POC == 2)
                {
                    DateTime time3 = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.VoluntaryRetirementdate).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    time4 = new DateTime(time3.Year, time3.Month, 1);
                    ViewBag.FromDate = Convert.ToDateTime(time4).AddMonths(1).ToString("dd.MM.yyyy");
                    ViewBag.Todate = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "Till Date" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).AddDays(-1.0).ToString("dd.MM.yyyy");
                    ViewBag.FromDatee = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "NA" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).ToString("dd/MM/yyyy");
                }
                else if (tbluserdetail.RetirementType.ToString() != "1")
                {
                    DateTime time5 = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.RetirementTypedate).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    time4 = new DateTime(time5.Year, time5.Month, 1);
                    ViewBag.FromDate = Convert.ToDateTime(time4).AddMonths(1).ToString("dd.MM/yyyy");
                    ViewBag.Todate = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "Till Date" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).AddDays(-1.0).ToString("dd.MM.yyyy");
                    ViewBag.FromDatee = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "NA" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).ToString("dd/MM/yyyy");
                }
                else if (tbluserdetail.DOE.HasValue && (Convert.ToDateTime(tbluserdetail.DOE).ToString("dd/MM/yyyy") != "01/01/1900"))
                {
                    DateTime time6 = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.DOE).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    time4 = new DateTime(time6.Year, time6.Month, 1);
                    ViewBag.FromDate = Convert.ToDateTime(time4).AddMonths(1).ToString("dd.MM.yyyy");
                    ViewBag.Todate = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "Till Date" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).AddDays(-1.0).ToString("dd.MM.yyyy");
                    ViewBag.FromDatee = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "NA" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).ToString("dd/MM/yyyy");
                }
                else
                {
                    time4 = new DateTime(time2.Year, time2.Month, 1);
                    ViewBag.FromDate = Convert.ToDateTime(time4).AddMonths(1).ToString("dd.MM.yyyy");
                    ViewBag.Todate = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "Till Date" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).AddDays(-1.0).ToString("dd/MM/yyyy");
                    ViewBag.FromDatee = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "NA" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).ToString("dd/MM/yyyy");
                }
                ViewBag.NEtPension = tbluserdetail.BasicThree + "/- + D.A. w.e.f. 01/01/2016";
                ViewBag.CurrentDate = DateTime.Now.ToString("dd/MM/yyyy");
                string[] strArray = tbluserdetail.DDOConcern.Split(new char[] { '-' });
                ViewBag.To1 = strArray[0].ToString();
                ViewBag.To2 = strArray[1].ToString();
                ViewBag.IsWifealive = tbluserdetail.WifeAlive;
                ViewBag.basicPensionEndDate = Convert.ToDateTime(tbluserdetail.BasicPensionEndDate).ToString("dd/MM/yyyy");
            }
            return base.View();
        }


        public ActionResult DeathRetirement5D()
        {
            return View();
        }


        [HttpPost]
        public ActionResult DeathRetirement5D(string PPO)
        {
            tbluserdetail tbluserdetail = (from item in this.PE.tbluserdetails
                                           where item.PPOID == PPO
                                           select item).FirstOrDefault<tbluserdetail>();
            if (tbluserdetail != null)
            {
                DateTime time4;
                DateTime time = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.DOB).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                ViewBag.DOB = Convert.ToDateTime(tbluserdetail.DOB).ToString("dd.MM.yyyy");
                ViewBag.PPONo = PPO;
                ViewBag.FileNo = tbluserdetail.FileNo;
                string str = string.Empty;
                string str2 = string.Empty;
                ViewBag.basicPensionEndDate = Convert.ToDateTime(tbluserdetail.BasicPensionEndDate).ToString("dd/MM/yyyy");
                if (tbluserdetail.Relation.ToString() == "2")
                {
                    str = "Sh. " + tbluserdetail.WifeName + " H/O";
                    if (tbluserdetail.WifeAlive.ToString() == "0")
                    {
                        str = "Lt. " + tbluserdetail.WifeName + " , Husband";
                    }
                    else
                    {
                        str = "Sh. " + tbluserdetail.WifeName + " , Husband";
                    }
                }
                else
                {
                    str = "Smt. " + tbluserdetail.WifeName + " W/O ";
                    if (tbluserdetail.WifeAlive.ToString() == "0")
                    {
                        str = str + "Lt. " + tbluserdetail.Name;
                    }
                    else
                    {
                        str = str + "Lt. " + tbluserdetail.Name;
                    }
                }
                ViewBag.Name = str + " , " + tbluserdetail.Designation;
                if (tbluserdetail.POC == 1)
                {
                    ViewBag.ClassOfPension = "SUP";
                }
                else if (tbluserdetail.POC == 2)
                {
                    ViewBag.ClassOfPension = "VR";
                }
                else
                {
                    ViewBag.ClassOfPension = "FP";
                }
                ViewBag.Address = tbluserdetail.PermanentAddress;
                ViewBag.PIM = tbluserdetail.PIM;
                ViewBag.DateOFIssue = Convert.ToDateTime(tbluserdetail.DOIPPO).ToString("dd/MM/yyyy");
                if (tbluserdetail.Relation.ToString() == "2")
                {
                    ViewBag.FatherName = "W/O " + tbluserdetail.WifeName;
                }
                else
                {
                    ViewBag.FatherName = "S/O " + tbluserdetail.FatherName;
                }
                ViewBag.NEtPensionDA = tbluserdetail.NetPension + "/- + D.A.";
                ViewBag.NEtFamilyPension = tbluserdetail.FamilyThree + "/- + D.A.";
                ViewBag.WifeName = str2;
                DateTime time2 = Convert.ToDateTime(tbluserdetail.DOR);
                if (tbluserdetail.POC == 2)
                {
                    DateTime time3 = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.VoluntaryRetirementdate).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    time4 = new DateTime(time3.Year, time3.Month, 1);
                    ViewBag.FromDate = Convert.ToDateTime(time4).AddMonths(1).ToString("dd.MM.yyyy");
                    ViewBag.Todate = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "Till Date" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).AddDays(-1.0).ToString("dd.MM.yyyy");
                    ViewBag.FromDatee = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "NA" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).ToString("dd/MM/yyyy");
                }
                else if (tbluserdetail.RetirementType.ToString() != "1")
                {
                    DateTime time5 = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.RetirementTypedate).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    time4 = new DateTime(time5.Year, time5.Month, 1);
                    ViewBag.FromDate = Convert.ToDateTime(time4).AddMonths(1).ToString("dd.MM/yyyy");
                    ViewBag.Todate = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "Till Date" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).AddDays(-1.0).ToString("dd.MM.yyyy");
                    ViewBag.FromDatee = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "NA" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).ToString("dd/MM/yyyy");
                }
                else if (tbluserdetail.DOE.HasValue && (Convert.ToDateTime(tbluserdetail.DOE).ToString("dd/MM/yyyy") != "01/01/1900"))
                {
                    DateTime time6 = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.DOE).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    time4 = new DateTime(time6.Year, time6.Month, 1);
                    ViewBag.FromDate = Convert.ToDateTime(time4).AddMonths(1).ToString("dd.MM.yyyy");
                    ViewBag.Todate = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "Till Date" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).AddDays(-1.0).ToString("dd.MM.yyyy");
                    ViewBag.FromDatee = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "NA" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).ToString("dd/MM/yyyy");
                }
                else
                {
                    time4 = new DateTime(time2.Year, time2.Month, 1);
                    ViewBag.FromDate = Convert.ToDateTime(time4).AddMonths(1).ToString("dd.MM.yyyy");
                    ViewBag.Todate = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "Till Date" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).AddDays(-1.0).ToString("dd/MM/yyyy");
                    ViewBag.FromDatee = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "NA" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).ToString("dd/MM/yyyy");
                }
                ViewBag.NEtPension = tbluserdetail.BasicThree + "/- + D.A. w.e.f. 01/01/2016";
                ViewBag.CurrentDate = DateTime.Now.ToString("dd/MM/yyyy");
                string[] strArray = tbluserdetail.DDOConcern.Split(new char[] { '-' });
                ViewBag.To1 = strArray[0].ToString();
                ViewBag.To2 = strArray[1].ToString();
                ViewBag.IsWifealive = tbluserdetail.WifeAlive;
            }
            return base.View();
        }

        public ActionResult DeathRetirement4A()
        {
            return View();
        }
        public ActionResult DeathRetirement4B()
        {
            return View();
        }

        public ActionResult DeathRetirement4C()
        {
            return View();
        }


        public ActionResult PFPD() 
        {
        return View();
        }

        [HttpPost]
        public ActionResult PFPD(string PPO)
        {
            DateTime time3;
            tbluserdetail tbluserdetail = (from item in this.PE.tbluserdetails
                where item.PPOID == PPO
                select item).FirstOrDefault<tbluserdetail>();
            decimal num = Convert.ToDecimal(tbluserdetail.BasicPension.ToString().Split(new char[] { '_' })[0].ToString());
            decimal num2 = (Convert.ToDecimal(tbluserdetail.LastPay) * 107M) / 100M;
            decimal num3 = Convert.ToDecimal(tbluserdetail.LastPay) + num2;
            DateTime time = Convert.ToDateTime(tbluserdetail.DOR);
            if (Convert.ToDateTime(tbluserdetail.DOE).ToString("dd/MM/yyyy") != "01/01/1900")
            {
                ViewBag.DOR = Convert.ToDateTime(tbluserdetail.DOE).ToString("dd/MM/yyyy");
            }
            else if (Convert.ToDateTime(tbluserdetail.VoluntaryRetirementdate).ToString("dd/MM/yyyy") != "01/01/1900")
            {
                ViewBag.DOR = Convert.ToDateTime(tbluserdetail.VoluntaryRetirementdate).ToString("dd/MM/yyyy");
            }
            else
            {
                ViewBag.DOR = Convert.ToDateTime(tbluserdetail.DOR).ToString("dd/MM/yyyy");
            }
            ViewBag.Name = tbluserdetail.Name + " , " + tbluserdetail.Designation;
            ViewBag.DOB = Convert.ToDateTime(tbluserdetail.DOB).ToString("dd/MM/yyyy");
            ViewBag.DOJ = Convert.ToDateTime(tbluserdetail.DOJ).ToString("dd/MM/yyyy");
            ViewBag.GrossService = tbluserdetail.Qualifyservice + " (Y-M-D) ";
            ViewBag.LessNonQualifyingservice = (tbluserdetail.LessQualifyingService == "") ? "NA" : tbluserdetail.LessQualifyingService;
            ViewBag.NetQualifyingService = tbluserdetail.NetQualifyingService + " (Y-M-D) ";
            ViewBag.lastPay = tbluserdetail.LastPay;
            ViewBag.WifeName = (tbluserdetail.WifeName == "") ? "NA" : tbluserdetail.WifeName;
            ViewBag.Relation = (Convert.ToInt32(tbluserdetail.Relation) == 1) ? "Wife" : "Husband";
            if (tbluserdetail.POC == 2)
            {
                DateTime time2 = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.VoluntaryRetirementdate).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                time3 = new DateTime(time2.Year, time2.Month, 1);
                ViewBag.FromDate = Convert.ToDateTime(time3).AddMonths(1).ToString("dd/MM/yyyy");
                ViewBag.Todate = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "Till Date" : Convert.ToDateTime(time3).AddYears(7).AddMonths(1).AddDays(-1.0).ToString("dd/MM/yyyy");
                ViewBag.FromDatee = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "NA" : Convert.ToDateTime(time3).AddYears(7).AddMonths(1).ToString("dd/MM/yyyy");
            }
            else if (tbluserdetail.RetirementType.ToString() != "1")
            {
                DateTime time4 = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.RetirementTypedate).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                time3 = new DateTime(time4.Year, time4.Month, 1);
                ViewBag.FromDate = Convert.ToDateTime(time3).AddMonths(1).ToString("dd/MM/yyyy");
                ViewBag.Todate = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "Till Date" : Convert.ToDateTime(time3).AddYears(7).AddMonths(1).AddDays(-1.0).ToString("dd/MM/yyyy");
                ViewBag.FromDatee = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "NA" : Convert.ToDateTime(time3).AddYears(7).AddMonths(1).ToString("dd/MM/yyyy");
            }
            else if (tbluserdetail.DOE.HasValue && (Convert.ToDateTime(tbluserdetail.DOE).ToString("dd/MM/yyyy") != "01/01/1900"))
            {
                DateTime time5 = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.DOE).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                time3 = new DateTime(time5.Year, time5.Month, 1);
                ViewBag.FromDate = Convert.ToDateTime(time3).AddMonths(1).ToString("dd/MM/yyyy");
                ViewBag.Todate = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "Till Date" : Convert.ToDateTime(time3).AddYears(7).AddMonths(1).AddDays(-1.0).ToString("dd/MM/yyyy");
                ViewBag.FromDatee = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "NA" : Convert.ToDateTime(time3).AddYears(7).AddMonths(1).ToString("dd/MM/yyyy");
            }
            else
            {
                time3 = new DateTime(time.Year, time.Month, 1);
                ViewBag.FromDate = Convert.ToDateTime(time3).AddMonths(1).ToString("dd/MM/yyyy");
                ViewBag.Todate = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "Till Date" : Convert.ToDateTime(time3).AddYears(7).AddMonths(1).AddDays(-1.0).ToString("dd/MM/yyyy");
                ViewBag.FromDatee = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "NA" : Convert.ToDateTime(time3).AddYears(7).AddMonths(1).ToString("dd/MM/yyyy");
            }
            ViewBag.BasicPension = num;
            ViewBag.Todatee = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "NA" : "Onward";
            ViewBag.Familypension = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? 0 : ((Convert.ToInt32(tbluserdetail.LastPay) * 30) / 100);
            if (tbluserdetail.ProvisionalPension == 2)
            {
                ViewBag.DCRG = tbluserdetail.DCRG;
                ViewBag.LPC = tbluserdetail.Recovery;
                ViewBag.NOCCP = tbluserdetail.WithHeld;
                ViewBag.NetPayable = tbluserdetail.NetAmountDCRG;
            }
            else
            {
                ViewBag.DCRG = "NA";
                ViewBag.LPC = "NA";
                ViewBag.NOCCP = "NA";
                ViewBag.NetPayable = "NA";
            }
            return View();
        }

        public ActionResult PPO()
        {
            string PPO = Session["Username"].ToString();
            IQueryable<tblPensionerDocument> queryable = from e in this.PE.tblPensionerDocuments
                where (e.PPOID == PPO) && (e.DocumentType == "3")
                select e;
            foreach (tblPensionerDocument document in queryable)
            {
                ViewBag.Imageurl = "../../Document/" + document.ImageUrl;
            }
            return View();
        }

        public JsonResult UpdatePayScale(string PPO, string PayScale)
        {
            string str = new PayScaleRepository().UpdatePayScale(PPO, PayScale);
            return Json(str);
        }

        public ActionResult ForwardingLetter()
        {
            return View();
        }

        [HttpPost]
        public ActionResult ForwardingLetter(string PPO)
        {
            tbluserdetail tbluserdetail = (from item in this.PE.tbluserdetails
                                           where item.PPOID == PPO
                                           select item).FirstOrDefault<tbluserdetail>();
            if (tbluserdetail != null)
            {
                DateTime time4;
                DateTime time = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.DOB).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                ViewBag.DOB = Convert.ToDateTime(tbluserdetail.DOB).ToString("dd.MM.yyyy");
                ViewBag.PPONo = PPO;
                ViewBag.FileNo = tbluserdetail.FileNo;
                ViewBag.DDOConcern = tbluserdetail.DDOConcern;
                ViewBag.EmailId = tbluserdetail.EmailID;

                DateTime BasicenddateTest = Convert.ToDateTime("01/01/2016");
                if (tbluserdetail.BasicPensionEndDate > BasicenddateTest)
                {
                    ViewBag.BasicTest = 1;
                    ViewBag.basicPenstionEndDate = Convert.ToDateTime(tbluserdetail.BasicPensionEndDate).ToString("dd/MM/yyyy");
                }
                else
                {
                    ViewBag.BasicTest = 0;
                }

                string str = string.Empty;
                string str2 = string.Empty;
                //if (tbluserdetail.Relation.ToString() == "2")
                //{
                //    str = "Smt. " + tbluserdetail.Name + " , " + tbluserdetail.Designation +" (Retd.)";
                //    if (tbluserdetail.WifeAlive.ToString() == "0")
                //    {
                //        str2 = "Lt. " + tbluserdetail.WifeName + " , Husband";
                //    }
                //    else
                //    {
                //        str2 = "Sh. " + tbluserdetail.WifeName + " , Husband";
                //    }
                //}
                //else
                //{
                //    str = "Sh. " + tbluserdetail.Name + " , " + tbluserdetail.Designation;
                //    if (tbluserdetail.WifeAlive.ToString() == "0")
                //    {
                //        str2 = "Lt. " + tbluserdetail.WifeName;
                //    }
                //    else
                //    {
                //        str2 = "Smt. " + tbluserdetail.WifeName;
                //    }
                //}
                if (tbluserdetail.POC == 3)
                {                    
                        str = "Smt. " + tbluserdetail.WifeName + " W/O";
                        if (tbluserdetail.WifeAlive.ToString() == "0")
                        {
                            str = str + " Lt. " + tbluserdetail.Name;
                        }
                        else
                        {
                            str = str + " Lt. " + tbluserdetail.Name;
                        }                    
                }
                else
                {                    
                        str = "Sh. " + tbluserdetail.Name;
                        str2 = "S/O. " + tbluserdetail.FatherName;
                }
                ViewBag.Name = str + " , " + tbluserdetail.Designation + "(" + "Retd." + ") " + str2;
                //if (tbluserdetail.DOE > tbluserdetail.DOR)
                //{
                //    str = "Sh. " + tbluserdetail.Name;
                //}
                //else
                //{
                //    if (tbluserdetail.Relation.ToString() == "2")
                //    {
                //        str = "Sh. " + tbluserdetail.WifeName + " H/O";
                //        if (tbluserdetail.WifeAlive.ToString() == "0")
                //        {
                //            str = "Lt. " + tbluserdetail.WifeName + " , Husband";
                //        }
                //        else
                //        {
                //            str = "Sh. " + tbluserdetail.WifeName + " , Husband";
                //        }
                //    }
                //    else
                //    {
                //        str = "Smt. " + tbluserdetail.WifeName + " W/O";
                //        if (tbluserdetail.WifeAlive.ToString() == "0")
                //        {
                //            str = str + " Lt. " + tbluserdetail.Name;
                //        }
                //        else
                //        {
                //            str = str + " Lt. " + tbluserdetail.Name;
                //        }
                //    }
                //}
               // ViewBag.Name = str + " , " + tbluserdetail.Designation;

                if (tbluserdetail.Relation.ToString() == "2")
                {
                    ViewBag.FatherName = "W/O " + tbluserdetail.WifeName;
                }
                else
                {
                    ViewBag.FatherName = "S/O " + tbluserdetail.FatherName;
                }


                //ViewBag.Name = str;
                if (tbluserdetail.POC == 1)
                {
                    ViewBag.ClassOfPension = "SUP";
                }
                else if (tbluserdetail.POC == 2)
                {
                    ViewBag.ClassOfPension = "VR";
                }
                else
                {
                    ViewBag.ClassOfPension = "FP";
                 //   str = "Widow Smt. " + tbluserdetail.WifeName;
                    ViewBag.FatherName = "W/O " + tbluserdetail.Name;
                }
                ViewBag.Address = tbluserdetail.PermanentAddress;
                ViewBag.PIM = tbluserdetail.PIM;
                ViewBag.DateOFIssue = Convert.ToDateTime(tbluserdetail.DOIPPO).ToString("dd/MM/yyyy");
                

                ViewBag.NEtPensionDA = tbluserdetail.NetPension + "/- + D.A.";
                ViewBag.NEtFamilyPension = tbluserdetail.NetFamilyPension + "/- + D.A.";                
                DateTime time2 = Convert.ToDateTime(tbluserdetail.DOR);
                if (tbluserdetail.POC == 2)
                {
                    DateTime time3 = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.VoluntaryRetirementdate).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    time4 = new DateTime(time3.Year, time3.Month, 1);
                    ViewBag.FromDate = Convert.ToDateTime(time4).AddMonths(1).ToString("dd.MM.yyyy");
                    ViewBag.Todate = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "Till Date" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).AddDays(-1.0).ToString("dd.MM.yyyy");
                    ViewBag.FromDatee = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "NA" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).ToString("dd/MM/yyyy");
                }
                else if (tbluserdetail.RetirementType.ToString() != "1")
                {
                    DateTime time5 = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.RetirementTypedate).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    time4 = new DateTime(time5.Year, time5.Month, 1);
                    ViewBag.FromDate = Convert.ToDateTime(time4).AddMonths(1).ToString("dd.MM/yyyy");
                    ViewBag.Todate = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "Till Date" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).AddDays(-1.0).ToString("dd.MM.yyyy");
                    ViewBag.FromDatee = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "NA" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).ToString("dd/MM/yyyy");
                }
                else if (tbluserdetail.DOE.HasValue && (Convert.ToDateTime(tbluserdetail.DOE).ToString("dd/MM/yyyy") != "01/01/1900"))
                {
                    DateTime time6 = DateTime.ParseExact(Convert.ToDateTime(tbluserdetail.DOE).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    time4 = new DateTime(time6.Year, time6.Month, 1);
                    ViewBag.FromDate = Convert.ToDateTime(time4).AddMonths(1).ToString("dd.MM.yyyy");
                    ViewBag.Todate = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "Till Date" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).AddDays(-1.0).ToString("dd.MM.yyyy");
                    ViewBag.FromDatee = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "NA" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).ToString("dd/MM/yyyy");
                }
                else
                {
                    time4 = new DateTime(time2.Year, time2.Month, 1);
                    ViewBag.FromDate = Convert.ToDateTime(time4).AddMonths(1).ToString("dd.MM.yyyy");
                    ViewBag.Todate = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "Till Date" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).AddDays(-1.0).ToString("dd/MM/yyyy");
                    ViewBag.FromDatee = (Convert.ToInt32(tbluserdetail.WifeAlive) == 0) ? "NA" : Convert.ToDateTime(time4).AddYears(7).AddMonths(1).ToString("dd/MM/yyyy");
                }
                ViewBag.NEtPension = tbluserdetail.NetPension + "/- + D.A. w.e.f. 01/01/2016";
                ViewBag.CurrentDate = DateTime.Now.ToString("dd/MM/yyyy");
                //string[] strArray = tbluserdetail.DDOConcern.Split(new char[] { '-' });
                //ViewBag.To1 = strArray[0].ToString();
                //ViewBag.To2 = strArray[1].ToString();
                ViewBag.IsWifealive = tbluserdetail.WifeAlive;
            }
            return base.View();
        }
        [HttpPost]
        [ValidateInput(false)]
        public EmptyResult Export(string GridHtml)
        {
            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment;filename=Grid.doc");
            Response.Charset = "";
            Response.ContentType = "application/vnd.ms-word";
            Response.Output.Write(GridHtml);
            Response.Flush();
            Response.End();
            return new EmptyResult();
        }
    }

    
}
