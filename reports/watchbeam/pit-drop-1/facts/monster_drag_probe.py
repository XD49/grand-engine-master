import sys,re; p=sys.argv[1]; t=open(p,encoding='utf-8',newline='').read(); nl='\r\n' if '\r\n' in t else '\n'
i=t.index("public void Put(WoodPiece p, bool settle)"); j=t.index("PoseFromModel(b); }"+nl+"        }",i); h=t[i:j]
a="var b = Of(p) ?? Add(p);"; assert h.count(a)==1
h=h.replace(a,a+' int nPut = 0; if (!settle) { putN.TryGetValue(p.Id, out nPut); putN[p.Id] = nPut + 1; if (nPut == 0 && System.Environment.GetEnvironmentVariable("PUT_WAKE") == "1") b.Rb.isKinematic = false; } bool putAw = b.Awake; Vector3 putAt = p.Mid;')
tail='PoseFromModel(b); if (nPut < 4 || putAw) Debug.Log($"PUTSAY {p.Kind} {p.Id} call {nPut + 1}, frame {Time.frameCount}: awake {putAw}, lies {Vector3.Distance(p.Mid, putAt):0.000} m from where it was put"); }'
t=t[:i]+h+tail+t[j+len("PoseFromModel(b); }"):]
t=t[:i]+"static readonly System.Collections.Generic.Dictionary<int, int> putN = new System.Collections.Generic.Dictionary<int, int>();"+nl+"        "+t[i:]
open(p,'w',encoding='utf-8',newline='').write(t); print('patched')
