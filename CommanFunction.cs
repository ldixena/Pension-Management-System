using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Globalization;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;

namespace PensionCalculate.Models
{
    public class CommanFunction
    {
        PensionNewSystemEntities PE = new PensionNewSystemEntities();
        static string str = ConfigurationManager.ConnectionStrings["PensionConnection"].ConnectionString;        
        public static string Relation(int? RelationId)
        {
            String RelationName = string.Empty;
            switch (RelationId)
            {
                case 1:
                    RelationName = "Father";
                    break;
                case 2:
                    RelationName = "Mother";
                    break;
                case 3:
                    RelationName = "Sister";
                    break;
                case 4:
                    RelationName = "Son";
                    break;
                case 5:
                    RelationName = "Daughter";
                    break;
                case 6:
                    RelationName = "Wife";
                    break;
                default:
                    RelationName = "Self";
                    break;
            }
            return RelationName;
        }

        public static string NumbersToWords(int inputNumber)
        {
            int inputNo = inputNumber;

            if (inputNo == 0)
                return "Zero";

            int[] numbers = new int[4];
            int first = 0;
            int u, h, t;
            System.Text.StringBuilder sb = new System.Text.StringBuilder();

            if (inputNo < 0)
            {
                sb.Append("Minus ");
                inputNo = -inputNo;
            }

            string[] words0 = {"" ,"One ", "Two ", "Three ", "Four ",
            "Five " ,"Six ", "Seven ", "Eight ", "Nine "};
            string[] words1 = {"Ten ", "Eleven ", "Twelve ", "Thirteen ", "Fourteen ",
            "Fifteen ","Sixteen ","Seventeen ","Eighteen ", "Nineteen "};
            string[] words2 = {"Twenty ", "Thirty ", "Forty ", "Fifty ", "Sixty ",
            "Seventy ","Eighty ", "Ninety "};
            string[] words3 = { "Thousand ", "Lakh ", "Crore " };

            numbers[0] = inputNo % 1000; // units
            numbers[1] = inputNo / 1000;
            numbers[2] = inputNo / 100000;
            numbers[1] = numbers[1] - 100 * numbers[2]; // thousands
            numbers[3] = inputNo / 10000000; // crores
            numbers[2] = numbers[2] - 100 * numbers[3]; // lakhs

            for (int i = 3; i > 0; i--)
            {
                if (numbers[i] != 0)
                {
                    first = i;
                    break;
                }
            }
            for (int i = first; i >= 0; i--)
            {
                if (numbers[i] == 0) continue;
                u = numbers[i] % 10; // ones
                t = numbers[i] / 10;
                h = numbers[i] / 100; // hundreds
                t = t - 10 * h; // tens
                if (h > 0) sb.Append(words0[h] + "Hundred ");
                if (u > 0 || t > 0)
                {
                    if (h > 0 || i == 0) sb.Append("and ");
                    if (t == 0)
                        sb.Append(words0[u]);
                    else if (t == 1)
                        sb.Append(words1[u]);
                    else
                        sb.Append(words2[t - 2] + words0[u]);
                }
                if (i != 0) sb.Append(words3[i - 1]);
            }
            return sb.ToString().TrimEnd();
        }

        public static string CheckNullDate(DateTime? DateValue)
        {
            if (DateValue == null || Convert.ToDateTime(DateValue).ToString("dd/MM/yyyy") == "01/01/1900" || Convert.ToDateTime(DateValue).ToString("dd/MM/yyyy") == "01/01/0001")            
                return string.Empty;            
            else            
                return Convert.ToDateTime(DateValue).ToString("dd/MM/yyyy");            
        }

        public static DateTime ConvertStringToDate(String DateValue)
        {
            if (string.IsNullOrEmpty(DateValue) || DateValue == "01/01/0001")            
                return Convert.ToDateTime("01/01/1900");            
            else
                return Convert.ToDateTime(DateTime.ParseExact(DateValue, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));            
        }

        public static string GetCurrentPPOValue(DateTime DOIPPO, DateTime _Date)
        {
            if (DOIPPO.Month == _Date.AddMonths(-1).Month && DOIPPO.Year == _Date.AddMonths(-1).Year)
                return "1";
            else
                return "0";
        }

        //public static string GetRemark(DateTime dor, int LifeCertificatemonth, int totalDays, int days, DateTime lifeStartDate)
        //{ 
            
        //}

        public decimal Getlastda(int IsRevised)
        {
            decimal LastDa = 0;
            if (IsRevised==1)            
                LastDa = Convert.ToDecimal(PE.tblDaReviseds.ToList().LastOrDefault().DaRate);                             
            else            
                LastDa = Convert.ToDecimal(PE.tblDas.ToList().LastOrDefault().DaRate);
            
            return LastDa;
        }

        public static decimal ConvertStringValueToDecimal(string DecimalValue)
        {
            if (!string.IsNullOrEmpty(DecimalValue))
                return Convert.ToDecimal(DecimalValue);
            else
                return 0;
        }

        public tbluserdetail GetPPODetailByPPONo(string PPO)
        {
            tbluserdetail ud = (from it in PE.tbluserdetails
                                where it.PPOID == PPO
                                select it
                                      ).FirstOrDefault();

            return ud;
        }

        public List<tblDaRevised> GetRevisedda(DateTime _dor,int BasicPensionstatus)
        {
            List<tblDaRevised> _DaRevised = new List<tblDaRevised>();            
                _DaRevised = (from it in PE.tblDaReviseds
                              where it.DateOfRate.Value.Year == _dor.Year
                              select it
                                         ).ToList();
            
               if (_DaRevised.Count == 0)
               {
                   _DaRevised = (from it in PE.tblDaReviseds
                                 where it.Active==1
                                 select it
                                             ).ToList();
               }
            
             
            
            return _DaRevised;
        }

        public List<tblDa> GetDA(DateTime _dor, int BasicPensionstatus)
        {
            List<tblDa> _DaRevised = new List<tblDa>();
            _DaRevised = (from it in PE.tblDas
                          where it.DateOfRate.Value.Year == _dor.Year
                          select it
                                     ).ToList();

            if (_DaRevised.Count == 0)
            {
                _DaRevised = (from it in PE.tblDas
                              where it.Active == 1
                              select it
                                          ).ToList();
            }



            return _DaRevised;
        }



        public static DateTime GetDate(string datestring)
        {
            if (datestring == "")
            {
                return Convert.ToDateTime("01/01/1900");
            }
            else
            {
                return Convert.ToDateTime(DateTime.ParseExact(datestring, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            }
            
        }

        public static decimal checkDecimalobject(object obj)
        {
            if (obj == null || Convert.ToString(obj) == "")
                return 0;
            else
                return Convert.ToDecimal(obj);
        }

        public static int GetccValue()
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

        static public string calculateAge(DateTime birthDate, DateTime now)
        {
            birthDate = birthDate.Date;
            now = now.Date;

            var days = now.Day - birthDate.Day;
            if (days < 0)
            {
                var newNow = now.AddMonths(-1);
                days += (int)(now - newNow).TotalDays;
                now = newNow;
            }
            var months = now.Month - birthDate.Month;
            if (months < 0)
            {
                months += 12;
                now = now.AddYears(-1);
            }
            var years = now.Year - birthDate.Year;
            if (years == 0)
            {
                if (months == 0)
                    return days.ToString() + " days";
                else
                    return months.ToString() + " months";
            }
            return years.ToString();
        } 

    }
}