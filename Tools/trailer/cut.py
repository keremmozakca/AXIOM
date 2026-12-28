# The cut of the trailer: which shot, title, line and sound comes when (seconds). Used by render.py and mix.py.
import os
EVERY=int(os.environ.get('EVERY','1'))   # 8 while the pictures are only the quick test recording
DE=os.environ.get('TRAILER_LANG','EN')=='DE'   # the German film: longer sentences, so the part before the march is 4.7 s longer
D=41.6 if DE else 36.9                    # the music starts to march
m=lambda x: D-26.43+x                    # time of the march (Evil March) -> time of the trailer
HIT=m(64.06); END=HIT+13.6
def s(t,clip,at=0,**k): return dict(t=t,clip=clip,at=at,**k)
INTRO=[s(0,None),
 s(1.4,'opening.city',.05,fin=1.0), s(4.7,'opening.banner',0,dy=-40), s(8.0,'opening.kessler',.4,dy=-20),
 s(14.0,'lecture.lenz',.8,dy=30), s(15.7,'lecture.kessler',.5,dy=70), s(18.7,'lecture.lenz',8.4,dy=30),
 s(21.5,'closing.soldiers',2.6,gamma=.76,dy=110,zoom=1.3,cx=.62,cy=.72), s(23.1,'lecture.lenz',19.3,dy=20), s(28.1,'opening.lucian',2.0), s(31.2,'opening.mask',.4,to=34.6,fout=.35),
 s(34.6,None)]
if DE: INTRO=[s(0,None),
 s(2.0,'opening.city',.05,fin=1.0), s(5.4,'opening.banner',0,dy=-40), s(8.75,'closing.soldiers',.3,gamma=.76,dy=110,zoom=1.3,cx=.62,cy=.72), s(10.5,'opening.kessler',.05,dy=-20),
 s(17.3,'lecture.lenz',.8,dy=30), s(18.9,'lecture.kessler',.5,dy=70), s(22.5,'lecture.lenz',8.4,dy=30),
 s(25.9,'closing.soldiers',2.6,gamma=.76,dy=110,zoom=1.3,cx=.62,cy=.72), s(27.3,'lecture.lenz',19.3,dy=20), s(32.0,'opening.lucian',2.0), s(35.6,'opening.mask',.35,to=39.3,fout=.35),
 s(39.3,None)]
SHOTS=INTRO+[
 s(m(26.43),'mask.front',.1,hit=1,dy=130,zoom=1.45,cx=.48,cy=.74), s(m(27.63),'hero.low',.3,dy=-60),
 s(m(28.83),'yard.wide',1.0,hit=1,push=.05,cx=.42,cy=.52),
 s(m(31.1),'sneak.side',.65,hit=1,gamma=.72,dy=40), s(m(32.35),'hero.face',.95,dy=130),
 s(m(33.6),'mesmer.eye',.25,hit=1,dy=138), s(m(34.8),'mesmer.shoulder',.35),
 s(m(36.0),'resonator.back',.35,hit=1), s(m(37.2),'resonator.guard',.5),
 s(m(38.4),'volta.side',.2,hit=1), s(m(39.6),'volta.low',1.1,zoom=1.25,cx=.5,cy=.6),
 s(m(40.8),'takedown.front',.5,hit=1,gamma=.66,dy=-60), s(m(41.9),'takedown.side',1.35,gamma=.68),
 s(m(43.2),'drag.side',.2,hit=1,gamma=.76), s(m(44.4),'drag.front',2.5,gamma=.74),
 s(m(45.57),'blackout.hand',.9,hit=1), s(m(46.25),'blackout.wide',.66,gamma=.62,push=.03),
 s(m(47.9),'overload.back',1.75,hit=1,dy=-40), s(m(49.1),'overload.front',1.75,gamma=.7,dy=-40),
 s(m(50.2),'chase.guards',.15,hit=1,gamma=.72), s(m(51.35),'chase.front',.9,gamma=.66),
 s(m(52.5),'chase.side',.3,hit=1,gamma=.7), s(m(53.1),'chase.guards',1.5,gamma=.68), s(m(53.7),'hero.face',.3,dy=130), s(m(54.25),'chase.side',2.4,gamma=.7),
 s(m(54.8),'closing.roof',.8,fin=.5,dy=95), s(m(59.1),'closing.flag',.3),
 s(m(62.2),'opening.silhouette',.6,hit=1), s(m(63.1),'opening.reveal',1.6,hit=1,zoom=1.6,cx=.24,cy=.50), s(m(63.7),'opening.mask',3.3,hit=1),
 s(HIT,None)]
