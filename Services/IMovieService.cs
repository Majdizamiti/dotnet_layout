using System.Collections.Generic;
using tp4.Models;   // si vos modèles sont dans ce namespace

namespace tp4.Services   // ou tp4.Data, selon votre organisation
{
    public interface IMovieService
    {
        IEnumerable<Movie> GetAllMovies();
        Movie GetMovieById(int id);
        IEnumerable<Movie> GetMoviesByGenreId(int genreId);
        IEnumerable<Movie> GetMoviesByGenreName(string genreName);
        IEnumerable<Movie> GetMoviesOrderedByTitleAsc();
        IEnumerable<Movie> GetMoviesOrderedByTitleDesc();
        void AddMovie(Movie movie);
        void UpdateMovie(Movie movie);
        void DeleteMovie(int id);
    }
}