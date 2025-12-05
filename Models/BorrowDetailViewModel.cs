using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DoAnCoSo.Models
{
    public class BorrowDetailViewModel
    {
        public string BorrowID { get; set; }
        public string BookID { get; set; }
        public string Title { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public bool IsReturnRequested { get; set; }
        public string Status { get; set; }
    }
}