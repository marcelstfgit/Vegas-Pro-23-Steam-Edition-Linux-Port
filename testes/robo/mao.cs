// clica, arrasta e digita dentro do Wine, sem tocar no mouse do computador
using System; using System.IO; using System.Threading; using System.Runtime.InteropServices; using System.Text; using System.Collections.Generic;
class Mao {
  [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern short VkKeyScan(char c); [DllImport("user32.dll")] static extern bool SetCursorPos(int x,int y);
  [DllImport("user32.dll")] static extern void mouse_event(uint f,int dx,int dy,uint d,IntPtr e);
  [DllImport("user32.dll")] static extern void keybd_event(byte v,byte s,uint f,IntPtr e);
  [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr h,int n); [DllImport("user32.dll")] static extern bool MoveWindow(IntPtr h,int x,int y,int w,int a,bool p); [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr h);
  [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int GetWindowText(IntPtr h,StringBuilder s,int n);
  [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int GetClassName(IntPtr h,StringBuilder s,int n);
  [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
  [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h,out R r);
  delegate bool EP(IntPtr h,IntPtr l); [DllImport("user32.dll")] static extern bool EnumWindows(EP p,IntPtr l);
  [DllImport("user32.dll")] static extern IntPtr SendMessageTimeout(IntPtr h,uint m,IntPtr w,IntPtr l,uint f,uint t,out IntPtr r);
  struct R{ public int l,t,r,b; }
  static void Mv(int x,int y){ SetCursorPos(x,y); mouse_event(1,0,0,0,IntPtr.Zero); }
  static void K(byte v,bool up){ keybd_event(v,0,up?2u:0u,IntPtr.Zero); }
  static List<IntPtr> Js(){ var o=new List<IntPtr>(); EnumWindows(delegate(IntPtr h,IntPtr l){ R r; GetWindowRect(h,out r); if(IsWindowVisible(h)&&r.r-r.l>20&&r.b-r.t>20) o.Add(h); return true; },IntPtr.Zero); return o; }
  static string T(IntPtr h){ var s=new StringBuilder(200); GetWindowText(h,s,200); return s.ToString(); }
  static void Main(string[] a){ string f=a[0]; foreach(string l0 in File.ReadAllLines(f)){ var q=l0.Trim().Split(' '); try{ switch(q[0]){
    case "clica": Mv(int.Parse(q[1]),int.Parse(q[2])); Thread.Sleep(60); int n=q.Length>3?int.Parse(q[3]):1; for(int i=0;i<n;i++){ mouse_event(2,0,0,0,IntPtr.Zero); Thread.Sleep(35); mouse_event(4,0,0,0,IntPtr.Zero); Thread.Sleep(50);} break;
    case "direito": Mv(int.Parse(q[1]),int.Parse(q[2])); Thread.Sleep(60); mouse_event(8,0,0,0,IntPtr.Zero); Thread.Sleep(35); mouse_event(16,0,0,0,IntPtr.Zero); break;
    case "arrasta": { int x1=int.Parse(q[1]),y1=int.Parse(q[2]),x2=int.Parse(q[3]),y2=int.Parse(q[4]),ms=q.Length>5?int.Parse(q[5]):400; Mv(x1,y1); Thread.Sleep(80); mouse_event(2,0,0,0,IntPtr.Zero); Thread.Sleep(80); int p=Math.Max(6,ms/16); for(int i=1;i<=p;i++){ Mv(x1+(x2-x1)*i/p,y1+(y2-y1)*i/p); Thread.Sleep(16);} Thread.Sleep(60); mouse_event(4,0,0,0,IntPtr.Zero); break; }
    case "tecla": { byte m=0; string k=q[1]; if(k.StartsWith("ctrl+")){ m=0x11; k=k.Substring(5);} else if(k.StartsWith("alt+")){ m=0x12; k=k.Substring(4);} else if(k.StartsWith("shift+")){ m=0x10; k=k.Substring(6);} byte v= k=="del"?(byte)0x2E:k=="esc"?(byte)0x1B:k=="enter"?(byte)0x0D:k=="espaco"?(byte)0x20:k=="esq"?(byte)0x25:k=="dir"?(byte)0x27:k=="cima"?(byte)0x26:k=="baixo"?(byte)0x28:k=="home"?(byte)0x24:k=="tab"?(byte)9:k.StartsWith("f")&&k.Length>1?(byte)(0x6F+int.Parse(k.Substring(1))):(byte)char.ToUpper(k[0]); if(m!=0)K(m,false); K(v,false); Thread.Sleep(30); K(v,true); if(m!=0)K(m,true); break; }
    case "digita": foreach(char ch in l0.Substring(7)){ short vk=VkKeyScan(ch); byte b=(byte)(vk&255); int sh=vk>>8; if((sh&1)!=0)K(0x10,false); K(b,false); Thread.Sleep(12); K(b,true); if((sh&1)!=0)K(0x10,true); Thread.Sleep(12); } break;
    case "espera": Thread.Sleep(int.Parse(q[1])); break;
    case "frente": foreach(var h in Js()) if(T(h).Contains(l0.Substring(7).Trim())) SetForegroundWindow(h); break;
    case "tamanho": foreach(var h in Js()) if(T(h).Contains("VEGAS Pro")){ R r; GetWindowRect(h,out r); if(r.r-r.l<400) continue; ShowWindow(h,9); MoveWindow(h,int.Parse(q[1]),int.Parse(q[2]),int.Parse(q[3]),int.Parse(q[4]),true); } break;
    case "janelas": foreach(var h in Js()){ R r; GetWindowRect(h,out r); var c=new StringBuilder(100); GetClassName(h,c,100); if(c.ToString().StartsWith("Shell")||r.r-r.l<30) continue; Console.WriteLine(h.ToString("X")+" | "+T(h)+" | "+c+" | "+r.l+","+r.t+" "+(r.r-r.l)+"x"+(r.b-r.t)); } break;
    case "vivo": { bool ok=true; foreach(var h in Js()) if(T(h).Contains("VEGAS Pro")){ IntPtr z; if(SendMessageTimeout(h,0,IntPtr.Zero,IntPtr.Zero,2,q.Length>1?uint.Parse(q[1]):5000,out z)==IntPtr.Zero) ok=false; } Console.WriteLine(ok?"vivo":"SEM RESPOSTA"); break; }
    } }catch(Exception x){ Console.WriteLine("erro "+l0+" "+x.Message); } } } }
