using Microsoft.EntityFrameworkCore;
using adhesive.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace adhesive.Data
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options) { }

        public DbSet<Adhesive_name_data> Adhesive_Name_Data { get; set; }

        public DbSet<Adhesive_data> Adhesive_Data { get; set; }

        public DbSet<Admin> Admin { get; set; }



        public DbSet<User> User { get; set; }

        public DbSet<Login_adhesive> Login_Adhesive { get; set; }

        public DbSet<Product_qty> Product_qty { get; set; }

        //trial
        public IEnumerable<Adhesive_data> Result { get; set; }


    }
}
