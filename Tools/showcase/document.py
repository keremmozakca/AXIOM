# document.py : writes docs/SHOWCASE.md (the timeline, shot by shot) and youtube.txt (title, text, chapters) from timeline.py
import os,sys; sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
import timeline as T,panel
clock=lambda t:'%d:%02d'%(int(t)//60,int(t)%60)
VIEW=lambda s:'whole screen' if s.get('whole') else 'drawing' if s.get('card') else 'English and German, wipe' if s.get('wipe') else 'outside view, player view in the corner' if s.get('view')=='outside' else 'player view, outside view in the corner' if s.get('second') else 'game'
o=['# Feature showcase: timeline','','The video goes through the rubric, about 30 seconds for each criterion. Length: **%s**. Everything in it is the real game, filmed in Play mode by `AXIOM > Art > Record Showcase Scenes`;'%clock(T.END),
 'a virtual Xbox controller plays, and the guards decide for themselves. How it is made: [Tools/showcase/README.md](../Tools/showcase/README.md).','',
 '**The picture:** the game stands at the left. At the right: the controller with what is pressed in this moment, the state machine and the sight formula of the guard, events in the code. Below: the chapter, its points, one short sentence and the progress of the video.','',
 '**The senses:** white to red cone = sight and suspicion, blue = side vision, orange = close range, green ray = the guard can see this part of the body, red ray = a wall blocks it, light blue rings = noise, pink rings = radio call, dashed line = way on the NavMesh.','','| Time | Chapter | Points |','| --- | --- | --- |']
N=[(a,b,C) for a,b,C in T.SPANS]
for a,b,C in N: o.append('| %s | %s | %s |'%(clock(a),(C['n']+'. ' if C['n'] else '')+(C['title'] or ('Title and contents' if a==0 else 'End card: both trailers and the full gameplay as QR codes')),C.get('points','')))
for a,b,C in N:
    if not C['title']: continue
    o+=['','## %s. %s (%s to %s)%s'%(C['n'],C['title'],clock(a),clock(b),' · '+C['points'] if C.get('points') else ''),'','| Time | Seconds | What is seen | Text below |','| --- | --- | --- | --- |']
    for c,s,t in T.LIST:
        if T.CHAPTERS[c] is C: o.append('| %s | %.1f | `%s` (%s) | %s |'%(clock(t),s['dur'],s.get('clip') or s.get('card') or 'lang.'+s['wipe'],VIEW(s),s['text']))
open(panel.P+'docs/SHOWCASE.md','w',encoding='utf-8',newline='\n').write('\n'.join(o)+'\n')
y=['AXIOM: Theorem of Rebellion | Feature Showcase','','Every feature of AXIOM, a third-person stealth game made with Unity 6.3 LTS (URP) for CSE 4213 Game Programming (3D track).','The guards’ senses are drawn into the picture: sight cones, rays, noise rings, radio calls and NavMesh paths. A virtual Xbox controller plays the real game.','']
y+=['Trailer: '+T.TRAILER,'Trailer auf Deutsch: '+T.TRAILER_DE]+(['Full gameplay: '+T.GAMEPLAY] if T.GAMEPLAY else [])+['']+['%s %s'%(clock(a),C['title'] or ('Title' if a==0 else 'Links')) for a,b,C in N]
y+=['']+T.CREDITS+['Licences: https://creativecommons.org/licenses/by/4.0/ and https://creativecommons.org/licenses/by/3.0/']
open(panel.P+'Tools/showcase/youtube.txt','w',encoding='utf-8',newline='\n').write('\n'.join(y)+'\n'); print('written',clock(T.END))
