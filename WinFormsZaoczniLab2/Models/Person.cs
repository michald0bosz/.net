using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsZaoczniLab2.Models
{
    public class Person
    {
        //public string Name { get; set; }

        private string name;

        public string Name
        {
            get {
                //tu moglibysmy sprawdzic uprawnienia do odczytu
                if (true)
                {
                    
                }
                return name; }
            set 
            {
                //if (value == "")
                //{
                //    name = "brak nazwiska";
                //}
                //else
                //    name = value;

                name = value == "" ? "brak nazwiska" : value;
            }
        }


        public string Surname { get; set; }

        public int Height { get; set; }


        public int Age => DateTime.Today.Year - DateBirth.Year;

        public DateTime DateBirth { get; set; }

        //private string name2;

        //public string GetName() {  return name2; } 


        //ZLE!!! złamana paradygmat hermetyzacji
        //public string Name2;

    }
}
