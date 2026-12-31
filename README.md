# VEGAS Pro 23 no Linux · Steam Edition

[![Eclipse. Apresentação do projeto VEGAS Pro 23 no Linux com uma linha do tempo de quatro planos.](preview.jpg)](https://github.com/marcelstfgit/Vegas-Pro-23-Steam-Edition-Linux-Port/raw/refs/heads/main/VEGAS.html)

**[Baixar a apresentação interativa](https://github.com/marcelstfgit/Vegas-Pro-23-Steam-Edition-Linux-Port/raw/refs/heads/main/VEGAS.html)** · [Resultados](#resultados) · [Arquivos da apresentação](docs/)

O projeto acompanha uma pergunta prática. Dá para abrir um projeto do VEGAS Pro 23 pelo Dolphin, editar o vídeo e voltar ao trabalho depois de trocar de janela no Linux?

A edição da Steam roda em testes no Bazzite com uma GeForce RTX 3060 e uma versão personalizada do Proton 11.0-3. A compatibilidade ainda está em desenvolvimento.

## Prévia de 16 segundos

Abra o arquivo **VEGAS.html** no navegador. A cena *Eclipse* tem quatro trechos. Selecione um deles ou arraste o cursor para comparar o plano geral, o corte, a fusão e a mudança de cor. A barra de espaço controla a reprodução. A prévia funciona sem internet.

A cena ilustra a montagem no navegador. Os testes abaixo foram executados no editor.

## Resultados

| Teste local | Resultado observado em 31/12/2026 |
| --- | --- |
| Abertura do editor | A janela principal ficou visível em **24 de 24** tentativas após o ajuste. Antes, ficava oculta em 3 de 24. |
| Reprodução | 15 ciclos de reproduzir e parar na primeira execução da rodada 10. |
| Linha do tempo | 20 aplicações da mesma transição e 20 operações de corte e exclusão nessa execução. |
| Dolphin | Abertura de projetos `.veg` e localização da mídia na pasta configuradas no sistema de teste. |
| Efeitos | Duas execuções completas na rodada 10. A terceira travou em Motion Blur. O teste isolado de Z-Depth registrou erro. |

## Sobre o projeto

Iniciativa independente para quem já tem o [VEGAS Pro 23 Steam Edition](https://store.steampowered.com/app/4006040/). Esta publicação contém a apresentação e o registro dos testes. O aplicativo, os instaladores e os arquivos da Steam ficam fora do repositório.

Para editar a apresentação, abra [docs/index.html](docs/index.html) na cópia local. Depois de uma alteração, rode `python3 empacotar.py` na raiz para gerar o arquivo único. A fonte [Inter](docs/assets/Inter-OFL.txt) acompanha a página sob a licença SIL Open Font License 1.1.
