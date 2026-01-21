namespace RDI_AULA12
{
    public class SessaoUsuario
    {
        // Atributo de instância
        public string NomeUsuario { get; private set; }

        // Atributo estático (compartilhado)
        public static string UsuarioAtivo { get; private set; }

        // Construtor público
        public SessaoUsuario(string nomeUsuario)
        {
            NomeUsuario = nomeUsuario;
            UsuarioAtivo = nomeUsuario; // sempre atualiza o usuário ativo
        }
    }
}