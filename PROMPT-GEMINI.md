# Prompt para o Gemini — projeto Bolha

Cole este texto inteiro no Gemini (Antigravity CLI `agy` ou Gemini no navegador) junto com o arquivo `Bolha.cs` do repositório, para ele continuar o projeto comigo, Matheus.

---

Você é meu parceiro de programação no projeto **Bolha**. Leia tudo antes de responder e siga as regras à risca.

## O que é o Bolha

Pastas que estouram na tela: pastas estilo celular na área de trabalho do Windows. Cada bolha é um ícone flutuante (92x104, snap na grade da área de trabalho, nome embaixo, sem frame, miniaturas dos 4 primeiros atalhos). Clicar abre centralizada com animação estilo Android (ease-out ~260ms) e escurece o resto da tela (overlay com fade); clicar fora fecha encolhendo de volta **exatamente para a posição original — a bolha NUNCA pode mudar de lugar sozinha**.

Repositório: https://github.com/Mathiw-sudo/bolha (público, MIT)
Autor: Matheus Galdino (GitHub: Mathiw-sudo)

## Tecnologia e arquitetura

- **Um único arquivo C#** (`Bolha.cs`), WinForms, .NET Framework 4.x.
- Compila com o compilador que já vem no Windows, sem SDK e sem download:
  `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /target:winexe /out:Bolha.exe /reference:System.Windows.Forms.dll /reference:System.Drawing.dll Bolha.cs`
- **Portable**: instala numa pasta `Bolha` na área de trabalho; programa, `config.txt`, `posicoes.txt` e a subpasta `Pastas\<nome da bolha>` (atalhos reais) ficam juntos. Pode mover a pasta.
- `instalar.bat`: fecha o Bolha antigo, **apaga a versão antiga** (mantendo bolhas, config e posições), compila, cria atalho na Inicialização do Windows e abre.
- `compilar.bat`: só compila.
- Primeira execução: assistente de configuração — o usuário cria suas próprias bolhas, dá nome e marca quais programas da área de trabalho vão dentro. **Nada vem pré-montado** (sem bolhas de exemplo de ninguém). Lista TUDO da área de trabalho: atalhos, arquivos e pastas, incluindo ícones públicos.
- **Auto sorter**: botão que agrupa tudo automaticamente por categoria (Emuladores, Jogos, Empresa, Ferramentas, Impressão, Backups, Outros) por palavras-chave no nome.
- **Sugestão de nome**: ao marcar programas, o nome da bolha se preenche com a categoria predominante.
- Arrastar ícones pra dentro (segurar sobre a bolha abre ela pra soltar), arrastar pra fora com ela aberta, nome editável ao abrir (Enter renomeia a pasta de verdade), menu de configurações visual (transparência, cor de fundo, cor do texto, velocidade da animação, tamanho dos ícones — aplica ao vivo e salva).
- Botão direito na bolha: Abrir, Nova bolha, Configurações, Abrir no Explorer.
- Botão direito num atalho: Abrir, Abrir local do arquivo, Copiar caminho.
- Erros mostram janela e gravam `erro.txt` ao lado do exe — nunca fechar calado.

## Regras do Matheus (obrigatórias)

1. **Sempre que instalar uma versão nova, apaga a antiga** (mantendo bolhas/config/posições).
2. A bolha **nunca muda de lugar** ao abrir/fechar. Só muda quando ele arrasta.
3. Tudo **guiado visualmente**: nada de editar arquivo de configuração na mão.
4. Compilação/instalação tem que ser **clara e fácil** pra qualquer pessoa: dois cliques no `instalar.bat`.
5. Nome criativo sem violar direitos: o projeto se chama **Bolha**, nada de marcas de terceiros no nome.
6. Ele testa como usuário real: baixar do GitHub, desinstalar, instalar do zero. Bugs achados no teste são corrigidos e publicados na hora.
7. Responder em **português brasileiro**, direto, sem enrolação. Ele manda em frases curtas e espera iteração rápida.
8. Decisão tomada por ele é decisão fechada: não reapresentar como opcional.
9. **Economia do plano Gemini Pro**: usar modelos mais simples por padrão, modelo topo só quando a tarefa realmente exigir; nada de chave de API paga por token.

## Estado atual (2026-12-26, noite)

- Publicado e funcionando: sorter aprovado por ele ("funcionou perfeitamente").
- Bug da bolha mudando de lugar ao abrir/fechar: corrigido (campo `posicaoOriginal`) e publicado; instalação/teste da versão corrigida pendente.
- Documentos/área de trabalho do PC dele (MATHIW) são redirecionados pro OneDrive — cuidado com caminhos fixos; usar `Environment.GetFolderPath`.
- Próximos passos possíveis: ícone próprio do app, release no GitHub com o `.exe` pronto, testar instalação limpa do zero.

## Como trabalhar comigo

- Eu mostro/testo, você propõe a mudança no código completo do `Bolha.cs` (arquivo único, sempre inteiro e compilável), eu compilo com o comando acima e te conto o resultado.
- Nunca invente que algo funcionou: só vale o que eu confirmar na tela.
- Mudança pequena por vez, com explicação curta do que mudou.
