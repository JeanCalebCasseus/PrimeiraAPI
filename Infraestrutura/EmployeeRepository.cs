using PrimeiraAPI.Model;

namespace PrimeiraAPI.Infraestrutura
{
    public class EmployeeRepository : IEmployeeRepository // A classe EmployeeRepository implementa a interface IEmployeeRepository, o que significa que ela deve fornecer implementações para os métodos definidos na interface.
    {

        public readonly ConnectionContext _context = new ConnectionContext(); // A classe EmployeeRepository tem um campo chamado context, que é uma instância da classe ConnectionContext. Isso permite que a classe EmployeeRepository interaja com o banco de dados usando o Entity Framework.
        public void Add(Employee employee)
        {
            _context.Employees.Add(employee); // O método Add recebe um objeto Employee como parâmetro e o adiciona ao conjunto de Employees do contexto. Isso prepara o objeto para ser inserido no banco de dados. Significa que vai adicionar os dados do funcionário ao banco de dados.
            _context.SaveChanges(); // O método SaveChanges salva as alterações feitas no contexto no banco de dados.
        }

        public List<Employee> Get()
        {
            return _context.Employees.ToList(); // O método Get retorna uma lista de todos os funcionários no repositório. Ele usa o método ToList para converter o conjunto de Employees do contexto em uma lista de objetos Employee.
        }
    }
}
