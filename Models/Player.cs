using System.ComponentModel.DataAnnotations;

namespace t1formularioweb.Models
{
    public class Player
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [Display(Name = "Nombre del Jugador")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "La edad es obligatoria")]
        public int Edad { get; set; }

        [Required(ErrorMessage = "Selecciona tu frecuencia de juego")]
        [Display(Name = "Frecuencia de Juego")]
        public string FrecuenciaJuego { get; set; }

        [Required(ErrorMessage = "Indica tus años de experiencia en LOL")]
        [Display(Name = "Años Jugando LOL")]
        public int AniosJuego { get; set; }
    }
}