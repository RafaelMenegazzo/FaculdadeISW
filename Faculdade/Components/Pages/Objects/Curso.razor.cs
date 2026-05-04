namespace Faculdade.Components.Pages.Objects
{
    public class Curso
    {
        public int Id { get; set; }
        public string? Nome { get; set; }

        public List<Materias>? Materias { get; set; }
    }
}
