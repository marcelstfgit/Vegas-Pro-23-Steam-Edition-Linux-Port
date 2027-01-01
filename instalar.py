#!/usr/bin/env python3
"""Prepara o VEGAS Pro 23 (Steam) para rodar no Linux. / Sets up VEGAS Pro 23 (Steam) on Linux.

  ./instalar.py              instala ou atualiza  / install or update
  ./instalar.py --verificar  só confere           / check only
  ./instalar.py --remover    desfaz               / undo
  opções / options:  --sem-mascara (não converte o AI Smart Mask)  --pastas (usa suas pastas do Linux)  --steam PASTA
"""
import argparse, glob, hashlib, io, json, os, re, shutil, subprocess, sys, tarfile, tempfile, urllib.request, venv, zipfile
AQUI = os.path.dirname(os.path.abspath(__file__)); VEGAS = '4006040'; PROTON = '4628710'; BASE = 'proton-11.0-3'
NOME = 'Proton-Vegas'; SELO = 'vegas23-linux.json'; PT = (os.environ.get('LC_ALL') or os.environ.get('LC_MESSAGES') or os.environ.get('LANG') or '').lower().startswith('pt')
SELAWIK = 'https://github.com/microsoft/Selawik/releases/download/1.01/Selawik_Release.zip'
WINETRICKS = 'https://raw.githubusercontent.com/Winetricks/winetricks/master/src/winetricks'


def t(pt, en): return pt if PT else en
def diz(pt, en): print('•', t(pt, en), flush=True)
def para(pt, en): print('✗', t(pt, en), file=sys.stderr); sys.exit(1)
def ler(f): return open(f, encoding='utf-8', errors='replace').read()


def acha_steam(dado):
    h = os.path.expanduser('~')
    for d in ([dado] if dado else [h + '/.local/share/Steam', h + '/.steam/steam', h + '/.var/app/com.valvesoftware.Steam/.local/share/Steam']):
        if os.path.exists(d + '/steamapps/libraryfolders.vdf'): return os.path.realpath(d)
    para('Não achei a Steam. Use --steam PASTA.', 'Steam not found. Use --steam FOLDER.')


def acha_app(steam, app):
    libs = [steam] + re.findall(r'"path"\s+"([^"]+)"', ler(steam + '/steamapps/libraryfolders.vdf'))
    for l in libs:
        f = f'{l}/steamapps/appmanifest_{app}.acf'
        if os.path.exists(f):
            d = l + '/steamapps/common/' + re.search(r'"installdir"\s+"([^"]+)"', ler(f))[1]
            if os.path.isdir(d): return l, d
    return None, None


def copia(de, para_):
    """Troca um arquivo de uma vez só, sem deixar metade gravada."""
    os.makedirs(os.path.dirname(para_), exist_ok=True); shutil.copyfile(de, para_ + '.novo'); shutil.copymode(de, para_ + '.novo'); os.replace(para_ + '.novo', para_)


def aberto():
    for p in glob.glob('/proc/[0-9]*/cmdline'):
        try:
            if open(p, 'rb').read().split(b'\0')[0].lower().endswith(b'vegas230.exe'): return True
        except OSError: pass
    return False


