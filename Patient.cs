using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace OOP6.DB
{
    public class Patient
    {
        public int PatientId { get; set; }

        public string? PatientName { get; set; }

        public string? Surname { get; set; }

        public int Year { get; set; }

        public string? Diagnosis { get; set; }

        public string? Treatment { get; set; }

        public string Fullname { get => $"{PatientName} {Surname} ({Diagnosis})"; }
    }
}
