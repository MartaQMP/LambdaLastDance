using LambdaLastDance.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace LambdaLastDance.Data
{
    public class CineContext: DbContext
    {
        public CineContext(DbContextOptions<CineContext> options) : base(options){}

        public DbSet<Pelicula> Peliculas { get; set; }
    }
}