class Vegas:
    def __init__(s, a):
        s.a = a; s.steam = acha_steam(a.steam); s.lib, s.pasta = acha_app(s.steam, VEGAS); _, s.base = acha_app(s.steam, PROTON)
        if not s.pasta: para('Instale o VEGAS Pro 23 pela Steam primeiro.', 'Install VEGAS Pro 23 from Steam first.')
        if not (a.remover or os.path.exists(s.pasta + '/App/vegas230.exe')): para('O VEGAS ainda não terminou de se instalar. Escolha o Proton 11.0 em Propriedades > Compatibilidade, abra o VEGAS uma vez pela Steam, espere a instalação dele acabar, feche e rode de novo. É normal ele dar erro nessa vez.', 'VEGAS has not finished its own setup. Choose Proton 11.0 in Properties > Compatibility, start VEGAS once from Steam, wait for its setup to end, close it and run this again. An error in VEGAS is expected that first time.')
        s.ferr = f'{s.steam}/compatibilitytools.d/{NOME}'; s.comp = f'{s.lib}/steamapps/compatdata/{VEGAS}'; s.pfx = s.comp + '/pfx'; s.sis = s.pfx + '/drive_c/windows/system32'
        s.nv = os.path.exists('/proc/driver/nvidia/version')

    # ---- conferência
    def confere(s):
        ok = True; mostra = lambda v, pt, en: print('  ✓' if v else '  ✗', t(pt, en))
        selo = s.ferr + '/' + SELO; v = os.path.exists(selo); mostra(v, 'Proton do VEGAS instalado', 'VEGAS Proton build installed'); ok &= v
        if v:
            for f, h in json.loads(ler(selo)).items():
                if hashlib.sha256(open(f'{s.ferr}/{f}', 'rb').read()).hexdigest() != h: mostra(False, f'peça diferente: {f}', f'file changed: {f}'); ok = False
        for v, pt, en in ((s.net48(), '.NET Framework 4.8', '.NET Framework 4.8'), (s.tem_wintrust(), 'verificação de assinatura', 'signature check'), (s.mascara_leve(), 'AI Smart Mask leve (opcional)', 'light AI Smart Mask (optional)')):
            mostra(v, pt, en); ok &= v or 'opcional' in pt
        return ok

    def net48(s):
        # o registro do Proton já diz "4.8" por causa do Mono; só o arquivo da Microsoft prova
        f = s.pfx + '/drive_c/windows/Microsoft.NET/Framework64/v4.0.30319/clr.dll'
        if not os.path.exists(f): return False
        u = lambda x: re.escape(x.encode('utf-16le')); return bool(re.search(u('FileVersion') + b'\\0{0,6}' + u('4.8.'), open(f, 'rb').read()))
    def tem_wintrust(s):
        f = s.sis + '/wintrust.dll'; return os.path.exists(f) and hashlib.sha256(open(f, 'rb').read()).hexdigest() == s.soma('prefixo/wintrust.dll')
    def mascara_leve(s):
        f = s.pasta + '/App/models/sam_encoder_data.bin'; return os.path.exists(f) and os.path.getsize(f) < 2_000_000_000
    def soma(s, nome):
        with tarfile.open(AQUI + '/pacote/vegas23-linux.tar.xz') as p: return hashlib.sha256(p.extractfile(nome).read()).hexdigest()

    # ---- instalação
    def proton(s, pac):
        if not s.base: para(f'Instale o "Proton 11.0" na Steam (Biblioteca > Ferramentas) ou abra steam://install/{PROTON}', f'Install "Proton 11.0" in Steam (Library > Tools) or open steam://install/{PROTON}')
        if BASE not in ler(s.base + '/version'): v = ler(s.base + '/version').strip(); para(f'Estas peças são do {BASE}. O seu é {v}. Procure uma versão mais nova deste projeto.', f'These files match {BASE}. Yours is {v}. Look for a newer release of this project.')
        if os.path.exists(s.ferr) and not os.path.exists(s.ferr + '/' + SELO): para(f'Já existe um {s.ferr} que não veio deste instalador. Mova essa pasta e rode de novo.', f'{s.ferr} exists and was not made by this installer. Move it away and run this again.')
        diz('Copiando o Proton 11', 'Copying Proton 11'); novo = s.ferr + '.novo'; shutil.rmtree(novo, ignore_errors=True); os.makedirs(os.path.dirname(s.ferr), exist_ok=True)
        subprocess.run(['cp', '-a', '--reflink=auto', s.base, novo], check=True); somas = {}
        for raiz, _, fs in os.walk(pac + '/proton'):
            for f in fs:
                de = f'{raiz}/{f}'; rel = os.path.relpath(de, pac + '/proton'); copia(de, f'{novo}/{rel}'); somas[rel] = hashlib.sha256(open(de, 'rb').read()).hexdigest()
        p = ler(novo + '/proton'); a = 'self.dlloverrides["opencl"] = "n,d"'
        if p.count(a) != 1: para('O Proton não é o esperado. Nada foi trocado.', 'Unexpected Proton script. Nothing was changed.')
        open(novo + '/proton', 'w').write(p.replace(a, 'pass  # VEGAS: OpenCL'))
        open(novo + '/compatibilitytool.vdf', 'w').write('"compatibilitytools"\n{\n  "compat_tools"\n  {\n    "%s"\n    {\n      "install_path" "."\n      "display_name" "Proton Vegas"\n      "from_oslist"  "windows"\n      "to_oslist"    "linux"\n    }\n  }\n}\n' % NOME)
        u = {'OCL_ICD_VENDORS': '/run/host/etc/OpenCL/vendors', 'DXVK_CONFIG': 'dxgi.syncInterval = 0', 'WINE_FILE_MANAGER': s.ferr + '/abre-pasta', 'PROTON_USE_XALIA': '0'}
        open(novo + '/user_settings.py', 'w').write('user_settings = ' + json.dumps(u, indent=4, ensure_ascii=False) + '\n'); open(novo + '/' + SELO, 'w').write(json.dumps(somas, indent=1))
        velho = s.ferr + '.antes'
        if os.path.exists(s.ferr): shutil.rmtree(velho, ignore_errors=True); os.rename(s.ferr, velho)
        os.rename(novo, s.ferr); shutil.rmtree(velho, ignore_errors=True)

    def ambiente(s):
        m = re.search(r'"require_tool_appid"\s+"(\d+)"', ler(s.ferr + '/toolmanifest.vdf')); _, rt = acha_app(s.steam, m[1]) if m else (None, None)
        if not rt: para('Falta o Steam Linux Runtime do Proton 11. Abra a Steam uma vez e deixe terminar os downloads.', 'The Steam Linux Runtime for Proton 11 is missing. Open Steam once and let its downloads finish.')
        e = dict(os.environ, STEAM_COMPAT_DATA_PATH=s.comp, STEAM_COMPAT_CLIENT_INSTALL_PATH=s.steam, STEAM_COMPAT_INSTALL_PATH=s.pasta, STEAM_COMPAT_LIBRARY_PATHS=s.lib + '/steamapps', STEAM_COMPAT_APP_ID=VEGAS, SteamAppId=VEGAS, SteamGameId=VEGAS, WINEDEBUG='-all', PROTON_LOG='0')
        return e, [rt + '/_v2-entry-point', '--verb=run', '--', s.ferr + '/proton']

    def roda(s, *args, verbo='run', pasta=None):
        e, c = s.ambiente(); return subprocess.run(c + [verbo, *args], env=e, cwd=pasta or s.pasta, stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL).returncode

    def prefixo(s, pac):
        os.makedirs(s.comp, exist_ok=True)
        diz('Preparando a pasta do Windows', 'Preparing the Windows folder'); s.roda('cmd', '/c', 'exit')
        if not os.path.isdir(s.sis): para('O Proton não criou a pasta do Windows. Abra o VEGAS uma vez pela Steam e rode de novo.', 'Proton could not create the Windows folder. Start VEGAS once from Steam and run this again.')
        if not s.net48(): s.instala_net()
        for f in os.listdir(pac + '/prefixo'):
            if f.startswith('nv') and not s.nv: continue
            copia(f'{pac}/prefixo/{f}', f'{s.sis}/{f}')
        with tempfile.TemporaryDirectory(dir=s.pfx + '/drive_c') as d:
            for f in sorted(os.listdir(pac + '/registro')):
                if f.startswith('nvidia') and not s.nv: continue
                shutil.copy(f'{pac}/registro/{f}', d)
                if s.roda('regedit', '/S', f'C:\\{os.path.basename(d)}\\{f}', verbo='runinprefix'): para(f'Falhou o registro {f}', f'Registry file {f} failed')
        # o mesmo comando que a Steam roda ao instalar o VEGAS (installscript.vdf). Na primeira vez ele falha por causa da assinatura, e sem ele o VEGAS abre com "Error code: -59"
        diz('Registrando o VEGAS', 'Registering VEGAS'); s.roda('./vegas230.exe', '/register', '/user', '609', pasta=s.pasta + '/App')
        s.fontes(); s.prefs()
        if s.a.pastas: s.pastas()

    def instala_net(s):
        if not shutil.which('cabextract'): para('Instale o pacote "cabextract" e rode de novo.', 'Install the "cabextract" package and run this again.')
        if not (os.environ.get('DISPLAY') or os.environ.get('WAYLAND_DISPLAY')): para('Rode dentro da área de trabalho. O .NET precisa de uma tela.', 'Run this inside a desktop session. .NET needs a display.')
        diz('Instalando o .NET 4.8 da Microsoft. Leva alguns minutos', 'Installing Microsoft .NET 4.8. This takes a few minutes')
        # os arquivos do prefixo são atalhos para o Proton, só de leitura; o instalador da Microsoft precisa trocá-los (senão para com o código 67)
        for raiz, _, fs in os.walk(s.pfx + '/drive_c/windows'):
            for f in (f'{raiz}/{x}' for x in fs):
                if os.path.islink(f) and os.path.isfile(f): shutil.copyfile(f, f + '.novo'); os.replace(f + '.novo', f)
        with tempfile.TemporaryDirectory() as d:
            w = shutil.which('winetricks')
            if not w: w = d + '/winetricks'; urllib.request.urlretrieve(WINETRICKS, w); os.chmod(w, 0o755)
            e = dict(os.environ, WINEPREFIX=s.pfx, WINE=s.ferr + '/files/bin/wine', WINESERVER=s.ferr + '/files/bin/wineserver', WINETRICKS_LATEST_VERSION_CHECK='disabled', WINEDEBUG='-all')
            with open(s.comp + '/net48.log', 'w') as log: subprocess.run([w, '-q', '--force', 'dotnet48'], env=e, stdout=log, stderr=log); subprocess.run([e['WINE'], 'winecfg', '-v', 'win10'], env=e, stdout=log, stderr=log); subprocess.run([e['WINESERVER'], '-w'], env=e)
        if not s.net48(): para(f'O .NET 4.8 não instalou. Veja {s.comp}/net48.log', f'.NET 4.8 did not install. See {s.comp}/net48.log')

    def fontes(s):
        d = s.pfx + '/drive_c/windows/Fonts'
        if os.path.exists(d + '/selawk.ttf') or os.path.exists(d + '/segoeui.ttf'): return
        try:
            z = zipfile.ZipFile(io.BytesIO(urllib.request.urlopen(SELAWIK, timeout=60).read()))
            for n in z.namelist():
                if n.lower().endswith('.ttf'): open(f'{d}/{os.path.basename(n)}', 'wb').write(z.read(n))
        except Exception as x: diz(f'Fonte Selawik não baixada ({x}). O VEGAS funciona com outra fonte', f'Selawik font not downloaded ({x}). VEGAS works with another font')

    def prefs(s):
        # a prévia não fica preta ao trocar de janela
        f = s.pfx + '/drive_c/users/steamuser/AppData/Local/VEGAS Pro/23.0/persist.prefs'; p = '<Pref ID="fCloseMediaOnLossOfFocus" TYPE="AS_INT">0</Pref>\n'
        x = ler(f) if os.path.exists(f) else '<?xml version="1.0" encoding="UTF-8"?>\n<Preferences>\n</Preferences>\n'
        if 'fCloseMediaOnLossOfFocus' not in x and '</Preferences>' in x:
            os.makedirs(os.path.dirname(f), exist_ok=True); open(f, 'w', encoding='utf-8').write(x.replace('</Preferences>', p + '</Preferences>'))

    def pastas(s):
        for nome, x in (('Desktop', 'DESKTOP'), ('Documents', 'DOCUMENTS'), ('Downloads', 'DOWNLOAD'), ('Music', 'MUSIC'), ('Pictures', 'PICTURES'), ('Videos', 'VIDEOS')):
            real = subprocess.run(['xdg-user-dir', x], capture_output=True, text=True).stdout.strip(); d = f'{s.pfx}/drive_c/users/steamuser/{nome}'
            if not real or os.path.realpath(real) == os.path.expanduser('~') or not os.path.isdir(real) or os.path.islink(d): continue
            if os.path.isdir(d):
                if os.path.exists(d + '.antes'): continue
                os.rename(d, d + '.antes')
                if os.listdir(d + '.antes'): diz(f'O que estava em {nome} ficou em {d}.antes', f'The previous contents of {nome} are in {d}.antes')
            os.symlink(real, d)

    def mascara(s):
        if s.a.sem_mascara or s.mascara_leve(): return
        m = s.pasta + '/App/models'
        if not os.path.exists(m + '/sam_encoder_data.bin'): return
        diz('Convertendo o AI Smart Mask para um modelo mais leve', 'Converting AI Smart Mask to a lighter model')
        with tempfile.TemporaryDirectory(dir=s.comp) as d:
            try:
                # o uv traz um Python compatível só para esta conta; tudo fica na pasta temporária
                venv.create(d + '/v', with_pip=True); subprocess.run([d + '/v/bin/python', '-m', 'pip', 'install', '-q', '--disable-pip-version-check', 'uv'], check=True)
                e = dict(os.environ, UV_CACHE_DIR=d + '/c', UV_PYTHON_INSTALL_DIR=d + '/p', UV_PYTHON_PREFERENCE='only-managed', UV_NO_PROGRESS='1')
                subprocess.run([d + '/v/bin/uv', 'run', '-q', '--no-project', '--python', '3.12', '--with', 'onnxruntime==1.32.0', '--with', 'onnx', '--with', 'numpy', 'python', AQUI + '/fontes/mascara/mascara.py', 'aplicar', m], env=e, check=True, stdout=subprocess.DEVNULL)
            except Exception as x: diz(f'Não deu para converter ({x}). Use a precisão "Low, fast" no AI Smart Mask', f'Conversion failed ({x}). Use "Low, fast" precision in AI Smart Mask')

    def instala(s):
        if aberto(): para('Feche o VEGAS e rode de novo.', 'Close VEGAS and run this again.')
        if not s.nv: diz('Placa NVIDIA não encontrada. Só testei com NVIDIA', 'No NVIDIA card found. Only NVIDIA was tested')
        elif not glob.glob('/etc/OpenCL/vendors/*nvidia*'): para('Falta o OpenCL da NVIDIA. Instale o pacote (opencl-nvidia no Arch e CachyOS, nvidia-opencl-icd no Debian e Ubuntu) e rode de novo.', 'NVIDIA OpenCL is missing. Install the package (opencl-nvidia on Arch and CachyOS, nvidia-opencl-icd on Debian and Ubuntu) and run this again.')
        with tempfile.TemporaryDirectory() as d:
            with tarfile.open(AQUI + '/pacote/vegas23-linux.tar.xz') as p: p.extractall(d, **({'filter': 'data'} if hasattr(tarfile, 'data_filter') else {}))
            s.proton(d); s.prefixo(d)
        s.mascara()
        if not s.confere(): sys.exit(1)
        print(t('\nPronto. Falta escolher o Proton na Steam:\n  1. Feche e abra a Steam.\n  2. VEGAS Pro 23 > Propriedades > Compatibilidade > marque a caixa e escolha "Proton Vegas".', '\nDone. Now pick the Proton build in Steam:\n  1. Restart Steam.\n  2. VEGAS Pro 23 > Properties > Compatibility > tick the box and choose "Proton Vegas".'))

    def remove(s):
        if aberto(): para('Feche o VEGAS e rode de novo.', 'Close VEGAS and run this again.')
        m = s.pasta + '/App/models'
        if os.path.exists(m + '/sam_encoder_data.bin.original'): subprocess.run([sys.executable, AQUI + '/fontes/mascara/mascara.py', 'voltar', m], check=True)
        if os.path.exists(s.ferr + '/' + SELO): shutil.rmtree(s.ferr); diz('Proton do VEGAS removido. Escolha outro em Propriedades > Compatibilidade', 'VEGAS Proton build removed. Pick another one in Properties > Compatibility')
        else: diz('O Proton do VEGAS não foi posto por este instalador. Não mexi nele', 'The VEGAS Proton build was not installed by this script. Left alone')


if __name__ == '__main__':
    if sys.version_info < (3, 10): para('Precisa do Python 3.10 ou mais novo.', 'Python 3.10 or newer is required.')
    a = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    for o in ('--verificar', '--remover', '--sem-mascara', '--pastas'): a.add_argument(o, action='store_true')
    a.add_argument('--steam'); a = a.parse_args(); v = Vegas(a)
    if a.verificar: sys.exit(0 if v.confere() else 1)
    v.remove() if a.remover else v.instala()
