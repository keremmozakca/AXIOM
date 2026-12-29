# sheet.py <out.jpg> <columns> <width> <picture or clip[:from:to:step]> ... : a contact sheet, to look at recorded clips quickly
import sys,os,glob
from PIL import Image,ImageDraw
R=os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))).replace('\\','/')+'/Screenshots/Showcase/'
out,cols,w=sys.argv[1],int(sys.argv[2]),int(sys.argv[3]); fs=[]
for a in sys.argv[4:]:
    if os.path.exists(a): fs.append(a); continue
    p=a.split(':'); second=p[0].startswith('b/'); c=p[0][2:] if second else p[0]
    f=sorted(glob.glob(R+c+('/b*.jpg' if second else '/[0-9]*.jpg')))
    n=int(p[1]) if len(p)==2 else 4
    if len(p)==4: f=f[int(p[1]):int(p[2]):int(p[3])]
    elif f: f=[f[int(i*(len(f)-1)/max(1,n-1))] for i in range(n)]
    fs+=f
ims=[]
for f in fs:
    i=Image.open(f); i=i.resize((w,int(w*i.height/i.width))); ImageDraw.Draw(i).text((6,4),'/'.join(f.replace('\\','/').split('/')[-2:]),fill=(255,255,0)); ims.append(i)
h=max(i.height for i in ims); s=Image.new('RGB',(cols*w,-(-len(ims)//cols)*h))
for k,i in enumerate(ims): s.paste(i,(k%cols*w,k//cols*h))
s.save(out,quality=88)
