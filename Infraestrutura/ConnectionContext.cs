using Microsoft.EntityFrameworkCore;
using PrimeiraAPI.Model;


namespace PrimeiraAPI.Infraestrutura
{
    public class ConnectionContext : DbContext // A classe ConnectionContext herda de DbContext, que é a classe base do Entity Framework para trabalhar com bancos de dados. Ela representa uma sessão com o banco de dados e é usada para consultar e salvar dados.
    {
        public DbSet<Employee> Employees { get; set; } // Representa a tabela "employee" no banco de dados. Cada instância de Employee corresponde a um registro na tabela.

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) // O método OnConfiguring é usado para configurar a conexão com o banco de dados. Ele é chamado pelo Entity Framework quando a instância do contexto é criada.
        {
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=postgres;Username=postgres;Password=@@Caleb28289090@"); // Configura o Entity Framework para usar o PostgreSQL como provedor de banco de dados e especifica os detalhes da conexão.
        }
    }
}
