# panel.py : the column at the right of the picture. It draws what ShowcaseLog.cs wrote for this very picture: the Xbox gamepad that
# plays, the state machine and the sight formula of the watched guard, the civilian, the music layers, the events, the sense colours.
import glob,os,functools,math
from PIL import Image,ImageDraw,ImageFont
P=os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))).replace('\\','/')+'/'; F=P+'Assets/_Project/Art/UI/Fonts/'
W,H=280,882; GOLD=(226,186,112); PALE=(236,226,204); DIM=(128,120,108); LINE=(74,64,48); CARD=(20,22,33); RED=(222,72,52); GREEN=(140,214,140); CYAN=(130,214,226); BLUE=(96,140,226); ORANGE=(240,160,70)
@functools.lru_cache(None)
def font(n,s): return ImageFont.truetype(F+n+'.ttf',s)
HEAD=font('Cinzel-Bold',15); TXT=font('EBGaramond-Regular',19); BOLD=font('EBGaramond-Bold',19); SMALL=font('EBGaramond-Regular',16); TYPE=font('SpecialElite-Regular',14)
PLAY={'A':'Jump','B':'Crouch','X':'','Y':'Interact (hold)','LB':'','RB':'Mesmer Lens','L3':'Run','R3':'','MENU':'Pause','VIEW':'','UP':'Choose gadget','DOWN':'Choose gadget','LEFT':'Choose gadget','RIGHT':'Choose gadget'}
MENU={'A':'Select','B':'Back','UP':'Move up','DOWN':'Move down','LEFT':'Less','RIGHT':'More','MENU':'Pause'}
GUARD=[('Patrol',GREEN),('Post',GREEN),('Listen',(230,220,130)),('Suspicious',(236,206,90)),('Investigate',(240,190,80)),('Search',ORANGE),('Chase',(236,110,60)),('Attack',RED),('Stunned',CYAN),('Commanded',(200,140,236)),('Unconscious',(150,150,160))]
CIVIL=[('Routine',GREEN),('Notice',(236,206,90)),('Flee',ORANGE),('Cower',RED),('Retreat',(240,190,80)),('Report',(236,110,60)),('Shelter',BLUE),('Calm',(180,200,210))]
class Panel:
    def __init__(s): s.im=Image.new('RGB',(W,H),(11,12,20)); s.d=ImageDraw.Draw(s.im); s.y=0
    def card(s,title,h):
        s.d.rounded_rectangle((0,s.y,W-1,s.y+h),9,fill=CARD,outline=LINE); s.d.text((14,s.y+9),title.upper(),font=HEAD,fill=GOLD); y=s.y+35; s.y+=h+12; return y
