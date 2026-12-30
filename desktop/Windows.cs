using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Diagnostics;
using System.Globalization;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Imaging;

#pragma warning disable 0649
class Item {
 public string id,kind,name,wallet,dest,date,note,category;
 public long total,amount,saved;
}
class Book {
 public string nick,error,month;
 public int dark;
 public long income,expense,limit;
 public Item[] wallets,balances,rows,plans;
 public string[] groups;
 public Dictionary<string,long> by;
}
#pragma warning restore 0649
public class Finora:Window {
 readonly Process node=new Process();
 readonly JavaScriptSerializer json=new JavaScriptSerializer{MaxJsonLength=int.MaxValue};
 readonly CultureInfo tr=CultureInfo.GetCultureInfo("tr-TR");
 readonly BitmapImage logo=new BitmapImage(new Uri(Path.GetFullPath("assets/icon.png")));
 Book b;
 StackPanel body;
 string month=DateTime.Today.ToString("yyyy-MM"),filter="Tümü";
 string[] pages={"Özet","İşlem","Geçmiş","Cüzdan","Plan","Hesap"};
 string[] kinds={"in","out","move"},types={"Gelir","Gider","Transfer"},pk={"limit","goal","bill"},pt={"Aylık bütçe","Birikim hedefi","Abonelik"};
 string ink,muted,card,bg,green;
 const string white="#FFFFFF",mint="#AEF5C8",pine="#104E3A";
 static Brush C(string hex){return (Brush)new BrushConverter().ConvertFromString(hex);}
 string TL(long x){return (x/100m).ToString("N2",tr)+" ₺";}
 string Money(long x){return x==0?"":(x/100m).ToString("F2",tr);}
 string NameOf(string id){return b.wallets.First(w=>w.id==id).name;}
 void Call(object q){
  node.StandardInput.WriteLine(Convert.ToBase64String(Encoding.UTF8.GetBytes(json.Serialize(q))));
  var s=node.StandardOutput.ReadLine();
  if(s==null)throw new Exception("Veri motoru açılamadı. Node.js 24 kurulumunu kontrol edin.");
  Book next=json.Deserialize<Book>(s);
  if(next.error!=null)throw new Exception(next.error);
  b=next;month=b.month;
 }
 TextBlock T(string s,double size=15,string color=null,bool bold=false){
  return new TextBlock{Text=s,TextWrapping=TextWrapping.Wrap,Foreground=C(color??ink),FontSize=size,FontWeight=bold||size>=20?FontWeights.SemiBold:FontWeights.Normal,Margin=new Thickness(0,3,0,3),VerticalAlignment=VerticalAlignment.Center};
 }
 Border Box(UIElement child,string color=null,int pad=18){
  return new Border{Child=child,Padding=new Thickness(pad),Background=C(color??card),CornerRadius=new CornerRadius(16),Margin=new Thickness(0,0,0,14)};
 }
 StackPanel Stack(params UIElement[] elements){
  var p=new StackPanel();foreach(var e in elements)p.Children.Add(e);return p;
 }
 DockPanel Line(UIElement left,params UIElement[] right){
  var p=new DockPanel();foreach(var e in right.Reverse()){DockPanel.SetDock(e,Dock.Right);p.Children.Add(e);}p.Children.Add(left);return p;
 }
 Button Btn(string title,Action action,string color=null,string fg=white){
  var bt=new Button{Content=title,FontSize=14,FontWeight=FontWeights.SemiBold,Background=C(color??"#157453"),Foreground=C(fg),Height=40,Padding=new Thickness(15,0,15,0),Margin=new Thickness(4,3,0,3),Cursor=System.Windows.Input.Cursors.Hand};
  var border=new FrameworkElementFactory(typeof(Border));
  border.SetValue(Border.BackgroundProperty,new TemplateBindingExtension(Control.BackgroundProperty));
  border.SetValue(Border.CornerRadiusProperty,new CornerRadius(10));
  border.SetValue(Border.PaddingProperty,new TemplateBindingExtension(Control.PaddingProperty));
  var cp=new FrameworkElementFactory(typeof(ContentPresenter));
  cp.SetValue(FrameworkElement.HorizontalAlignmentProperty,HorizontalAlignment.Center);
  cp.SetValue(FrameworkElement.VerticalAlignmentProperty,VerticalAlignment.Center);
  border.AppendChild(cp);bt.Template=new ControlTemplate(typeof(Button)){VisualTree=border};
  bt.MouseEnter+=(s,e)=>bt.Opacity=.78;bt.MouseLeave+=(s,e)=>bt.Opacity=1;
  bt.Click+=(s,e)=>{try{action();}catch(Exception ex){MessageBox.Show(this,ex.Message,"Finora");}};
  return bt;
 }
 TextBox Field(StackPanel p,string title,string value=""){
  p.Children.Add(T(title,14,muted,true));
  var t=new TextBox{Text=value,Padding=new Thickness(10,7,10,7),FontSize=16,Margin=new Thickness(0,0,0,9),BorderBrush=C("#A0B8AF"),Background=C(bg),Foreground=C(ink),CaretBrush=C(ink)};
  p.Children.Add(t);return t;
 }
 ComboBox Choice(StackPanel p,string title,string[] items,int index=0){
  var c=new ComboBox{ItemsSource=items,SelectedIndex=Math.Max(0,index),Padding=new Thickness(9,7,9,7),FontSize=15,Margin=new Thickness(0,0,0,9)};
  p.Children.Add(T(title,14,muted,true));p.Children.Add(c);return c;
 }
 DatePicker DateField(StackPanel p,string date){
  var c=new DatePicker{SelectedDate=date==null?DateTime.Today:DateTime.ParseExact(date,"yyyy-MM-dd",CultureInfo.InvariantCulture),FontSize=16,Margin=new Thickness(0,0,0,9),Language=System.Windows.Markup.XmlLanguage.GetLanguage("tr-TR")};
  p.Children.Add(T("Tarih",14,muted,true));p.Children.Add(c);return c;
 }
 string DateOf(DatePicker d){if(!d.SelectedDate.HasValue)throw new Exception("Tarih seçin.");return d.SelectedDate.Value.ToString("yyyy-MM-dd");}
 void Draw(int page=0,Item edit=null){
  bool dark=b.dark==1;
  ink=dark?"#EFFAF4":"#15392F";muted=dark?"#B3CFC4":"#537267";card=dark?"#213C35":white;bg=dark?"#122821":"#F1F6F3";green=dark?mint:"#117350";
  Background=C(bg);
  var root=new DockPanel{Background=C(bg)};
  var side=Stack(new Image{Source=logo,Width=64,Height=64,HorizontalAlignment=HorizontalAlignment.Left},T("Finora",29,white),T("KİŞİSEL FİNANS",11,mint,true));
  side.Children.Add(new Border{Height=30});
  string[] icons={"◫","＋","≡","◈","◎","⚙"};
  for(int i=0;i<6;i++){
   int n=i;var button=Btn(icons[i]+"    "+pages[i],()=>Draw(n),i==page?mint:pine,i==page?pine:white);
   button.Height=48;side.Children.Add(button);
  }
  var rail=new DockPanel{Width=195,Background=C(pine),LastChildFill=true};
  var profile=Stack(T(String.IsNullOrWhiteSpace(b.nick)?"Misafir":b.nick,16,white,true),T("●  Bu bilgisayarda",13,mint));
  profile.Margin=new Thickness(24);DockPanel.SetDock(profile,Dock.Bottom);rail.Children.Add(profile);
  side.Margin=new Thickness(14,30,14,0);rail.Children.Add(side);root.Children.Add(rail);
  var head=Line(T(pages[page],30),Btn("＋  İşlem ekle",()=>Draw(1)));
  if(page==0||page==2){
   var dt=DateTime.ParseExact(month+"-01","yyyy-MM-dd",CultureInfo.InvariantCulture);
   Action<int> shift=n=>{Call(new{month=dt.AddMonths(n).ToString("yyyy-MM")});Draw(page);};
   head=Line(T(pages[page],30),Btn("‹",()=>shift(-1),card,ink),Btn(dt.ToString("MMMM yyyy",tr),()=>{Call(new{});Draw(page);},card,ink),Btn("›",()=>shift(1),card,ink));
  }else if(page==1)head=Line(T(edit==null?"Yeni işlem":"İşlemi düzenle",28));
  head.Margin=new Thickness(0,0,0,18);
  body=Stack(head);body.Margin=new Thickness(30,24,30,25);body.MaxWidth=1050;
  root.Children.Add(new ScrollViewer{Content=body,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalContentAlignment=HorizontalAlignment.Stretch});
  Content=root;
  switch(page){case 0:Overview();break;case 1:Entry(edit);break;case 2:History();break;case 3:Wallets();break;case 4:Plans(edit);break;case 5:Account();break;}
 }
 void Add(UIElement e){body.Children.Add(e);}
 void Bar(StackPanel p,string label,long val,long max){
  p.Children.Add(Line(T(label),T(TL(val),15,ink,true)));
  var grid=new Grid{Height=9,Background=C(bg),Margin=new Thickness(0,4,0,12)};
  double f=Math.Min(1,(double)val/Math.Max(1,max));
  grid.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(f,GridUnitType.Star)});
  grid.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1-f,GridUnitType.Star)});
  grid.Children.Add(new Border{Background=C(val>max?"#D86255":green),CornerRadius=new CornerRadius(4)});p.Children.Add(grid);
 }
 void Overview(){
  Add(Box(Line(Stack(T("TÜM CÜZDANLAR",12,mint,true),T(TL(b.balances.Sum(w=>w.total)),36,white),T("Ayın farkı   "+TL(b.income-b.expense),15,white)),Btn("＋  İşlem ekle",()=>Draw(1),mint,pine)),pine,24));
  var grid=new UniformGrid{Columns=2};
  var a=Box(Stack(T("↗   Gelir",15,muted,true),T(TL(b.income),24,green)));a.Margin=new Thickness(0,0,7,14);grid.Children.Add(a);
  var z=Box(Stack(T("↘   Gider",15,muted,true),T(TL(b.expense),24,b.dark==1?"#FFA99A":"#B24640")));z.Margin=new Thickness(7,0,0,14);grid.Children.Add(z);Add(grid);
  var p=Stack(T("Harcama dağılımı",20));
  if(b.limit>0)Bar(p,"Bütçe  ·  "+TL(b.limit),b.expense,b.limit);
  if(b.by.Count==0)p.Children.Add(T("Bu ay henüz gider yok.",15,muted));
  foreach(var pair in b.by.OrderByDescending(k=>k.Value))Bar(p,pair.Key,pair.Value,b.expense);
  Add(Box(p));Add(Line(T("Son işlemler",20),Btn("Geçmiş  ›",()=>Draw(2),card,green)));
  Rows(b.rows.Where(r=>r.date.StartsWith(month)).Take(4),false);
 }
 void Entry(Item r){
  var p=Stack();
  var k=Choice(p,"İşlem türü",types,r==null?1:Array.IndexOf(kinds,r.kind));
  var names=b.wallets.Select(x=>x.name).ToArray();
  var w=Choice(p,"Kaynak cüzdan",names,r==null?0:Array.FindIndex(b.wallets,x=>x.id==r.wallet));
  var from=Stack();var cat=Choice(from,"Kategori",b.groups,r==null?2:Array.IndexOf(b.groups,r.category));
  var to=Stack();var dest=Choice(to,"Hedef cüzdan",names,r==null||r.dest==null?Math.Min(1,names.Length-1):Array.FindIndex(b.wallets,x=>x.id==r.dest));
  if(names.Length<2)to.Children.Add(Btn("Önce ikinci bir cüzdan oluştur",()=>Draw(3)));
  p.Children.Add(from);p.Children.Add(to);
  Action toggle=()=>{from.Visibility=k.SelectedIndex==2?Visibility.Collapsed:Visibility.Visible;to.Visibility=k.SelectedIndex==2?Visibility.Visible:Visibility.Collapsed;};
  k.SelectionChanged+=(s,e)=>toggle();toggle();
  var amount=Field(p,"Tutar (TL)",r==null?"":Money(r.amount));var dt=DateField(p,r==null?null:r.date);
  var note=Field(p,"Açıklama",r==null?"":r.note);
  p.Children.Add(Line(Btn("Kaydet",()=>{
   string date=DateOf(dt);
   Call(new{op="entry",id=r==null?null:r.id,kind=kinds[k.SelectedIndex],wallet=b.wallets[w.SelectedIndex].id,dest=b.wallets[dest.SelectedIndex].id,category=cat.Text,amount=amount.Text,date,note=note.Text,month=date.Substring(0,7)});
   filter="Tümü";Draw(2);if(b.limit>0&&b.expense>b.limit)MessageBox.Show("Bu ayın bütçesi aşıldı.","Finora");
  }),Btn("Vazgeç",()=>Draw(r==null?0:2),bg,ink)));Add(Box(p));
 }
 void Rows(IEnumerable<Item> rows,bool controls){
  if(!rows.Any())Add(Box(T("Bu seçim için kayıt yok.",15,muted)));
  foreach(var r in rows){
   var info=Stack(T(r.dest==null?r.category:NameOf(r.wallet)+" → "+NameOf(r.dest),16,ink,true),T(r.date+"   ·   "+(r.dest==null?NameOf(r.wallet):"Transfer")+"   "+r.note,14,muted));
   var cash=T((r.kind=="in"?"+ ":r.kind=="out"?"− ":"")+TL(r.amount),16,r.kind=="in"?green:ink,true);
   Add(Box(controls?Line(info,cash,Btn("Düzenle",()=>Draw(1,r),bg,ink),Btn("Sil",()=>Delete(r,false),"#A54443")):Line(info,cash),card,13));
  }
 }
 void Delete(Item r,bool plan){
  if(MessageBox.Show(this,(plan?r.name:r.date+"  "+TL(r.amount))+" silinsin mi?","Finora",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
  Call(new{op=plan?"drop":"remove",r.id,month});Draw(plan?4:2);
 }
 void History(){
  var p=Stack();var c=Choice(p,"Kategori",new[]{"Tümü"}.Concat(b.groups).Concat(new[]{"Transfer"}).ToArray());
  c.SelectedItem=filter;c.SelectionChanged+=(s,e)=>{filter=(string)c.SelectedItem;Draw(2);};
  Add(Line(p,Btn("Tümünü CSV olarak kaydet",Export)));
  Rows(b.rows.Where(r=>r.date.StartsWith(month)&&(filter=="Tümü"||filter==(r.dest==null?r.category:"Transfer"))),true);
 }
 string Cell(string x){
  if(x==null)x="";
  if(x.TrimStart().Length>0&&"=+-@".Contains(x.TrimStart()[0]))x="'"+x;
  return "\""+x.Replace("\"","\"\"")+"\"";
 }
 void Export(){
  var dlg=new Microsoft.Win32.SaveFileDialog{FileName="Finora.csv",Filter="CSV (*.csv)|*.csv"};
  if(dlg.ShowDialog(this)!=true)return;
  var csv=new StringBuilder("Tarih;Tür;Cüzdan;Hedef;Kategori;TL;Not\r\n");
  foreach(var r in b.rows)csv.AppendLine(String.Join(";",new[]{r.date,types[Array.IndexOf(kinds,r.kind)],NameOf(r.wallet),r.dest==null?"":NameOf(r.dest),r.category,Money(r.amount),r.note}.Select(Cell)));
  File.WriteAllText(dlg.FileName,csv.ToString(),new UTF8Encoding(true));
 }
 void Wallets(){
  foreach(var w in b.balances)Add(Box(Line(T(w.name,19,ink,true),T(TL(w.total),21,green))));
  var p=Stack();var name=Field(p,"Yeni cüzdan adı");
  p.Children.Add(Btn("Cüzdan oluştur",()=>{Call(new{op="wallet",name=name.Text,month});Draw(3);}));Add(Box(p));
 }
 void Plans(Item r){
  var p=Stack(T(r==null?"Yeni plan":"Planı düzenle",20));
  var k=Choice(p,"Plan türü",pt,r==null?0:Array.IndexOf(pk,r.kind));
  var name=Field(p,"Plan adı",r==null?"":r.name);
  var amount=Field(p,"Tutar (TL)",r==null?"":Money(r.amount));
  var dt=DateField(p,r==null?null:r.date);
  var group=Stack();var saved=Field(group,"Biriken (TL)",r==null?"":Money(r.saved));p.Children.Add(group);
  Action toggle=()=>group.Visibility=k.SelectedIndex==1?Visibility.Visible:Visibility.Collapsed;
  toggle();k.SelectionChanged+=(s,e)=>toggle();
  p.Children.Add(Line(Btn("Planı kaydet",()=>{
   Call(new{op="plan",id=r==null?null:r.id,kind=pk[k.SelectedIndex],name=name.Text,amount=amount.Text,date=DateOf(dt),saved=saved.Text,month});Draw(4);
  }),Btn("Temizle",()=>Draw(4),bg,ink)));Add(Box(p));
  foreach(var plan in b.plans){
   var row=Stack(T(plan.name+"   ·   "+TL(plan.amount),18,ink,true),T(pt[Array.IndexOf(pk,plan.kind)]+"    "+plan.date,14,muted));
   if(plan.kind=="goal")Bar(row,"Biriken",plan.saved,plan.amount);
   Add(Box(Line(row,Btn("Düzenle",()=>Draw(4,plan),bg,ink),Btn("Sil",()=>Delete(plan,true),"#A54443"))));
  }
 }
 void Account(){
  var p=Stack();var nick=Field(p,"Profil adı",b.nick);
  var dark=new CheckBox{Content="Koyu tema",IsChecked=b.dark==1,Foreground=C(ink),FontSize=16,Margin=new Thickness(0,12,0,18)};p.Children.Add(dark);
  p.Children.Add(Btn("Tercihleri kaydet",()=>{Call(new{op="profile",nick=nick.Text,dark=dark.IsChecked==true,month});Draw(5);}));Add(Box(p));
  Add(Box(Stack(T("Yerel hesap",20),T("Kayıtlar bu bilgisayarda tutulur. Telefonla eşitlenmez. SQLite ve CSV dosyaları şifresizdir.",15,muted))));
 }
 Finora(bool test){
  Title="Finora";Icon=logo;Width=Math.Min(1080,SystemParameters.WorkArea.Width);Height=Math.Min(790,SystemParameters.WorkArea.Height);MinWidth=800;MinHeight=540;WindowStartupLocation=WindowStartupLocation.CenterScreen;FontFamily=new FontFamily("Segoe UI");
  node.StartInfo=new ProcessStartInfo("node.exe","--disable-warning=ExperimentalWarning desktop/book.cjs"+(test?" --check":"")){
    UseShellExecute=false,CreateNoWindow=true,RedirectStandardInput=true,RedirectStandardOutput=true,StandardOutputEncoding=Encoding.UTF8};
  node.Start();Closed+=(s,e)=>{node.StandardInput.Close();node.Dispose();};
  Call(new{});Draw();
 }
 void Check(){
  Call(new{op="wallet",name="Banka"});
  Call(new{op="entry",kind="in",wallet="cash",amount="3000",category="Burs",date=month+"-01",note="Öğrenci bursu"});
  Call(new{op="entry",kind="out",wallet="cash",amount="125,50",category="Yemek",date=month+"-02",note="Öğle yemeği"});
  Call(new{op="plan",kind="goal",name="Gezi",date=month+"-20",amount="2000",saved="500"});
  if(b.expense!=12550||b.rows[0].note!="Öğle yemeği")throw new Exception("Kayıt hatası");
  for(int i=0;i<6;i++){
   Draw(i);var root=(FrameworkElement)Content;
   root.Measure(new Size(1000,740));root.Arrange(new Rect(0,0,1000,740));root.UpdateLayout();
   var bitmap=new RenderTargetBitmap(1000,740,96,96,PixelFormats.Pbgra32);bitmap.Render(root);
   var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(bitmap));
   using(var f=File.Create("desktop/check-"+i+".png"))png.Save(f);
  }
  Close();
 }
 [STAThread] public static int Main(string[] args){
  if(!File.Exists("desktop/book.cjs"))Directory.SetCurrentDirectory(AppDomain.CurrentDomain.BaseDirectory);
  bool test=args.Contains("--check");
  using(var mutex=new System.Threading.Mutex(false,"Local\\FinoraYusufDesktop"+(test?"Test":""))){
   if(!mutex.WaitOne(0)){MessageBox.Show("Finora zaten açık.");return 0;}
   try{var app=new Application();var win=new Finora(test);if(test)win.Check();else app.Run(win);return 0;}
   catch(Exception e){if(test)Console.Error.WriteLine(e);else MessageBox.Show(e.Message,"Finora");return 1;}
   finally{mutex.ReleaseMutex();}
  }
 }
}

