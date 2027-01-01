#!/usr/bin/python3 -Iu
# Fila autônoma de testes do VEGAS: roda sozinha, separa quebra nova de repetida e deixa relatorio.md
import os,re,sys,json,glob,time,shutil,hashlib,subprocess,datetime
H=os.path.expanduser('~'); K=H+'/.local/state/vegas23'; M=K+'/mesa'; S=M+'/saida'; W=K+'/proton-ensaio/files/lib/wine'
Q=M+'/quebras.json'; EST=M+'/estado.json'; REL=M+'/relatorio.md'; PARE=M+'/pare-fila'
PECAS=['x86_64-windows/ntdll.dll','x86_64-windows/comdlg32.dll','x86_64-windows/opencl.dll','x86_64-unix/opencl.so','x86_64-unix/winepulse.so']
longa=[(f'Rodada longa {a} a {a+9}',f'mistura {a} {a+9}',60) for a in range(17,67,10)]
PLANOS={'rapido':[('Tocar depois de exportar','tocar exporta2',60),('Congelamento 1','vaza',30),('Sequência da Squeeze','mistura 37 43',60)],
 'completo':[('Tocar depois de exportar','tocar exporta2',60),('AI Z-Depth','so AI Z-Depth',115),('AI Smart Mask','so AI Smart Mask 2.0',115)]+[(f'Congelamento {i}','vaza',30) for i in range(1,7)]+longa+[('Sequência da Squeeze','mistura 37 43',60)]}
def sh(*a,**k): return subprocess.run(a,capture_output=True,text=True,**k)
def ler(f):
    try: return open(f,encoding='utf-8',errors='replace').read().splitlines()
    except OSError: return []
def carrega(f,p):
    try: return json.load(open(f))
    except (OSError,ValueError): return p
def grava(f,t):
    open(f+'.tmp','w').write(t if isinstance(t,str) else json.dumps(t,ensure_ascii=False,indent=1)); os.replace(f+'.tmp',f)
copia=lambda: sh('pgrep','-f',r'^\./vegas230\.exe').stdout.split()
real=lambda: sh('pgrep','-f',r'^S:.*vegas230\.exe').stdout.split()
def placa(): return 'None' in ''.join(l for l in sh('nvidia-smi','-q').stdout.splitlines() if 'Recovery Action' in l)
def livre():
    a,b=sh('nvidia-smi','--query-gpu=memory.free,memory.total','--format=csv,noheader,nounits').stdout.split(','); return int(a)
def hashes(): return {p:hashlib.sha256(open(W+'/'+p,'rb').read()).hexdigest() for p in PECAS}
E=dict(plano='',inicio='',situacao='',etapa='',feitas=[],total=0,pecas={})
def diz(sit,etapa=None):
    E['situacao']=sit; E['atualizado']=time.strftime('%d/%m %H:%M:%S')
    if etapa is not None: E['etapa']=etapa
    grava(EST,E); relatorio()
def relatorio():
    L=[f"# Testes do VEGAS · plano {E['plano']}",'',f"Situação: **{E['situacao']}** · {E.get('atualizado','')}",f"Início {E['inicio']} · {len(E['feitas'])} de {E['total']} etapas",'','| Etapa | Resultado | Duração | Travas desfeitas | Maior espera |','|---|---|---|---|---|']
    for f in E['feitas']: L.append(f"| {f['nome']} | {f['resultado']} | {f['seg']} s | {f['desfeitas']} | {f['espera']} |")
    q=carrega(Q,{})
    if q:
        L+=['','## Quebras conhecidas','']
        for s,v in q.items(): L.append(f"- {v['tipo']} em «{v['passo']}», {v['vezes']} vez(es), última {v['ultima']}, tarefa #{v.get('tarefa','sem registro')}. Provas em `{v['provas']}`")
    grava(REL,'\n'.join(L)+'\n')
def prepara():
    # saída de som muda e mesa invisível; sem elas nada abre
    if 'vegas_teste' not in sh('pactl','list','short','sinks').stdout:
        d=sh('pactl','get-default-sink').stdout.strip()
        r=sh('pactl','load-module','module-null-sink','sink_name=vegas_teste','sink_properties=device.description=Testes_VEGAS_mudo priority.session=0 priority.driver=0'); open(M+'/som.modulo','w').write(r.stdout)
        time.sleep(1)
        if d and sh('pactl','get-default-sink').stdout.strip()!=d: sh('pactl','set-default-sink',d)
        if 'vegas_teste' not in sh('pactl','list','short','sinks').stdout: return 'sem saída muda'
    def viva():
        a=' '.join(ler(M+'/amb')); d=re.search(r'DISPLAY=(:\d+)',a); x=re.search(r'XAUTHORITY=(\S+)',a)
        return bool(d) and sh('timeout','5','xdotool','getdisplaygeometry',env=dict(os.environ,DISPLAY=d[1],**({'XAUTHORITY':x[1]} if x else {}))).returncode==0
    if not viva():
        sh('systemctl','--user','reset-failed','vegas-mesa'); sh('systemd-run','--user','--collect','--unit=vegas-mesa',M+'/liga')
        for _ in range(20):
            time.sleep(1)
            if viva(): break
        else: return 'mesa invisível não abriu'
    if not placa(): return 'placa de vídeo em falha, reinicie o computador'
