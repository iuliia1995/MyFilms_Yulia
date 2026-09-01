using Microsoft.AspNetCore.Mvc;
using MyFilmApi.Models;

namespace MyFilmApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FilmController : ControllerBase
    {
        private static List<Film> _filmList = new List<Film>
        {
            new Film
            {
                Id = 1,
                Title = "Коммерсант",
                Description = "Коммерсант описание",
                Year = 2026,
                PhotoPath = "images/FilmKommersantAvatar.png"
            },
            new Film
            {
                Id = 2,
                Title = "Человек Паук",
                Description = "Человек Паук описание",
                Year = 2025,
                PhotoPath = "images/SpiderManAvatar.png"
            }
        };

        // GET: api/film
        [HttpGet]
        public IActionResult GetAllFilms()
        {
            return Ok(_filmList);
        }

        // GET: api/film/{id}
        [HttpGet("{id}")]
        public IActionResult GetFilmById(int id)
        {
            var film = _filmList.FirstOrDefault(f => f.Id == id);
            if (film == null)
                return NotFound($"Фильм с ID {id} не найден.");
            return Ok(film);
        }

        // POST: api/film
        [HttpPost]
        public IActionResult AddFilm([FromBody] Film film)
        {
            // Генерируем новый ID
            film.Id = _filmList.Any() ? _filmList.Max(f => f.Id) + 1 : 1;
            _filmList.Add(film);
            return CreatedAtAction(nameof(GetFilmById), new { id = film.Id }, film);
        }

        // DELETE: api/film/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteFilm(int id)
        {
            var film = _filmList.FirstOrDefault(f => f.Id == id);
            if (film == null)
                return NotFound($"Фильм с ID {id} не найден.");
            _filmList.Remove(film);
            return Ok($"Фильм '{film.Title}' удален.");
        }

        // PUT: api/film/{id}
        [HttpPut("{id}")]
        public IActionResult UpdateFilm(int id, [FromBody] Film updatedFilm)
        {
            var film = _filmList.FirstOrDefault(f => f.Id == id);
            if (film == null)
                return NotFound($"Фильм с ID {id} не найден.");

            film.Title = updatedFilm.Title;
            film.Description = updatedFilm.Description;
            film.Year = updatedFilm.Year;
            film.PhotoPath = updatedFilm.PhotoPath;

            return Ok(film);
        }
    }
}