using Energy;
using System.Text.Json.Nodes;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Automation;
using ShapePath=System.Windows.Shapes.Path;

namespace SysDatIQ;

sealed partial class MainWindow
{
    static readonly string[] Palette=["#00856B","#5080D4","#F1AB48","#986BD6","#89BFB4"];
    static string Value(decimal? value)=>value?.ToString("#,0.##")??"–";
    Border Surface(UIElement content)=>new(){Child=content,CornerRadius=new CornerRadius(14),Background=Brushes.White,
        BorderBrush=line,BorderThickness=new Thickness(1),Padding=new Thickness(20,17,20,17)};
    void Dashboard()
    {
        var meters=Of("Messstelle").OrderBy(m=>m.Field("eltern")!="").ToArray();
        var meter=meters.FirstOrDefault(x=>Id(x)==meterId)??meters.FirstOrDefault();
        var heading=Add(body,new DockPanel{Margin=new Thickness(0,0,0,14)});
        var actions=Right(heading,new StackPanel{Orientation=Orientation.Horizontal,VerticalAlignment=VerticalAlignment.Center});
        if(meter!=null)Tool(actions,18,"Ablesung erfassen",()=>Navigate(6),true);
        Text(heading,"Energieanalyse",28).Margin=new Thickness(0,3,0,0);
        if(meter==null){
            var empty=Card(body);
            Text(empty,"Die erste Messstelle einrichten",20);
            Text(empty,"Sobald zwei Zählerstände vorliegen, siehst du hier den gemessenen Verbrauch. Für die Kosten hinterlegst du den Arbeitspreis.",14,muted);
            if(Of("Standort").Any())Tool(empty,4,"Messstelle anlegen",()=>Navigate(4),true);
            else Tool(empty,2,"Erstaufnahme fortsetzen",()=>Navigate(2),true);
            Balance();
            return;
        }
        meterId=Id(meter);
        string unit=meter.Field("einheit");
        var data=Analysis.Calculate(rows,meterId,DateTimeOffset.Now,duration);
        var filters=Add(body,new WrapPanel{Margin=new Thickness(0,0,0,14)});
        var selector=Add(filters,new ComboBox{Width=260,FontSize=13,Margin=new Thickness(0,3,10,3)});
        foreach(var m in meters)selector.Items.Add(m.Field("medium")+"  ·  "+m.Field("name")+"  #"+Id(m));
        selector.SelectedIndex=Array.IndexOf(meters,meter);
        AutomationProperties.SetName(selector,"Messstelle");
        selector.SelectionChanged+=(_,_)=>{if(selector.SelectedIndex>=0){meterId=Id(meters[selector.SelectedIndex]);historyPage=0;ShowPage();}};
        foreach(var days in new[]{7,30,90,365,0}){
            var b=ActionButton(filters,days==0?"Gesamt":days==365?"12 Monate":days+" Tage",()=>{duration=days;historyPage=0;ShowPage();});
            b.Padding=new Thickness(12,5,12,5);b.Margin=new Thickness(2,3,2,3);
            b.Foreground=duration==days?teal:muted;b.Background=duration==days?mint:Brushes.Transparent;
            b.BorderBrush=Brushes.Transparent;
            if(days==365)b.Content="365 Tage";
        }
        if(data.Readings.Length>1){
            var span=Text(filters,$"{data.Readings[0].At:dd.MM.yy} – {data.Readings[^1].At:dd.MM.yy}",12,muted);
            span.VerticalAlignment=VerticalAlignment.Center;span.Margin=new Thickness(11,4,0,4);
        }
        var stats=Add(body,new Grid{Margin=new Thickness(0,0,0,16)});
        void Metric(int col,int icon,string name,string number,string note,string fg,string bg){
            stats.ColumnDefinitions.Add(new ColumnDefinition());
            var stack=new StackPanel();
            var card=Add(stats,Surface(stack));
            Grid.SetColumn(card,col);
            card.Margin=new Thickness(col==0?0:8,0,col==2?0:8,0);
            var title=Add(stack,new DockPanel());
            Right(title,new Border{Background=ColorBrush(bg),CornerRadius=new CornerRadius(10),Width=35,Height=35,Child=NavIcon(icon,ColorBrush(fg))});
            Text(title,name,14,muted).Margin=new Thickness(0,6,0,2);
            Text(stack,number,25).Margin=new Thickness(0,1,0,5);
            Text(stack,note,12,muted).Margin=new Thickness(0);
        }
        Metric(0,20,"Verbrauch",data.Usage==null?"–":Value(data.Usage)+" "+unit,
            data.Readings.Length+" Ablesungen im Zeitraum","#007960","#DAF5EA");
        Metric(1,8,"Verbrauchskosten",data.Cost==null?"–":$"{data.Cost:N2} €",
            data.Cost!=null?"Ohne Grundpreis":data.Usage==null?"Verbrauch fehlt":"Preise und Ablesungen prüfen","#3767BD","#E8EFFF");
        Metric(2,21,"Tagesmittel",data.PerDay==null?"–":Value(data.PerDay)+" "+unit,
            "Je 24 Stunden Messdauer","#8455BF","#F2EBFF");
        if(data.Usage==null||data.Cost==null){
            var alert=Add(body,new DockPanel{Margin=new Thickness(0,0,0,12)});
            var go=Right(alert,new StackPanel());
            if(data.Usage==null){
                Tool(go,6,"Dateneingang",()=>Navigate(6));
                Text(alert,"Für den Verbrauch fehlen zwei zusammengehörige Ablesungen. Zeitraum erweitern oder Zählerstände erfassen.",14,muted);
            }else{
                Tool(go,8,"Preise prüfen",()=>Navigate(8));
                Text(alert,"Mindestens ein Intervall hat keinen eindeutigen Preis. Hinterlege den Tarif und bei Preiswechseln einen Zwischenstand.",14,muted);
            }
        }
        charts=Add(body,new Grid{Margin=new Thickness(0,0,0,16)});
        charts.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(68,GridUnitType.Star)});
        charts.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(32,GridUnitType.Star)});
        charts.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
        charts.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
        var plot=new StackPanel();
        Add(charts,Surface(plot));
        var ring=new StackPanel();
        var side=Add(charts,Surface(ring));Grid.SetColumn(side,1);side.Margin=new Thickness(16,0,0,0);
        charts.SizeChanged+=(_,_)=>Adapt();charts.Loaded+=(_,_)=>Adapt();
        var plotHeader=Add(plot,new WrapPanel());
        var modes=new[]{"Verbrauch","Kosten","Zählerstand"};
        foreach(var i in Enumerable.Range(0,3)){
            int mode=i;
            var tab=ActionButton(plotHeader,modes[i],()=>{chartMode=mode;ShowPage();});
            tab.Padding=new Thickness(11,4,11,4);tab.MinHeight=36;
            tab.Background=chartMode==i?ink:Brushes.Transparent;tab.Foreground=chartMode==i?Brushes.White:muted;
            tab.BorderBrush=Brushes.Transparent;
        }
        var graph=Add(plot,new Canvas{Height=218,Margin=new Thickness(0,10,0,0)});
        graph.SizeChanged+=(_,_)=>DrawSeries(graph,data,unit);
        Text(plot,chartMode==2?"Abgelesene Stände · "+unit:"Je Messintervall · Datum der Endablesung",12,muted);
        DrawRing(ring);
        ReadingsTable(data,unit);
    }

    void DrawSeries(Canvas area,Analysis data,string unit)
    {
        area.Children.Clear();
        var points=chartMode==2?data.Readings.Select(x=>(x.At,(decimal?)x.Value)).ToArray()
            :data.Intervals.Select(x=>(x.End.At,chartMode==0?x.Usage:x.Cost)).ToArray();
        if(!points.Any(p=>p.Item2.HasValue)){
            var hint=Text(area,chartMode==1?"Noch keine berechenbaren Kosten":"Keine Messintervalle vorhanden",14,muted);
            Canvas.SetTop(hint,90);return;
        }
        int skip=Math.Max(0,points.Length-40);
        points=points.Skip(skip).ToArray();
        double maximum=(double)(points.Max(x=>x.Item2)??0);
        double tick=Math.Pow(10,Math.Floor(Math.Log10(Math.Max(maximum,.01))));
        tick*=maximum/tick>4?2:maximum/tick>2?1:.5;
        double top=maximum==0?1:Math.Ceiling(maximum/tick)*tick;
        double left=65,width=Math.Max(40,area.ActualWidth-left-8),height=164,pitch=width/points.Length;
        var color=ColorBrush(chartMode==0?Palette[0]:chartMode==1?Palette[1]:Palette[3]);
        void Note(string label,double x,double y,double w,TextAlignment alignment){
            var t=Text(area,label,11,muted);t.Margin=new Thickness(0);t.Width=w;t.TextAlignment=alignment;
            t.TextWrapping=TextWrapping.NoWrap;t.TextTrimming=TextTrimming.CharacterEllipsis;
            Canvas.SetLeft(t,x);Canvas.SetTop(t,y);
        }
        Note((chartMode==1?"€":unit)+(skip>0?"   ·   letzte 40 Werte":""),0,0,220,TextAlignment.Left);
        for(int i=0;i<=4;i++){
            double y=22+height*i/4;
            Add(area,new Line{X1=left,Y1=y,X2=left+width,Y2=y,Stroke=line,StrokeThickness=1});
            Note((top*(4-i)/4).ToString("#,0.###"),0,y-7,left-9,TextAlignment.Right);
        }
        int stride=Math.Max(1,(int)Math.Ceiling(56/pitch));
        for(int i=0;i<points.Length;i++){
            var (date,value)=points[i];
            double x=left+(i+.5)*pitch,h=height*(double)(value??0)/top,w=Math.Min(42,pitch*.68);
            string label=date.ToString("dd.MM.yyyy HH:mm zzz")+"   ·   "+(value==null?"Preis fehlt":Value(value)+(chartMode==1?" €":" "+unit));
            var bar=Add(area,new Border{Width=w,Height=Math.Max(2,h),Background=value==null?line:color,
                CornerRadius=new CornerRadius(Math.Min(5,w/3),Math.Min(5,w/3),0,0),ToolTip=label});
            AutomationProperties.SetName(bar,label);
            bar.MouseEnter+=(_,_)=>bar.Opacity=.7;bar.MouseLeave+=(_,_)=>bar.Opacity=1;
            Canvas.SetLeft(bar,x-w/2);Canvas.SetTop(bar,22+height-Math.Max(2,h));
            if(i%stride==0)Note(date.ToString("dd.MM."),Math.Min(x-23,area.ActualWidth-46),196,46,TextAlignment.Center);
        }
    }

    void DrawRing(StackPanel panel)
    {
        Text(panel,"Anlagenbedarf",18).Margin=new Thickness(0,2,0,4);
        Text(panel,"Theoretisch pro Jahr · alle Standorte",12,muted).Margin=new Thickness(0,0,0,12);
        var assets=Of("Anlage").ToArray();
        var grouped=assets.Where(r=>r["energie"]!=null).GroupBy(a=>a.Field("kategorie") is ""?"Sonstige":a.Field("kategorie"))
            .Select(g=>(Name:g.Key,Kwh:g.Sum(r=>r["energie"]!.GetValue<decimal>()))).OrderByDescending(x=>x.Kwh).ToList();
        if(grouped.Count>5)grouped=[..grouped.Take(4),("Weitere",grouped.Skip(4).Sum(x=>x.Kwh))];
        var total=grouped.Sum(x=>x.Kwh);
        var circle=Add(panel,new Grid{Width=148,Height=148,Margin=new Thickness(0,1,0,12)});
        Add(circle,new Ellipse{Width=144,Height=144,Stroke=line,StrokeThickness=16});
        var center=Add(circle,new StackPanel{VerticalAlignment=VerticalAlignment.Center});
        var totalText=Text(center,grouped.Count==0?"–":Value(total>=10000?total/1000:total),19);
        totalText.TextAlignment=TextAlignment.Center;totalText.Margin=new Thickness(0);
        Text(center,total>=10000?"MWh":"kWh",12,muted).TextAlignment=TextAlignment.Center;
        double angle=-Math.PI/2;
        Point P(double a)=>new(74+64*Math.Cos(a),74+64*Math.Sin(a));
        for(int i=0;i<grouped.Count;i++){
            var (name,kwh)=grouped[i];
            var color=ColorBrush(Palette[i]);
            double span=total==0?0:2*Math.PI*(double)(kwh/total);
            if(span>0){
                double gap=span>=2*Math.PI?.00001:Math.Min(.04,span*.1);
                var arc=new PathFigure{StartPoint=P(angle),IsClosed=false};
                arc.Segments.Add(new ArcSegment(P(angle+span-gap),new Size(64,64),0,span-gap>Math.PI,SweepDirection.Clockwise,true));
                Add(circle,new ShapePath{Data=new PathGeometry([arc]),Stroke=color,StrokeThickness=16,ToolTip=name+" · "+Value(kwh)+" kWh"});
                angle+=span;
            }
            var item=Add(panel,new DockPanel());
            Right(item,new TextBlock{Text=Value(kwh)+" kWh",FontSize=12,FontWeight=FontWeights.SemiBold,VerticalAlignment=VerticalAlignment.Center});
            Add(item,new Ellipse{Width=9,Height=9,Fill=color,Margin=new Thickness(0,0,7,0)});
            var text=Text(item,name,12,muted);text.TextWrapping=TextWrapping.NoWrap;text.TextTrimming=TextTrimming.CharacterEllipsis;text.ToolTip=name;
        }
        var unknown=assets.Count(r=>r["energie"]==null);
        if(unknown>0)Text(panel,"Ohne Verbrauchsdaten: "+unknown,12,muted);
        if(grouped.Count==0)Tool(panel,18,"Anlagen erfassen",()=>Navigate(3));
    }

    void ReadingsTable(Analysis data,string unit)
    {
        var block=Card(body);
        var title=Add(block,new DockPanel());
        var controls=Right(title,new StackPanel{Orientation=Orientation.Horizontal});
        if(historyPage>0)ActionButton(controls,"Neuere",()=>{historyPage--;ShowPage();});
        if((historyPage+1)*15<data.Readings.Length)ActionButton(controls,"Ältere",()=>{historyPage++;ShowPage();});
        Text(title,"Messwerte",18);
        void RowOf(bool heading,params string[] columns){
            var grid=Add(block,new Grid());
            for(int i=0;i<columns.Length;i++){
                grid.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(i==0?1.55:1,GridUnitType.Star)});
                var t=Text(grid,columns[i],heading?12:13,heading?muted:ink);
                t.TextAlignment=i is 1 or 2 or 3?TextAlignment.Right:TextAlignment.Left;
                t.Margin=new Thickness(i==4?22:4,10,4,10);
                Grid.SetColumn(t,i);
            }
            Add(block,new Border{Background=line,Height=1});
        }
        RowOf(true,"Ablesezeit","Stand ("+unit+")","Verbrauch ("+unit+")","Kosten (€)","Quelle");
        foreach(var i in Enumerable.Range(0,data.Readings.Length).Reverse().Skip(historyPage*15).Take(15)){
            var v=data.Readings[i];var period=i>0?data.Intervals[i-1]:null;
            RowOf(false,v.At.ToString("dd.MM.yyyy HH:mm zzz"),Value(v.Value),Value(period?.Usage),period?.Cost?.ToString("N2")??"–",v.Source);
        }
        if(data.Readings.Length==0)Text(block,"Keine Ablesung im gewählten Zeitraum.",14,muted);
    }
}