def quadros(d,fio):
    # assinatura: por onde o fio passou dentro do VEGAS e dos efeitos
    for l in reversed(ler(d+'/steam-4006040.log')):
        if ':vegas:vegas_dump_threads thread '+fio+':' in l:
            f=re.findall(r'(\S+?)"?\+([0-9a-f]+)',l.split('thread '+fio+':')[1])
            return [m.split('.')[0]+'+'+o for m,o in f if re.match(r'vegas230|\w+\.of|Vfx|Magix|sharedk',m)][:3]
    return []
def assina(d,tipo,passo):
    L=ler(d+'/steam-4006040.log'); fr=[]
    if tipo=='trava':
        m=next((re.search(r'timed out in thread (\w+), blocked by (\w+)',l) for l in reversed(L) if 'wait timed out' in l),None)
        if m: fr=quadros(d,m[1])+['|']+quadros(d,m[2])
    else:
        x=[i for i,l in enumerate(L) if 'dispatch_exception code=c0000005' in l]
        if x:
            t=re.match(r'[\d.]+:\w+:(\w+):',L[x[-1]]); t=t and t[1]
            for l in L[x[-1]:x[-1]+80]:
                r=re.search(r'virtual_unwind backtrace: \w+: L"([^"]+)" \+ 0*(\w+)',l)
                if r and f':{t}:' in l and not re.match(r'ntdll|kernel',r[1]): fr.append(r[1]+'+'+r[2])
            fr=fr[:4]
    base=tipo+' '+(' '.join(fr) if len([f for f in fr if f!='|'])>1 else re.sub(r'[\d.]+','#',passo))
    return hashlib.sha256(base.encode()).hexdigest()[:16],fr
def aviso(d):
    # janela pequena aberta sem fio preso em tranca: é aviso do VEGAS, não trava
    if any('wait timed out' in l for l in ler(d+'/steam-4006040.log')): return None
    for f in sorted(glob.glob(d+'/*.png')):
        r=sh('identify','-format','%w %h %#',f).stdout.split()
        if len(r)==3 and 150<int(r[0])<900 and 60<int(r[1])<500:
            t=sh('tesseract',f,'-','--psm','6').stdout if shutil.which('tesseract') else ''
            return hashlib.sha256(('aviso '+r[2]).encode()).hexdigest()[:16],f,' '.join(t.split())[:200]
def fala(passo):
    p=re.sub(r'^(\d+|##) ','',passo)
    for a,b in (('ef ','ao aplicar '),('== mistura','ao começar uma mistura'),('== ','ao abrir '),('gerador ','com o gerador '),('fx trilha ','com o efeito de trilha '),('foto ','ao desenhar o quadro'),('mesmo efeito','ao repetir o mesmo efeito'),('transicao ','com a transição '),('fx audio ','com o efeito de som '),('fx video ','com o efeito '),('fx ','com o efeito '),('controle ','ao mexer em '),('## ','ao terminar '),('tocar','ao tocar o vídeo'),('toca','ao tocar o vídeo')):
        if p.startswith(a): return b if a in ('== mistura','foto ','mesmo efeito','tocar','toca') else b+p[len(a):].split(' (')[0].split('=')[0].strip()
    return 'ao fazer '+p
