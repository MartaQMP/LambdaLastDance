using LambdaLastDance.Data;
using LambdaLastDance.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace LambdaLastDance.Repositories
{
    public class RepositoryPeliculas
    {
        private CineContext context;

        public RepositoryPeliculas(CineContext context)
        {
            this.context = context;
        }

        public async Task<List<Pelicula>> GetPeliculasAsync()
        {
            return await this.context.Peliculas.ToListAsync();
        }

        public async Task<Pelicula> FindPeliculaAsync(int id)
        {
            return await this.context.Peliculas.FirstOrDefaultAsync(x => x.IdPelicula == id);
        }

        public async Task<List<Pelicula>> GetPeliculasActorAsync(string actor)
        {
            return await this.context.Peliculas.Where(x => x.Actores.Contains(actor)).ToListAsync();
        }

    }
}
