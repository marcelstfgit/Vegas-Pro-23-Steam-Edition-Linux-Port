using System; using System.IO; using System.Collections.Generic; using System.Windows.Forms; using System.Threading; using System.Drawing;
using ScriptPortal.Vegas;
public class EntryPoint {
  Vegas v; string B=@"Z:\home\USUARIO\vegas23\mesa\saida\"; string midia=@"Z:\home\USUARIO\vegas23\mesa\midia\t.mp4";
  void L(string f,string s){ using(var w=new FileStream(B+f,FileMode.Append,FileAccess.Write,FileShare.ReadWrite)){ var b=System.Text.Encoding.UTF8.GetBytes(s+"\n"); w.Write(b,0,b.Length); w.Flush(true);} }
  string passo=""; void P(string s){ passo=s; L("passos.txt",DateTime.Now.ToString("HH:mm:ss.fff")+" "+s); }
  void Anda(PlugInNode n,string tipo,Dictionary<string,PlugInNode> d,List<string> o,int prof){
    foreach(PlugInNode c in n){ if(c.IsContainer){ if(prof<6) Anda(c,tipo,d,o,prof+1); } else { string k=tipo+"|"+c.UniqueID; if(!d.ContainsKey(k)){ d[k]=c; o.Add(k);} } } }
  void Espera(int ms){ var t=DateTime.Now; while((DateTime.Now-t).TotalMilliseconds<ms){ Application.DoEvents(); Thread.Sleep(5);} }
  void Foto(string t,double s){ P(t); v.SaveSnapshot(B+"f.png",ImageFileFormat.PNG,Timecode.FromSeconds(s)); }
  void Toca(string t,double s,int ms){ P(t); v.Transport.CursorPosition=Timecode.FromSeconds(s); v.Transport.Play(); Espera(ms); v.Transport.Stop(); Espera(60); }
  VideoTrack vt; AudioTrack at; VideoEvent e1,e2; AudioEvent a1; Media m;
  void Monta(){ v.Project.Tracks.Clear(); if(m==null) m=new Media(midia);
    vt=new VideoTrack(); v.Project.Tracks.Add(vt); at=new AudioTrack(); v.Project.Tracks.Add(at);
    e1=vt.AddVideoEvent(Timecode.FromSeconds(0),Timecode.FromSeconds(5)); e1.AddTake(m.GetVideoStreamByIndex(0));
    e2=vt.AddVideoEvent(Timecode.FromSeconds(3),Timecode.FromSeconds(5)); e2.AddTake(m.GetVideoStreamByIndex(0)).Offset=Timecode.FromSeconds(9);
    a1=at.AddAudioEvent(Timecode.FromSeconds(0),Timecode.FromSeconds(8)); a1.AddTake(m.GetAudioStreamByIndex(0)); }
  void Vitrine(Dictionary<string,PlugInNode> d,List<string> o){ v.Project.Tracks.Clear(); string P0=@"Z:\home\USUARIO\vegas23\mesa\vitrine\";
    var va=new VideoTrack(); v.Project.Tracks.Add(va); var vb=new VideoTrack(); v.Project.Tracks.Add(vb); var tr=new AudioTrack(); v.Project.Tracks.Add(tr); va.Name="Detalhes"; vb.Name="Abertura"; tr.Name="Trilha";
    var M=new Dictionary<string,Media>(); foreach(var n in new[]{"Horizonte","Montanhas","Rio","Eclipse"}) M[n]=new Media(P0+n+".mp4"); var som=new Media(P0+"Trilha.wav");
    string[] ordem={"Montanhas","Horizonte","Rio","Eclipse","Horizonte","Montanhas","Eclipse","Rio"}; double p=0; int i=0;
    foreach(var n in ordem){ var e=vb.AddVideoEvent(Timecode.FromSeconds(p),Timecode.FromSeconds(15)); e.AddTake(M[n].GetVideoStreamByIndex(0)); if(i==1||i==4) foreach(var k in o) if(k.StartsWith("video")&&d[k].Name=="Color Grading"){ e.Effects.Add(new Effect(d[k])); break; } if(i++>0) e.FadeIn.Length=Timecode.FromSeconds(3); p+=12; }
    double[] s={18,44,70}; string[] q={"Eclipse","Montanhas","Horizonte"}; for(i=0;i<3;i++){ var e=va.AddVideoEvent(Timecode.FromSeconds(s[i]),Timecode.FromSeconds(11)); e.AddTake(M[q[i]].GetVideoStreamByIndex(0)); e.FadeIn.Length=Timecode.FromSeconds(1.5); e.FadeOut.Length=Timecode.FromSeconds(1.5); }
    var au=tr.AddAudioEvent(Timecode.FromSeconds(0),Timecode.FromSeconds(99)); au.AddTake(som.GetAudioStreamByIndex(0)); v.Transport.CursorPosition=Timecode.FromSeconds(23); v.UpdateUI(); Espera(2500); }
  void Presets(Effect f,double s,int max){ int i=0; foreach(EffectPreset p in f.Presets){ if(i++>=max) break; P("ajuste pronto "+p.Name); f.Preset=p.Name; Foto("desenha ajuste "+i,s);} }
  void Testa(string tipo,PlugInNode n){
    if(tipo=="transicao"){
      Monta(); P("aplica"); var f=new Effect(n); e2.FadeIn.Length=Timecode.FromSeconds(2); e2.FadeIn.Transition=f; Foto("desenha",4); Presets(f,4,4); Toca("toca",2.6,700);
      P("diminui"); e2.AdjustStartLength(Timecode.FromSeconds(4),Timecode.FromSeconds(4),false); Foto("desenha menor",4.5);
      P("aumenta"); e2.AdjustStartLength(Timecode.FromSeconds(1.5),Timecode.FromSeconds(6),false); Foto("desenha maior",3); Toca("toca maior",1.5,500);
      P("corta"); e1.Split(Timecode.FromSeconds(1)); Espera(40);
      P("apaga"); e2.FadeIn.RemoveTransition(); Foto("desenha sem",3);
      P("desfaz"); using(var u=new UndoBlock("x")){ e2.FadeIn.Transition=new Effect(n); u.Cancel=true; } Espera(60);
    } else if(tipo=="video"){
      Monta(); P("aplica no evento"); var f=new Effect(n); e1.Effects.Add(f); Foto("desenha",1); Presets(f,1.2,4); Toca("toca",.5,700);
      P("corta"); e1.Split(Timecode.FromSeconds(2)); Foto("desenha corte",2.2); P("apaga"); e1.Effects.Clear(); Espera(40);
      P("aplica na trilha"); vt.Effects.Add(new Effect(n)); Foto("desenha trilha",2.5); P("apaga trilha"); vt.Effects.Clear(); Espera(40);
      P("desfaz"); using(var u=new UndoBlock("x")){ e1.Effects.Add(new Effect(n)); u.Cancel=true; } Espera(60);
    } else if(tipo=="gerador"){
      Monta(); P("cria"); var g=new Media(n); var e=vt.AddVideoEvent(Timecode.FromSeconds(9),Timecode.FromSeconds(3)); e.AddTake(g.GetVideoStreamByIndex(0)); Foto("desenha",10); Toca("toca",9,600); P("apaga"); vt.Events.Remove(e); Espera(60);
    } else {
      Monta(); P("aplica na trilha"); var f=new Effect(n); at.Effects.Add(f); Toca("toca",0,600); int i=0; foreach(EffectPreset p in f.Presets){ if(i++>=4) break; P("ajuste pronto "+p.Name); f.Preset=p.Name; Toca("toca ajuste "+i,1,250);} 
      P("corta"); a1.Split(Timecode.FromSeconds(3)); P("apaga"); at.Effects.Clear(); Espera(60); Toca("toca sem",0,200);
      P("aplica no evento"); try{ a1.Effects.Add(new Effect(n)); Toca("toca evento",0,400); P("apaga do evento"); a1.Effects.Clear(); }catch(Exception x){ L("res.txt","NOTA|so na trilha: "+x.Message.Replace("\n"," ")); }
      Espera(60);
    } }

