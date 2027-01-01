#!/usr/bin/env python3
"""Deixa o AI Smart Mask do VEGAS Pro 23 mais leve na precisão "High, slow".
Makes the VEGAS Pro 23 AI Smart Mask lighter at "High, slow" precision.

  mascara.py aplicar "PASTA_DO_VEGAS/App/models"   converte o modelo e guarda o original ao lado
  mascara.py voltar  "PASTA_DO_VEGAS/App/models"   devolve o original

Precisa de / requires: pip install onnx onnxruntime numpy   (o instalar.py já cuida disso / instalar.py does it for you)

O modelo original usa números de 32 bits e pede cerca de 7 GB da placa de vídeo. Este programa fixa o
tamanho interno da imagem, resolve de uma vez as contas de formato e passa os 32 blocos para 16 bits.
O trecho final ("neck") eleva valores ao quadrado, passa de 65504 e por isso continua em 32 bits.
"""
import os, shutil, sys, tempfile
NOME, PESOS = 'sam_encoder_high.onnx', 'sam_encoder_data.bin'


def converte(origem, destino, tmp):
    import numpy as np, onnx, onnxruntime as ort
    from onnx import TensorProto as T, helper, numpy_helper
    # 1. tamanho fixo de 1024 x 1024 logo depois do preenchimento da imagem
    m = onnx.load(f'{origem}/{NOME}', load_external_data=False); g = m.graph
    i, n = next((i, n) for i, n in enumerate(g.node) if n.name == '/Unsqueeze_4')
    o = n.output[0]; n.output[0] = o + '_livre'
    g.initializer.append(numpy_helper.from_array(np.array([1, 3, 1024, 1024], np.int64), 'forma_fixa'))
    g.node.insert(i + 1, helper.make_node('Reshape', [o + '_livre', 'forma_fixa'], [o], name='FormaFixa'))
    # o onnxruntime recusa atalho para fora da pasta: liga o mesmo arquivo, ou copia se o disco não deixar
    try: os.link(f'{origem}/{PESOS}', f'{tmp}/{PESOS}')
    except OSError: shutil.copyfile(f'{origem}/{PESOS}', f'{tmp}/{PESOS}')
    onnx.save(m, f'{tmp}/fixo.onnx')
    s = ort.SessionOptions(); s.graph_optimization_level = ort.GraphOptimizationLevel.ORT_ENABLE_BASIC
    s.optimized_model_filepath = f'{tmp}/plano.onnx'; s.intra_op_num_threads = 2
    s.add_session_config_entry('session.optimized_model_external_initializers_file_name', 'plano.bin')
    s.add_session_config_entry('session.optimized_model_external_initializers_min_size_in_bytes', '1024')
    ort.InferenceSession(f'{tmp}/fixo.onnx', s, providers=['CPUExecutionProvider'])
    # 2. blocos em 16 bits, entrada e trecho final em 32
    m = onnx.load(f'{tmp}/plano.onnx'); g = m.graph; nos = list(g.node)
    i0 = next(i for i, n in enumerate(nos) if n.name == 'FormaFixa'); iN = next(i for i, n in enumerate(nos) if i > i0 and 'neck' in n.name)
    antes, blocos, fim = nos[:i0 + 1], nos[i0 + 1:iN], nos[iN:]
    usa = lambda ns: {x for n in ns for x in n.input}
    so16 = usa(blocos) - usa(antes) - usa(fim)
    if any(n.op_type in ('Cast', 'Constant', 'ConstantOfShape') for n in blocos): sys.exit('Modelo diferente do esperado. Nada foi trocado.')
    for t in g.initializer:
        if t.data_type == T.FLOAT and t.name in usa(blocos):
            if t.name not in so16: sys.exit('Modelo diferente do esperado. Nada foi trocado.')
            t.CopyFrom(numpy_helper.from_array(numpy_helper.to_array(t).astype(np.float16), t.name))
    o = antes[-1].output[0]; antes[-1].output[0] = o + '_32'
    ida = helper.make_node('Cast', [o + '_32'], [o], to=T.FLOAT16, name='Para16')
    feitos = {x for n in blocos for x in n.output}; volta = {}
    for n in fim:
        for k, x in enumerate(n.input):
            if x in feitos:
                volta.setdefault(x, helper.make_node('Cast', [x], [x + '_32'], to=T.FLOAT, name=f'Para32_{len(volta)}')); n.input[k] = x + '_32'
    del g.node[:]; g.node.extend(antes + [ida] + blocos + list(volta.values()) + fim); del g.value_info[:]
    op = [x for x in m.opset_import if x.domain in {n.domain for n in g.node} | {''}]; del m.opset_import[:]; m.opset_import.extend(op); m.ir_version = 8
    onnx.save(m, f'{destino}/{NOME}.novo', save_as_external_data=True, all_tensors_to_one_file=True, location=PESOS + '.novo', size_threshold=1024)
    # o modelo aponta para o arquivo de pesos pelo nome definitivo
    m = onnx.load(f'{destino}/{NOME}.novo', load_external_data=False)
    for t in m.graph.initializer:
        for e in t.external_data:
            if e.key == 'location': e.value = PESOS
    onnx.save(m, f'{destino}/{NOME}.novo')


def main():
    if len(sys.argv) != 3 or sys.argv[1] not in ('aplicar', 'voltar'): sys.exit(__doc__)
    d = sys.argv[2]; g = {x: f'{d}/{x}' for x in (NOME, PESOS)}
    tem = all(os.path.exists(x + '.original') for x in g.values())
    if sys.argv[1] == 'voltar':
        if not tem: sys.exit('Nada para desfazer.')
        for x in g.values(): os.replace(x + '.original', x)
        print('Modelo original de volta.'); return
    if os.path.getsize(g[PESOS]) < 2_000_000_000: sys.exit('O modelo leve já está instalado.')
    for x in g.values():
        if os.path.exists(x + '.novo'): os.remove(x + '.novo')
    with tempfile.TemporaryDirectory(dir=d) as t: converte(d, d, t)
    for x in g.values(): os.replace(x, x + '.original'); os.replace(x + '.novo', x)
    print('Modelo leve instalado. O original ficou guardado com o final .original')


if __name__ == '__main__': main()
