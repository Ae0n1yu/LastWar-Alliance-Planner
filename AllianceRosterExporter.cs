using System;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security;

class LastWarTHP {
    class Entry {
        public string uid,signup,slot;
        public int field;
    }
    static Dictionary<long,Entry> entries=new Dictionary<long,Entry>();
    static List<Dictionary<string,Entry>> candidates=new List<Dictionary<string,Entry>>();
    // An empty time list differs from a missing or unsupported cache.
    static string Periods(long address,int field){
        byte[] z=Read(address,32);
        if(z.Length!=32||z[8]!=5)return "?";
        int count=BitConverter.ToInt32(z,12), mask=0;
        if(count<0||count>32)return "?";
        if(count==0)return "-";
        var values=Read(L(z,16),16*count);
        if(values.Length!=16*count)return "?";
        for(int i=0;i<values.Length;i+=16){
            if(values[i+8]==0)continue;
            if(values[i+8]!=19)return "?";
            long t=L(values,i);
            if(t==1)mask|=1;
            else if(t==(field==0?3:2))mask|=2;
            else return "?";
        }
        return new[]{"-","A","B","AB"}[mask];
    }
    static void JoinEntries(Dictionary<string,Member> roster,int f){
        var matching=candidates.Where(d=>d.Count==roster.Count&&d.Values.All(e=>e.field==f&&roster.ContainsKey(e.uid))).ToList();
        foreach(var m in roster.Values){
            var rows=matching.Select(d=>d[m.uid]).ToList();
            if(rows.Count==0)continue;
            if(rows.All(r=>r.signup==rows[0].signup))m.signup[f]=rows[0].signup;
            if(rows.All(r=>r.slot==rows[0].slot))m.slot[f]=rows[0].slot;
        }
        var all=roster.Values;
        Console.WriteLine("{0}  选时段 {1} 人，报名未知 {2} 人，编队 A {3} / B {4}。请核对游戏时段。",
            f==0?"沙漠":"峡谷",all.Count(m=>m.signup[f].Contains("A")||m.signup[f]=="B"),
            all.Count(m=>m.signup[f]=="?"),all.Count(m=>m.slot[f].StartsWith("A")),all.Count(m=>m.slot[f].StartsWith("B")));
    }
    static HashSet<string> accounts=new HashSet<string>();
    static Dictionary<string,HashSet<string>> affiliations=new Dictionary<string,HashSet<string>>();
    static Dictionary<string,string> labels=new Dictionary<string,string>();
    static string Field(Dictionary<string,long> d, Dictionary<string,byte> tags,string key){
        return tags.ContainsKey(key)&&(tags[key]==68||tags[key]==84)?Text(d[key]):"";
    }
    [DllImport("kernel32.dll",SetLastError=true)] static extern IntPtr OpenProcess(int access,bool inherit,int id);
    [DllImport("kernel32.dll")] static extern long VirtualQueryEx(IntPtr h,long p,[Out] long[] info,long size);
    [DllImport("kernel32.dll")] static extern bool ReadProcessMemory(IntPtr h,long p,[Out] byte[] buf,int n,out long read);
    [DllImport("kernel32.dll")] static extern bool CloseHandle(IntPtr h);
    static IntPtr handle;
    static string root=AppDomain.CurrentDomain.BaseDirectory;
    static long L(byte[] b,int i){return BitConverter.ToInt64(b,i);}
    static byte[] Read(long p,int n){
        long got;
        var data=new byte[n];
        if(p<65536 || p>0x7fffffffffff || !ReadProcessMemory(handle,p,data,n,out got) || got!=n)
            return new byte[0];
        return data;
    }
    static string Text(long p){
        var b=Read(p+24,128);
        int n=Array.IndexOf(b,(byte)0);
        if(n<=0)return "";
        return Encoding.UTF8.GetString(b,0,n);
    }
    class Member {
        public string uid,name;
        public string[] signup={"?","?"},slot={"?","?"};
        public long rank,power;
        public SortedSet<long> values=new SortedSet<long>();
        public long Max {get{return values.Count==0?0:values.Max;}}
    }
    static Dictionary<long,Member> members=new Dictionary<long,Member>();
    static Dictionary<string,SortedSet<long>> powers=new Dictionary<string,SortedSet<long>>();
    static Dictionary<long,string> keys=new Dictionary<long,string>();
    static List<long> tables=new List<long>();
    static void Inspect(long address,byte[] nodes){
        var d=new Dictionary<string,long>();
        var tags=new Dictionary<string,byte>();
        for(int j=0;j<nodes.Length;j+=32){
            if(nodes[j+24]!=68)continue;
            long ka=L(nodes,j+16);
            string key;
            if(!keys.TryGetValue(ka,out key))keys[ka]=key=Text(ka);
            switch(key){
                case "uid":case "power":case "heroPower":case "name":case "rank":case "allianceId":case "alAbbr":case "abbr":case "allianceName":
                case "playerStaminaGoldNum":case "todayFreeStamina":case "tempStaminaValue":
                case "selectBattlePeriodList":case "chooseTimeList":case "state":case "group":case "weeklyProgress":case "joinTime":
                    d[key]=L(nodes,j);tags[key]=nodes[j+8];break;
            }
        }
        if(!d.ContainsKey("uid"))return;
        string uid=tags["uid"]==68?Text(d["uid"]):tags["uid"]==19?d["uid"].ToString():"";
        if(uid.Length<10||uid.Length>20||uid.Any(c=>c<'0'||c>'9'))return;
        if(d.ContainsKey("group")&&d.ContainsKey("state")&&d.ContainsKey("heroPower")&&
           (d.ContainsKey("chooseTimeList")||d.ContainsKey("selectBattlePeriodList"))){
            int f=d.ContainsKey("chooseTimeList")?1:0;
            string key=f==0?"selectBattlePeriodList":"chooseTimeList";
            long g=d["group"],st=d["state"];
            string slot=g==0&&st==0?"-":(g==1||g==2)&&(st==1||st==2)?(g==1?"A":"B")+st:"?";
            entries[address]=new Entry{uid=uid,field=f,signup=tags[key]==69?Periods(d[key],f):"?",slot=slot};
        }
        // Use the local character state rather than the most frequently cached profile.
        string alliance=Field(d,tags,"allianceId");
        if(d.ContainsKey("todayFreeStamina")&&d.ContainsKey("tempStaminaValue")&&d.ContainsKey("playerStaminaGoldNum"))
            accounts.Add(uid+"|"+alliance);
        if(alliance.Length>0){
            if(!affiliations.ContainsKey(uid))affiliations[uid]=new HashSet<string>();
            affiliations[uid].Add(alliance);
            string abbr=Field(d,tags,"alAbbr");
            if(abbr=="")abbr=Field(d,tags,"abbr");
            string title=Field(d,tags,"allianceName");
            if(abbr!=""&&title!="")labels[alliance]=title.StartsWith("["+abbr+"]")?title:"["+abbr+"] "+title;
        }
        if(d.ContainsKey("heroPower")&&tags["heroPower"]==19&&d["heroPower"]>0){
            if(!powers.ContainsKey(uid))powers[uid]=new SortedSet<long>();
            powers[uid].Add(d["heroPower"]);
        }
        if(d.ContainsKey("weeklyProgress")&&d.ContainsKey("joinTime")&&d.ContainsKey("rank")&&d.ContainsKey("power")&&
           d.ContainsKey("name")&&(tags["name"]==68||tags["name"]==84)&&d["rank"]>=1&&d["rank"]<=5){
            members[address]=new Member{uid=uid,name=Text(d["name"]),rank=d["rank"],power=d["power"]};
        }
    }
    static List<Member> Scan(){
        // Lua 5.3 x64: Table header, 16-byte TValue and 32-byte Node.
        var m=new long[6];var buf=new byte[4194304];
        for(long p=0;VirtualQueryEx(handle,p,m,48)>0&&m[3]>0&&m[0]+m[3]>p;p=m[0]+m[3]){
            if((int)m[4]!=4096||((m[4]>>32)&0xfe)==0||((m[4]>>32)&256)!=0||(int)m[5]!=0x20000)continue;
            for(long q=m[0];q<m[0]+m[3];q+=buf.Length-24){
                long n;
                if(!ReadProcessMemory(handle,q,buf,(int)Math.Min(buf.Length,m[0]+m[3]-q),out n))continue;
                for(int i=0;i+32<=n;i+=8){
                    if(buf[i+8]!=5||buf[i+11]<4||buf[i+11]>8)continue;
                    long ptr=L(buf,i+24);
                    if(ptr<65536||ptr>=0x800000000000||(ptr&7)!=0)continue;
                    var nodes=Read(ptr,32<<buf[i+11]);
                    if(nodes.Length==0)continue;
                    tables.Add(q+i);
                    Inspect(q+i,nodes);
                }
            }
        }
        // Only accept a roster containing the configured account, never a union of unrelated lists.
        if(accounts.Count!=1)throw new Exception("无法唯一识别当前角色。请重启游戏，只登录一个角色，打开同盟成员页后再试。");
        var current=accounts.Single().Split('|');
        string anchor=current[0], alliance=current[1];
        if(String.IsNullOrEmpty(alliance))throw new Exception("未识别到当前角色的同盟，请确认已加入同盟并完成加载。");
        var best=new Dictionary<string,Member>();
        foreach(long a in tables){
            var z=Read(a,32);
            if(z.Length!=32||z[8]!=5||z[11]>8)continue;
            int len=BitConverter.ToInt32(z,12);
            if(len<0||len>1024)continue;
            var set=new Dictionary<string,Member>();var activity=new Dictionary<string,Entry>();
            foreach(var data in new[]{Read(L(z,16),len*16),Read(L(z,24),32<<z[11])})
                for(int j=0;j<data.Length;j+=16){
                    Entry entry;if(data[j+8]==69&&entries.TryGetValue(L(data,j),out entry))activity[entry.uid]=entry;
                    Member member;
                    if(data[j+8]==69&&members.TryGetValue(L(data,j),out member))set[member.uid]=member;
                }
            if(activity.ContainsKey(anchor)&&activity.Count>=2)candidates.Add(activity);
            if(!set.ContainsKey(anchor)||set.Count<2)continue;
            int same=0,other=0;
            foreach(string id in set.Keys){
                if(id==anchor||!affiliations.ContainsKey(id))continue;
                if(affiliations[id].Contains(alliance))same++;else other++;
            }
            if(other>0&&other>=same)continue;
            if(set.Count>best.Count)best=set;
        }
        // A closed member screen can leave individual member rows but no parent table.
        // Require matching UID sets from BOTH activities and a member row for every UID.
        if(best.Count<2){
            var byUid=members.Values.GroupBy(x=>x.uid).ToDictionary(g=>g.Key,g=>g.First());
            var choices=candidates.Where(c=>c.Count>=10&&c.Values.All(e=>e.field==0)&&
                c.Keys.All(byUid.ContainsKey)&&c.Keys.Count(id=>affiliations.ContainsKey(id)&&affiliations[id].Contains(alliance))*2>c.Count&&
                candidates.Any(z=>z.Count==c.Count&&z.Values.All(e=>e.field==1&&c.ContainsKey(e.uid)))).ToList();
            if(choices.Count>0&&choices.All(c=>c.Count==choices[0].Count&&c.Keys.All(choices[0].ContainsKey))){
                foreach(var id in choices[0].Keys)best[id]=byUid[id];
                Console.WriteLine("成员页集合未加载，已用两个活动中一致的 UID 集合与成员记录交叉匹配。请核对人数。");
            }
        }
        if(best.Count<2)throw new Exception("未找到包含当前角色的同盟名单。请打开同盟成员列表，等待加载后再试。");
        Console.WriteLine("已识别角色 {0}  |  同盟 {1}",best[anchor].name,labels.ContainsKey(alliance)?labels[alliance]:"名称未缓存");
        JoinEntries(best,0);JoinEntries(best,1);
        foreach(var x in best.Values)if(powers.ContainsKey(x.uid))x.values=powers[x.uid];
        return best.Values.OrderByDescending(x=>x.Max).ThenBy(x=>x.uid).ToList();
    }
    static void Put(ZipArchive zip,string path,string xml){
        using(var w=new StreamWriter(zip.CreateEntry(path).Open(),new UTF8Encoding(false)))w.Write(xml);
    }
    static string Cell(string s,bool header=false){
        var clean=new string(s.Where(c=>c>=32).ToArray());
        return "<c t='inlineStr' s='"+(header?1:0)+"'><is><t xml:space='preserve'>"+SecurityElement.Escape(clean)+"</t></is></c>";
    }
    static string Number(long n){return "<c s='2'><v>"+n+"</v></c>";}
    static void Export(List<Member> rows,Stream output){
        const string rel="http://schemas.openxmlformats.org/officeDocument/2006/relationships";
        const string main="http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        const string rs="<Relationships xmlns='http://schemas.openxmlformats.org/package/2006/relationships'>";
        using(var zip=new ZipArchive(output,ZipArchiveMode.Create,true)){
            Put(zip,"[Content_Types].xml","<Types xmlns='http://schemas.openxmlformats.org/package/2006/content-types'><Default Extension='rels' ContentType='application/vnd.openxmlformats-package.relationships+xml'/><Default Extension='xml' ContentType='application/xml'/><Override PartName='/xl/workbook.xml' ContentType='application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml'/><Override PartName='/xl/styles.xml' ContentType='application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml'/><Override PartName='/xl/worksheets/sheet1.xml' ContentType='application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml'/></Types>");
            Put(zip,"_rels/.rels",rs+"<Relationship Id='rId1' Type='"+rel+"/officeDocument' Target='xl/workbook.xml'/></Relationships>");
            Put(zip,"xl/workbook.xml","<workbook xmlns='"+main+"' xmlns:r='"+rel+"'><sheets><sheet name='同盟 THP' sheetId='1' r:id='rId1'/></sheets></workbook>");
            Put(zip,"xl/_rels/workbook.xml.rels",rs+"<Relationship Id='rId1' Type='"+rel+"/worksheet' Target='worksheets/sheet1.xml'/><Relationship Id='rId2' Type='"+rel+"/styles' Target='styles.xml'/></Relationships>");
            Put(zip,"xl/styles.xml","<styleSheet xmlns='"+main+"'><fonts count='2'><font><sz val='11'/><name val='Calibri'/></font><font><b/><color rgb='FFFFFFFF'/><sz val='11'/></font></fonts><fills count='3'><fill><patternFill patternType='none'/></fill><fill><patternFill patternType='gray125'/></fill><fill><patternFill patternType='solid'><fgColor rgb='FF116567'/><bgColor indexed='64'/></patternFill></fill></fills><borders count='1'><border/></borders><cellStyleXfs count='1'><xf numFmtId='0' fontId='0' fillId='0' borderId='0'/></cellStyleXfs><cellXfs count='3'><xf xfId='0'/><xf xfId='0' fontId='1' fillId='2' applyFont='1' applyFill='1'/><xf xfId='0' numFmtId='3' applyNumberFormat='1'/></cellXfs><cellStyles count='1'><cellStyle name='Normal' xfId='0' builtinId='0'/></cellStyles></styleSheet>");
            var xml=new StringBuilder("<worksheet xmlns='"+main+"'><sheetViews><sheetView workbookViewId='0'><pane ySplit='1' topLeftCell='A2' activePane='bottomLeft' state='frozen'/></sheetView></sheetViews><sheetFormatPr defaultRowHeight='20'/><cols>");
            int i=0;
            foreach(int width in new[]{26,24,19,9,18,17,48,17,17,17,17}){
                i++;xml.Append("<col min='"+i+"' max='"+i+"' width='"+width+"' customWidth='1'/>");
            }
            xml.Append("</cols><sheetData><row r='1'>");
            foreach(string title in new[]{"昵称","玩家 UID","THP 最高值","职级","名单总战力","取值说明","其他 THP 读数","沙漠报名","峡谷报名","沙漠编队","峡谷编队"})xml.Append(Cell(title,true));
            xml.Append("</row>");i=1;
            foreach(var x in rows){
                xml.Append("<row r='"+(++i)+"'>"+Cell(x.name)+Cell(x.uid)+(x.Max>0?Number(x.Max):"<c/>")+Cell("R"+x.rank)+Number(x.power)+Cell(x.Max==0?"未缓存":x.values.Count==1?"单一数值":"取最高值")+Cell(String.Join(" / ",x.values.Where(v=>v!=x.Max).Select(v=>v.ToString("#,##0"))))+Cell(x.signup[0])+Cell(x.signup[1])+Cell(x.slot[0])+Cell(x.slot[1])+"</row>");
            }
            Put(zip,"xl/worksheets/sheet1.xml",xml+"</sheetData><autoFilter ref='A1:K"+i+"'/></worksheet>");
        }
    }
    static int Main(string[] args){
        int code=0;
        try{
            var games=Process.GetProcessesByName("LastWar");
            if(games.Length!=1)throw new Exception("请只打开一个 LastWar 客户端，并进入同盟成员列表。");
            Console.WriteLine("正在只读检查 LastWar，请保持成员列表打开…");
            handle=OpenProcess(0x410,false,games[0].Id);
            if(handle==IntPtr.Zero)throw new Exception("无法读取 LastWar，请确认客户端允许读取。系统错误 "+Marshal.GetLastWin32Error());
            List<Member> rows;
            try{rows=Scan();}finally{CloseHandle(handle);}
            var dir=Directory.CreateDirectory(Path.Combine(root,"exports"));
            string path=Path.Combine(dir.FullName,"THP_"+DateTime.Now.ToString("yyyyMMdd_HHmmss_fff")+".xlsx");
            using(var buffer=new MemoryStream()){
                Export(rows,buffer);buffer.Position=0;
                using(var f=new FileStream(path,FileMode.CreateNew,FileAccess.Write))buffer.CopyTo(f);
            }
            int missing=rows.Count(x=>x.Max==0);
            Console.WriteLine("名单 {0} 人，已匹配 {1} 人，未缓存 {2} 人。请与游戏人数核对。",rows.Count,rows.Count-missing,missing);
            Console.WriteLine(path);
            if(missing>0)code=2;
        }catch(Exception e){Console.Error.WriteLine("导出失败："+e.Message);code=1;}
        if(!args.Contains("--no-pause")&&!Console.IsInputRedirected){Console.WriteLine("按回车退出");Console.ReadLine();}
        return code;
    }
}