  string Lim(string x){ var b=new System.Text.StringBuilder(); foreach(char c in x) b.Append(char.IsLetterOrDigit(c)?c:'_'); return b.Length>70?b.ToString().Substring(0,70):b.ToString(); }
  bool Vazia(string f){ using(var b=new Bitmap(f)){ int c0=b.GetPixel(5,5).ToArgb(); for(int y=5;y<b.Height;y+=17) for(int x=5;x<b.Width;x+=17) if(b.GetPixel(x,y).ToArgb()!=c0) return false; return true; } }
  void F2(string nome,double s){ P("foto "+nome); string f=B+@"..\fotos\"+nome+".png"; v.Transport.CursorPosition=Timecode.FromSeconds(s); v.UpdateUI(); Espera(220); for(int i=0;i<7;i++){ v.SaveSnapshot(f,ImageFileFormat.PNG); if(!Vazia(f)) break; Espera(200); } }
  RenderTemplate wav;
  void Som(string nome){ P("som "+nome); if(wav==null){ foreach(Renderer r in v.Renderers){ if(r.FileTypeName=="Wave"){ foreach(RenderTemplate t in r.Templates){ if(t.IsValid()){ wav=t; break; } } } if(wav!=null) break; } if(wav==null) throw new Exception("sem wav"); }
    RenderStatus st=v.Render(B+@"..\sons\"+nome+".wav",wav,Timecode.FromSeconds(1),Timecode.FromSeconds(2)); if(st!=RenderStatus.Complete) throw new Exception("render "+st); }
  void Prova(string k,PlugInNode n,int i){ string tipo=k.Split('|')[0]; string nm=tipo+"_"+i.ToString("000"); Monta();
    if(tipo=="transicao"){ e2.FadeIn.Length=Timecode.FromSeconds(2); var f=new Effect(n); e2.FadeIn.Transition=f; F2(nm+"_a",3.7); F2(nm+"_b",4.3); }
    else if(tipo=="video"){ var f=new Effect(n); e1.Effects.Add(f); F2(nm+"_a",1); int c=0; foreach(EffectPreset p in f.Presets){ if(c++>=5) break; P("ajuste "+p.Name); f.Preset=p.Name; F2(nm+"_p"+c,1); } }
    else if(tipo=="gerador"){ var g=new Media(n); var e=vt.AddVideoEvent(Timecode.FromSeconds(9),Timecode.FromSeconds(3)); e.AddTake(g.GetVideoStreamByIndex(0)); F2(nm+"_a",10); }
    else { var f=new Effect(n); at.Effects.Add(f); Som(nm+"_a"); int c=0; foreach(EffectPreset p in f.Presets){ if(c++>=3) break; P("ajuste "+p.Name); f.Preset=p.Name; Som(nm+"_p"+c); } } }
  // --- mexe em todos os controles
  double Lim2(object def,string[] ns,double pad){ if(def==null) return pad; foreach(var n in ns){ var p=def.GetType().GetProperty(n); object o=null; if(p!=null) o=p.GetValue(def,null); else { var f=def.GetType().GetField(n); if(f!=null) o=f.GetValue(def);} if(o!=null){ try{ double d=Convert.ToDouble(o); if(!double.IsInfinity(d)&&!double.IsNaN(d)&&Math.Abs(d)<1e6) return d; }catch{} } } return pad; }
  object Def(OFXParameter p){ try{ return p.Definition; }catch{ return null; } }
  void PC(OFXParameter p){ try{ p.ParameterChanged(); }catch(NullReferenceException){ } }
  void Ve(double s){ v.Transport.CursorPosition=Timecode.FromSeconds(s); v.UpdateUI(); Espera(45); }
  bool leve=false,calma=false,so2=false;
  // --- avisos do VEGAS: le o texto, anota e aperta OK, para o robo nao ficar preso
  delegate bool EP(IntPtr h,IntPtr l);
  [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool EnumWindows(EP p,IntPtr l);
  [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool EnumChildWindows(IntPtr h,EP p,IntPtr l);
  [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
  [System.Runtime.InteropServices.DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h,out uint p);
  [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool PostMessage(IntPtr h,uint m,IntPtr w,IntPtr l);
  [System.Runtime.InteropServices.DllImport("user32.dll",CharSet=System.Runtime.InteropServices.CharSet.Unicode)] static extern int GetClassName(IntPtr h,System.Text.StringBuilder s,int n);
  [System.Runtime.InteropServices.DllImport("user32.dll",CharSet=System.Runtime.InteropServices.CharSet.Unicode)] static extern int GetWindowText(IntPtr h,System.Text.StringBuilder s,int n);
  static bool modoCena=false;
  void Avisos(){ uint eu=(uint)System.Diagnostics.Process.GetCurrentProcess().Id; var t=new Thread(delegate(){ while(true){ Thread.Sleep(1500); try{ var o=new List<IntPtr>();
      EnumWindows(delegate(IntPtr h,IntPtr l){ uint p; GetWindowThreadProcessId(h,out p); var c=new System.Text.StringBuilder(64); GetClassName(h,c,64); if(p==eu&&IsWindowVisible(h)&&c.ToString()=="#32770") o.Add(h); return true; },IntPtr.Zero);
      if(modoCena) EnumWindows(delegate(IntPtr h,IntPtr l){ uint p; GetWindowThreadProcessId(h,out p); var c=new System.Text.StringBuilder(64); GetWindowText(h,c,64); if(p==eu&&IsWindowVisible(h)&&c.ToString()=="Welcome") PostMessage(h,0x10,IntPtr.Zero,IntPtr.Zero); return true; },IntPtr.Zero);
      foreach(var h in o){ string x=""; bool ok=false; EnumChildWindows(h,delegate(IntPtr f,IntPtr l){ var c=new System.Text.StringBuilder(64); var w=new System.Text.StringBuilder(400); GetClassName(f,c,64); GetWindowText(f,w,400); if(c.ToString()=="Static"&&w.Length>3) x+=" "+w; if(c.ToString()=="Button"&&w.ToString()=="OK") ok=true; return true; },IntPtr.Zero);
        if(!ok||x=="") continue; L("res.txt","AVISO|"+passo+"|"+x.Replace("\r"," ").Replace("\n"," ").Trim()); PostMessage(h,0x111,(IntPtr)1,IntPtr.Zero); } }catch(Exception){} } }); t.IsBackground=true; t.Start(); }
  void TocaMede(string q,double s){ P("tenta "+q); string e=""; try{ v.Transport.CursorPosition=Timecode.FromSeconds(s); v.Transport.Play(); }catch(Exception x){ e=" erro "+x.GetType().Name; } Espera(1500); bool on=false; try{ on=v.Transport.IsPlaying; }catch(Exception){} L("tocar.txt",q+"|"+(on?"tocou":"NAO tocou")+e); try{ v.Transport.Stop(); }catch(Exception){} Espera(600); }
  void Video(string nome){ P("exporta video "+nome); foreach(Renderer q in v.Renderers){ string z=q.FileTypeName; if(!(z.Contains("AVC")||z.Contains("HEVC"))) continue; foreach(RenderTemplate t in q.Templates){ if(!t.IsValid()) continue; string x=t.Name; if(!x.Contains("1080")||x.Contains("4K")) continue; L("tocar.txt","modelo de video|"+z+" / "+x); var st=v.Render(B+@"..\sons\"+nome+".mp4",t,Timecode.FromSeconds(1),Timecode.FromSeconds(1)); L("tocar.txt","exportar video|"+st); return; } } L("tocar.txt","exportar video|sem modelo"); }
  static System.Windows.Forms.Timer relogio; // continua depois que o roteiro termina
  // vigia: anota em mudou.txt cada mudança do projeto feita com a mão
  System.Windows.Forms.Timer vigia; string Foto2(){ var b=new System.Text.StringBuilder(); try{ foreach(Track k in v.Project.Tracks){ b.Append(k.IsVideo()?"V":"A"); foreach(TrackEvent e in k.Events){ b.AppendFormat("[{0:0.00}+{1:0.00}",e.Start.ToMilliseconds()/1000,e.Length.ToMilliseconds()/1000); if(e.Selected) b.Append("*"); var ve=e as VideoEvent; if(ve!=null){ if(ve.Effects.Count>0) b.Append(" fx"+ve.Effects.Count+":"+ve.Effects[ve.Effects.Count-1].PlugIn.Name); if(ve.FadeIn.Transition!=null) b.Append(" tr:"+((Effect)ve.FadeIn.Transition).PlugIn.Name); } b.Append("]"); } b.Append(" "); } b.Append("| cursor "+(v.Transport.CursorPosition.ToMilliseconds()/1000).ToString("0.00")+(v.Transport.IsPlaying?" tocando":"")); }catch(Exception x){ b.Append("erro "+x.GetType().Name); } return b.ToString(); }
  void Vigia(){ string u=""; vigia=new System.Windows.Forms.Timer(); vigia.Interval=150; vigia.Tick+=delegate{ string a=Foto2(); if(a!=u){ u=a; L("mudou.txt",DateTime.Now.ToString("HH:mm:ss.fff")+" "+a); } }; vigia.Start(); }
  Dictionary<string,PlugInNode> gd; List<string> go; void Maos(Dictionary<string,PlugInNode> d,List<string> o,string ef){ gd=d; go=o; v.Project.Tracks.Clear(); string P0=@"Z:\home\USUARIO\vegas23\mesa\vitrine\"; vt=new VideoTrack(); v.Project.Tracks.Add(vt); at=new AudioTrack(); v.Project.Tracks.Add(at);
    var h=new Media(P0+"Horizonte.mp4"); var ec=new Media(P0+"Eclipse.mp4"); var so=new Media(P0+"Trilha.wav"); e1=vt.AddVideoEvent(Timecode.FromSeconds(0),Timecode.FromSeconds(15)); e1.AddTake(h.GetVideoStreamByIndex(0)); e2=vt.AddVideoEvent(Timecode.FromSeconds(12),Timecode.FromSeconds(15)); e2.AddTake(ec.GetVideoStreamByIndex(0)); e2.FadeIn.Length=Timecode.FromSeconds(3); a1=at.AddAudioEvent(Timecode.FromSeconds(0),Timecode.FromSeconds(27)); a1.AddTake(so.GetAudioStreamByIndex(0));
    if(ef.Contains(";")){ vt.Events.Clear(); string[] m=ef.StartsWith("Scene Detection;")?new[]{"Cenas","Eclipse"}:new[]{"Horizonte","Eclipse","Rio","Montanhas"}; int q=0; foreach(string nx in ef.Split(';')){ var md=new Media(P0+m[q%m.Length]+".mp4"); var e=vt.AddVideoEvent(Timecode.FromSeconds(q*12),Timecode.FromSeconds(11)); e.AddTake(md.GetVideoStreamByIndex(0)); q++; foreach(var k in o) if(k.StartsWith("video")&&d[k].Name==nx){ e.Effects.Add(new Effect(d[k])); break; } } }
    else if(ef!="") foreach(var k in o) if(k.StartsWith("video")&&d[k].Name==ef){ var f=new Effect(d[k]); e1.Effects.Add(f); if(f.IsOFX) foreach(OFXParameter p in f.OFXEffect.Parameters) L("controles.txt",ef+" | "+p.Name+" | "+p.Label+" | "+p.ParameterType+" | "+p.Enabled); break; }
    v.Transport.CursorPosition=Timecode.FromSeconds(4); v.UpdateUI(); Espera(800); Vigia(); }
  void Relogio(){ string u=""; relogio=new System.Windows.Forms.Timer(); relogio.Interval=250; relogio.Tick+=delegate{ string a; try{ a=v.Transport.IsPlaying?"tocando":"parado"; }catch(Exception x){ a="erro "+x.GetType().Name; } if(a!=u){ u=a; L("estado.txt",DateTime.Now.ToString("HH:mm:ss.fff")+" "+a+" cursor "+v.Transport.CursorPosition.ToMilliseconds()); } }; relogio.Start(); }
  void Exporta2(){ Monta(); Ve(1); TocaMede("antes de exportar",.5); Som("exp2"); TocaMede("depois de exportar o som",.5); Video("exp3"); TocaMede("depois de exportar video",.5); }
  void Exporta(){ Monta(); Ve(1); Som("exp1"); TocaMede("exportou o som sem ter tocado antes",.5); Ve(1.3); TocaMede("de novo, depois de mover o cursor",.5); Espera(5000); TocaMede("de novo, 5 s depois",.5);
    e1.Mute=!e1.Mute; Ve(1); e1.Mute=!e1.Mute; Ve(1); TocaMede("depois de editar",.5);
    v.NewProject(false,false); Espera(1000); Monta(); Ve(1); TocaMede("projeto novo",.5); Som("exp2"); TocaMede("tocou, exportou o som e tocou",.5); Video("exp3"); TocaMede("depois de exportar video",.5); Espera(4000); TocaMede("4 s depois do video",.5); }
  void Tocar(PlugInNode n){ Monta(); Ve(1); TocaMede("sem efeito",.5); var f=new Effect(n); e1.Effects.Add(f); Ve(1); Espera(4000); TocaMede("com o efeito, sem mexer",.5);
    int c=0; foreach(int alvo in new[]{1,3,8,20}){ while(c<alvo){ foreach(OFXParameter p in f.OFXEffect.Parameters){ if(c>=alvo) break; try{ if(p is OFXDoubleParameter){ var d=(OFXDoubleParameter)p; d.Value=d.Value==0?0.3:d.Value*.8; } else if(p is OFXBooleanParameter){ var d=(OFXBooleanParameter)p; d.Value=!d.Value; } else continue; P("mexe "+p.Name); PC(p); Ve(1+(c%7)*.03); c++; }catch(Exception){} } } TocaMede("depois de "+alvo+" mudanças",.5); Espera(6000); TocaMede("depois de "+alvo+" mudanças e 6 s",.5); }
    e1.Effects.Clear(); Ve(1); TocaMede("efeito removido",.5); Espera(5000); TocaMede("efeito removido e 5 s",.5); v.NewProject(false,false); Espera(1000); Monta(); Ve(1); TocaMede("projeto novo",.5); }
  void Controles(string k,PlugInNode n,int i){ string tipo=k.Split('|')[0]; if(tipo=="audio") return; Monta(); double s=1; Effect f;
    if(tipo=="transicao"){ e2.FadeIn.Length=Timecode.FromSeconds(2); f=new Effect(n); e2.FadeIn.Transition=f; s=4; }
    else if(tipo=="video"){ f=new Effect(n); e1.Effects.Add(f); }
    else { var g=new Media(n); var e=vt.AddVideoEvent(Timecode.FromSeconds(9),Timecode.FromSeconds(3)); e.AddTake(g.GetVideoStreamByIndex(0)); f=g.Generator; s=10; }
    string nm=tipo+"_"+i.ToString("000"); if(!f.IsOFX||f.OFXEffect==null){ L("notas.txt",k+"|sem controles OFX"); return; }
    F2(nm+"_c0",s); int q=0,foto=0; foreach(OFXParameter p in f.OFXEffect.Parameters){ string nome=p.Name+" ("+p.ParameterType+")"; try{
        if(p is OFXDoubleParameter){ var d=(OFXDoubleParameter)p; double o=d.Value,a=Lim2(Def(p),new[]{"DisplayMin","Min"},Math.Abs(o)>1?o*.2:0),b=Lim2(Def(p),new[]{"DisplayMax","Max"},Math.Abs(o)>1?o*2.5:1); foreach(double x in new[]{a,b,a+(b-a)*.7}){ P("controle "+nome+"="+x.ToString("0.###")); d.Value=x; PC(p); Ve(s+(foto++%7)*.03); } }
        else if(p is OFXIntegerParameter){ var d=(OFXIntegerParameter)p; int a=(int)Lim2(Def(p),new[]{"DisplayMin","Min"},0),b=(int)Lim2(Def(p),new[]{"DisplayMax","Max"},10); foreach(int x in new[]{a,b,(a+b)/2}){ P("controle "+nome+"="+x); d.Value=x; PC(p); Ve(s+(foto++%7)*.03); } }
        else if(p is OFXBooleanParameter){ var d=(OFXBooleanParameter)p; P("controle "+nome); d.Value=!d.Value; PC(p); Ve(s+(foto++%7)*.03); }
        else if(p is OFXChoiceParameter){ var d=(OFXChoiceParameter)p; int c=0; foreach(OFXChoice x in d.Choices){ if(c++>=6) break; if(leve&&x.Name.StartsWith("High")) continue; P("controle "+nome+"="+x.Name); d.Value=x; PC(p); Ve(s+(foto++%7)*.03); } }
        else if(p is OFXRGBParameter){ P("controle "+nome); ((OFXRGBParameter)p).Value=new OFXColor(.9,.2,.1); PC(p); Ve(s+(foto++%7)*.03); }
        else if(p is OFXRGBAParameter){ P("controle "+nome); ((OFXRGBAParameter)p).Value=new OFXColor(.1,.8,.2,.7); PC(p); Ve(s+(foto++%7)*.03); }
        else if(p is OFXDouble2DParameter){ P("controle "+nome); var x=((OFXDouble2DParameter)p).Value; x.X+=.15; x.Y+=.1; ((OFXDouble2DParameter)p).Value=x; PC(p); Ve(s+(foto++%7)*.03); }
        else if(p is OFXDouble3DParameter){ P("controle "+nome); var x=((OFXDouble3DParameter)p).Value; x.X+=.2; x.Y+=.2; ((OFXDouble3DParameter)p).Value=x; PC(p); Ve(s+(foto++%7)*.03); }
        else continue; q++; if(q%8==1&&q<60) F2(nm+"_c"+q,s);
      }catch(Exception x){ L("notas.txt",k+"|"+passo+" ["+nome+"]|"+x.GetType().Name+" "+x.Message.Replace("\r","").Replace("\n"," ")); } }
    F2(nm+"_cz",s); if(calma){ P("espera 20 s"); Espera(20000); } Toca("toca",s,400); L("notas.txt",k+"|controles "+q);
    if(so2){ for(int vz=1;vz<4;vz++) TocaMede("de novo, vez "+vz,.5); e1.Effects.Clear(); Ve(1); TocaMede("efeito removido",.5); } }
  // --- tudo junto, editando com o video tocando
  void Mistura(int sem,Dictionary<string,PlugInNode> d,List<string> o){
    var r=new Random(sem); var T=new List<PlugInNode>(); var V=new List<PlugInNode>(); var A=new List<PlugInNode>(); var G=new List<PlugInNode>();
    foreach(var k in o){ if(k.StartsWith("transicao")) T.Add(d[k]); else if(k.StartsWith("video")){ if(!d[k].Name.StartsWith("AI ")) V.Add(d[k]); } else if(k.StartsWith("audio")) A.Add(d[k]); else G.Add(d[k]); }
    Monta(); int ruins=0; Func<VideoEvent> E=delegate{ return vt.Events.Count==0?null:(VideoEvent)vt.Events[r.Next(vt.Events.Count)]; };
    for(int i=0;i<45;i++){ int q=r.Next(17); try{
      if(q==0||q==1){ var t=T[r.Next(T.Count)]; VideoEvent alvo=null; foreach(TrackEvent x in vt.Events) if(x.FadeIn.Length>Timecode.FromSeconds(0)) alvo=(VideoEvent)x; if(alvo==null) alvo=E(); P(i+" transicao "+t.Name); if(alvo.FadeIn.Length==Timecode.FromSeconds(0)) alvo.FadeIn.Length=Timecode.FromSeconds(1); alvo.FadeIn.Transition=new Effect(t); }
      else if(q==2||q==3){ var n=V[r.Next(V.Count)]; P(i+" fx evento "+n.Name); E().Effects.Add(new Effect(n)); }
      else if(q==4){ var n=V[r.Next(V.Count)]; P(i+" fx trilha "+n.Name); if(vt.Effects.Count<3) vt.Effects.Add(new Effect(n)); }
      else if(q==5||q==6){ var n=A[r.Next(A.Count)]; P(i+" fx audio "+n.Name); if(at.Effects.Count<5) at.Effects.Add(new Effect(n)); }
      else if(q==7){ var e=E(); P(i+" corta"); e.Split(Timecode.FromMilliseconds(e.Length.ToMilliseconds()*(0.2+0.6*r.NextDouble()))); }
      else if(q==8||q==9){ var e=E(); P(i+" redimensiona"); double ini=Math.Max(0,e.Start.ToMilliseconds()-800+1600*r.NextDouble()); e.AdjustStartLength(Timecode.FromMilliseconds(ini),Timecode.FromMilliseconds(400+5000*r.NextDouble()),r.Next(2)==0); }
      else if(q==10){ var e=E(); P(i+" move"); e.Start=Timecode.FromMilliseconds(8000*r.NextDouble()); }
      else if(q==11){ if(vt.Events.Count>2){ P(i+" apaga evento"); vt.Events.Remove(E()); } }
      else if(q==12){ foreach(TrackEvent x in vt.Events) if(x.FadeIn.Transition!=null){ P(i+" apaga transicao"); x.FadeIn.RemoveTransition(); break; } }
      else if(q==13){ var e=E(); P(i+" tira fx"); if(e.Effects.Count>0) e.Effects.RemoveAt(r.Next(e.Effects.Count)); }
      else if(q==14){ P(i+" desfaz"); using(var u=new UndoBlock("m")){ var e=E(); e.Effects.Add(new Effect(V[r.Next(V.Count)])); e.Split(Timecode.FromMilliseconds(e.Length.ToMilliseconds()*0.5)); u.Cancel=true; } }
      else if(q==15){ var g=G[r.Next(G.Count)]; P(i+" gerador "+g.Name); var md=new Media(g); var e=vt.AddVideoEvent(Timecode.FromMilliseconds(8000*r.NextDouble()),Timecode.FromSeconds(2)); e.AddTake(md.GetVideoStreamByIndex(0)); }
      else { P(i+" evento novo"); var e=vt.AddVideoEvent(Timecode.FromMilliseconds(8000*r.NextDouble()),Timecode.FromSeconds(3)); e.AddTake(m.GetVideoStreamByIndex(0)); }
      }catch(Exception x){ ruins++; L("notas.txt","mistura "+sem+" "+passo+": "+x.GetType().Name+" "+x.Message.Replace("\r","").Replace("\n"," ")); }
      if(i%6==1){ P(i+" tocar"); v.Transport.CursorPosition=Timecode.FromMilliseconds(5000*r.NextDouble()); v.Transport.Play(); }
      if(i%15==14){ P(i+" parar"); v.Transport.Stop(); v.Transport.CursorPosition=Timecode.FromMilliseconds(6000*r.NextDouble()); }
      Espera(60+r.Next(260)); P(i+" ok"); }
    P("parar"); v.Transport.Stop(); Espera(100); P("limpa"); v.Project.Tracks.Clear(); Espera(100); }
  int pausa=4500;
  void Vaza(Dictionary<string,PlugInNode> d,List<string> o){
    var V=new List<PlugInNode>(); PlugInNode sl=null; var T=new List<PlugInNode>(); foreach(var k in o){ if(k.StartsWith("video")&&!d[k].Name.StartsWith("AI ")) V.Add(d[k]); if(k.StartsWith("transicao")){ T.Add(d[k]); if(d[k].Name=="Slide") sl=d[k]; } }
    Action<double> Ver=delegate(double t){ v.Transport.CursorPosition=Timecode.FromSeconds(t); v.UpdateUI(); Espera(130); };
    Action<string> G=delegate(string g){ v.Transport.Stop(); Espera(pausa); P("## "+g); Espera(300); };
    Monta(); Ver(1); G("base");
    for(int i=0;i<15;i++){ v.Transport.CursorPosition=Timecode.FromSeconds(i%5); v.Transport.Play(); Espera(300); v.Transport.Stop(); } G("tocar e parar x15");
    e2.FadeIn.Length=Timecode.FromSeconds(2); for(int i=0;i<20;i++){ e2.FadeIn.Transition=new Effect(sl); Ver(3.5+i%5*0.2); e2.FadeIn.RemoveTransition(); } G("mesma transicao x20");
    foreach(var n in T){ e2.FadeIn.Transition=new Effect(n); Ver(3.9); e2.FadeIn.RemoveTransition(); } G("todas as transicoes, 1a vez");
    foreach(var n in T){ e2.FadeIn.Transition=new Effect(n); Ver(3.9); e2.FadeIn.RemoveTransition(); } G("todas as transicoes, 2a vez");
    for(int i=0;i<20;i++){ e1.Effects.Add(new Effect(V[3])); Ver(0.5+i%5*0.2); e1.Effects.RemoveAt(0); } G("mesmo efeito x20: "+V[3].Name);
    for(int z=1;z<4;z++){ foreach(var n in V){ try{ P("ef "+n.Name); e1.Effects.Add(new Effect(n)); Ver(1); e1.Effects.RemoveAt(0); }catch(Exception){} } G("todos os efeitos, vez "+z); }
    for(int i=0;i<20;i++){ e1.Split(Timecode.FromSeconds(1)); Ver(1.2); vt.Events.RemoveAt(1); e1.Length=Timecode.FromSeconds(4); Ver(1); } G("cortar e apagar x20");
    for(int i=0;i<20;i++){ var md=new Media(d[o.Find(x=>x.StartsWith("gerador"))]); var e=vt.AddVideoEvent(Timecode.FromSeconds(9),Timecode.FromSeconds(2)); e.AddTake(md.GetVideoStreamByIndex(0)); Ver(9.5); vt.Events.Remove(e); } G("gerador x20");
    v.NewProject(false,false); G("projeto novo"); }
  // troca de projeto com efeito na tela, sem pausa, por s segundos
  void Novo(Dictionary<string,PlugInNode> d,List<string> o,string q){ int s=int.Parse(q.Split(' ')[0]); string so=q.Contains(" ")?q.Substring(q.IndexOf(' ')+1):""; var V=new List<PlugInNode>(); var Ge=new List<PlugInNode>(); foreach(var k in o){ if(k.StartsWith("video")&&!d[k].Name.StartsWith("AI ")&&d[k].IsOFX&&(so==""||so.Contains(d[k].Name))) V.Add(d[k]); if(k.StartsWith("gerador")) Ge.Add(d[k]); }
    var r=new Random(3); var fim=DateTime.Now.AddSeconds(s); int n=0,ok=0; while(DateTime.Now<fim){ n++; P("volta "+n); try{ m=null; Monta(); var ef=V[n%V.Count]; P("volta "+n+" "+ef.Name); e1.Effects.Add(new Effect(ef)); var g=new Media(Ge[n%Ge.Count]); var e=vt.AddVideoEvent(Timecode.FromSeconds(9),Timecode.FromSeconds(2)); e.AddTake(g.GetVideoStreamByIndex(0));
        foreach(double t in new[]{1.0,9.5,3.5,r.NextDouble()*3}){ v.Transport.CursorPosition=Timecode.FromSeconds(t); v.UpdateUI(); Espera(n%3==0?10:90); } P("volta "+n+" novo"); v.NewProject(false,false); ok++; }catch(Exception x){ L("falhas.txt","volta "+n+" "+passo+" "+x.GetType().Name+" "+x.Message); Espera(200); } }
    L("voltas.txt",n+" com "+ok+" projetos novos"); }
  // um efeito que segura a placa pede quadros novos enquanto outros são devolvidos: repete sem pausa por s segundos
  void Quadro(Dictionary<string,PlugInNode> d,List<string> o,int s){ var V=new List<PlugInNode>(); var Ge=new List<PlugInNode>(); var T=new List<PlugInNode>(); foreach(var k in o){ if(k.StartsWith("video")&&!d[k].Name.StartsWith("AI ")&&d[k].IsOFX) V.Add(d[k]); if(k.StartsWith("gerador")) Ge.Add(d[k]); if(k.StartsWith("transicao")) T.Add(d[k]); }
    Monta(); e2.FadeIn.Length=Timecode.FromSeconds(2); var r=new Random(7); var fim=DateTime.Now.AddSeconds(s); int n=0; Action<double,int> Ver=delegate(double t,int ms){ v.Transport.CursorPosition=Timecode.FromSeconds(t); v.UpdateUI(); Espera(ms); };
    while(DateTime.Now<fim){ n++; try{ if(n%5==1) P("volta "+n); if(n%3==0){ e1.Effects.Clear(); e1.Effects.Add(new Effect(V[r.Next(V.Count)])); } if(n%7==0) e2.FadeIn.Transition=new Effect(T[r.Next(T.Count)]);
      Ver(r.NextDouble()*2.8,40); Ver(3.2+r.NextDouble()*1.6,40); var md=new Media(Ge[n%2==0?0:r.Next(Ge.Count)]); var e=vt.AddVideoEvent(Timecode.FromSeconds(9),Timecode.FromSeconds(2)); e.AddTake(md.GetVideoStreamByIndex(0)); Ver(9.2+r.NextDouble(),60); Ver(5+r.NextDouble()*2.5,30); vt.Events.Remove(e); }catch(Exception x){ L("falhas.txt","volta "+n+" "+x.Message); } }
    L("voltas.txt",""+n); }
  public void FromVegas(Vegas vegas){ v=vegas; string modo=File.ReadAllText(B+@"..\modo.txt").Trim(); modoCena=modo.StartsWith("cena"); Avisos(); try{
      Espera(1500); P("lista"); var d=new Dictionary<string,PlugInNode>(); var o=new List<string>();
      Anda(v.Transitions,"transicao",d,o,0); Anda(v.VideoFX,"video",d,o,0); Anda(v.Generators,"gerador",d,o,0); Anda(v.AudioFX,"audio",d,o,0);
      var feito=new HashSet<string>(); if(File.Exists(B+"res.txt")) foreach(var l in File.ReadAllLines(B+"res.txt")) if(l.StartsWith("INI|")) feito.Add(l.Substring(4));
      var fila=new List<string>(); if(modo.StartsWith("rep ")){ var q=modo.Split(' '); for(int i=1;i<=int.Parse(q[2]);i++) fila.Add("mistura|"+q[1]+"|"+i); } else if(modo.StartsWith("mistura")){ var q=modo.Split(' '); for(int i=int.Parse(q[1]);i<=int.Parse(q[2]);i++) fila.Add("mistura|"+i); } else fila=o;
      if(modo.StartsWith("cheio ")){ var q=modo.Split(' '); fila=new List<string>(); for(int i=int.Parse(q[1]);i<=int.Parse(q[2]);i++) Mistura(i,d,o); P("## cheia, agora a máscara"); Maos(d,o,"AI Smart Mask 2.0"); L("res.txt","CENA"); return; }
      if(modo=="diag"){ Monta(); L("diag.txt","valido "+m.IsValid()+" offline "+m.IsOffline()+" dur "+m.Length+" vid "+m.HasVideo()+" aud "+m.HasAudio()+" evento "+e1.ActiveTake.Media.FilePath+" mudo "+e1.Mute+" trilhas "+v.Project.Tracks.Count);
        for(int i=0;i<8;i++){ F2("diag_"+i,1+i*0.3); Espera(i<4?100:1500); } v.WaitForIdle(); F2("diag_8",1); v.Transport.CursorPosition=Timecode.FromSeconds(1); v.UpdateUI(); Espera(1500); P("s"); v.SaveSnapshot(B+@"..\fotos\diag_9.png",ImageFileFormat.PNG);
        foreach(Renderer r in v.Renderers){ string te=""; int nt=0; try{ foreach(RenderTemplate t in r.Templates){ nt++; if(nt<4) te+=" ["+t.Name+" ok="+t.IsValid()+"]"; } }catch(Exception x){ te=x.Message; } L("diag.txt",r.FileTypeName+" | "+r.FileExtension+" | "+nt+te); }
        L("res.txt","FIM"); v.Exit(); return; }
      if(modo.StartsWith("novo ")){ Novo(d,o,modo.Substring(5)); L("res.txt","FIM"); v.Exit(); return; }
      if(modo.StartsWith("quadro ")){ Quadro(d,o,int.Parse(modo.Substring(7))); L("res.txt","FIM"); v.Exit(); return; }
      if(modo.StartsWith("curto ")){ pausa=500; int vz=int.Parse(modo.Substring(6)); for(int i=1;i<=vz;i++){ P("### vez "+i); m=null; try{ Vaza(d,o); }catch(Exception x){ L("falhas.txt","vez "+i+" "+passo+" "+x.GetType().Name+" "+x.Message); } L("voltas.txt",i+" "+DateTime.Now.ToString("HH:mm:ss")); } L("res.txt","FIM"); v.Exit(); return; }
      if(modo=="vaza"){ Vaza(d,o); L("res.txt","FIM"); v.Exit(); return; }
      if(modo=="cena exporta"){ Monta(); Ve(1); Som("exp1"); Ve(.5); Relogio(); L("res.txt","CENA"); return; }
      if(modo.StartsWith("cena maos")){ Maos(d,o,modo.Length>10?modo.Substring(10):""); L("res.txt","CENA"); return; }
      if(modo=="cena vitrine"){ Vitrine(d,o); L("res.txt","CENA"); return; }
      if(modo=="cena simples"){ Monta(); Ve(.5); Relogio(); L("res.txt","CENA"); return; }
      if(modo=="cena"){ Monta(); e2.FadeIn.Length=Timecode.FromSeconds(2); foreach(var k in o) if(d[k].Name=="Barn Door"||d[k].UniqueID.EndsWith("barndoor}")){ e2.FadeIn.Transition=new Effect(d[k]); break; } v.Transport.CursorPosition=Timecode.FromSeconds(4); v.UpdateUI(); L("res.txt","CENA"); return; }
      if(modo=="prova"||modo.StartsWith("so ")||modo.StartsWith("leve ")||modo.StartsWith("calma ")){ Monta(); F2("base_1",1); e2.FadeIn.Length=Timecode.FromSeconds(2); F2("base_37",3.7); F2("base_43",4.3); Som("base"); }
      so2=modo.StartsWith("so ")||modo.StartsWith("calma "); leve=modo.StartsWith("leve "); calma=modo.StartsWith("calma "); string so=modo.StartsWith("so ")?modo.Substring(3):leve?modo.Substring(5):calma?modo.Substring(6):modo.StartsWith("tocar exporta")?"Quick Blur":modo.StartsWith("tocar ")?modo.Substring(6):null; foreach(var k in fila){ if(so!=null&&(!d.ContainsKey(k)||d[k].Name!=so)) continue; if(feito.Contains(k)|| (modo=="controles"&&d.ContainsKey(k)&&(d[k].Name=="AI Z-Depth"||d[k].Name=="AI Smart Mask 2.0"||!d[k].IsOFX))) continue; L("res.txt","INI|"+k); var t=DateTime.Now; P("== "+k+(d.ContainsKey(k)?" "+d[k].Name:""));
        try{ if(modo=="prova") Prova(k,d[k],o.IndexOf(k)); else if(modo=="tocar exporta") Exporta(); else if(modo=="tocar exporta2") Exporta2(); else if(modo.StartsWith("tocar ")) Tocar(d[k]); else if(modo=="controles"||so!=null) Controles(k,d[k],o.IndexOf(k)); else if(modo=="todos") Testa(k.Split('|')[0],d[k]); else Mistura(int.Parse(k.Split('|')[1]),d,o); L("res.txt","OK|"+k+"|"+(int)(DateTime.Now-t).TotalMilliseconds); }
        catch(Exception x){ L("res.txt","ERRO|"+k+"|"+passo+"|"+x.GetType().Name+": "+x.Message.Replace("\r","").Replace("\n"," ")); } }
      L("res.txt","FIM"); }catch(Exception x){ L("res.txt","GERAL|"+passo+"|"+x.ToString().Replace("\r","").Replace("\n"," ")); }
    try{ v.Project.Tracks.Clear(); v.NewProject(false,false);}catch{} P("sair"); var prin=Thread.CurrentThread; var tv=new Thread(delegate(){ for(int i=0;i<3;i++){ Thread.Sleep(7000); try{ prin.Suspend(); System.Diagnostics.StackTrace st=null; try{ st=new System.Diagnostics.StackTrace(prin,false); }finally{ prin.Resume(); } L("saida-presa.txt",DateTime.Now+"\n"+st); }catch(Exception x){ L("saida-presa.txt",x.Message); } } }); tv.IsBackground=true; tv.Start(); v.Exit(); }
}
