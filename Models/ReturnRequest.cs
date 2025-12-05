using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DoAnCoSo.Models
{
    public class ReturnRequest
    {
        public string BorrowID { get; set; }
        public string BookID { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public string UserID { get; set; }
        public string UserEmail { get; set; }
        public string UserPhone { get; set; }
    }
}