L=lambda en,de: de if DE else en
def T(t,to,text,size=92,**k): return dict(t=t,to=to,text=text,size=size,**k)
LOW=dict(y=790,gap=14,band=1)
TITLES=[T(round(D-1.95,2),D-.1,'',120,font='tri',fin=.15,fout=.1,glow=.8,y=540),
 T(m(28.95),m(31.05),L('LIGHT REVEALS.','LICHT VERRÄT.'),80,**LOW), T(m(33.75),m(35.95),L('A LENS PERSUADES.','EINE LINSE ÜBERZEUGT.'),80,**LOW),
 T(m(36.15),m(38.35),L('SOUND DECEIVES.','SCHALL TÄUSCHT.'),80,**LOW), T(m(38.55),m(40.75),L('CURRENT STRIKES.','STROM SCHLÄGT ZU.'),80,**LOW),
 T(m(45.7),m(47.85),L('DARKNESS FORGIVES.','DUNKELHEIT VERZEIHT.'),80,**LOW),
 T(HIT,HIT+7.2,'',64,font='tri',fin=.05,fout=.8,glow=.8,y=300,grow=.06),
 T(HIT,HIT+7.2,'AXIOM',230,gap=54,y=510,fin=.05,fout=.8,glow=.5,grow=.06),
 T(HIT+1.2,HIT+7.2,L('THEOREM OF REBELLION','THEOREM DER REBELLION'),50,gap=17,y=690,fin=.9,fout=.8,grow=.03),
 T(HIT+7.8,END-.4,L('A STUDENT GAME MADE WITH UNITY','EIN STUDENTENPROJEKT, ENTWICKELT MIT UNITY'),40,gap=9,y=430,fin=.6,fout=.8,grow=0),
 T(HIT+8.1,END-.4,L('Music: “Evil March” and “Long Note One” by Kevin MacLeod (incompetech.com), CC BY 4.0','Musik: „Evil March“ und „Long Note One“ von Kevin MacLeod (incompetech.com), CC BY 4.0'),27,font='EBGaramond-Regular',gap=1,y=560,fin=.6,fout=.8,grow=0,glow=.1,rgb=(205,196,180)),
 T(HIT+8.1,END-.4,L('“Lament” by peastman (opengameart.org), CC BY 3.0   ·   All voices are synthetic   ·   Captured from the real game','„Lament“ von peastman (opengameart.org), CC BY 3.0   ·   Alle Stimmen sind synthetisch   ·   Aufgenommen im echten Spiel'),27,font='EBGaramond-Regular',gap=1,y=606,fin=.6,fout=.8,grow=0,glow=.1,rgb=(205,196,180))]
FLASH=[(m(26.43),.9),(m(50.2)+.44,.25),(m(62.2),.6),(m(63.1),.6),(m(63.7),.6)]
VOICE=[(.7,'VO_opening.city',.8),(4.9,'VO_opening.flag',.8),(8.4,'VO_opening.helios',.85),(15.8,'VO_prologue.over',.85),(18.8,'VO_prologue.no_crime',.85),
 (23.2,'VO_prologue.page',.9),(31.5,'VO_opening.mask',.9),(35.0,'VO_opening.therefore',1.0),
 (m(46.5),'VO_announce.sabotage',1.55),(m(55.0),'VO_closing.books',1.2),(m(59.7),'VO_closing.chained',1.3)]
if DE: VOICE=[(t,'DE/'+n,g) for t,n,g in [(.5,'VO_opening.city',.8),(5.75,'VO_opening.flag',.8),(10.65,'VO_opening.helios',.85),(18.8,'VO_prologue.over',.85),(22.6,'VO_prologue.no_crime',.85),
 (27.4,'VO_prologue.page',.9),(34.6,'VO_opening.mask',.9),(39.7,'VO_opening.therefore',1.0),
 (m(46.2),'VO_announce.sabotage',1.55),(m(54.7),'VO_closing.books',1.2),(m(60.0),'VO_closing.chained',1.3)]]
