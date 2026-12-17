using Energy;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Automation;
using ShapePath=System.Windows.Shapes.Path;

namespace SysDatIQ;

sealed partial class MainWindow
{
    readonly Brush canvas=ColorBrush("#F4F7F9"), muted=ColorBrush("#566B7A"), line=ColorBrush("#E2E9ED"), mint=ColorBrush("#DBF5EB");
    Border? sidebar;
    Grid? charts;
    bool collapsed;
    long meterId;
    int duration=30,chartMode;
    static readonly Dictionary<int,string> Symbols=new(){
        [0]="M3,11 V21 H7 V11 Z M10,4 V21 H14 V4 Z M17,8 V21 H21 V8 Z",
        [1]="M3,21 H21 M5,21 V3 H15 V21 M15,9 H20 V21 M8,7 H11 M8,11 H11 M8,15 H11",
        [2]="M8,5 H5 V21 H19 V5 H16 M9,3 H15 V7 H9 Z M8,13 L11,16 16,10",
        [3]="M3,21 V4 H7 V13 L14,9 V13 L21,9 V21 Z M7,17 H9 M14,17 H16",
        [4]="M3,18 A10,10 0 1 1 21,18 Z M12,14 L17,8 M6,13 H7 M11,7 H12",
        [5]="M2,6 H15 V17 H2 Z M15,10 H19 L22,14 V17 H15 M5,17 A2,2 0 1 0 9,17 M16,17 A2,2 0 1 0 20,17",
        [6]="M4,15 V20 H20 V15 M12,3 V15 M7,10 L12,15 17,10",
        [7]="M3,4 V20 H21 M7,15 L11,10 15,13 21,5 M17,5 H21 V9",
        [8]="M19,6 C9,-3 1,16 13,20 Q17,21 19,18 M3,10 H15 M3,14 H14",
        [9]="M12,2 Q12,12 2,12 Q12,12 12,22 Q12,12 22,12 Q12,12 12,2 M19,2 V7 M16.5,4.5 H21.5",
        [10]="M9,17 C9,14 5,13 5,9 A7,7 0 1 1 19,9 C19,13 15,14 15,17 Z M10,21 H14",
        [11]="M5,3 H14 L20,9 V21 H5 Z M14,3 V9 H20 M9,13 H16 M9,17 H14",
        [12]="M3,6 H21 V20 H3 Z M9,6 V3 H15 V6 M3,12 H21 M10,12 V14 H14 V12",
        [13]="M20,12 V20 H4 V4 H15 M9,11 L12,14 21,4",
        [14]="M2,6 H10 L12,8 H22 V20 H2 Z M2,11 H22",
        [15]="M3,11 A9,9 0 1 1 6,19 M3,5 V11 H9 M12,7 V12 L16,14",
        [16]="M3,6 H8 M12,6 H21 M3,12 H14 M18,12 H21 M3,18 H6 M10,18 H21 M8,4 H12 V8 H8 Z M14,10 H18 V14 H14 Z M6,16 H10 V20 H6 Z",
        [17]="M4,5 H20 M4,12 H20 M4,19 H20",
        [18]="M12,3 V21 M3,12 H21",
        [19]="M10,4 H4 V20 H10 M10,12 H22 M17,7 L22,12 17,17",
        [20]="M14,2 L4,14 H11 L10,22 20,9 H13 Z",
        [21]="M12,3 A9,9 0 1 1 11.99,3 M12,7 V12 L16,14",
        [22]="M5,9 L12,16 19,9",
        [23]="M9,5 L16,12 9,19",
        [24]="M4,12 L10,18 20,6"
    };
    static FrameworkElement NavIcon(int id,Brush color,int size=20)
    {
        var path=new ShapePath{Data=Geometry.Parse(Symbols[id]),Stroke=color,StrokeThickness=1.8,
            StrokeLineJoin=PenLineJoin.Round,StrokeStartLineCap=PenLineCap.Round,StrokeEndLineCap=PenLineCap.Round};
        var c=new Canvas{Width=24,Height=24};
        c.Children.Add(path);
        return new Viewbox{Child=c,Width=size,Height=size,VerticalAlignment=VerticalAlignment.Center};
    }
    static StackPanel Row(Panel host)=>Add(host,new StackPanel{Orientation=Orientation.Horizontal,VerticalAlignment=VerticalAlignment.Center});
    static T Right<T>(DockPanel host,T item) where T:UIElement {DockPanel.SetDock(item,Dock.Right);return Add(host,item);}
    void Brand(Panel target)
    {
        var logo=Row(target);
        logo.Margin=new Thickness(10,12,0,24);
        var mark=new Grid{Width=36,Height=36};
        Add(mark,new Border{CornerRadius=new CornerRadius(10),Background=teal});
        Add(mark,new ShapePath{Data=Geometry.Parse("M20,5 L8,21 H17 L15,31 28,14 H19 Z"),Fill=Brushes.White});
        Add(logo,mark);
        var label=Add(logo,new StackPanel{Margin=new Thickness(9,0,0,0)});
        Text(label,"SysDatIQ",20).Margin=new Thickness(0);
        Text(label,"Energiemanager",12,muted).Margin=new Thickness(0);
    }
    Button Tool(Panel host,int icon,string title,Action click,bool solid=false)
    {
        var b=ActionButton(host,title,click,solid);
        var content=new StackPanel{Orientation=Orientation.Horizontal};
        Add(content,NavIcon(icon,b.Foreground,18));
        if(title!="")Add(content,new TextBlock{Text=title,Margin=new Thickness(9,0,0,0),VerticalAlignment=VerticalAlignment.Center});
        b.Content=content;
        AutomationProperties.SetName(b,title);
        return b;
    }
    void Arm(Button b,string name)
    {
        b.ToolTip=name;AutomationProperties.SetName(b,name);
        b.Width=42;b.Padding=new Thickness(0);b.BorderBrush=Brushes.Transparent;
    }
    void Nav(Panel host,int id,string title)
    {
        bool selected=id==(customer==0 && page==0?1:page);
        var b=ActionButton(host,title,()=>Navigate(id));
        b.HorizontalAlignment=HorizontalAlignment.Stretch;
        b.HorizontalContentAlignment=HorizontalAlignment.Left;
        b.BorderBrush=Brushes.Transparent;b.Background=selected?mint:Brushes.Transparent;
        b.Foreground=selected?teal:ColorBrush("#405567");
        b.FontWeight=selected?FontWeights.SemiBold:FontWeights.Normal;
        b.Margin=new Thickness(0,1,0,1);b.Padding=new Thickness(12,5,8,5);
        var group=new StackPanel{Orientation=Orientation.Horizontal};
        Add(group,NavIcon(id,b.Foreground,19));
        Add(group,new TextBlock{Text=title,VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(12,0,0,0)});
        AutomationProperties.SetName(b,title);
        b.Content=group;
    }
    void Adapt()
    {
        if(sidebar==null||!sidebar.IsLoaded)return;
        if(charts is null)return;
        bool stack=charts.ActualWidth<785;
        charts.ColumnDefinitions[1].Width=stack?new GridLength(0):new GridLength(32,GridUnitType.Star);
        Grid.SetRow(charts.Children[1],stack?1:0);
        Grid.SetColumn(charts.Children[1],stack?0:1);
        ((FrameworkElement)charts.Children[1]).Margin=new Thickness(stack?0:16,0,0,0);
    }

