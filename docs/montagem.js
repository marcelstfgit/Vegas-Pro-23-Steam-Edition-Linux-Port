'use strict';
(() => {
  const $ = id => document.getElementById(id);
  const start = $('start'), transport = $('transport'), scrub = $('scrub');
  const takes = Array.from(document.querySelectorAll('.take'));
  const reduce = matchMedia('(prefers-reduced-motion: reduce)');
  const fps = 24, last = 383;
  let frame = 0, playing = false, since = 0, request = 0;
  const two = n => String(n).padStart(2,'0');
  function draw(n) {
    frame = Math.max(0, Math.min(n,last));
    const part = Math.floor(frame/96), t = frame%96/95;
    const z = [1+.16*t,1.9-.30*t,1.60-.46*t,1.14-.14*t][part];
    const pos = [0,1,1,0][part], mix = part===2 ? Math.min(t*2,1) : part===3 ? 1-Math.min(t*2,1) : 0;
    const move = reduce.matches ? 'none' : 'scale('+z+') translateY('+ (pos*1.3)+'%)';
    $('scene').style.transform=move;
    $('grade').style.transform=move;
    $('grade').style.opacity=mix;
    $('scene').style.filter=part===3 ? 'saturate('+(1+.42*t)+') hue-rotate('+(-18*t)+'deg)' : '';
    scrub.value=frame;
    scrub.parentNode.style.setProperty('--pos', (frame/last*100)+'%');
    const time = '00:00:'+two(Math.floor(frame/fps))+':'+two(frame%fps);
    $('tc').textContent=time;
    scrub.setAttribute('aria-valuetext', takes[part].querySelector('b').textContent+' '+time);
    takes.forEach((btn,i)=>btn.setAttribute('aria-pressed',String(i===part)));
  }
  function tick(now) {
    if (!playing) return;
    const n = Math.floor((now-since)*fps/1000);
    if (n!==frame) draw(n);
    if (n>last) setPlay(false);
    else request = requestAnimationFrame(tick);
  }
  function setPlay(on) {
    cancelAnimationFrame(request);
    playing=on;
    if (on && frame===last) draw(0);
    const label = on?'Pausar prévia':frame===last?'Rever prévia':frame===0?'Reproduzir prévia':'Continuar prévia';
    start.querySelector('span').textContent = label;
    transport.setAttribute('aria-label', label);
    for (const b of [start,transport]) b.querySelector('use').setAttribute('href',on?'#pause':'#play');
    if(on) {since=performance.now()-frame*1000/fps; request=requestAnimationFrame(tick);}
  }
  for (const b of [start,transport]) b.addEventListener('click',()=>setPlay(!playing));
  takes.forEach(b=>b.addEventListener('click',()=>{draw(Number(b.dataset.frame));setPlay(false);}));
  scrub.addEventListener('input',()=>{draw(Number(scrub.value));setPlay(false);});
  document.addEventListener('visibilitychange',()=>{if(document.hidden) setPlay(false);});
  document.addEventListener('keydown',e=>{
    if (e.code==='Space' && !e.repeat && e.target===document.body && window.scrollY < $('topo').clientHeight/2) {
      e.preventDefault();setPlay(!playing);
    }
  });
  draw(0);
})();
