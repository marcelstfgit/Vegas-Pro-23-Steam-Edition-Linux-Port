# VEGAS Pro 23 Steam Edition no Linux

[English](README.md) · **Português (Brasil)**

[![Eclipse, uma prévia de montagem com quatro planos para o projeto VEGAS Pro 23 no Linux](preview.pt-BR.jpg)](https://github.com/marcelstfgit/Vegas-Pro-23-Steam-Edition-Linux-Port/raw/refs/heads/main/VEGAS.html)

**[Baixar a prévia interativa](https://github.com/marcelstfgit/Vegas-Pro-23-Steam-Edition-Linux-Port/raw/refs/heads/main/VEGAS.html)** · [Resultados](#resultados) · [Patches do Wine](consertos/README.pt-BR.md) · [Problemas conhecidos](consertos/README.pt-BR.md#problemas-conhecidos)

O projeto adapta o Wine do Proton para rodar o [VEGAS Pro 23 Steam Edition](https://store.steampowered.com/app/4006040/) no Linux. Os ajustes tratam da janela do editor, da integração com o Dolphin do KDE, de travamentos na edição, de efeitos via OpenCL e da reprodução após exportar.

**Em desenvolvimento.** É preciso ter o VEGAS na Steam. O repositório reúne patches, fontes modificados do Wine, scripts de compilação e testes. Um instalador coloca tudo no lugar. Nenhum arquivo do VEGAS é distribuído aqui.

## Instalação

É preciso ter uma placa NVIDIA com o driver e o pacote OpenCL, a Steam instalada como pacote nativo, Python 3.10 ou mais novo e o `cabextract`.

1. Na Steam, instale o VEGAS Pro 23 e o **Proton 11.0** (Biblioteca › Ferramentas).
2. Em VEGAS Pro 23 › Propriedades › Compatibilidade, escolha **Proton 11.0** e abra o VEGAS uma vez. É nessa hora que a Steam roda a instalação dele. O editor pode fechar com erro, e isso é esperado. Se ficar aberto, feche.
3. Rode o instalador:

```sh
git clone https://github.com/marcelstfgit/Vegas-Pro-23-Steam-Edition-Linux-Port.git
cd Vegas-Pro-23-Steam-Edition-Linux-Port
./instalar.py
```

4. Reinicie a Steam e troque a compatibilidade para **Proton Vegas**.

A etapa do .NET leva alguns minutos e baixa cerca de 120 MB da Microsoft.

O instalador copia o seu Proton 11.0-3 e troca nove arquivos do Wine na cópia. O Proton original fica como está. Na pasta do Windows usada pelo VEGAS, ele instala o .NET 4.8 da Microsoft, o ajuste de assinatura e as bibliotecas de vídeo da NVIDIA, e repete o registro que a Steam roda ao instalar o VEGAS. Também converte o modelo do AI Smart Mask para gastar menos memória de vídeo e guarda o arquivo original.

| Comando | O que faz |
| --- | --- |
| `./instalar.py --verificar` | Confere a instalação sem mudar nada |
| `./instalar.py --remover` | Remove a cópia do Proton e devolve o modelo original do AI Smart Mask |
| `./instalar.py --pastas` | Também liga Área de trabalho, Documentos, Downloads e as pastas de mídia do VEGAS às suas pastas do Linux |
| `./instalar.py --sem-mascara` | Não converte o AI Smart Mask |

Rode de novo depois que a Steam atualizar ou verificar o VEGAS. O instalador foi testado em um computador, com Bazzite e GeForce RTX 3060. O VEGAS abriu pela instalação nova e completou uma rodada automática de edição com efeitos na placa de vídeo. Steam em Flatpak, placas AMD e Intel ainda não foram testadas.

## Prévia de 16 segundos

Baixe **VEGAS.html**, abra no navegador e selecione **PT-BR** no topo. Escolha um trecho ou arraste o cursor para comparar o plano geral, o corte, a fusão e a mudança de cor. A barra de espaço reproduz ou pausa a cena. A prévia funciona sem internet.

A cena *Eclipse* demonstra uma montagem no navegador. Os resultados abaixo vêm de testes separados no editor.

## Resultados

Os testes de 31 de dezembro de 2026 usaram Bazzite, KDE, GeForce RTX 3060 com 12 GB de memória de vídeo e uma versão personalizada do Proton 11.0-3.

| Teste | Resultado observado |
| --- | --- |
| Inicialização | A janela principal apareceu em **24 de 24** tentativas após o ajuste. Antes, ficava oculta em 3 de 24. |
| Edição | A primeira execução da rodada 10 incluiu 15 ciclos de reprodução e parada, 20 aplicações da mesma transição e 20 operações de corte e exclusão. |
| Arquivos | No sistema de teste, foi possível abrir projetos `.veg` pelo Dolphin e localizar a mídia na pasta a partir do VEGAS. |
| Efeitos | Duas execuções da rodada 10 chegaram ao fim. A terceira travou em Motion Blur. O teste isolado de Z-Depth registrou erro. |
| Testes de travamento | Passaram **6 de 6** repetições da troca de efeitos e **57 de 57** combinações de transições e efeitos de vídeo e áudio durante a reprodução. |
| Reprodução após exportar | Sem microfone, o vídeo voltou a tocar em todas as tentativas após exportar áudio e vídeo com o ajuste. Sem o ajuste, falhou em todas. Falta testar com o microfone ligado. |

O AI Smart Mask em alta precisão precisa da conversão do modelo, feita pelo instalador. As [notas técnicas](consertos/README.pt-BR.md) explicam cada alteração e a origem dos três bloqueios.

## Arquivos do projeto

| Pasta | Conteúdo |
| --- | --- |
| [instalar.py](instalar.py) | Instalador. Os arquivos compilados do Wine ficam em [pacote/](pacote/) |
| [consertos/](consertos/README.pt-BR.md) | Seis patches do Wine, resultados de testes e limitações |
| [fontes/](fontes/) | Arquivos do Wine modificados para decodificação de vídeo na NVIDIA e tratamento de texto |
| [construir/](construir/) | Scripts de compilação do contêiner Fedora de referência |
| [testes/](testes/) | Reprodução dos travamentos e testes automatizados do editor |
| [docs/](docs/) | Código da prévia interativa |

Para editar a prévia, abra [docs/index.html](docs/index.html) localmente. Depois de alterar os arquivos, rode `python3 empacotar.py` na raiz do repositório para gerar novamente o HTML autônomo.

Esta é uma iniciativa independente de compatibilidade. Os patches e os fontes derivados do Wine seguem a [LGPL 2.1 ou posterior](consertos/LICENCA-LGPL-2.1.txt). A prévia inclui a fonte [Inter sob a licença SIL Open Font License 1.1](docs/assets/Inter-OFL.txt).
