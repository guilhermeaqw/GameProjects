# GameProjects

Planejamento de jogos em português para Windows x64. Inclui biblioteca de projetos, roteiros, personagens com referências, tarefas, diagramas e quadros livres.

[Instalar a versão mais recente](https://github.com/guilhermeaqw/GameProjects/releases/latest/download/GameProjects-win-Setup.exe)

## Atualizações

O instalador configura o Velopack por usuário. Ao abrir o aplicativo e depois a cada 15 minutos, ele verifica os releases públicos do GitHub. Quando o download termina, o título da janela avisa que a atualização será aplicada na próxima abertura. Sem conexão, o editor continua disponível.

Cada push para main inicia o workflow Windows. A publicação ocorre se a compilação e o empacotamento concluírem com sucesso. Use branches separadas para mudanças que ainda não devem chegar aos usuários. Apenas colaboradores de confiança devem poder alterar main ou publicar releases. Os binários atuais não possuem certificado de assinatura de código.

## Dados

O aplicativo instalado lê a biblioteca local em %LOCALAPPDATA%\ProjetosStudio\projetos.json e mantém a gravação anterior em projetos.json.bak. As bibliotecas dos usuários não são enviadas ao GitHub. Use o menu do cartão para exportar uma cópia JSON. Em outro dispositivo, use Importar projeto.

A versão web/index.html funciona separadamente no navegador e não recebe atualizações automáticas. Para migrar do navegador, exporte cada projeto e importe pelo aplicativo.

## Desenvolvimento

No Windows, instale .NET SDK 8 e o runtime WebView2. A ferramenta vpk também pode exigir o SDK 10. A interface é autocontida em web/index.html. O host Windows fica em desktop/Program.cs.

    dotnet publish desktop/App.csproj -c Release -o dist
    dotnet tool install vpk --version 1.2.161 --tool-path tools
    ./tools/vpk.exe pack -u GameProjects -v 1.0.0 -p dist -e Projetos.exe -o Releases --packTitle Projetos --framework net8-x64-desktop,webview2 -r win-x64 --noPortable

Para testar uma atualização local, use um número menor que o do último release e instale o pacote. O executável avulso em dist serve para desenvolvimento e não instala atualizações.

Os projetos incluídos são exemplos de planejamento. O estudo de The Last of Us contém spoilers e não é oficial. Créditos e licenças das dependências estão no HTML e nos arquivos de licença.
