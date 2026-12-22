using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Hindustancopperlimited.Models
{
    public class BreadcrumbItem
    {
        public string Title { get; set; }

        public string Url { get; set; }

        public bool IsClickable { get; set; }

        public bool IsCurrentPage { get; set; }
    }
}