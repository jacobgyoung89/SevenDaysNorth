using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SevenDaysNorth
{
    public sealed partial class Backpack
    {
        static readonly string[] journalTabs={"Journey","Maps","Memories","Field Guide","Photographs","Clues"};
        int journalTab,leaf;
        bool editingNote;
        GUIStyle pen;
        readonly List<Entry> leaves=new();

        void ShowJournal(int tab)
        {
            Open(Panel.Notes);
            pageOffset=0;
            photo=Mathf.Max(0,State.book.pictures.Count-1);
            SelectTab(tab);
        }
        void SelectTab(int tab)
        {
            journalTab=tab;
            leaf=0;
            editingNote=false;
            if(tab!=7) opened=null;
            Cue(paper);
        }
        bool Opening=>!string.IsNullOrEmpty(Today.opening) && !Story.entries.Contains(Today.opening);
        bool CanTake(Entry e)=>e.requires==null || Array.TrueForAll(e.requires,Story.entries.Contains);
        void Pages()
        {
            leaves.Clear();
            if(journalTab==7 && opened!=null)
            {
                foreach(var id in opened.contents) leaves.Add(Today.Find(id));
            }
            else foreach(var day in route.chapters)
                foreach(var e in day.entries)
                    if(Story.entries.Contains(e.id) && (journalTab==5)==(e.kind=="Fragment" || e.kind=="Clue"))
                        leaves.Add(e);
        }
        void Turn(int delta)
        {
            if(journalTab==4)
            {
                int n=State.book.pictures.Count;
                if(n>0) photo=(photo+delta+n)%n;
            }
            else if(journalTab==0) leaf=1-leaf;
            else
            {
                Pages();
                if(leaves.Count>0) leaf=(leaf+delta+leaves.Count)%leaves.Count;
            }
            Cue(paper);
        }
        void ReadOpening()
        {
            TakeEntry(Today.Find(Today.opening));
            if(Today.Find(Today.page)!=null) TakeEntry(Today.Find(Today.page));
            leaf=0;
        }
        void JournalKeys(Keyboard kb)
        {
            if(editingNote) return;
            if(kb[Keys.journal].wasPressedThisFrame){Dismiss();return;}
            if(kb.nKey.wasPressedThisFrame){SelectTab(3);return;}
            if(kb.leftArrowKey.wasPressedThisFrame) SelectTab((journalTab+5)%6);
            if(kb.rightArrowKey.wasPressedThisFrame) SelectTab((journalTab+1)%6);
            if(kb.upArrowKey.wasPressedThisFrame) Turn(-1);
            if(kb.downArrowKey.wasPressedThisFrame) Turn(1);
            if(!kb.enterKey.wasPressedThisFrame) return;
            if(journalTab==0 && (Opening || leaf==1) && !string.IsNullOrEmpty(Today.opening)) ReadOpening();
            else if(journalTab==0 && Story.finished.Contains(Today.day)) SelectTab(6);
            else if(journalTab==7)
            {
                Pages();
                if(leaf<leaves.Count) TakeEntry(leaves[leaf]);
            }
            else Turn(1);
        }
        void DrawJournal()
        {
            pen??=new GUIStyle(bodyText){fontStyle=FontStyle.Italic,fontSize=19};
            Ink(new Rect(-8,-8,1016,680),0x593e2c);
            Ink(new Rect(0,0,1000,664),0xefe1bf);
            Ink(new Rect(8,6,984,652),Card);
            if(journalTab!=4)
            {
                for(int y=116;y<602;y+=28) Ink(new Rect(26,y,948,1),0xeae2c9);
                Ink(new Rect(492,76,14,534),Sand);
                Ink(new Rect(498,76,2,534),0xb5a582);
                for(int y=98;y<590;y+=48) Ink(new Rect(485,y,28,5),0x897050);
            }
            for(int i=0;i<journalTabs.Length;i++)
                if(Button(18+144*i,18,140,(journalTab==i?"• ":"")+journalTabs[i],journalTab!=i)) SelectTab(i);
            if(Button(886,18,96,"Close")) {Dismiss();return;}
            switch(journalTab)
            {
                case 0: JourneyPage(); break;
                case 1: ChartPage(); break;
                case 3:
                    Heading("Field guide");
                    for(int i=0;i<speciesNotes.Length;i++)
                    {
                        bool seen=(State.book.seen&(1<<i))!=0;
                        Type(new Rect(40,172+i*76,420,72),seen?speciesNotes[i]+
                            ((State.book.photographed&(1<<i))!=0?"  /  Photo":""):"—  Undiscovered",bodyText,seen?Pine:Copper);
                    }
                    Type(new Rect(536,125,420,238),"Field notes",title,Pine);
                    if(Button(536,306,360,"Photographs and observations")) SelectTab(4);
                    break;
                case 4:
                    Album();
                    editingNote=GUI.GetNameOfFocusedControl()=="fieldNote";
                    return;
                case 6:
                    Heading("Day "+Today.day+" complete");
                    Type(new Rect(40,170,425,130),Today.location+"\n"+Today.title,pen,Dark);
                    var next=route.Next(Story);
                    if(next!=null)
                    {
                        Type(new Rect(534,110,428,162),"Day "+next.day+" unlocked\n"+next.location+"\n"+next.title,title,Pine);
                        Type(new Rect(534,284,410,168),next.intro,pen,Dark);
                        if(next.playable)
                        {
                            if(Button(536,467,320,"Continue to "+next.location))ContinueJourney();
                        }
                        else Type(new Rect(534,467,410,52),"Preview only   /   This route is still to come.",bold,Copper);
                    }
                    if(Button(536,530,320,"Stay in this wilderness")) Dismiss();
                    break;
                default: Keepsakes(); break;
            }
            Type(new Rect(34,610,930,38),"LEFT / RIGHT    Tabs           UP / DOWN    Pages           ENTER    Select           ESC    Close",small,Pine);
        }
        void Heading(string s)=>Type(new Rect(38,80,438,76),s,title,Pine);
        void JourneyPage()
        {
            var c=Today;
            Heading("Day "+c.day+"   /   "+c.title);
            Type(new Rect(40,154,423,42),c.location,bold,Copper);
            if(Opening || (leaf==1 && !string.IsNullOrEmpty(c.opening)))
            {
                Type(new Rect(40,202,420,182),c.intro,pen,Dark);
                var first=Story.Current(c);
                if(first!=null)
                {
                    Type(new Rect(40,399,420,42),first.title,small,Copper);
                    foreach(var id in first.goals)
                    {
                        var goal=c.Objective(id);
                        if(Story.Done(goal) || !Story.Ready(c,goal))continue;
                        Type(new Rect(40,441,420,80),goal.description,bold,Pine);
                        break;
                    }
                }
                Type(new Rect(532,85,430,504),c.Find(c.opening)?.text,bodyText,Dark);
                if(Button(40,533,384,"Turn to the journal")) ReadOpening();
                return;
            }
            Type(new Rect(40,198,426,335),c.Find(c.page)?.text??c.intro,pen,Dark);
            if(!string.IsNullOrEmpty(c.opening) && Button(40,546,225,"Opening letter")) leaf=1;
            var mission=Story.Current(c);
            Type(new Rect(532,84,426,50),mission?.title??"Day complete",title,Pine);
            int y=144;
            foreach(bool optional in new[]{false,true})
            {
                Type(new Rect(532,y,426,30),optional?"IF THERE’S TIME":"THE TRAIL",small,Copper);
                y+=32;
                foreach(var g in c.goals)
                {
                    if(g.optional!=optional || !optional && c.Group(g.id)!=mission)continue;
                    bool done=Story.Done(g);
                    Type(new Rect(532,y,438,29),(done?"[x]  ":Story.Ready(c,g)?"[  ]  ":"  ·   ")+g.description+
                        (g.count>1?"   "+Story.Count(g.id)+" / "+g.count:""),done || !Story.Ready(c,g)?bodyText:bold,done?0x546959:Dark);
                    y+=29;
                }
            }
            if(Story.finished.Contains(c.day) && Button(535,548,340,"Chapter complete   /   Next")) SelectTab(6);
        }
        void ChartPage()
        {
            Heading(Today.location);
            Texture map=string.IsNullOrEmpty(Today.map)?Hands.TrailChart(Settings):Resources.Load<Texture>(Today.map);
            if(map) GUI.DrawTexture(new Rect(26,157,449,374),map,ScaleMode.ScaleToFit);
            Type(new Rect(533,105,424,234),Today.directions,pen,Dark);
            int y=340;
            foreach(var m in Today.landmarks)
            {
                Type(new Rect(534,y,421,48),Story.places.Contains(m.id)?m.label:"—  Unmarked landmark",bold,Pine);
                y+=52;
            }
        }
        void Keepsakes()
        {
            Pages();
            Heading(journalTab==7?opened?.label:journalTab==5?"Map fragments":"Memories");
            if(journalTab==5) Type(new Rect(38,148,425,60),"Time capsule   /   "+Story.fragments.Count+" of 6"+
                (Story.MapReady?"   •   Map assembled":""),bold,Copper);
            if(leaves.Count==0){Type(new Rect(38,220,417,65),"Nothing tucked here yet.",pen,Pine);return;}
            for(int i=0;i<leaves.Count;i++)
                if(Button(40,214+i*48,404,(i==leaf?"• ":"")+leaves[i].title,i!=leaf)) leaf=i;
            var e=leaves[leaf];
            bool taken=Story.entries.Contains(e.id);
            if(!CanTake(e)){Type(new Rect(530,145,422,180),"Examine the photograph and letter first.",pen,Pine);return;}
            int top=94;
            if(!string.IsNullOrEmpty(e.image))
            {
                GUI.DrawTexture(new Rect(535,108,420,238),Resources.Load<Texture>(e.image),ScaleMode.ScaleToFit);
                top=363;
            }
            else if(e.kind=="Photo" || e.kind=="Fragment"){PrintInsert(e.kind=="Photo");top=363;}
            Type(new Rect(532,top,428,532-top),e.text,e.id==Today.opening?bodyText:pen,Dark);
            if(!taken && Button(535,550,404,e.kind=="Photo"?"Examine photograph":e.kind=="Letter"?"Read letter":"Take   /   "+e.title)) TakeEntry(e);
            else if(taken) Type(new Rect(535,550,424,44),"Filed in "+(e.kind=="Fragment"?"Clues":"Memories"),bold,Copper);
        }
        void PrintInsert(bool photoPrint)
        {
            // Original block-print stand-ins, replaceable by each entry's image path.
            Ink(new Rect(546,102,408,246),0xd2bf9b);
            Ink(new Rect(541,96,408,246),0xfff9e8);
            Ink(new Rect(555,110,380,204),photoPrint?0xdfc99d:0xeed7a4);
            for(int i=0;i<38;i++)
            {
                int h=(int)(24+18*Mathf.Sin(i*.31f)+9*Mathf.Cos(i*.63f));
                Ink(new Rect(555+i*10,photoPrint?209-h:110,10,photoPrint?h+1:h+46),photoPrint?0x777151:0x689595);
            }
            if(!photoPrint){Type(new Rect(601,220,270,74),"Superior     ~     I",pen,Pine);return;}
            Ink(new Rect(555,210,380,104),0x77948a);
            for(int i=0;i<2;i++)
            {
                int x=703+i*59,y=177+i*47;
                Ink(new Rect(x,y,35,36),0x533e30);
                Ink(new Rect(x-8,y+32,51,280-y),i==0?0x494739:0xa74628);
            }
            Ink(new Rect(555,266,380,9),0x735038);
        }
    }
}
