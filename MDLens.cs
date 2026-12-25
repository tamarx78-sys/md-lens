using System;
using System.IO;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Diagnostics;
using System.Reflection;
using System.Threading;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Win32;
[assembly: AssemblyTitle("MD Lens")]
[assembly: AssemblyProduct("MD Lens")]
[assembly: AssemblyDescription("Markdown viewer for Windows")]
[assembly: AssemblyVersion("2.2.0.0")]
[assembly: AssemblyFileVersion("2.2.0.0")]
class MDLens {
 static string Read(string key){using(var s=new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream(key)))return s.ReadToEnd();}
 static string Encode(string s){return Convert.ToBase64String(Encoding.UTF8.GetBytes(s));}
 static string Asset(string name){
  using(var src=Assembly.GetExecutingAssembly().GetManifestResourceStream(name))
  using(var data=new MemoryStream()){src.CopyTo(data);return Convert.ToBase64String(data.ToArray());}
 }
 static string Chrome(){
  foreach(var root in new[]{Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)}){
   string p=Path.Combine(root,@"Google\Chrome\Application\chrome.exe");if(File.Exists(p))return p;
  }
  foreach(var h in new[]{"HKEY_CURRENT_USER","HKEY_LOCAL_MACHINE"}){
   var p=Registry.GetValue(h+@"\Software\Microsoft\Windows\CurrentVersion\App Paths\chrome.exe","",null) as string;
   if(File.Exists(p))return p;
  }
  throw new Exception("Google Chrome が見つかりません。");
 }
 static string Page(string[] files){
  string docs=String.Join(",",files.Select(p=>"['"+Encode(Path.GetFileName(p))+"','"+Encode(File.ReadAllText(p,new UTF8Encoding(false,true)))+"']"));
  return Read("view").Replace("MDNONCE",Guid.NewGuid().ToString("N")).Replace("/*DOCS*/",docs).Replace("/*MARKED*/",Read("marked")).Replace("LENS_PNG",Asset("png")).Replace("LENS_SVG",Asset("svg"));
 }
 static byte[] html;
 static string host,path;
 static Stopwatch idle=Stopwatch.StartNew();
 static void Respond(TcpClient c){
  using(c)try{
   c.ReceiveTimeout=3000;c.SendTimeout=10000;
   var stream=c.GetStream();var req=new StringBuilder();int ch;
   while(req.Length<8192&&(ch=stream.ReadByte())!=-1){req.Append((char)ch);if(ch==10&&req.ToString().EndsWith("\r\n\r\n"))break;}
   var lines=req.ToString().Split('\n');
   if(!lines.Any(l=>l.Trim().Equals("Host: "+host,StringComparison.OrdinalIgnoreCase)))return;
   bool main=lines[0]=="GET "+path+" HTTP/1.1\r",ping=lines[0]=="GET "+path+"alive HTTP/1.1\r";
   if(main||ping)lock(idle)idle.Restart();
   var head=Encoding.ASCII.GetBytes("HTTP/1.1 "+(main?"200 OK":ping?"204 No Content":"404 Not Found")+"\r\nContent-Type: text/html; charset=utf-8\r\nX-Content-Type-Options: nosniff\r\nX-Frame-Options: DENY\r\nReferrer-Policy: no-referrer\r\nCache-Control: no-store\r\nConnection: close\r\nContent-Length: "+(main?html.Length:0)+"\r\n\r\n");
   stream.Write(head,0,head.Length);if(main)stream.Write(html,0,html.Length);
  }catch(IOException){}catch(SocketException){}
 }
 [STAThread] static void Main(string[] args){
  try{
   string chrome=Chrome();
   foreach(var f in args){
    if(!new[]{".md",".markdown",".mdx",".txt"}.Contains(Path.GetExtension(f).ToLowerInvariant()))
     throw new Exception("Markdown またはテキストファイルを指定してください。");
   }
   html=Encoding.UTF8.GetBytes(Page(args));
   var server=new TcpListener(IPAddress.Loopback,0);server.Start();
   host="127.0.0.1:"+((IPEndPoint)server.LocalEndpoint).Port;path="/"+Guid.NewGuid().ToString("N")+"/";
   #if TEST
   File.WriteAllText("local.url.txt","http://"+host+path);
   #else
   Process.Start(new ProcessStartInfo(chrome,"--app=http://"+host+path){UseShellExecute=false});
   #endif
   while(true){
    lock(idle)if(idle.Elapsed.TotalSeconds>150)break;
    if(server.Pending()){var c=server.AcceptTcpClient();ThreadPool.QueueUserWorkItem(_=>Respond(c));}
    else Thread.Sleep(200);
   }
   server.Stop();
  }catch(Exception ex){MessageBox.Show(ex.Message,"MD Lens");}
 }
}


