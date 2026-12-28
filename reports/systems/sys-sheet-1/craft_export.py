# CRAFT-1: the tab "Crafting" of a counted workbook -> ../craft-1/recipes.csv, items.csv, drops.csv, bench.csv. For the coder. Same rules as LOADER-FORMAT.md
import sys,os,csv; sys.dont_write_bytecode=True; HERE=os.path.dirname(os.path.abspath(__file__)); os.chdir(HERE); sys.path[:0]=[HERE,os.environ.get("PYLIB","")]
import craft_plan as C; from openpyxl import load_workbook
FILES=[("recipes","rec","ABCDEFGHIJ","recipe,name,way,bench_place,makes,seconds,needs,amount,taken_from,status",len(C.REC)),("items","item","ABCDEFGIJ","item,name,kind,weight,stack,in_game,name_today,comes_from,status",len(C.ITEMS)),("drops","drop","ABCDEFGJ","machine,name,part,parts,one_in,first_always,lies_until,status",len(C.DROPS)),("bench","ben","ABDCJ","name,what,number,unit,status",len(C.BEN))]
def tables(book,at):
    w=load_workbook(book,data_only=True)[C.TAB]; out={}
    for f,k,cols,head,n in FILES:
        q=lambda v:"" if v is None else str(int(v)) if isinstance(v,float) and v==int(v) else str(v).replace(", "," / ").replace(","," ")
        out[f]=[head.split(",")]+[[q(w[f"{c}{at[k]+i}"].value) for c in cols] for i in range(n)]
    return out
def rows_at():      # where the three tables begin
    r=5; i=r+len(C.REC)+3; return dict(rec=r,item=i,drop=i+len(C.ITEMS)+3,ben=i+len(C.ITEMS)+3+len(C.DROPS)+8)
if __name__=="__main__":
    os.makedirs("../craft-1",exist_ok=True)
    for f,t in tables(sys.argv[1] if len(sys.argv)>1 else "sheet_v1.xlsx",rows_at()).items():
        csv.writer(open(f"../craft-1/{f}.csv","w",newline="",encoding="utf-8")).writerows(t); print(f,len(t)-1,"rows")
