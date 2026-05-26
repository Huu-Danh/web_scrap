using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Scrap_purchasing_distribution.Models
{
    public class FinancialStatistics
    {
        public bool Success { get; set; }
        public FinancialData Data { get; set; }
    }

    public class FinancialData
    {
        public Period Period { get; set; }
        public Revenue Revenue { get; set; }
        public Expenses Expenses { get; set; }
        public int Profit { get; set; }
    }



    public class Revenue
    {
        public decimal Total { get; set; } 
        public int OrderCount { get; set; } 
        public decimal AveragePerOrder { get; set; } 
    }

    public class Expenses
    {
        public decimal Total { get; set; } 
        public int ScheduleCount { get; set; } 
        public decimal AveragePerSchedule { get; set; } 
    }
}