using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Text;
using WinFormsZaoczniLab2.Models;

namespace WinFormsZaoczniLab2
{
    public class StudntsContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Mark> Marks { get; set; }
    }
}
