using Microsoft.AspNetCore.Mvc;
using PrimeiraAPI.Model;
using PrimeiraAPI.ViewModel;

namespace PrimeiraAPI.Controllers
{
    [ApiController] // O atributo [ApiController] indica que esta classe é um controlador de API. Ele habilita recursos específicos para controladores de API, como a validação automática de modelos e a formatação de respostas.
    [Route("api/v1/employee")] // O atributo [Route] define a rota para os métodos deste controlador. Neste caso, a rota é "api/v1/employee", o que significa que as solicitações HTTP para essa rota serão direcionadas para os métodos deste controlador. Essa é rota para acessar os metodos dentro do EmployeeController, ou seja, para acessar os dados dos funcionários.
    public class EmployeeController : ControllerBase // A classe EmployeeController herda de ControllerBase, que é a classe base para controladores de API no ASP.NET Core. Isso significa que a classe EmployeeController pode lidar com solicitações HTTP e retornar respostas HTTP.
    {
        private readonly IEmployeeRepository _employeeRepository;
        // colocar a variavel dentro de um construtor
        public EmployeeController(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository ?? throw new ArgumentNullException(nameof(employeeRepository));
        }

        [HttpPost] // Este é o verbo utilizado para indicar que este método é responsável por lidar com solicitações HTTP POST. Isso significa que quando uma solicitação POST for feita para a rota "api/v1/employee", este método será executado.
        // Metodo para adiciaonar o funcionarios
        public IActionResult Add(EmployeeViewModel employeeView) // Aqui recebe a clasee EmployeeViewModel como para,etro e dei o nome de employeeView
        {
            var employee = new Employee(employeeView.Name, employeeView.Age, null);

            _employeeRepository.Add(employee); // Aqui estou chamando o método Add do repositório para adicionar o funcionário criado a partir do EmployeeViewModel.

            return Ok(); // O método retorna um resultado HTTP 200 OK, indicando que a operação foi bem-sucedida. Você pode personalizar a resposta conforme necessário, por exemplo, retornando o funcionário criado ou uma mensagem de sucesso.
        }

        // Fazendo o metodo get para listar os funcionarios
        [HttpGet]
        public IActionResult Get()
        {
            var employees = _employeeRepository.Get(); // Aqui estou chamando o método Get do repositório para obter a lista de funcionários.
            return Ok(employees); // O método retorna um resultado HTTP 200 OK, juntamente com a lista de funcionários obtida do repositório. Isso permite que o cliente receba os dados dos funcionários em resposta à solicitação GET.
        }
    }
}
