using System;

namespace Faculdade.Components.Pages.Objects
{
    public class Aluno : Pessoa
    {
        public List<Matricula>? Matriculas { get; set; }
    }
}
