
using Newtonsoft.Json;
using Projeto360.Dominio.Entidades;
using Projeto360.Servico.JsonPlaceHolderServico;
using Projeto360.Servicos.Interface;

public class JsonPlaceHolderServico : IJsonPlaceHolder
{
    private readonly HttpClient _httpClient;

    public JsonPlaceHolderServico()
    {
        _httpClient = new HttpClient();
        _httpClient.BaseAddress = new Uri("https://jsonplaceholder.typicode.com/");
    }

    public async Task<List<Tarefa>> ListarTarefas()
    {
        HttpResponseMessage response = await _httpClient.GetAsync("todos");
        response.EnsureSuccessStatusCode();

        string responseBody = await response.Content.ReadAsStringAsync();
        var todo = JsonConvert.DeserializeObject<List<Todo>>(responseBody);

        var tarefas = todo.Select(todo => new Tarefa
        {
            ID = todo.Id,
            Nome = todo.Title,
            Completa = todo.Completed
        }).ToList();

        return tarefas;
    }

  
}