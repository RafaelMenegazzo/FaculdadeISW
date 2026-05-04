namespace Faculdade.Components.Pages.Objects
{
    public class Matricula
    {
        public int Id { get; set; }

        public int AlunoId { get; set; }
        public Aluno? Aluno { get; set; }

        public int MateriaId { get; set; }
        public Materias? Materia { get; set; }

        public float Nota1 { get; set; }
        public float Nota2 { get; set; }

        public string? Status { get; set; }
    }
}
