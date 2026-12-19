using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsZaoczniLab2.Models
{
    public class Student : Person
    {
        public int Id { get; set; }

        public string IndexNumber { get; set; }

        public Mark FinalMark { get; set; }

        public Student()
        {
            FinalMark = new Mark();
        }


        public string ShowInfo => $"{Name} {Surname}, lat {Age}," +
            $" urodzony w {DateBirth}, uzyskal ocene {FinalMark.Value}";
            //+ (FinalMark.Description != "" ? $"wraz z opisem: {FinalMark.Description}" : "") ;

    }
}
