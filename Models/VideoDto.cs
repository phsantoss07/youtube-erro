using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations; // <--- ADICIONE ESTA LINHA!

namespace Youtube_API.Models
{
    public class VideoDto 
    {
        [Required]
        [StringLength(100)]
        public string Titulo { get; set; }

        [Required]
        [StringLength(50)]
        public string Canal { get; set; }

        [Required]
        public int DuracaoSegundos { get; set; }

        // CRÍTICO: Estes nomes ('Imagem', 'VideoArquivo') devem ser os mesmos
        // dos atributos 'name' no seu formulário HTML/JavaScript.
        [Required]
        public IFormFile Imagem { get; set; } 

        [Required]
        public IFormFile VideoArquivo { get; set; }
    }
}