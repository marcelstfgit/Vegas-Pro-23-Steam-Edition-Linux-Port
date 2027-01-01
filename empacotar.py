"""Build the standalone bilingual preview with the font license embedded."""
from base64 import b64encode
from pathlib import Path

ROOT = Path(__file__).resolve().parent
DOCS = ROOT / 'docs'

def uri(filename, mime):
    data = (DOCS / 'assets' / filename).read_bytes()
    return 'data:' + mime + ';base64,' + b64encode(data).decode('ascii')

def build():
    page = (DOCS / 'index.html').read_text(encoding='utf-8')
    css = (DOCS / 'cinema.css').read_text(encoding='utf-8')
    js = (DOCS / 'montagem.js').read_text(encoding='utf-8')
    license_text = (DOCS / 'assets/Inter-OFL.txt').read_text(encoding='utf-8')
    css = css.replace('url(assets/inter.woff2)', 'url(' + uri('inter.woff2', 'font/woff2') + ')')
    css = css.replace('url(assets/eclipse.webp)', 'var(--imagem)')
    css = ':root{--imagem:url(' + uri('eclipse.webp', 'image/webp') + ')}\n' + css
    page = page.replace('<link rel="stylesheet" href="cinema.css">', '<style>/*\n' + license_text + '\n*/\n' + css + '</style>')
    page = page.replace('<script src="montagem.js"></script>', '<script>\n' + js + '\n</script>')
    if 'url(assets/' in page or 'src="montagem.js"' in page or '<link rel="stylesheet"' in page:
        raise ValueError('The preview still references a local asset')
    (ROOT / 'VEGAS.html').write_text(page, encoding='utf-8')

if __name__ == '__main__':
    build()
