// Cria o construtor da aplicacao web configurando os servicos padroes
var builder = WebApplication.CreateBuilder(args);

// Adiciona o suporte para Controllers com as Views do padrao MVC
builder.Services.AddControllersWithViews();

// Registra o servico de filmes como Singleton para manter os dados salvos na memoria
builder.Services.AddSingleton<gerenciadorfilmes.Services.IFilmeService, gerenciadorfilmes.Services.FilmeService>();

// Constroi a aplicacao com as configuracoes definidas acima
var app = builder.Build();

// Configura o tratamento de erros caso o ambiente nao seja de desenvolvimento
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Redireciona todas as requisicoes HTTP automaticamente para HTTPS seguro
app.UseHttpsRedirection();

// Permite o uso de arquivos estaticos como CSS, JavaScript e imagens da pasta wwwroot
app.UseStaticFiles();

// Ativa o sistema de roteamento para direcionar as URLs para os locais corretos
app.UseRouting();

// Ativa o sistema de autorizacao de usuarios na aplicacao
app.UseAuthorization();

// Define a rota padrao da aplicacao direcionando para a HomeController e acao Index
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Inicia a execucao da aplicacao web
app.Run();
