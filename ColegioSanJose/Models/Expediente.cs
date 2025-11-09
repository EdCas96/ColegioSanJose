using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ColegioSanJose.Models
{
    public class Expediente
    {
        public int ExpedienteId { get; set; }

        public int AlumnoId { get; set; }      // FK
        public int MateriaId { get; set; }     // FK

        public decimal NotaFinal { get; set; }
        public string? Observaciones { get; set; }

        [ValidateNever]
        public Alumno? Alumno { get; set; }

        [ValidateNever]
        public Materia? Materia { get; set; }
    }
}
