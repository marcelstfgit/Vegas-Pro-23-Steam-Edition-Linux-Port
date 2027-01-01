# Consertos do VEGAS Pro 23 no Linux

[English](README.md) · **Português (Brasil)** · [Início](../README.pt-BR.md)

Alterações feitas sobre o Wine do Proton 11.0-3 (`proton-wine-11.0-3`, commit `957ac7c` de [ValveSoftware/wine](https://github.com/ValveSoftware/wine)). Nenhum arquivo do VEGAS faz parte deste repositório.

| Arquivo | O que resolve |
| --- | --- |
| [`01-uso-igual-ao-windows.patch`](01-uso-igual-ao-windows.patch) | Janela preta ao abrir, janela principal que não aparecia, arrastar arquivos do Dolphin, acentos nos nomes e abrir a pasta no gerenciador do Linux. |
| [`02-travas-do-vegas.patch`](02-travas-do-vegas.patch) | Queda com imagem vazia em uma transição, memória de efeito usada depois de apagada e duas esperas em cruz que congelavam o programa. |
| [`03-opencl-placa-de-video.patch`](03-opencl-placa-de-video.patch) | Efeitos na placa de vídeo pelo OpenCL e aviso de fim de tarefa (`clSetEventCallback`). |
| [`04-tocar-depois-de-exportar.patch`](04-tocar-depois-de-exportar.patch) | Sem microfone no computador, o VEGAS não tocava mais depois de exportar som ou vídeo. |
| `../fontes/nvcuda`, `../fontes/msvcrt` | Fontes alterados para decodificar vídeo na placa e para uma função de texto que faltava. |

## As duas esperas em cruz

1. A tela principal segura o projeto e espera um efeito. O efeito tenta pegar o projeto 10 mil vezes, a cada 10 ms, e o VEGAS congela por 100 segundos. O trecho aparece 159 vezes no `vegas230.exe` da versão 23.0, compilação 302.
2. Um fio segura a memória de imagens e espera a placa de vídeo. Outro segura a placa e espera a memória de imagens. O congelamento não termina.

O conserto só age quando a espera sem saída é certa. Ele vale apenas para o processo `vegas230.exe`.

## Tocar depois de exportar

Em um computador sem microfone, o Wine ainda oferecia a entrada "PulseAudio Input". Depois de exportar, o VEGAS tentava reabrir essa entrada, recebia um erro e deixava todo o som fechado. O aviso era "An error occurred while starting playback. The request is not enabled for this device.". Com o patch, o Wine só oferece essa entrada quando existe um microfone. Este patch vale para qualquer programa que use o mesmo Proton.

## Testes em 31/12/2026

Bazzite, KDE, GeForce RTX 3060 de 12 GB, em uma cópia do programa.

| Teste | Resultado |
| --- | --- |
| Travas provocadas de propósito (`testes/prova.c`) | Desfeitas em cerca de 0,5 s. Sem o conserto, a primeira vai até o fim do prazo e a segunda não termina. |
| Congelamento ao trocar efeitos | 6 de 6 repetições sem travar |
| Misturas de transições, efeitos de vídeo e de áudio com o vídeo tocando | 57 de 57 |
| Sequência que travava em 3 de 4 vezes | Passou em todas as repetições |
| Tocar depois de exportar som e vídeo, sem microfone | Tocou em todas as tentativas. Sem o patch, falhou em todas. Não foi testado com microfone ligado. |

## Problemas conhecidos

- O AI Smart Mask na precisão alta pode fechar o VEGAS. Ele pede cerca de 8 GB da placa de vídeo. Acontece também sem estes consertos.
- A proteção contra a imagem vazia não chegou a ser acionada nos testes, embora a queda não tenha voltado.
- Ainda não há instalador para outros computadores. Os ajustes de assinatura (`wintrust`), .NET 4.8 e NVDEC usados nesta máquina ainda não estão documentados aqui.

## Compilar

Os roteiros de `construir/` são os usados nesta máquina, dentro de um contêiner Fedora 45 com `mingw64-gcc`. Eles esperam o código do Wine em `/b/src`, com os patches aplicados por `git apply`, e a compilação em `/b/o`.

## Licença

Os patches e os fontes derivados do Wine seguem a LGPL 2.1 ou posterior, no arquivo [LICENCA-LGPL-2.1.txt](LICENCA-LGPL-2.1.txt).
