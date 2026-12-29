# check.py : is every clip of timeline.py there and long enough? Prints what is missing, too short or has too long a sentence.
import sys,os,glob; sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
import timeline,render
from panel import font
bad=0
for c,s,t in timeline.LIST:
    n=s.get('clip'); names=[n] if n else ['lang.%s.%s'%(s['wipe'],l) for l in ('en','de')] if s.get('wipe') else []
    for q in names:
        k=render.count(q); need=int((s.get('at',0)+s['dur']*s.get('speed',1))*30) if n else 4
        if k<need: bad+=1; print('%-20s has %5.1f s, needs %5.1f s'%(q,k/30,need/30))
        if s.get('second') and not os.path.exists(render.R+q+'/b0001.jpg'): bad+=1; print(q,'has no second picture')
    l=len(render.split(s['text'],font('EBGaramond-Regular',34),render.PW-8))
    if l>2: bad+=1; print('too long:',s['text'])
print('problems:',bad,' length %.1f s'%timeline.END)