def registra(sig,v): return 'sem registro'
def avalia(nome,dest,seg):
    P=ler(dest+'/passos.txt'); R=ler(dest+'/res.txt'); q=carrega(Q,{}); ruins=0; novas=0; antigas=carrega(M+'/antigas.json',{})
    for r in R:
        c=r.split('|')
        if c[0] not in ('TRAVOU','QUEDA'): continue
        d=dest+'/'+os.path.basename(c[-1]); passo=c[-2].strip()
        if not passo: continue            # demorou só para abrir
        tipo='trava' if c[0]=='TRAVOU' else 'queda'; sig,fr=assina(d,tipo,passo); ruins+=1
        w=aviso(d) if tipo=='trava' else None
        if w: tipo='aviso'; sig=w[0]; fr=[os.path.basename(w[1]),w[2]]
        novas+=sig not in antigas
        v=q.setdefault(sig,dict(tipo=tipo,passo=passo,etapa=nome,vezes=0,quadros=fr,provas=d)); v['vezes']+=1; v['ultima']=time.strftime('%d/%m/%Y %H:%M')
        if v.get('tarefa','sem registro')=='sem registro': v['tarefa']=registra(sig,v)
        grava(Q,q)
    erros=[r for r in R if r.startswith(('ERRO|','GERAL|','AVISO|'))]+[l for l in ler(dest+'/tocar.txt') if 'NAO tocou' in l]; ok=sum(r.startswith('OK|') for r in R)
    ant=None; pior=(0,'')
    for l in P:
        try: h=datetime.datetime.strptime(l[:12],'%H:%M:%S.%f')
        except ValueError: continue
        if ant and not l[13:].startswith('##'):
            g=(h-ant[0]).total_seconds()
            if pior[0]<g<3600: pior=(g,ant[1])
        ant=(h,l[13:])
    logs=[dest+'/steam-4006040.log']+glob.glob(dest+'/trava*/steam-4006040.log')
    des=max([sum('VEGAS: ' in l and 'err:' in l for l in ler(f)) for f in logs] or [0])
    fim='FIM' in R[-1:]
    res='passou' if fim and not ruins and not erros else (f'{ruins} quebra(s)' if ruins else (f'{len(erros)} erro(s) ou aviso(s)' if erros else 'não terminou'))
    if ruins and not novas: res+=', já conhecida sem o conserto'
    if ok and res=='passou': res+=f', {ok} de {ok}'
    if res.startswith('passou'):
        for f in logs:
            if os.path.exists(f): sh('gzip','-f',f)
    E['feitas'].append(dict(bloqueia=bool(novas or erros or not (fim or ruins)),nome=nome,resultado=res,seg=seg,desfeitas=des,espera=f'{pior[0]:.0f} s em «{pior[1][:40]}»' if pior[0]>=3 else 'menos de 3 s',pasta=dest)); return res.startswith('passou')
def roda(nome,modo,lim):
    while real() or livre()<5500:
        diz('esperando o seu VEGAS fechar' if real() else 'esperando a placa de vídeo ter espaço',nome)
        if os.path.exists(PARE): return None
        time.sleep(20)
    if copia(): sh(M+'/fecha',timeout=70)
    if copia(): return 'a cópia de teste ficou aberta'
    p=prepara()
    if p: return p
    diz('testando',nome); shutil.rmtree(S,ignore_errors=True); os.makedirs(S); shutil.copy(M+'/rodada1/lista.txt',S); open(M+'/modo.txt','w').write(modo+'\n'); t=time.time()
    md=subprocess.Popen(['bash','-c',f'sleep 10; exec {M}/mede'],stderr=subprocess.DEVNULL)
    with open(M+'/supervisor.log','w') as f: subprocess.run(['python3','-Iu',M+'/supervisor.py'],env=dict(os.environ,LIM=str(lim)),stdout=f,stderr=f)
    for _ in range(30):
        if not copia(): break
        time.sleep(1)
    md.terminate(); dest=f"{M}/resultados/{E['pasta']}/{len(E['feitas'])+1:02d}-{re.sub(r'\W+','-',nome)}"; os.makedirs(os.path.dirname(dest),exist_ok=True); shutil.move(S,dest)
    avalia(nome,dest,int(time.time()-t)); diz('testando')
    return 'a cópia de teste não fechou' if copia() else None
def main(plano):
    if os.path.exists(PARE): os.remove(PARE)
    E.update(plano=plano,inicio=time.strftime('%d/%m %H:%M'),pasta=time.strftime('%m%d-%H%M%S'),total=len(PLANOS[plano]),pecas=hashes()); parou=None
    for n,m,l in PLANOS[plano]:
        if os.path.exists(PARE): parou='parado a pedido'; os.remove(PARE); break
        parou=roda(n,m,l)
        if parou: break
    if hashes()!=E['pecas']: parou=parou or 'as peças mudaram durante o teste'
    bons=sum(f['resultado'].startswith('passou') for f in E['feitas']); tudo=not parou and len(E['feitas'])==E['total'] and not any(f['bloqueia'] for f in E['feitas'])
    if tudo and plano in ('completo','rapido'):
        grava(M+'/aprovado.json',dict(quando=time.strftime('%d/%m/%Y %H:%M'),pecas=E['pecas']))
    diz(('parou: '+parou) if parou else f"terminou, {bons} de {E['total']} etapas passaram",'')
    sh('notify-send','-h','boolean:suppress-sound:true','Testes do VEGAS',E['situacao'])
if __name__=='__main__':
    p=' '.join(sys.argv[1:]) or 'completo'
    if p not in PLANOS:   # so|leve|calma NOME [xN]: um efeito só; leve pula a precisão alta, calma espera 20 s antes de tocar
        m=re.match(r'(so|leve|calma|tocar) (.+?)(?: x(\d+))?$',p)
        if not m: sys.exit('plano desconhecido: '+p)
        PLANOS[p]=[(f'{m[2]} {i+1}',m[1]+' '+m[2],115) for i in range(int(m[3] or 1))]
    main(p)
