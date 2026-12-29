# cards.py : pictures that are drawn, not filmed: title, list of chapters, the guard's state machine, the event channels, the numbers of
# the Profiler and the end card with the QR codes. draw(name, seconds since its start, its length, width, height) -> picture
import functools,math,os
from PIL import Image,ImageDraw,ImageFilter
import panel,qr,timeline
from panel import GOLD,PALE,DIM,RED,GREEN,CYAN,BLUE,ORANGE,font
NIGHT=(11,12,20); BACK='docs/images/courtyard.jpg'
def ease(x): x=min(1,max(0,x)); return x*x*(3-2*x)
def spaced(d,x,y,text,f,gap,fill):
    w=sum(f.getlength(c)+gap for c in text)-gap; x-=w/2
    for c in text: d.text((x,y),c,font=f,fill=fill,anchor='ls'); x+=f.getlength(c)+gap
def three(d,x,y,s,fill=GOLD):
    r=s*.42
    for a,b in ((0,-s),(-s,s*.75),(s,s*.75)): d.ellipse((x+a-r,y+b-r,x+a+r,y+b+r),fill=fill)
@functools.lru_cache(None)
def backdrop(name,w,h,dark,blur):
    im=Image.open(panel.P+name).convert('RGB'); k=max(w/im.width,h/im.height); im=im.resize((int(im.width*k)+1,int(im.height*k)+1),Image.LANCZOS); x,y=(im.width-w)//2,(im.height-h)//2
    im=im.crop((x,y,x+w,y+h)); im=im.filter(ImageFilter.GaussianBlur(blur)) if blur else im; return Image.blend(im,Image.new('RGB',(w,h),NIGHT),dark)
def title(u,l,w,h):
    im=backdrop(BACK,w,h,.6,3).copy(); q=Image.new('RGB',(w,h)); q.paste(im); d=ImageDraw.Draw(q); c=w/2
    three(d,c,250,34); spaced(d,c,520,'AXIOM',font('Cinzel-Bold',190),44,GOLD); spaced(d,c,610,'THEOREM OF REBELLION',font('Cinzel-Regular',44),15,PALE)
    d.line((c-330,670,c+330,670),fill=GOLD,width=2); spaced(d,c,745,'FEATURE SHOWCASE',font('Cinzel-Bold',52),14,GOLD)
    d.text((c,812),'Every criterion of the rubric in about half a minute',font=font('EBGaramond-Italic',38),fill=PALE,anchor='mm')
    d.text((c,960),'CSE 4213 Game Programming  ·  3D Track  ·  Unity 6.3 LTS (URP)',font=font('EBGaramond-Regular',30),fill=(190,182,164),anchor='mm')
    return Image.blend(im,q,ease((u-.2)/.9))
