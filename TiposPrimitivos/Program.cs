Console.Clear();

string nome = "Emerson";
string nomeDoMeio = "Matos";
string ultimoNome = "Oliveira";
string nomeCompleto = "Emerson Matos Oliveira";
char sexo = 'M';
int idade = 41;
bool casado = true;

idade = 39;
idade += 2; 

string resultado = Convert.ToString(idade) + " - " + nome;

var solteiro = !casado; // false
var maiorDeIdade = true;
var menorDeIdade = false;
var cidade = "Sertãozinho";
var cadastroAtivo = true;
var cadastroInativo = !true;

//idade += "1"; -- Ilegal 

Console.WriteLine($"Nome: {nome}");
Console.WriteLine($"Nome do meio: {nomeDoMeio}");
Console.WriteLine($"Ultimo nome: {ultimoNome}");
Console.WriteLine($"Nome completo: {nomeCompleto}");
Console.WriteLine($"Nome completo concatenado: {nome} {nomeDoMeio} {ultimoNome}");
Console.WriteLine($"Sexo: {sexo}");
Console.WriteLine($"Idade: {idade}");
Console.WriteLine($"Casado: {casado}");
Console.WriteLine($"Solteiro: {solteiro}");
Console.WriteLine($"Maior de idade: {maiorDeIdade}");
Console.WriteLine($"Menor de idade: {menorDeIdade}");
Console.WriteLine($"Cidade: {cidade}");
Console.WriteLine($"Cadastro ativo: {cadastroAtivo}");
Console.WriteLine($"Cadastro inativo: {cadastroInativo}");
Console.WriteLine($"Resultado: {resultado}");
Console.WriteLine("--------------------------------");

var dadoConvertido = Convert.ToString(idade); 
Console.WriteLine($"Dado convertido: {dadoConvertido} é uma string");