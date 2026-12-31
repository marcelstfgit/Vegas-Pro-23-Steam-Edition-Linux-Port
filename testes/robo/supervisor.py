#!/usr/bin/python3 -Iu
import os,time,subprocess,glob,shutil,sys
M=os.path.expanduser('~/.local/state/vegas23/mesa'); S=M+'/saida'; R=S+'/res.txt'; PS=S+'/passos.txt'
EP=os.path.dirname(M)+'/ensaio/pfx/drive_c/users/steamuser/AppData/Local/VEGAS Pro/ErrorReport'
def pid():
    r=subprocess.run(['pgrep','-f',r'^\./vegas230\.exe'],capture_output=True,text=True).stdout.split(); return r[0] if r else None
def ler(f):
    try: return open(f,encoding='utf-8',errors='replace').read().splitlines()
    except OSError: return []
def placa():
    g=subprocess.run(['nvidia-smi','-q'],capture_output=True,text=True).stdout
    return [l.split(':')[1].strip() for l in g.splitlines() if 'Recovery Action' in l]
nomes=lambda:{l.rsplit('|',1)[0]:l.rsplit('|',1)[1] for l in ler(S+'/lista.txt')}
def atual():
    ini=None
    for l in ler(R):
        if l.startswith('INI|'): ini=l[4:]
        elif l.startswith(('OK|','ERRO|','QUEDA|','TRAVOU|')): ini=None
    return ini
def guarda(t):
    d=f"{S}/{t}{time.strftime('%H%M%S')}"; os.makedirs(d,exist_ok=True)
    for f in glob.glob(EP+'/*.erpt')+[S+'/steam-4006040.log',PS]:
        try: shutil.copy2(f,d)
        except OSError: pass
    return d
def marca(t,d,extra=''):
    k=atual(); p=(ler(PS) or ['?'])[-1][13:]
    with open(R,'a') as f: f.write(f"{t}|{k}|{p}|{d}\n")
    print(t,k and k.split('|')[0],repr(nomes().get(k,k)),'passo:',p,extra,'placa',placa(),d)
LIM=int(os.environ.get('LIM','115')); vazias=0; ult=0
while True:
    if os.path.exists(M+'/pare'): os.remove(M+'/pare'); print('parado a pedido'); break
    if any(l.startswith('GERAL') for l in ler(R)): print([l[:300] for l in ler(R) if l.startswith('GERAL')][0]); break
    if 'FIM' in ler(R)[-1:]: 
        print('FIM total',sum(l.startswith('OK|') for l in ler(R)),'ok',[l for l in ler(R) if l.startswith('ERRO')].__len__(),'erros',placa()); break
    if not pid():
        for f in glob.glob(EP+'/*.erpt'): os.remove(f)
        subprocess.Popen([M+'/vai'],stdout=open(M+'/vegas.log','w'),stderr=subprocess.STDOUT,start_new_session=True); 
        for _ in range(60):
            time.sleep(1)
            if pid(): break
    n0=len(ler(R)); t=time.time(); tam=tam0=os.path.getsize(PS) if os.path.exists(PS) else 0
    while pid():
        time.sleep(.5)
        if os.path.exists(M+'/pare'): break
        if time.time()-ult>3:
            ult=time.time(); g=subprocess.run(['nvidia-smi','--query-compute-apps=pid,used_memory','--format=csv,noheader,nounits'],capture_output=True,text=True).stdout
            m=[x.split(',')[1].strip() for x in g.splitlines() if x.split(',')[0]==pid()]
            if m: open(S+'/memoria.txt','a').write(f"{time.strftime('%H:%M:%S')} {m[0]} {(ler(PS) or [''])[-1][13:90]}\n")
        try: s=os.path.getsize(PS)
        except OSError: s=0
        if s!=tam: tam=s;t=time.time()
        if 'FIM' in ler(R)[-1:]: 
            time.sleep(12); subprocess.run([M+'/fecha']); break
        if time.time()-t>(LIM if tam!=tam0 else max(LIM,115)):  # abertura tem folga
            d=guarda('trava'); p=pid()
            with open(d+'/pilha.txt','w') as f: subprocess.run(['timeout','40','gdb','-p',p,'-batch','-ex','thread apply all bt 25'],stdout=f,stderr=subprocess.DEVNULL)
            subprocess.run(['timeout','70',M+'/pilha',d+'/win.txt'])
            env=dict(os.environ,DISPLAY=[l.split('DISPLAY=')[1].split()[0] for l in ler(M+'/amb') if 'DISPLAY=' in l][0])
            j=subprocess.run(['timeout','5','xdotool','search','--onlyvisible','--name','.','getwindowname','%@'],env=env,capture_output=True,text=True).stdout.split('\n')
            w=subprocess.run(['timeout','5','xdotool','search','--onlyvisible','--name','.'],env=env,capture_output=True,text=True).stdout.split()
            for x in w: subprocess.run(['timeout','5','import','-window',x,f'{d}/{x}.png'],env=env,stderr=subprocess.DEVNULL)
            marca('TRAVOU',d,'janelas %s'%sorted(set(filter(None,j)))); subprocess.run([M+'/fecha']); time.sleep(3)
            if pid():
                subprocess.run(['bash','-c','cd '+M+'; . ./amb; export WAYLAND_DISPLAY= DISPLAY PROTON_LOG=0 WINEDEBUG=-all; timeout 15 ./roda runinprefix taskkill /F /IM vegas230.exe >/dev/null 2>&1; sleep 3'])
                print('encerrada por dentro do Wine; placa',placa())
                if pid() or placa()!=['None']: print('PARADO'); sys.exit(2)
            break
    else:
        if 'FIM' not in ler(R)[-1:]:
            d=guarda('queda'); marca('QUEDA',d)
            vazias=vazias+1 if len(ler(R))<=n0+1 else 0
            if vazias>=3: print('tres quedas sem progresso'); break
    if placa()!=['None']: print('PLACA EM FALHA, parado'); break
