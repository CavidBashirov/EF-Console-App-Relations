using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ORMApp.Models
{
    internal class StudentInfo
    {
        public int Id { get; set; }
        public int Age { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
    }
}
