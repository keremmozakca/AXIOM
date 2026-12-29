# render.py <out dir> <first frame> <last frame> [step] : draws the finished pictures of the showcase, 1920 x 1080
# The game picture stands top left, panel.py's column at the right, the chapter and its sentence below, with the progress of the film.
# What is shown when comes from timeline.py; whole-screen pictures (title, diagrams, end card) from cards.py.
import sys,os,json,functools
from PIL import Image,ImageDraw,ImageFont,ImageFilter
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__))); import timeline,panel,cards
from panel import GOLD,PALE,DIM,font
R=panel.P+'Screenshots/Showcase/'; T=panel.P+'Screenshots/Trailer/'; W,H,FPS=1920,1080,30; X,Y,PW,PH=20,18,1580,889; CX=1620; BAR=918
@functools.lru_cache(None)
def rows(clip):
    f=R+clip+'/log.jsonl'; return [json.loads(l) for l in open(f,encoding='utf-8') if l.endswith('}\n')] if os.path.exists(f) else []   # the last line of a clip that was stopped may be half
@functools.lru_cache(None)
def count(clip): return len(rows(clip))
@functools.lru_cache(6)
def load(clip,i,second=False):
    n=max(1,min(count(clip),i)); f=R+clip+'/'+('b' if second else '')+'%04d.jpg'%n
    if i>count(clip) and (i-count(clip))>3: print('SHORT',clip,i,count(clip))
    return Image.open(f).convert('RGB')
def ease(x): x=min(1,max(0,x)); return x*x*(3-2*x)
def tag(im,x,y,text,colour=GOLD,right=False):
    f=font('Cinzel-Bold',17); w=f.getlength(text)+22; x=x-w if right else x; d=ImageDraw.Draw(im); d.rounded_rectangle((x,y,x+w,y+27),6,fill=(14,15,24),outline=colour); d.text((x+w/2,y+13),text,font=f,fill=colour,anchor='mm')
@functools.lru_cache(None)
def curve(gamma):
    """brighter shadows: a night game is hard to see in a compressed video"""
    x=[(v/255)**gamma for v in range(256)]; return [int(round(255*min(1,v+.05*(v-.5)*(1-abs(2*v-1))))) for v in x]*3
def picture(s,u):
    """the game picture of shot s, u seconds after its start, PW x PH"""
    i=int(round((s.get('at',0)+u*s.get('speed',1))*FPS))+1
    if s.get('hold') is not None: i=min(i,int(s['hold']*FPS)+1)
    if s.get('wipe'): return wipe(s,u)
    if s.get('card'): return cards.draw(s['card'],u,s['dur'],PW,PH)
    big,small=(True,False) if s.get('view')=='outside' else (False,True)
    im=load(s['clip'],i,big and s.get('second',False)); z=s.get('zoom',1)*(1+s.get('push',0)*u); w,h=im.size; cx,cy=s.get('cx',.5)*w,s.get('cy',.5)*h; a,b=w/z,h/z; x0=min(max(0,cx-a/2),w-a); y0=min(max(0,cy-b/2),h-b)
    light=curve(s.get('gamma',.84)); im=im.resize((PW,PH),Image.BICUBIC,(x0,y0,x0+a,y0+b)).point(light)
    if s.get('second'):
        k=ease(u/.5); iw,ih=608,342; q=load(s['clip'],i,small).resize((iw,ih),Image.BICUBIC).point(light); x=PW-int((iw+14)*k) if s.get('pip')!='left' else int((iw+14)*k)-iw; im.paste(GOLD,(x-3,11,x+iw+3,17+ih)); im.paste(q,(x,14)); tag(im,x+8,22,'PLAYER VIEW' if big else 'OUTSIDE VIEW')
    if s.get('tag'): tag(im,16,PH-43,s['tag'])
    return im
def wipe(s,u):
    """the same moment in both languages, a gold line between them"""
    n=s['wipe']; a,b=(load('lang.%s.%s'%(n,l),4).resize((PW,PH),Image.BICUBIC) for l in ('en','de')); d=s['dur']; k=ease((u-.35)/(d*.42)); back=ease((u-d*.72)/(d*.22))*.5; x=int(PW*(1-k+back)); im=a.copy(); im.paste(b.crop((x,0,PW,PH)),(x,0))
    q=ImageDraw.Draw(im)
    if 0<x<PW: q.rectangle((x-3,0,x+2,PH),fill=GOLD)
    if x>140: tag(im,x-14,PH-60,'ENGLISH',right=True)
    if PW-x>140: tag(im,x+14,PH-60,'DEUTSCH')
    return im
def split(text,f,w):
    out,l=[],''
    for q in text.split():
        if f.getlength((l+' '+q).strip())>w: out.append(l); l=q
        else: l=(l+' '+q).strip()
    return out+[l]
