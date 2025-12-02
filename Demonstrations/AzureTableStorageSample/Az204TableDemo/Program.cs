using System.Xml;
using Azure.Data.Tables;

string connectionString = "DefaultEndpointsProtocol=https;AccountName=stgaccountdev001;AccountKey=n3MkLy3IH/VVd5r4xKSJVjfI7MCSl2e0CDok+eF0TAuyXG/L2khTpV5DfWHZZy001+sCSX7N+dCF+AStFqXSug==;EndpointSuffix=core.windows.net";
string tableName = "Alunos";

var tableClient = new TableClient(connectionString, tableName);

tableClient.CreateIfNotExists();

var aluno = new TableEntity("TurmaA", Guid.NewGuid().ToString())
{
    {"Nome", "Maria"},
    {"Nota", 4}
};

tableClient.AddEntity(aluno);
Console.WriteLine("Aluno inserido com sucesso!!");

//var entity = tableClient.GetEntity<TableEntity>("TurmaA", aluno.RowKey);
//Console.WriteLine($"Aluno encontrado {entity.Value["Nome"]} - Nota {entity.Value["Nota"]}");

/*await foreach(var entity in tableClient.QueryAsync<TableEntity>(e => e.PartitionKey == "TurmaA"))
{
    Console.WriteLine($"Aluno encontrado {entity["Nome"]} - Nota {entity["Nota"]}");
}*/

await foreach(var entity in tableClient.QueryAsync<TableEntity>(e => (int)e["Nota"] > 5))
{
    Console.WriteLine($"Aluno encontrado {entity["Nome"]} - Nota {entity["Nota"]}");
}

Console.ReadLine();

