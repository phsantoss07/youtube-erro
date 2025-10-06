using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;


namespace Youtube_API.Models
{
    public class Video
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Titulo { get; set; }

        [Required]
        public string Canal { get; set; }

        // Caminhos RELATIVOS no servidor (Ex: /uploads/capas/nome.jpg)
        [Required]
        public string CaminhoCapa { get; set; }

        // Caminho do arquivo de vídeo
        [Required]
        public string CaminhoVideo { get; set; }

        [Required]
        public int DuracaoSegundos { get; set; }

        // CRÍTICO: Incluído para corrigir o erro de compilação no Controller
        public DateTime DataUpload { get; set; }
    }
}