@functools.lru_cache(8)
def bottom(c,text):
    C=timeline.CHAPTERS[c]; im=Image.new('RGB',(W,H-BAR),(11,12,20)); d=ImageDraw.Draw(im); f=font('Cinzel-Bold',34); d.text((X+4,26),C['n'],font=f,fill=GOLD,anchor='lm'); x=X+4+f.getlength(C['n'])+(22 if C['n'] else 0)
    d.text((x,26),C['title'].upper(),font=font('Cinzel-Bold',29),fill=PALE,anchor='lm')
    if C.get('points'):
        t=C['points'].upper(); g=font('Cinzel-Bold',19); w=g.getlength(t)+26; d.rounded_rectangle((X+PW-w,9,X+PW,41),8,outline=GOLD,width=2); d.text((X+PW-w/2,25),t,font=g,fill=GOLD,anchor='mm')
    g=font('EBGaramond-Regular',34); l=split(text,g,PW-8)
    if len(l)>2: print('LONG',text)
    for i,q in enumerate(l[:2]): d.text((X+4,70+i*38),q,font=g,fill=(222,214,196),anchor='lm')
    return im
def progress(d,t):
    x0,x1,y=X,W-20,H-13; d.rectangle((x0,y,x1,y+4),fill=(46,44,46))
    for a,b,C in timeline.SPANS:
        p,q=(int(x0+(x1-x0)*v/timeline.END) for v in (a,b)); 
        if t>=a: d.rectangle((p,y,int(x0+(x1-x0)*min(t,b)/timeline.END),y+4),fill=GOLD)
        d.rectangle((q-1,y-3,q+1,y+4),fill=(11,12,20))
def headline(im,C,u):
    """the name of the chapter over the first two seconds of its picture"""
    k=ease(u/.35)*ease((2.5-u)/.5)
    if k<=0 or not C.get('big',True): return im
    m=plate(C['title'],C.get('points','')); a=m[0].point(lambda v:int(v*k)); im=im.copy(); im.paste((0,0,0),mask=m[1].point(lambda v:int(v*k*.85))); im.paste(GOLD,mask=a); return im
@functools.lru_cache(4)
def plate(title,points):
    m=Image.new('L',(PW,PH)); d=ImageDraw.Draw(m); s=86
    while font('Cinzel-Bold',s).getlength(title.upper())>PW-160: s-=4
    d.text((PW/2,PH/2),title.upper(),font=font('Cinzel-Bold',s),fill=255,anchor='mm')
    if points: d.text((PW/2,PH/2+s*.95),points.upper(),font=font('Cinzel-Bold',30),fill=235,anchor='mm')
    b=Image.new('L',(PW,PH)); ImageDraw.Draw(b).rectangle((0,PH/2-110,PW,PH/2+150),fill=190); return m,b.filter(ImageFilter.GaussianBlur(60))
def feeds(s,u):
    out=[]
    for r in rows(s['clip'])[:int((s.get('at',0)+u)*FPS)+1]:
        for e in r.get('ev',[]):
            if out and out[-1][1]==e: out[-1]=(r['f'],e)
            else: out.append((r['f'],e))
    n=(s.get('at',0)+u)*FPS; return [((n-f)/FPS,e) for f,e in out]
def frame(n):
    t=n/FPS; c,s,a=timeline.at(t); u=t-a; C=timeline.CHAPTERS[c]
    if s.get('whole'):
        im=cards.draw(s['card'],u,s['dur'],W,H) if s.get('card') else picture(s,u).resize((W,H),Image.BICUBIC); 
        if s.get('card')!='end' and s.get('card')!='title': pass
        k=ease(u/.5)*ease((s['dur']-u)/.5); return im if k>=1 else Image.blend(Image.new('RGB',(W,H)),im,k)
    pic=picture(s,u); first=a; j=timeline.INDEX[id(s)]
    if u<.27 and j and not s.get('cut'):                         # a short dissolve from the shot before
        q=timeline.LIST[j-1]
        if not q[1].get('whole'): pic=Image.blend(picture(q[1],t-q[2]),pic,ease(u/.27))
    pic=headline(pic,C,t-timeline.SPANS[c][0]); im=Image.new('RGB',(W,H),(11,12,20)); d=ImageDraw.Draw(im); d.rectangle((X-3,Y-3,X+PW+2,Y+PH+2),fill=(96,80,52)); im.paste(pic,(X,Y))
    r=rows(s['clip']) if s.get('clip') else []; i=int((s.get('at',0)+u*s.get('speed',1))*FPS); row=r[min(len(r)-1,i)] if r else {}
    im.paste(panel.draw(s.get('panel',[]),row,feeds(s,u) if 'feed' in s.get('panel',[]) else ()),(CX,Y)); im.paste(bottom(c,s.get('text','')),(0,BAR)); progress(d,t); return im
if __name__=='__main__':
    out,a,b=sys.argv[1],int(sys.argv[2]),int(sys.argv[3]); os.makedirs(out,exist_ok=True)
    for n in range(a,min(b,int(timeline.END*FPS)),int(sys.argv[4]) if len(sys.argv)>4 else 1): frame(n).save('%s/%05d.jpg'%(out,n),quality=93,subsampling=0)
