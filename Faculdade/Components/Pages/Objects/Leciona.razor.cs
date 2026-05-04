namespace Faculdade.Components.Pages.Objects
{
    public class Leciona
    {
        public int Id { get; set; }

        public int ProfessorId { get; set; }
        public Professor? Professor { get; set; }

        public int MateriaId { get; set; }
        public Materias? Materia { get; set; }
    }
}
