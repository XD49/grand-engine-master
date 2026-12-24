# To game tab of the recalculated workbook -> numbers.csv, and stops if a cell is wrong
import sys,os,csv,datetime; sys.path[:0]=[p for p in [os.environ.get("PYLIB","")] if p]; os.chdir(os.path.dirname(os.path.abspath(__file__)))
from openpyxl import load_workbook
wb=load_workbook("sheet_v1.xlsx",data_only=True); bad=[]
for ws in wb:
    for row in ws.iter_rows():
        for c in row:
            if isinstance(c.value,str) and (c.value.startswith("#") or c.value in("OUT","EMPTY","MISSING","WRONG")): bad.append((ws.title,c.coordinate,c.value))
rows=[[("" if v is None else v) for v in r[:5]] for r in wb["To game"].iter_rows(values_only=True) if r[0]]
bad+=[("To game",r[0],"no value: not counted by Excel yet?") for r in rows if r[1]==""]
if bad: print("numbers.csv NOT written; faults:",bad); sys.exit(1)
csv.writer(open("numbers.csv","w",newline="",encoding="utf-8")).writerows(rows); print(len(rows),"rows; faults:",bad); sys.exit(bool(bad))