def agenda(u,l,w,h):
    im=backdrop(BACK,w,h,.8,9).copy(); d=ImageDraw.Draw(im); spaced(d,w/2,130,'WHAT YOU WILL SEE',font('Cinzel-Bold',50),10,GOLD)
    L=[(a,C) for a,b,C in timeline.SPANS if C['title'] and not C.get('hide')]; n=(len(L)+1)//2
    for i,(a,C) in enumerate(L):
        k=ease((u-.25-i*.09)/.4); x=150+(i//n)*850; y=215+(i%n)*(790/n); col=lambda c:tuple(int(NIGHT[j]*(1-k)+c[j]*k) for j in range(3))
        d.text((x,y),'%d:%02d'%(a//60,a%60),font=font('EBGaramond-Regular',30),fill=col((168,160,142)),anchor='lm'); d.text((x+95,y),C['title'],font=font('EBGaramond-Bold',35),fill=col(PALE),anchor='lm')
        if C.get('points'): d.text((x+770,y),C['points'].split(',')[0],font=font('Cinzel-Bold',22),fill=col(GOLD),anchor='rm')
    return im
NODE={'Patrol':(.13,.44,GREEN,'walks his round'),'Listen':(.13,.76,(230,220,130),'somebody else goes'),'Suspicious':(.36,.23,(236,206,90),'stops and turns'),'Investigate':(.36,.62,(240,190,80),'walks to the place'),
 'Chase':(.62,.23,(236,110,60),'runs, calls the others'),'Attack':(.86,.23,RED,'pistol or baton'),'Search':(.62,.62,ORANGE,'three places, 15 s'),'Commanded':(.36,.89,(200,140,236),'Mesmer Lens'),'Stunned':(.62,.89,CYAN,'Volta trap, 7 s'),'Unconscious':(.86,.72,(160,160,172),'takedown')}
EDGE=[('Patrol','Suspicious','suspicion 0.3'),('Patrol','Investigate','noise'),('Patrol','Listen','noise, not his'),('Suspicious','Chase','suspicion 1'),('Suspicious','Investigate','suspicion 0'),('Investigate','Chase','sees him'),('Investigate','Search','finds nothing'),
 ('Chase','Attack','within 8 m'),('Attack','Chase','over 12 m'),('Chase','Search','4 s unseen'),('Search','Chase','sees him'),('Search','Patrol','gives up')]
CHAIN=['Patrol','Suspicious','Chase','Attack','Chase','Search','Patrol']
def machine(u,l,w,h):
    im=Image.new('RGB',(w,h),(15,16,26)); d=ImageDraw.Draw(im); spaced(d,w/2,62,'THE GUARD: ONE CLASS PER STATE',font('Cinzel-Bold',34),5,GOLD); step=(l-1.2)/len(CHAIN); i=min(len(CHAIN)-1,max(0,int((u-.6)/step))); now=CHAIN[i]; way=(CHAIN[i-1],now) if i else None
    bw,bh=230,78; at=lambda n:(NODE[n][0]*w,NODE[n][1]*h)
    for a,b,t in EDGE:
        (x0,y0),(x1,y1)=at(a),at(b); dx,dy=x1-x0,y1-y0; q=math.hypot(dx,dy); nx,ny=-dy/q*13,dx/q*13; on=(a,b)==way; col=GOLD if on else (92,86,76)
        def cut(sx,sy): k=min((bw/2+5)/abs(dx) if dx else 9,(bh/2+5)/abs(dy) if dy else 9); return k
        k=cut(0,0); p=(x0+dx*k+nx,y0+dy*k+ny); e=(x1-dx*k+nx,y1-dy*k+ny); d.line((p,e),fill=col,width=5 if on else 2); g=math.atan2(dy,dx)
        d.polygon([e]+[(e[0]-16*math.cos(g+s),e[1]-16*math.sin(g+s)) for s in (.4,-.4)],fill=col); f=font('EBGaramond-Regular',21); mx,my=(p[0]+e[0])/2+nx*.2,(p[1]+e[1])/2+ny*.2
        if (a,b)==('Search','Patrol'): mx,my=p[0]*.30+e[0]*.70,p[1]*.30+e[1]*.70
        if (a,b)==('Investigate','Chase'): mx,my=p[0]*.55+e[0]*.45,p[1]*.55+e[1]*.45
        if (a,b)==('Chase','Search'): mx-=52
        if (a,b)==('Search','Chase'): mx+=42; my+=34
        tw=f.getlength(t)/2+5; d.rectangle((mx-tw,my-12,mx+tw,my+13),fill=(15,16,26)); d.text((mx,my),t,font=f,fill=GOLD if on else (186,178,160),anchor='mm')
    for n,(x,y,c,t) in NODE.items():
        x,y=x*w,y*h; on=n==now; d.rounded_rectangle((x-bw/2,y-bh/2,x+bw/2,y+bh/2),12,fill=c if on else (30,32,46),outline=c,width=3); ink=(14,15,24) if on else PALE
        d.text((x,y-13),n,font=font('EBGaramond-Bold',29),fill=ink,anchor='mm'); d.text((x,y+17),t,font=font('EBGaramond-Regular',21),fill=ink if on else (170,164,150),anchor='mm')
    d.text((w*.49,h*.965),'from every state:  Mesmer Lens, Volta trap, takedown',font=font('EBGaramond-Italic',22),fill=(150,144,130),anchor='mm'); return im
CHANNEL=[('NoiseChannel','a noise: place, radius, kind',['AcousticResonator','PlayerNoiseEmitter','VoltaTrap'],['HearingSensor','NoiseSoundPlayer','NoiseVfxPlayer']),('GuardAlertChannel','a radio call: place, radius',['AlertBroadcaster','SearchlightDetector'],['AlertBroadcaster of the others']),
 ('LevelChanged','calm, tense, alarm',['AlertLevelManager'],['MusicLayerController','AlertLevelView','RunStats']),('ObjectiveChanged','the next objective',['ObjectiveManager'],['ObjectiveTextView','GadgetHintView'])]
def channels(u,l,w,h):
    im=Image.new('RGB',(w,h),(15,16,26)); d=ImageDraw.Draw(im); spaced(d,w/2,62,'SYSTEMS TALK THROUGH EVENTS',font('Cinzel-Bold',34),5,GOLD)
    for x,t in ((.18,'raises it'),(.5,'event'),(.82,'listens')): d.text((w*x,112),t,font=font('EBGaramond-Italic',27),fill=(170,164,150),anchor='mm')
    for i,(n,t,a,b) in enumerate(CHANNEL):
        y=205+i*178; k=((u*.62-i*.17)%1.0); d.rounded_rectangle((w*.5-190,y-48,w*.5+190,y+48),14,fill=(44,38,30),outline=GOLD,width=3); d.text((w*.5,y-13),n,font=font('EBGaramond-Bold',29),fill=GOLD,anchor='mm'); d.text((w*.5,y+18),t,font=font('EBGaramond-Regular',22),fill=PALE,anchor='mm')
        for side,L in ((0,a),(1,b)):
            x=w*(.18 if side==0 else .82)
            for j,q in enumerate(L):
                yy=y+(j-(len(L)-1)/2)*50; d.rounded_rectangle((x-165,yy-20,x+165,yy+20),8,fill=(30,32,46),outline=(92,86,76)); d.text((x,yy),q,font=font('EBGaramond-Regular',24),fill=PALE,anchor='mm')
                p,e=((x+168,yy),(w*.5-193,y)) if side==0 else ((w*.5+193,y),(x-168,yy)); d.line((p,e),fill=(92,86,76),width=2); z=(k-side*.5)*2
                if 0<z<1: X,Y=p[0]+(e[0]-p[0])*z,p[1]+(e[1]-p[1])*z; d.ellipse((X-8,Y-8,X+8,Y+8),fill=GOLD)
    return im
def perf(u,l,w,h):
    im=Image.new('RGB',(w,h),(15,16,26)); d=ImageDraw.Draw(im); spaced(d,w/2,62,'16.7 MS ARE ALLOWED PER FRAME',font('Cinzel-Bold',34),5,GOLD); k=ease((u-.3)/1.2)
    for i,(p,a,b) in enumerate((('Courtyard',6.9,6.5),('Amphitheatre',7.4,5.8))):
        y=130+i*128; d.text((60,y+34),p,font=font('EBGaramond-Bold',34),fill=PALE,anchor='lm')
        for j,(n,v,c) in enumerate((('CPU',a,GOLD),('GPU',b,CYAN))):
            yy=y+j*48; full=w-560; d.text((300,yy+15),n,font=font('EBGaramond-Regular',26),fill=(186,178,160),anchor='lm'); d.rounded_rectangle((370,yy,370+full,yy+30),8,fill=(34,36,50)); d.rounded_rectangle((370,yy,370+max(20,int(full*v/16.7*k)),yy+30),8,fill=c); d.text((385+full,yy+15),'%.1f ms'%(v*k),font=font('EBGaramond-Bold',28),fill=PALE,anchor='lm')
    q=Image.open(panel.P+'docs/images/profiler.png').convert('RGB'); s=min((w-120)/q.width,(h-450)/q.height); q=q.resize((int(q.width*s),int(q.height*s)),Image.LANCZOS); x=(w-q.width)//2; im.paste(GOLD,(x-2,398,x+q.width+2,402+q.height)); im.paste(q,(x,400))
    d.text((w/2,h-22),'Measured in the Unity Editor at 1920 × 1080 on a GeForce GTX 1650 laptop. The Profiler picture shows one frame of Play mode.',font=font('EBGaramond-Italic',25),fill=(170,164,150),anchor='mm'); return im
def code(link,size):
    m=qr.matrix(link); s=size//(qr.N+8); q=Image.new('RGB',(s*(qr.N+8),)*2,(250,246,234)); d=ImageDraw.Draw(q)
    for r in range(qr.N):
        for c in range(qr.N):
            if m[r,c]: x,y=(c+4)*s,(r+4)*s; d.rectangle((x,y,x+s-1,y+s-1),fill=(14,15,24))
    return q
def picture(name,size):                                # a QR code given as a picture: Tools/showcase/qr_*.png
    p=os.path.join(os.path.dirname(os.path.abspath(__file__)),name)
    if not os.path.exists(p): return None
    q=Image.open(p).convert('RGBA'); b=Image.new('RGBA',q.size,(255,255,255,255)); b.alpha_composite(q); b=b.convert('RGB'); b.thumbnail((size,size),Image.LANCZOS) if max(b.size)>size else None
    return b if max(b.size)>=size else b.resize((size*b.width//max(b.size),size*b.height//max(b.size)),Image.LANCZOS)
def end(u,l,w,h):
    im=Image.new('RGB',(w,h),NIGHT); d=ImageDraw.Draw(im); c=w/2; three(d,c,120,24); spaced(d,c,300,'AXIOM',font('Cinzel-Bold',120),30,GOLD); spaced(d,c,362,'THEOREM OF REBELLION',font('Cinzel-Regular',32),11,PALE); spaced(d,c,480,'A STUDENT GAME MADE WITH UNITY',font('Cinzel-Bold',40),9,GOLD); d.text((c,540),timeline.AUTHOR,font=font('Cinzel-Regular',34),fill=PALE,anchor='mm')
    f=font('EBGaramond-Regular',26); Q=300
    for i,t in enumerate(timeline.CREDITS): d.text((1128,742+i*39),t,font=f,fill=(205,196,180),anchor='mm')
    for x,t,link,given in ((60,'WATCH THE TRAILER',timeline.TRAILER,'qr_trailer.png'),(396,'TRAILER AUF DEUTSCH',timeline.TRAILER_DE,'qr_trailer_de.png'),(w-60-Q,'WATCH THE FULL GAMEPLAY',timeline.GAMEPLAY,'qr_gameplay.png')):
        d.text((x+Q/2,640),t,font=font('Cinzel-Bold',22),fill=GOLD,anchor='mm')
        q=picture(given,Q) or (code(link,Q) if link else None)
        if q: im.paste(q,(x+(Q-q.width)//2,668+(Q-q.height)//2))
        else: d.rectangle((x,668,x+Q,668+Q),outline=DIM,width=2); d.text((x+Q/2,668+Q/2),'link follows',font=f,fill=DIM,anchor='mm')
        if link: d.text((x+Q/2,1000),link.replace('https://',''),font=f,fill=PALE,anchor='mm')
    return im
def draw(name,u,l,w,h): return globals()[name](u,l,w,h)
