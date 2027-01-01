# Consertos do VEGAS Pro 23 no Linux

[English](README.md) · **Português (Brasil)** · [Início](../README.pt-BR.md)

Alterações feitas sobre o Wine do Proton 11.0-3 (`proton-wine-11.0-3`, commit `957ac7c` de [ValveSoftware/wine](https://github.com/ValveSoftware/wine)). Nenhum arquivo do VEGAS faz parte deste repositório.

| Arquivo | O que resolve |
| --- | --- |
| [`01-uso-igual-ao-windows.patch`](01-uso-igual-ao-windows.patch) | Janela preta ao abrir, janela principal que não aparecia, arrastar arquivos do Dolphin, acentos nos nomes e abrir a pasta no gerenciador do Linux. |
| [`02-travas-do-vegas.patch`](02-travas-do-vegas.patch) | Queda com imagem vazia em uma transição, memória de efeito usada depois de apagada e três esperas sem saída que congelavam o programa. |
| [`03-opencl-placa-de-video.patch`](03-opencl-placa-de-video.patch) | Efeitos na placa de vídeo pelo OpenCL e aviso de fim de tarefa (`clSetEventCallback`). |
| [`04-tocar-depois-de-exportar.patch`](04-tocar-depois-de-exportar.patch) | Sem microfone no computador, o VEGAS não tocava mais depois de exportar som ou vídeo. |
| [`05-nome-ao-salvar.patch`](05-nome-ao-salvar.patch) | A janela Salvar como abria com o cursor em "Copy media with project" e o nome digitado não aparecia. Agora o cursor começa no nome do arquivo. |
| [`06-assinatura-dos-plugins.patch`](06-assinatura-dos-plugins.patch) | O VEGAS confere a segunda assinatura dos plugins e parava com o erro -57. Agora o Wine encontra o certificado dessa assinatura. |
| [`mascara.py`](../fontes/mascara/mascara.py) | AI Smart Mask na precisão alta, que derrubava o VEGAS em uma placa de 12 GB. |
| `../fontes/nvcuda`, `../fontes/msvcrt` | Fontes alterados para decodificar vídeo na placa e para uma função de texto que faltava. |

## As três esperas sem saída

1. A tela principal segura o projeto e espera um efeito. O efeito tenta pegar o projeto 10 mil vezes, a cada 10 ms, e o VEGAS congela por 100 segundos. O trecho aparece 159 vezes no `vegas230.exe` da versão 23.0, compilação 302.
2. Um fio segura a memória de imagens e espera a placa de vídeo. Outro segura a placa e espera a memória de imagens. O congelamento não termina.
3. O fio da prévia fica com a placa enquanto espera um quadro. O fio que lê esse quadro precisa da mesma placa. Ao trocar de projeto, o VEGAS espera a prévia para sempre.

O conserto só age quando a espera sem saída é certa. Ele vale apenas para o processo `vegas230.exe`.

## Tocar depois de exportar

Em um computador sem microfone, o Wine ainda oferecia a entrada "PulseAudio Input". Depois de exportar, o VEGAS tentava reabrir essa entrada, recebia um erro e deixava todo o som fechado. O aviso era "An error occurred while starting playback. The request is not enabled for this device.". Com o patch, o Wine só oferece essa entrada quando existe um microfone. Este patch vale para qualquer programa que use o mesmo Proton.

## AI Smart Mask na precisão alta

A precisão alta é o padrão do efeito. O modelo dela usa números de 32 bits e pede cerca de 7 GB da placa, além do que o programa já usa. O [`mascara.py`](../fontes/mascara/mascara.py) converte o modelo que já vem na sua cópia do VEGAS e guarda o original ao lado. Ele fixa o tamanho interno da imagem, resolve as contas de formato uma vez só e passa os 32 blocos para 16 bits. O trecho final eleva valores ao quadrado, passa do limite de 16 bits e continua em 32.

```
pip install onnx onnxruntime numpy
python3 fontes/mascara/mascara.py aplicar "PASTA_DO_VEGAS/App/models"
python3 fontes/mascara/mascara.py voltar  "PASTA_DO_VEGAS/App/models"   # desfaz
```

Em 48 cliques sobre 4 imagens, a máscara coincidiu com a do modelo original em 99,97% na mediana e 99,1% no pior caso. Cada imagem levou cerca de 30% menos tempo na placa.

## Testes em 31/12/2026

Bazzite, KDE, GeForce RTX 3060 de 12 GB, em uma cópia do programa.

| Teste | Resultado |
| --- | --- |
| Travas provocadas de propósito (`testes/prova.c`) | Desfeitas em cerca de 0,5 s. Sem o conserto, a primeira vai até o fim do prazo e a segunda não termina. |
| Placa presa de propósito pelo fio da prévia | Sem o conserto, o VEGAS congela. Com ele, abriu 26 de 26 projetos novos e a maior parada foi de 1 segundo. |
| Edição com mouse e teclado | Cortar, apagar, desfazer, refazer, mover, puxar a borda, tocar, parar, arrastar mídia, efeito e transição, salvar e fechar. |
| AI Smart Mask, AI Auto Reframe, Color Match, LUT Filter, Scene Detection, Mesh Warp e Motion Tracker | Cada um usado pela própria janela, com resultado visível. |
| Congelamento ao trocar efeitos | 6 de 6 repetições sem travar |
| Misturas de transições, efeitos de vídeo e de áudio com o vídeo tocando | 57 de 57 |
| Sequência que travava em 3 de 4 vezes | Passou em todas as repetições |
| Tocar depois de exportar som e vídeo, sem microfone | Tocou em todas as tentativas. Sem o patch, falhou em todas. Não foi testado com microfone ligado. |

## Problemas conhecidos

- O AI Smart Mask na precisão alta ainda pode fechar o VEGAS se o modelo não for convertido com o `mascara.py`.
- O VEGAS guarda os quadros já desenhados na memória da placa e a enche em sessões longas. Ele solta essa memória quando falta espaço. Em um teste com 11,8 de 12 GB ocupados, o AI Smart Mask em alta precisão terminou e fez a máscara certa, mas a primeira análise levou cerca de 30 segundos em vez de 7.
- A proteção contra a imagem vazia não chegou a ser acionada nos testes, embora a queda não tenha voltado.
- O [instalador](../instalar.py) foi testado em um computador. Steam em Flatpak, placas AMD e Intel ainda não foram testadas.

## Compilar

Os roteiros de `construir/` são os usados nesta máquina, dentro de um contêiner Fedora 45 com `mingw64-gcc`. Eles esperam o código do Wine em `/b/src`, com os patches aplicados por `git apply`, e a compilação em `/b/o`.

## Licença

Os patches e os fontes derivados do Wine seguem a LGPL 2.1 ou posterior, no arquivo [LICENCA-LGPL-2.1.txt](LICENCA-LGPL-2.1.txt).
