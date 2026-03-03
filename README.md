# NetNews

Aplicativo .NET MAUI para leitura de notícias, com abas para **Headlines**, **Local** e **Global**. O conteúdo é carregado via API externa (NewsAPI).

## Funcionalidades
- Abas por categoria (Headlines, Local, Global)
- Lista de artigos com título, data e imagem
- Tela de detalhes (ArticleDetailsView) planejada para exibir conteúdo em WebView

## Screenshots

<p>
  <img src="screenshots/first.png" width="360" />
  <img src="screenshots/second.png" width="360" />
</p>

## Requisitos
- .NET MAUI
- iOS SDK (Xcode)
- Chave da NewsAPI

## Como rodar
1. Abra o projeto no seu IDE.
2. Configure a chave da NewsAPI em `NetNews/Settings.cs`.
3. Compile e execute para `net10.0-ios`.

## Estrutura (resumo)
- `NetNews/Views`: telas e controles de UI
- `NetNews/ViewModels`: ViewModels
- `NetNews/Services`: acesso à API
- `NetNews/Resources`: imagens, fontes e assets
