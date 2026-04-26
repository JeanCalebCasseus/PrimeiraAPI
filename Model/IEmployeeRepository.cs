namespace PrimeiraAPI.Model
{
    public interface IEmployeeRepository
    {
        void Add(Employee employee);// Método para adicionar um novo funcionário ao repositório. Ele recebe um objeto Employee como parâmetro e não retorna nenhum valor.

        List<Employee> Get(); // Método para obter uma lista de todos os funcionários no repositório. Ele retorna uma lista de objetos Employee.
    }
}
