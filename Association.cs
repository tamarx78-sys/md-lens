using System;
using System.IO;
using System.Windows.Forms;
using Microsoft.Win32;
using System.Runtime.InteropServices;
using System.Diagnostics;
class Setup {
 const string id="MDLens.Markdown", p=@"Software\Classes\"+id,c=@"Software\MDLens\Capabilities",r=@"Software\RegisteredApplications",o=@"Software\Classes\.md\OpenWithProgids",s=p+@"\shell\open\command";
 static RegistryKey root=Registry.CurrentUser;
 static string Get(string path,string name=""){using(var k=root.OpenSubKey(path))return k==null?null:k.GetValue(name) as string;}
 static void Put(string path,string name,string v){using(var k=root.CreateSubKey(path))k.SetValue(name,v);}
 static void Remove(string path,string name){using(var k=root.OpenSubKey(path,true))if(k!=null)k.DeleteValue(name,false);}
 [DllImport("shell32.dll")] static extern void SHChangeNotify(int e,uint f,IntPtr a,IntPtr b);
 static void Apply(bool add){
 string dir=AppDomain.CurrentDomain.BaseDirectory,exe=dir+"MDLens.exe",ico=dir+"MDLens-Document.ico",cmd="\""+exe+"\" \"%1\"";
 string owner=Get(s),target=Get(r,"MD Lens");
 if((owner!=null && owner!=cmd)||(target!=null && target!=c))throw new Exception("別の場所の MD Lens が登録されています。元の場所で解除してください。");
 if(add){
 if(!File.Exists(exe)||!File.Exists(ico))throw new Exception("MDLens.exe と MDLens-Document.ico と同じフォルダーに置いてください。");
 Put(s,"",cmd);Put(p,"","Markdown Document (MD Lens)");Put(p+@"\DefaultIcon","","\""+ico+"\",0");
 Put(c,"ApplicationName","MD Lens");Put(c,"ApplicationDescription","Markdown viewer for Chrome");Put(c,"ApplicationIcon","\""+exe+"\",0");
 Put(c+@"\FileAssociations",".md",id);Put(r,"MD Lens",c);
 using(var k=root.CreateSubKey(o))k.SetValue(id,new byte[0],RegistryValueKind.None);
 }else{
 if(owner!=cmd)throw new Exception("この場所の登録はありません。");
 if(Get(@"Software\Microsoft\Windows\CurrentVersion\Explorer\FileExts\.md\UserChoice","ProgId")==id)throw new Exception("先に Windows の既定のアプリで .md を別のアプリに変更してください。");
 Remove(o,id);Remove(r,"MD Lens");root.DeleteSubKeyTree(c,false);root.DeleteSubKeyTree(p,false);
 }
 }
 [STAThread] static int Main(){
 try{
#if TEST
 string t=@"Software\MDLensTest_"+Guid.NewGuid();
 using(root=Registry.CurrentUser.CreateSubKey(t)){
 try{Put(o,"other","ok");Apply(true);Apply(true);if(Get(c+@"\FileAssociations",".md")!=id||!Get(p+@"\DefaultIcon").EndsWith("ico\",0")||!Get(s).EndsWith("\"%1\""))return 2;Apply(false);if(Get(s)!=null||Get(o,"other")!="ok"||Get(r,"MD Lens")!=null)return 3;}
 finally{Registry.CurrentUser.DeleteSubKeyTree(t);}
 }
 Console.WriteLine("PASS");
#else
 var a=MessageBox.Show("現在のユーザーの .md 用アプリ候補に MD Lens を登録しますか？\n\nはい　登録して Windows の既定のアプリを開く\nいいえ　登録を解除する\nキャンセル　変更しない","MD Lens",MessageBoxButtons.YesNoCancel,MessageBoxIcon.Question,MessageBoxDefaultButton.Button3);
 if(a==DialogResult.Cancel)return 0;
 Apply(a==DialogResult.Yes);SHChangeNotify(0x8000000,0,IntPtr.Zero,IntPtr.Zero);
 if(a==DialogResult.Yes){MessageBox.Show("登録しました。次の画面で MD Lens を検索し、.md の既定に指定してください。","MD Lens");Process.Start("ms-settings:defaultapps");}
 else MessageBox.Show("登録を解除しました。","MD Lens");
#endif
 return 0;}catch(Exception e){
#if TEST
 Console.WriteLine(e.Message);
#else
 MessageBox.Show(e.Message,"MD Lens");
#endif
 return 1;}
 }
}
