using System;
using System.Collections.Generic;

namespace Report.Models
{
    public class DebtReportModel
    {
        public double Total { get; set; }
        public double Payed { get; set; }
        public double Remain => Total - Payed;
    }

    public class PersonReportModel
    {
        public PersonModel Person { get; set; }
        public DebtReportModel Debt { get; set; }
        public DebtReportModel Credit { get; set; }
    }

    public class PersonItem
    {
        public string Id { get; set; }
        public string Title { get; set; }
    }

    public class DebtReportSearchModel
    {
        public string Person { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public DebtReportModel Debt { get; set; }
        public DebtReportModel Credit { get; set; }
        public IList<PersonItem> People { get; set; }

        public IList<PersonReportModel> Items { get; set; }
    }
}
