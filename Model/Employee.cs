using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace PrimeiraAPI.Model
{
    [Table("employee")] // Especifica o nome da tabela no banco de dados.Isso porque o nome da classe é diferente do nome da tabela.
    public class Employee
    {
        [Key] // Especifica que a propriedade "id" é a chave primária da tabela. Isso é importante para o Entity Framework entender como identificar cada registro na tabela.

        public int id { get; private set; }
        public string name { get; private set; }
        public int age { get; private set; }
        public string? photo { get; private set; }

        public Employee( string name, int age, string photo)
        {
            this.name = name ?? throw new ArgumentNullException(nameof(name)); // Verifica se o nome é nulo e lança uma exceção se for. Isso garante que o nome seja sempre fornecido ao criar um objeto Employee.
            this.age = age;
            this.photo = photo;
        }
    }
}
