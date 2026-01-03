using Microsoft.EntityFrameworkCore;
using QRUserInfo.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;

namespace QRUserInfo.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<UserInfoEntity> UserInfos { get; set; }
        public DbSet<QRCodeEntity> QRCodes { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var connectionString =
                    System.Configuration.ConfigurationManager
                        .ConnectionStrings["DefaultConnection"]
                        .ConnectionString;

                optionsBuilder.UseSqlServer(connectionString);
            }
        }

    }
}