    void ShowPage()
    {
        charts=null;Background=canvas;
        var shell=new DockPanel();
        var menu=new StackPanel();
        var strip=new DockPanel{Margin=new Thickness(16,12,16,14)};
        sidebar=new Border{Width=221,Background=Brushes.White,Child=strip,BorderBrush=line,BorderThickness=new Thickness(0,0,1,0),
            Visibility=collapsed?Visibility.Collapsed:Visibility.Visible};
        DockPanel.SetDock(sidebar,Dock.Left);Add(shell,sidebar);
        var foot=new StackPanel();
        DockPanel.SetDock(foot,Dock.Bottom);Add(strip,foot);
        Add(foot,new Border{Height=1,Background=line,Margin=new Thickness(6,10,6,6)});
        Nav(foot,16,"Einstellungen");
        versionNote=Text(foot,"",11,muted);UpdateStatus();versionNote.Margin=new Thickness(12,6,0,0);
        Add(strip,Scroll(menu));Brand(menu);
        void Group(string name)=>Text(menu,name,11,muted).Margin=new Thickness(14,12,0,7);
        Group("ARBEITSBEREICH");
        Nav(menu,0,"Energieanalyse");Nav(menu,1,"Kunden");Nav(menu,2,"Erstaufnahme");
        Group("ENERGIEDATEN");
        Nav(menu,4,"Messstellen");Nav(menu,3,"Anlagen");Nav(menu,8,"Energiekosten");
        Group("BERATUNG");
        Nav(menu,10,"Maßnahmen");Nav(menu,11,"Berichte");Nav(menu,13,"Aufgaben");
        var extra=new StackPanel();
        Add(menu,new Expander{Header="Weitere Bereiche",Content=extra,IsExpanded=page is 5 or 6 or 7 or 9 or 12 or 14 or 15,Margin=new Thickness(9,12,0,0)});
        foreach(var i in new[]{6,7,5,9,12,14,15})Nav(extra,i,i switch{7=>"Jahresbilanz",14=>"Dokumente",15=>"Protokoll",_=>Pages[i]});

        var top=new DockPanel{Margin=new Thickness(20,9,25,9)};
        var header=new Border{Background=Brushes.White,BorderBrush=line,BorderThickness=new Thickness(0,0,0,1),Child=top};
        DockPanel.SetDock(header,Dock.Top);Add(shell,header);
        var account=Right(top,new StackPanel{Orientation=Orientation.Horizontal});
        var initial=new TextBlock{Text=user[..1].ToUpper(),Foreground=teal,FontWeight=FontWeights.SemiBold,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};
        Add(account,new Border{Child=initial,Background=mint,Width=34,Height=34,CornerRadius=new CornerRadius(17),ToolTip=user});
        Arm(Tool(account,19,"",LoginScreen),"Abmelden");
        var left=Row(top);
        Arm(Tool(left,17,"",()=>{collapsed=!collapsed;sidebar.Visibility=collapsed?Visibility.Collapsed:Visibility.Visible;}),"Navigation ein- oder ausblenden");
        var chooser=Add(left,new ComboBox{Width=246,Margin=new Thickness(9,0,0,0),FontSize=13});
        AutomationProperties.SetName(chooser,"Kunde wechseln");
        chooser.Items.Add("Alle Kunden");
        foreach(var c in customers)chooser.Items.Add(c.Field("name")+"  ·  "+c.Field("nummer"));
        chooser.SelectedIndex=Array.FindIndex(customers,c=>Id(c)==customer)+1;
        chooser.SelectionChanged+=(_,_)=>Guard(()=>SelectCustomer(chooser.SelectedIndex>0?Id(customers[chooser.SelectedIndex-1]):0));
        body=new StackPanel{Margin=new Thickness(28,21,28,30),MaxWidth=1560};
        Add(shell,Scroll(body));Content=shell;
        if(customer!=0 && page!=0 || page==16)
            Text(body,page switch{4=>"Messstellen",7=>"Jahresbilanz",16=>"Einstellungen",_=>Pages[page]},27).Margin=new Thickness(0,0,0,18);
        RenderPage();
    }
}
