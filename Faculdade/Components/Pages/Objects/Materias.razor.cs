namespace Faculdade.Components.Pages.Objects
{
    public class Materias
    {
        public int Id { get; set; }
        public string? Nome { get; set; }
        public int Horas { get; set; }

        public int CursoId { get; set; }
        public Curso? Curso { get; set; }

        public List<Matricula>? Matriculas { get; set; }
        public List<Leciona>? Professores { get; set; }
    }
}
