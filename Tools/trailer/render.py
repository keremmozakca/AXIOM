# render.py <work> <out dir> <first frame> <last frame> [step] : draws the finished pictures of the trailer
import sys,os,glob,functools,numpy as np
from PIL import Image,ImageDraw,ImageFont,ImageFilter
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__))); import cut
OUT,A,B=sys.argv[2],int(sys.argv[3]),int(sys.argv[4]); STEP=int(sys.argv[5]) if len(sys.argv)>5 else 1
P=os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))).replace('\\','/')+'/'; R=P+'Screenshots/Trailer/'; F=P+'Assets/_Project/Art/UI/Fonts/'
W,H,FPS=1920,1080,30; BAR=138
os.makedirs(OUT,exist_ok=True)
@functools.lru_cache(None)
def files(c): return sorted(glob.glob(R+c+'/*.jpg'))
@functools.lru_cache(None)
def font(n,s): return ImageFont.truetype(glob.glob(F+n+'.*tf')[0],s)
GOLD=np.linspace([255,236,190],[196,146,72],100)
def spaced(d,xy,text,f,gap,fill):
    x,y=xy
    for ch in text: d.text((x,y),ch,font=f,fill=fill,anchor='ls'); x+=f.getlength(ch)+gap
def width(text,f,gap): return sum(f.getlength(c)+gap for c in text)-gap
def tri(d,cx,cy,r,s,fill):
    for x,y in ((0,-s),(-s,s*.75),(s,s*.75)): d.ellipse((cx+x-r,cy+y-r,cx+x+r,cy+y+r),fill=fill)
@functools.lru_cache(64)
def plate(kind,text,size,gap,y,colour):
    """text as an alpha mask + glow"""
    m=Image.new('L',(W,H)); d=ImageDraw.Draw(m)
    if kind=='tri': tri(d,W//2,y,size*.27,size*.62,255)
    else:
        f=font(kind,size); w=width(text,f,gap); spaced(d,((W-w)/2,y+size*.35),text,f,gap,255)
    return m,m.filter(ImageFilter.GaussianBlur(18)),m.filter(ImageFilter.GaussianBlur(7))
_b=np.zeros((H,W),np.uint8); _b[:]=(np.exp(-((np.arange(H)-790)/95.)**2)*150)[:,None]; BAND=Image.fromarray(_b)   # a soft shadow behind a title
def ease(x): x=min(1,max(0,x)); return x*x*(3-2*x)
def titles(im,t):
    for T in cut.TITLES:
        a,b=T['t'],T['to']
        if not a<=t<b: continue
        k=ease((t-a)/T.get('fin',.25))*ease((b-t)/T.get('fout',.25))
        m,glow,shadow=plate(T.get('font','Cinzel-Bold'),T['text'],T['size'],T.get('gap',10),T.get('y',H//2),0)
        z=1+T.get('grow',.03)*(t-a)/(b-a)
        if z!=1:
            w,h=W/z,H/z; box=((W-w)/2,(H-h)/2,(W+w)/2,(H+h)/2)
            m,glow,shadow=(x.resize((W,H),Image.BICUBIC,box) for x in (m,glow,shadow))
        black=Image.new('RGB',(W,H))
        if T.get('band'): im.paste(black,mask=BAND.point(lambda v:int(v*k)))
        im.paste(black,mask=shadow.point(lambda v:int(min(255,v*1.5)*k*.8)))
        g=T.get('rgb'); y0=T.get('y',H//2)-T['size']*.4
        if g: ink=Image.new('RGB',(W,H),g)
        else:
            col=np.empty((H,1,3),np.uint8); i=np.clip((np.arange(H)-y0)/(T['size']*.8)*99,0,99).astype(int); col[:,0]=GOLD[i]; ink=Image.fromarray(col).resize((W,H))
        im.paste(Image.new('RGB',(W,H),(255,170,70)),mask=glow.point(lambda v:int(v*k*T.get('glow',.35))))
        im.paste(ink,mask=m.point(lambda v:int(v*k)))
    return im
VH=H-2*BAR; TINT=np.array([1.03,1.0,.96],np.float32); LIFT=np.array([0,.004,.012],np.float32)
yy,xx=np.mgrid[BAR:H-BAR,0:W]; VIG=(1-.42*np.clip(((xx/W-.5)**2*1.5+(yy/H-.5)**2*1.3)*1.7,0,1)).astype(np.float32)[...,None]
GR=[np.random.RandomState(i).normal(0,3.0,(VH,W)).astype(np.float32)[...,None] for i in range(3)]
def shot(t):
    S=None
    for s in cut.SHOTS:
        if s['t']<=t+1e-6: S=s
        else: break
    if S is None or not S.get('clip') or t>=S.get('to',1e9): return None
    f=files(S['clip']); u=t-S['t']; i=(S.get('at',0)+u*S.get('speed',1))*FPS/cut.EVERY
    if i<0 or not f: return None
    i=int(round(i)); 
    if i>=len(f) : print('SHORT',S['clip'],round(t,2),i,len(f)); i=len(f)-1
    im=Image.open(f[i]).convert('RGB'); L=S.get('len',1.0)
    z=S.get('zoom',1)*(1+S.get('push',.0)*u); w,h=im.size; cx,cy=S.get('cx',.5)*w,(S.get('cy',.5))*h
    if u<.2 and S.get('hit'): z*=1+.07*(1-u/.2)**2
    ww,hh=w/z,h/z; x0=min(max(0,cx-ww/2),w-ww); y0=min(max(0,cy-hh/2),h-hh)
    if z!=1 or im.size!=(W,H): im=im.resize((W,H),Image.LANCZOS if im.size==(W,H) else Image.BICUBIC,(x0,y0,x0+ww,y0+hh))
    dy=S.get('dy',0); box=np.zeros((VH,W,3),np.uint8); src=np.asarray(im)[max(0,BAR+dy):BAR+dy+VH]   # the bars leave room to move the picture
    box[:len(src)]=src; k=ease(u/S['fin']) if S.get('fin') else 1
    if S.get('fout'): k*=ease((S['to']-t)/S['fout'])
    x=table(S.get('gamma',.86),S.get('gain',1.06))[box]; lum=x.mean(2,keepdims=True); sat=S.get('sat',.92)
    x-=lum; x*=sat; x+=lum; x*=TINT; x+=LIFT; x*=VIG*(255*k)
    return x
@functools.lru_cache(None)
def table(gamma,gain):
    x=(np.arange(256)/255.)**gamma*gain; return (x+.10*(x-.5)*(1-np.abs(2*np.clip(x,0,1)-1))).astype(np.float32)   # brighter shadows, more contrast in the middle
for n in range(A,B,STEP):
    t=n/FPS; x=shot(t); im=Image.new('RGB',(W,H))
    if x is not None:
        for a,p in cut.FLASH:
            if a<=t<a+.35: k=p*(1-(t-a)/.35)**2; x=x*(1-k)+np.array([255,236,205],np.float32)*k
        x+=GR[n%3]; im.paste(Image.fromarray(np.clip(x,0,255).astype(np.uint8)),(0,BAR))
    im=titles(im,t)
    im.save('%s/%05d.jpg'%(OUT,n),quality=93,subsampling=0)
