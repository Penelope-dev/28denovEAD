// 1. Crie uma classe chamada Pessoa contendo os atributos


// using ead_28_de_nov;


// Pessoa p = new Pessoa();


// Console.WriteLine("Digite seu nome: ");
// p.Nome = Console.ReadLine();


// Console.WriteLine("Digite sua idade: ");
// p.Idade = int.Parse(Console.ReadLine());


// Console.WriteLine($"Seus dados: {p.ExibirDados()}");


// ------------------------------------------------------------


// 2. Classe com Operações


// using ead_28_de_nov;


// ContaBancaria conta = new ContaBancaria();


// Console.WriteLine("escreva o numero da sua conta bancaria: ");
// conta.NumeroConta = Console.ReadLine();


// Console.WriteLine("escreva o valor que deseja depositar: ");
// double dep = double.Parse(Console.ReadLine());
// conta.Depositar(dep);


// Console.WriteLine("digite o valor do seu saque: ");
// double saque = double.Parse(Console.ReadLine());
// conta.Sacar(saque);


// conta.ExibirSaldo();


// Console.WriteLine("operacoes concluidas! obrigada!");


// ------------------------------------------------------------


// 3. Classe com Métodos que Retornam Valores


// using ead_28_de_nov;


// Calculadora calculadora = new Calculadora();


// Console.WriteLine("digite o primeiro numero: ");
// int N1 = int.Parse(Console.ReadLine());


// Console.WriteLine("digite o segundo numero: ");
// int N2 = int.Parse(Console.ReadLine());


// Console.WriteLine("agora, digite uma das opcoes: ");
// Console.WriteLine("1 - Somar ");
// Console.WriteLine("2 - Subtrair");
// Console.WriteLine("3 - Multiplicar");
// Console.WriteLine("4 - Dividir");


// int escolha = int.Parse(Console.ReadLine());


// if (escolha == 1)
// {
//     Console.WriteLine($"o resultado da soma é: {calculadora.Somar(N1, N2)}");
// }
// else if (escolha == 2)
// {
//     Console.WriteLine($"o resultado da subtracao é: {calculadora.Subtrair(N1, N2)}");
// }
// else if (escolha == 3)
// {
//     Console.WriteLine($"o resultado da multiplicação é: {calculadora.Multiplicar(N1, N2)}");
// }
// else if (escolha == 4)
// {
//     Console.WriteLine($"o resultado da divisão é: {calculadora.Dividir(N1, N2)}");
// }


// ------------------------------------------------------------


// 4. Classe com Construtor


// using ead_28_de_nov;


// Produto produto = new Produto();


// Console.WriteLine("digite o nome o produto: ");
// string Nome = Console.ReadLine();


// Console.WriteLine("digite o seu preço: ");
// double Preco = double.Parse(Console.ReadLine());


// Console.WriteLine("digite a quantidade que quer: ");
// int Quantidade = int.Parse(Console.ReadLine());


// Console.WriteLine($"voce quer: {Nome}, {Quantidade} por R$ {produto.CalcularTotal(Quantidade, Preco)} no total ");


// ------------------------------------------------------------


// 5. Projeto Aplicado


using ead_28_de_nov;


Aluno aluno = new Aluno();


Console.WriteLine("digite o nome do aluno: ");
aluno.Nome = Console.ReadLine();


Console.WriteLine("digite a primeira nota do aluno: ");
aluno.Nota1 = double.Parse(Console.ReadLine());


Console.WriteLine("digite a segunda nota do aluno: ");
aluno.Nota2 = double.Parse(Console.ReadLine());


Console.WriteLine($"{aluno.VerificarSituacao()}");
