# 🫧 Bolha

**Pastas que estouram na tela.** Pastas estilo celular na área de trabalho do Windows: ícones flutuantes com miniaturas, que abrem centralizados com animação e escurecem o resto da tela — igual no celular.

![Windows](https://img.shields.io/badge/Windows-10%2F11-blue) ![Licença](https://img.shields.io/badge/licen%C3%A7a-MIT-green)

## O que ele faz

- Cada pasta vira um **ícone na área de trabalho**, com miniaturas dos 4 primeiros atalhos e o nome embaixo, igual a um ícone normal.
- **Clique** abre a pasta centralizada, com animação estilo Android e fade no resto da área de trabalho. Clique fora fecha.
- **Arrastar** move a pasta como um ícone, com **snap na grade** da área de trabalho. A posição fica salva.
- **Arrastar ícones pra dentro**: solte um atalho sobre a pasta, ou segure sobre ela — ela abre pra você soltar dentro.
- **Arrastar pra fora**: com a pasta aberta, arraste um ícone pra fora e ele volta pra área de trabalho.
- **Nome editável**: abra a pasta, clique no nome, digite e aperte Enter.
- **Configurações visuais**: botão direito numa pasta → Configurações. Transparência, cor de fundo, cor do texto, velocidade da animação e tamanho dos ícones, tudo aplicando ao vivo e salvo automaticamente.
- Botão direito num atalho: Abrir, Abrir local do arquivo, Copiar caminho.

Os atalhos são arquivos reais: ficam em `Documentos\Bolha\Pastas\<nome da pasta>`. Nada é escondido do Windows.

## Instalação (fácil)

Você não precisa instalar nada além do próprio Windows — o compilador já vem com ele.

1. Baixe este repositório (botão verde **Code → Download ZIP**) e extraia onde quiser.
2. Dê dois cliques em **`instalar.bat`**.
   - Ele compila o programa, cria as pastas de exemplo (Emuladores, Jogos, Ferramentas, Empresa) em `Documentos\Bolha\Pastas` e coloca o app pra **iniciar junto com o Windows**.
3. Pronto: as pastas aparecem na área de trabalho. Arraste atalhos pra dentro delas.

> O Windows pode mostrar um aviso do SmartScreen na primeira vez ("O Windows protegeu o computador"). Clique em **Mais informações → Executar assim mesmo**. Isso acontece porque o programa foi compilado no seu próprio PC e não tem assinatura digital de empresa.

## Só compilar (sem instalar)

Dê dois cliques em **`compilar.bat`**. Ele gera o `Bolha.exe` na mesma pasta, usando o compilador C# que já vem no Windows (`C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe`). Nenhum download, nenhum SDK.

Equivalente manual no PowerShell:

```powershell
& "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /target:winexe /out:Bolha.exe /reference:System.Windows.Forms.dll /reference:System.Drawing.dll Bolha.cs
```

## Como usar

| Ação | Como |
|---|---|
| Abrir/fechar pasta | Clique no ícone / clique fora |
| Mover pasta | Arrastar (encaixa na grade ao soltar) |
| Colocar atalho dentro | Arrastar o atalho sobre a pasta (segurar abre a pasta) |
| Tirar atalho | Abrir a pasta e arrastar o ícone pra fora |
| Renomear | Abrir, clicar no nome, digitar, Enter |
| Nova pasta | Criar uma subpasta em `Documentos\Bolha\Pastas` e reiniciar o app |
| Configurações | Botão direito na pasta → Configurações |
| Fechar o app | Gerenciador de Tarefas → Bolha → Finalizar tarefa |

## Desinstalar

1. Apague o atalho `Bolha` da pasta de Inicialização (`Win+R` → `shell:startup`).
2. Feche o app pelo Gerenciador de Tarefas.
3. Apague a pasta do programa. Seus atalhos continuam em `Documentos\Bolha\Pastas` — apague também se quiser.

## Requisitos

- Windows 10 ou 11 (64 bits)
- .NET Framework 4.x (já vem no Windows)

## Licença

MIT — use, copie e modifique à vontade.