# file, starts, from, length, gain, fade in, fade out
MUSIC=[('KevinMacLeod_LongNoteOne',0,4,D-.9,.45,2.5,1.6),('peastman_Lament',L(21,25.2),0,L(13.6,14.1),.42,2.0,1.2),('KevinMacLeod_EvilMarch',D,26.43,43,1.75,.005,3.0),
 ('KevinMacLeod_LongNoteOne',HIT+1,44,12.6,.45,2.5,2.0),('peastman_Lament',HIT+2.2,13.6,11.4,.55,1.5,2.5)]
NOISE=[(0,'AMB_City',.30,dict(dur=9,fi=1,fo=2)),(0,'AMB_ClockTick',.5,dict(dur=8,fi=.2,fo=2)),(8,'AMB_TeslaHum',.42,dict(dur=6.4,fi=.6,fo=.5)),
 (4.7,'boom',.5),(8.0,'boom',.5),(14.0,'boom',.6),(14.05,'impactMetal_heavy_001',.7),(14.1,'creak3',.5),
 (22.0,'footstep_concrete_001',.35),(22.45,'footstep_concrete_003',.35),(22.9,'footstep_concrete_002',.3),
 (28.1,'AMB_Wind',.35,dict(dur=6.6,fi=1,fo=.5)),(28.6,'creak1',.35),(31.2,'riser',.5,dict(len=3.4)),(35.0,'boom',.7)]
if DE: NOISE=[(0,'AMB_City',.30,dict(dur=11,fi=1,fo=2)),(0,'AMB_ClockTick',.5,dict(dur=9.5,fi=.2,fo=2)),(10.5,'AMB_TeslaHum',.42,dict(dur=7.2,fi=.6,fo=.5)),
 (5.4,'boom',.5),(10.5,'boom',.5),(17.3,'boom',.6),(17.35,'impactMetal_heavy_001',.7),(17.4,'creak3',.5),
 (9.0,'footstep_concrete_001',.3),(9.45,'footstep_concrete_003',.3),(9.9,'footstep_concrete_002',.3),(26.1,'footstep_concrete_001',.35),(26.55,'footstep_concrete_003',.35),(27.0,'footstep_concrete_002',.3),
 (32.0,'AMB_Wind',.35,dict(dur=7.3,fi=1,fo=.5)),(32.5,'creak1',.35),(35.6,'riser',.5,dict(len=3.7)),(39.7,'boom',.7)]
SOUND=NOISE+[
 (D,'boom',1.1),(m(33.6)+.72,'impactBell_heavy_001',.4),(m(37.2)+.33,'impactBell_heavy_000',.8),
 (m(38.4)+.35,'AMB_TeslaHum',1.0,dict(dur=1.4,fo=.5,rate=2.2)),(m(38.4)+.35,'impactGlass_medium_000',.6),(m(41.9)+.55,'impactPunch_heavy_000',1.0),(m(41.9)+.95,'impactSoft_heavy_001',.8),
 (m(43.2),'body_drag_000',.6),(m(43.9),'body_drag_001',.6),(m(44.6),'body_drag_002',.6),(m(45.57)+.7,'metalLatch',.9),(m(45.57)+.72,'boom',.8),
 (m(47.9),'AMB_TeslaHum',.9,dict(dur=2.3,fo=.3,rate=1.4)),(m(50.2)+.43,'pistol_shot_000',.8),(m(50.2)+.9,'pistol_shot_001',.7),(m(51.35)+.7,'pistol_shot_002',.55),(m(53.1)+.2,'pistol_shot_000',.7),
 (m(54.8),'AMB_Wind',.5,dict(dur=8,fi=.8,fo=1)),(m(62.2),'boom',.7),(m(63.1),'boom',.7),(m(63.7),'boom',.8),(HIT,'boom',1.3),(HIT,'impactBell_heavy_002',.6)]
