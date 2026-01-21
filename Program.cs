using System;

namespace RDI_AULA12
{
    class Program
    {
        static void Main(string[] args)
        {
            var sessao1 = new SessaoUsuario("Ana");
            Console.WriteLine(SessaoUsuario.UsuarioAtivo); // Ana

            var sessao2 = new SessaoUsuario("Carlos");
            Console.WriteLine(SessaoUsuario.UsuarioAtivo); // Carlos
        }
    }
}