def meter(d,x,y,w,v,colour,h=9):
    d.rounded_rectangle((x,y,x+w,y+h),h//2,fill=(44,45,58)); v=min(1,max(0,v))
    if v>.02: d.rounded_rectangle((x,y,x+max(h,int(w*v)),y+h),h//2,fill=colour)
@functools.lru_cache(None)
def body(on):
    """the gamepad without what is pressed, four times too large for smooth edges"""
    k=3; im=Image.new('RGB',(W*k,168*k),CARD); d=ImageDraw.Draw(im); E=lambda x,y,r,c:d.ellipse(((x-r)*k,(y-r)*k,(x+r)*k,(y+r)*k),fill=c)
    shell=(50,54,70) if on else (32,34,46)
    d.polygon([(a*k,b*k) for a,b in ((66,30),(214,30),(244,70),(262,140),(240,160),(214,146),(188,118),(92,118),(66,146),(40,160),(18,140),(36,70))],fill=shell)
    for x,y,r in ((66,56,27),(214,56,27),(40,140,21),(240,140,21)): E(x,y,r,shell)
    return im.resize((W,168),Image.LANCZOS)
def pad(p,row,names):
    y0=p.card('Xbox controller',246); d=p.d; live='pad' in row; p.im.paste(body(live),(1,y0-8)) ; d.rounded_rectangle((0,y0-35,W-1,y0+211),9,outline=LINE)
    a=row.get('pad') or [0]*6; b=set(row.get('btn') or []); o=y0-6
    def key(x,y,r,t,on,c=PALE):
        d.ellipse((x-r,y-r,x+r,y+r),fill=c if on else (28,30,42),outline=c if live else DIM,width=2); f=font('Cinzel-Bold',12); d.text((x,y),t,font=f,fill=(16,17,26) if on else (c if live else DIM),anchor='mm')
    def bar(x,y,w,t,v):
        d.rounded_rectangle((x,y,x+w,y+15),6,fill=(28,30,42),outline=PALE if live else DIM)
        if v>.05: d.rounded_rectangle((x,y,x+max(12,int(w*v)),y+15),6,fill=GOLD)
        d.text((x+w/2,y+8),t,font=font('Cinzel-Bold',10),fill=(16,17,26) if v>.6 else (PALE if live else DIM),anchor='mm')
    bar(46,o+0,46,'LT',a[4]); bar(188,o+0,46,'RT',a[5]); bar(46,o+19,46,'LB','LB' in b); bar(188,o+19,46,'RB','RB' in b)
    for x,y,sx,sy,t in ((74,o+64,a[0],a[1],'L3'),(172,o+98,a[2],a[3],'R3')):
        d.ellipse((x-19,y-19,x+19,y+19),fill=(24,26,37),outline=GOLD if abs(sx)+abs(sy)>.08 else (PALE if live else DIM),width=2)
        x+=sx*9; y-=sy*9; d.ellipse((x-11,y-11,x+11,y+11),fill=GOLD if t in b else (120,122,138) if abs(sx)+abs(sy)>.08 else (72,75,92))
    x,y=110,o+98
    for t,dx,dy in (('UP',0,-1),('DOWN',0,1),('LEFT',-1,0),('RIGHT',1,0)):
        cx,cy=x+dx*11,y+dy*11; d.rectangle((cx-6,cy-6,cx+6,cy+6),fill=GOLD if t in b else (78,81,98))
    key(206,o+82,10,'A','A' in b,(124,206,110)); key(224,o+64,10,'B','B' in b,(226,92,80)); key(188,o+64,10,'X','X' in b,(96,152,232)); key(206,o+46,10,'Y','Y' in b,(238,200,80))
    key(140,o+52,8,'','MENU' in b)
    say=[]
    if names is PLAY:
        s=math.hypot(a[0],a[1])
        if s>.1: say.append('Left stick: run' if 'L3' in b else 'Left stick: walk')
        if math.hypot(a[2],a[3])>.1: say.append('Right stick: look')
        if a[4]>.3: say.append('LT: aim')
        if a[5]>.3: say.append('RT: throw or place')
    for t in ('A','B','Y','RB','MENU','UP','DOWN','LEFT','RIGHT'):
        if t in b and names.get(t): say.append(('D-pad' if t in('UP','DOWN','LEFT','RIGHT') else 'Menu' if t=='MENU' else t)+': '+names[t].lower())
    k=row.get('key')
    if k: say=['Keyboard: '+k+' (crouch)']
    d.text((W/2,o+184),' + '.join(say[:2]) if len(say)>1 and len(' + '.join(say[:2]))<34 else (say or ['' if live else 'The game plays a film'])[0],font=TXT,fill=PALE if say else DIM,anchor='mm')
def states(p,title,all_,now,shown):
    y=p.card(title,37+27*((len(shown)+1)//2)); d=p.d; c=dict(all_)
    for i,n in enumerate(shown):
        x0=12+i%2*130; y0=y+i//2*27; on=n==now; d.rounded_rectangle((x0,y0,x0+124,y0+22),6,fill=c[n] if on else (30,32,44)); d.text((x0+62,y0+10),n,font=BOLD if on else SMALL,fill=(16,17,26) if on else (150,146,138),anchor='mm')
def guard(p,row,formula):
    g=row.get('g')
    if not g: return
    states(p,'Guard: '+g['n'],GUARD,g['s'],[n for n,_ in GUARD if n not in ('Post','Listen')]+([g['s']] if g['s'] in('Post','Listen') else []))
    y=p.card('Suspicion',70); u=g['u']; meter(p.d,14,y+4,196,u,RED if u>=1 else ORANGE if u>.5 else (236,206,90),14); p.d.text((W-14,y+10),'%d%%'%round(u*100),font=BOLD,fill=PALE,anchor='rm')
    if formula:
        y=p.card('S = G × A × I × H × D',178)
        for k,n in (('G','Body parts seen'),('A','Angle'),('I','Light'),('H','Motion'),('D','Distance')):
            p.d.text((14,y+9),k,font=BOLD,fill=GOLD,anchor='lm'); p.d.text((34,y+9),n,font=SMALL,fill=PALE,anchor='lm'); meter(p.d,142,y+5,90,g[k],CYAN); p.d.text((W-10,y+9),('%.2f'%g[k]).lstrip('0') if g[k]<1 else '1',font=SMALL,fill=PALE,anchor='rm'); y+=27
def person(p,row):
    c=row.get('c')
    if c: states(p,'Civilian: '+c['n'],CIVIL,c['s'],[n for n,_ in CIVIL])
LEGEND={'cone':((222,216,200),'Sight cone: 110°, 16 m'),'side':(BLUE,'Side vision, less sharp'),'near':(ORANGE,'Close: seen from any side'),'ray':(GREEN,'Ray reaches him: visible'),'wall':(RED,'Ray blocked by a wall'),
 'noise':(CYAN,'Noise radius'),'radio':((214,110,200),'Radio call to others'),'path':((236,206,90),'NavMesh path'),'dark':(BLUE,'Light box: dark'),'lit':((240,206,120),'Light box: lit'),'mesh':((96,170,220),'NavMesh: walkable floor'),'eye':(CYAN,'The game camera')}
def legend(p,keys):
    y=p.card('What the colours show',40+24*len(keys))
    for k in keys: c,t=LEGEND[k]; p.d.rounded_rectangle((14,y+3,32,y+16),4,fill=c); p.d.text((42,y+9),t,font=SMALL,fill=PALE,anchor='lm'); y+=24
def music(p,row):
    y=p.card('Music layers',128); v=row.get('music') or [0,0,0]
    for n,x,c in zip(('Calm','Search','Alarm'),v+[0,0],(GREEN,(236,206,90),RED)): p.d.text((14,y+10),n,font=TXT,fill=PALE,anchor='lm'); meter(p.d,86,y+4,176,x,c,13); y+=29
def hero(p,row):
    y=p.card('AXIOM',128); v=row.get('speed',0)
    for n,x,t,c in (('Speed',v/6,'%.1f m/s'%v,GOLD),('Light',row.get('light',0),'%d%%'%round(row.get('light',0)*100),(240,206,120)),('Health',row.get('hp',1),'%d%%'%round(row.get('hp',1)*100),RED)):
        p.d.text((14,y+10),n,font=TXT,fill=PALE,anchor='lm'); meter(p.d,74,y+5,118,x,c,11); p.d.text((W-12,y+10),t,font=SMALL,fill=PALE,anchor='rm'); y+=29
def feed(p,items,rows=6):
    y=p.card('Events in the code',40+42*rows)
    for age,t in items[-rows:]:
        a,_,b=t.partition(': '); k=1 if age<.7 else .62; c=lambda q:tuple(int(v*k) for v in q)
        p.d.text((14,y),a[:32],font=TYPE,fill=c(GOLD)); p.d.text((14,y+13),b[:36],font=SMALL,fill=c(PALE)); y+=42
def facts(p,title,lines):
    rows=[]
    for t in lines:
        w=''
        for q in t.split():
            if TXT.getlength(w+' '+q)>W-46: rows.append((w,rows and 0)); w=q
            else: w=(w+' '+q).strip()
        rows.append((w,0)); rows.append(None)
    y=p.card(title,38+sum(22 if r else 7 for r in rows)); new=True
    for r in rows:
        if r is None: y+=7; new=True; continue
        if new: [p.d.ellipse((20+a-2,y+11+b-2,20+a+2,y+11+b+2),fill=GOLD) for a,b in ((0,-5),(-5,3),(5,3))]
        p.d.text((32,y+10),r[0],font=TXT,fill=PALE,anchor='lm'); y+=22; new=False
def tweak(p,row):
    y=p.card('GuardProfile (Inspector)',96)
    for n,v,top,u in (('Vision Angle',row.get('angle',110),110,'°'),('Vision Range',row.get('range',16),16,' m')): p.d.text((14,y+10),n,font=TXT,fill=PALE,anchor='lm'); meter(p.d,118,y+5,96,v/top,GOLD,11); p.d.text((W-12,y+10),'%d%s'%(v,u),font=BOLD,fill=PALE,anchor='rm'); y+=30
def draw(kinds,row,feeds=()):
    """kinds: a list of 'pad','menu','guard','formula','civil','music','hero','feed' or ('legend',keys) or ('facts',title,lines)"""
    p=Panel()
    for k in kinds:
        n=k if isinstance(k,str) else k[0]
        if n=='pad': pad(p,row,PLAY)
        elif n=='menu': pad(p,row,MENU)
        elif n=='guard': guard(p,row,False)
        elif n=='formula': guard(p,row,True)
        elif n=='civil': person(p,row)
        elif n=='music': music(p,row)
        elif n=='hero': hero(p,row)
        elif n=='tweak': tweak(p,row)
        elif n=='feed': feed(p,feeds)
        elif n=='legend': legend(p,k[1])
        elif n=='facts': facts(p,k[1],k[2])
    return p.im
if __name__=='__main__':
    import json,sys
    r=[json.loads(l) for l in open(P+'Screenshots/Showcase/'+sys.argv[1]+'/log.jsonl',encoding='utf-8')]; q=[r[int(i)] for i in sys.argv[3:]]; o=Image.new('RGB',(W*4+60,H),(0,0,0))
    ev=[(1,e) for x in r for e in x.get('ev',[])]
    for i,k in enumerate((['pad','formula'],['pad','guard',('legend',['cone','side','near','ray','wall'])],['pad','hero','feed'],['menu','music',('facts','Good to know',['Eleven states, one class each.','Values live in GuardProfile and change in the Inspector.'])])): o.paste(draw(k,q[i%len(q)],ev),(i*(W+20),0))
    o.save(sys.argv[2])
