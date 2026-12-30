using System;
using System.Collections.Generic;
using Lumen.Campaign;
using Lumen.Simulation;

namespace Lumen
{
    public sealed partial class ValleyFront
    {
        const int CardsPerPage=3;
        int treeBranch,treePage;
        public bool ViewingTree=>page==Page.Tree;

        void ShowTree()
        {
            treeBranch=Campaign.Generation-1;
            treePage=0;
            Open(Page.Tree);
        }

        void FamilyTree(float x,float y)
        {
            int current=Campaign.Generation-1;
            bool live=treeBranch==current;
            var prior=live?null:Campaign.History[treeBranch];
            IReadOnlyList<Successor> children=live?Campaign.Children:prior.children;
            if(treeBranch>0 && Button(x+23,y+66,174,T("‹  Eltern","‹  Parents")))
            {
                treeBranch--;
                var branch=Campaign.History[treeBranch];
                treePage=Array.FindIndex(branch.children,c=>c.id==branch.after)/CardsPerPage;
                return;
            }
            Text(x+204,y+66,406,42,T("Stammbaum    /    Generation ","Family tree    /    Generation ")+(treeBranch+1),22,Mint);
            if(!live && Button(x+617,y+66,174,T("Heute  ›","Today  ›"))) { ShowTree(); return; }

            string leader=live?World.People.leaderName:prior.from;
            string partner=live?(World.Bond==BondStage.Married?World.Person(World.Companion).Name:null):prior.partner;
            string role=live?T("Regiert","Leading"):prior.died?T("Verstorben","Deceased"):T("Mit ins Niltal gereist","Travelled to the Nile");
            Box(x+354,y+176,106,3,Mint,0);
            Box(x+49,y+133,307,89,Field);
            Box(x+458,y+133,307,89,Field);
            Text(x+56,y+139,293,39,leader,18,Amber);
            Text(x+56,y+180,293,28,role,15,Paper);
            Text(x+465,y+139,293,39,partner??(live?"–":T("Unbekannt","Unknown")),18,Paper);
            Text(x+465,y+180,293,28,T("Ehepartner","Spouse"),15,Mint);
            if(children.Count==0)
            {
                Text(x+23,y+273,768,43,T("Noch keine Kinder","No children yet"),22,Paper);
                Paragraph(x+88,y+335,638,94,T("Öffne nach der Hochzeit die Familie mit J, um dich gemeinsam für ein Kind zu entscheiden.",
                    "After marriage, open Family with J to decide together to have a child."),Mint);
                return;
            }

            int start=treePage*CardsPerPage;
            int n=Math.Min(CardsPerPage,children.Count-start);
            const float stride=257;
            float mid=x+407;
            float half=(n-1)*stride*.5f;
            Box(mid-1,y+176,3,83,Mint,0);
            if(n>1) Box(mid-half,y+257,2*half,3,Mint,0);
            for(int i=0;i<n;i++)
            {
                var child=children[start+i];
                bool chosen=child.id==(live?Campaign.Heir?.id:prior.after);
                float left=mid-half+stride*i-121;
                Box(left+120,y+257,3,27,Mint,0);
                Box(left,y+284,242,150,chosen?Amber:Field);
                if(chosen) Box(left+2,y+286,238,146,Field);
                string relation=child.look.female?T("Tochter","Daughter"):T("Sohn","Son");
                bool young=Campaign.IsGrowing(child) && (live || !chosen);
                Text(left+4,y+293,234,32,child.name,child.name.Length>16?14:18,chosen?Amber:Paper);
                Text(left+4,y+330,234,28,relation+"    ·    "+(young?T("Kind","Child"):T("Erwachsen","Adult")),15,Mint);
                if(!live && chosen)
                {
                    if(Button(left+10,y+375,222,T("Nachfolge  ›","Successor  ›"),true))
                    { treeBranch++; treePage=0; return; }
                }
                else if(chosen) Text(left+4,y+376,234,38,T("Nachfolge","Heir"),17,Amber);
                else Text(left+4,y+376,234,38,T("Familienmitglied","Family member"),15,Paper);
            }
            if(start>0 && Button(x+23,y+448,118,"‹")) treePage--;
            Text(x+145,y+449,524,40,T("Kinder   ","Children   ")+(start+1)+"–"+(start+n)+" / "+children.Count,17,Paper);
            if(start+n<children.Count && Button(x+673,y+448,118,"›")) treePage++;
            Text(x+23,y+505,768,45,live?T("Bei früher Nachfolge wird die Kindheit erzählerisch übersprungen.",
                "Early succession skips to adulthood in the story."):Place(catalog.Zones[prior.region])+"    /    "+
                (prior.died?T("Tod","Death"):T("Epochenwechsel","New epoch")),16,Mint);
        }
    }
}
