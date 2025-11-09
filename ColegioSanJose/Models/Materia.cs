using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.Collections.Generic;

namespace ColegioSanJose.Models
{
    public class Materia
    {
        public int MateriaId { get; set; }     // PK
        public string NombreMateria { get; set; }
        public string Docente { get; set; }

        [ValidateNever]
        public ICollection<Expediente> Expedientes { get; set; } = new List<Expediente>();
    }
}
