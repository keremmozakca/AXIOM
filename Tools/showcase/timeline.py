# timeline.py : what the showcase shows, when, and the sentence below it. render.py draws it, mix.py takes the sound from the same list.
# A chapter: n (number), title, points, shots. A shot: clip (folder in Screenshots/Showcase), at (from this second), dur (seconds), text,
# panel (see panel.py), and if wanted: second=True (a second camera in the corner), view='outside' (that camera large), zoom/cx/cy/push,
# speed, tag, card (drawn by cards.py), wipe (one picture in two languages), whole=True (fills the screen), cut=True (no dissolve), gain (sound).
AUTHOR='Kerem Özakça - 220315059'
TRAILER='https://youtu.be/fFDNIXe8-wo'
TRAILER_DE='https://youtu.be/-V2z8fB-CTk'; GAMEPLAY='https://youtu.be/vHSblBXqQmY'      # the link of the full gameplay video: put it here, then draw the last seconds again (see README.md)
CREDITS=['Music: “Long Note One”, “Gloom Horizon” and “Evil March”','by Kevin MacLeod (incompetech.com), CC BY 4.0','“Lament” by peastman (opengameart.org), CC BY 3.0','All voices are synthetic','Captured from the real game, in Play mode']
def S(clip=None,at=0,dur=3,text=None,panel=None,**k): return dict(clip=clip,at=at,dur=dur,text=text,panel=panel,**k)
SEE=('legend',['cone','side','near','ray','wall']); HEAR=('legend',['noise','radio','path','cone'])
def F(title,*lines): return ('facts',title,list(lines))
CHAPTERS=[
 dict(n='',title='',shots=[S(card='title',dur=6,whole=True),S(card='agenda',dur=7,whole=True)]),
 dict(n='1',title='Opening film',shots=[
  S('film.opening',0.6,7.7,'An occupied city. The film is played by the game itself: its own models, lights and voices.',[F('Opening film','Made with Timeline and Cinemachine.','64 seconds, played at a new game.','Nothing is pre-rendered.','Spoken, with subtitles, in English and German.','Enter or A skips it.')]),
  S('film.opening',13.0,6.5,'Colonel Kessler and HELIOS, the weapon that burns a city with sunlight.'),
  S('film.opening',45.8,13.4,'Lucian tells it like a proof: first the facts, then the conclusion.')]),
 dict(n='2',title='The last lecture',shots=[
  S('film.lecture',4.8,16.2,'Professor Lenz teaches optics and resonance. The class listens.',[F('Lecture dialogue','The player sits in the hall as Lucian.','Every line is spoken and has a subtitle.','What Lenz explains here are the gadgets of the game.')]),
  S('film.lecture',44.6,13.4,'Colonel Kessler breaks into the lesson and takes Lenz away.'),S('film.lecture',60.9,4.9,'In secret, Lenz leaves a lens and a note in Lucian’s book.')]),
 dict(n='3',title='Player and camera',points='15 points',shots=[
  S('move.corridor',2.1,7.8,'Walk, run, jump and crouch with a CharacterController. The left stick sets the speed; crouching makes him slower, darker and quieter.',['pad','hero',F('Input System','One asset for keyboard, mouse and gamepad.','Speeds live in PlayerMovementSettings.')]),
  S('move.stairs',1.8,4.9,'Stairs and slopes up to 45 degrees: he neither slides nor sticks.'),
  S('move.camera',0,7.4,'Back to the wall: the Cinemachine camera comes closer instead of going through the stone.',['pad','hero',('legend',['eye'])],second=True)]),
 dict(n='4',title='NPC and enemy AI: sight',points='25 points, part 1 of 3',shots=[
  S(card='machine',dur=8.5,text='A guard is a state machine with one class per state. What he sees and hears moves him from one state to the next.',panel=[F('Two kinds of NPC','15 guards with 11 states.','15 civilians with 8 states: students, professors, a janitor.','All of them walk on the NavMesh.'),F('In the code','GuardBrain holds the machine.','Every state has Enter, Tick and Exit.','Values live in GuardProfile.')]),
  S('ai.sight',0,9.0,'Three rays look for head, chest and feet. Angle, light, movement and distance decide how fast the suspicion grows.',['pad','formula',SEE],second=True,view='outside',pip='left'),
  S('ai.sight',9.0,4.3,'Behind the corner the wall stops the rays. The guard walks to the place where he saw him last.',second=True,view='outside',pip='left'),
  S('ai.dark',1.6,5.4,'Darkness helps: 52 light boxes tell the guards how bright a place is. Crouched in the dark he is not seen a few metres away.',['pad','formula',('legend',['dark','lit','ray','wall'])]),
  S('ai.lit',0,4.6,'The same guard, the same hall, in the light of the desk lamp: the suspicion rises at once.')]),
 dict(n='5',title='NPC and enemy AI: teamwork',points='25 points, part 2 of 3',shots=[
  S('ai.hearing',1.2,11.6,'Hearing: a noise travels along the NavMesh, not through walls. The guards inside the ring walk over and look.',['pad','guard',HEAR],second=True,view='outside'),
  S('ai.chase',0,7.8,'He is seen: the guard calls the others by radio, runs, shoots, and strikes with the baton when he is close.',['pad','guard','feed'],second=True,view='outside'),
  S('ai.search',0.5,8.0,'Out of sight: they share out the area, and each one searches other places near the last position.',['guard',('legend',['cone','side','path'])],speed=1.7),
  S('ai.body',1.0,5.4,'A guard finds a knocked-out colleague and raises the alarm. So bodies are better hidden.',['guard','feed'])]),
 dict(n='6',title='Civilians and the Mesmer Lens',points='25 points, part 3 of 3',shots=[
  S('civ.student',1.8,7.2,'A student sees the mask: he freezes, runs and hides.',['pad','civil',HEAR]),
  S('civ.janitor',0,6.2,'The janitor runs to the nearest guard and tells him where AXIOM was.',['civil','guard']),
  S('civ.professors',0,6.0,'The professors take cover behind the table while the officer draws his pistol.',['pad','civil','guard']),
  S('mes.sleep',0,4.4,'The Mesmer Lens needs eye contact and gives one order, once per person. Forget and sleep.',['pad','guard',F('Mesmer Lens','15 m, line of sight, not yet in alarm.','Three uses: a risk, because he must see you first.')]),
  S('mes.search',0,4.4,'Search there: the guard walks to the place AXIOM looks at.'),
  S('mes.forget',0,4.2,'Forget: a frightened student goes back to his work.',['pad','civil',F('Mesmer Lens','15 m, line of sight, not yet in alarm.','Three uses: a risk, because he must see you first.')]),
  S('mes.door',0,3.4,'Open the door: the archivist unlocks the archive for AXIOM.',['pad','guard']),
  S('mes.door_opens',0,3.6)]),
 dict(n='7',title='Core loop and game state',points='10 points',shots=[
  S('menu.difficulty',0,4.2,'Start, difficulty, 19 objectives, 7 checkpoints, game over, victory: one run lasts 5 to 10 minutes.',['menu',F('Game state','GameStateManager owns pause, game over and victory.','Progress is saved for Continue.')]),
  S('film.lecture',71.4,1.7,'An objective leads to the next one. The first: take the lens out of the book.',['pad','feed']),S('loop.lens',0,2.2),
  S('loop.mask',0,5.6,'Lucian puts on the mask. From now on the guards are looking for AXIOM.'),
  S('loop.death',3.9,7.6,'Shot down: game over. Last Checkpoint starts again at the last safe place with the objectives of that moment.',['menu','feed']),
  S('loop.pause',0.2,4.8,'Pause stops the game time; the menu works with the gamepad.')]),
 dict(n='8',title='Level and environment',points='10 points',shots=[
  S('level.amphitheatre',0,3.4,'Five zones and a main block, built in edit mode from a Gothic kit of our own. First the Amphitheatre.',[F('The Academy','Everything stands in the scene before Play is pressed.','One baked NavMesh, occlusion culling, live lights.','Models from our own Blender scripts.')]),
  S('level.corridor',0,3.2,'The Grand Corridor of the main block.'),S('level.courtyard',0,3.4,'The Courtyard with its tower guard and searchlights.'),S('level.library',0,3.2,'The Great Library: shelves, galleries and very little light.'),
  S('level.laboratory',0,3.2,'The Laboratory.'),S('level.capacitor',0,3.2,'The hall of the great capacitor.'),S('level.tower',0,3.2,'The Clock Tower and its roof, the way out.'),
  S('level.navmesh',0,5.4,'One baked NavMesh: where people can walk. The guards’ rounds are waypoints in the scene.',[('legend',['mesh'])]),
  S('level.light',0,4.4,'Light boxes make light part of the play: warm is dangerous, blue is safe.',[('legend',['dark','lit'])])]),
 dict(n='9',title='Physics and interaction',points='8 points',shots=[
  S('phy.throw',0,4.6,'The Acoustic Resonator is a thrown Rigidbody. The arc and the ring show where it lands and how far it is heard.',second=True,panel=['pad',F('Gadgets','Resonator: Rigidbody.','Volta trap: trigger.','Mesmer Lens: ray.','Values in GadgetData.')]),
  S('phy.volta_set',0.4,2.4,'The Volta trap is placed on the floor.'),S('phy.volta_hit',0,3.8,'The trigger of the trap stuns the first guard who steps in: seven seconds without eyes and ears.',['guard']),
  S('phy.winch',0,2.1,'A winch opens the gate of the Library.',['pad',F('IInteractable','Levers, notes, doors, fuse box, winch, capacitor: one interface.','Hold Y or E.')]),S('phy.gate',0,2.6),
  S('phy.note',0,3.6,'Three notes by Professor Lenz explain HELIOS, the lock and the capacitor.'),S('phy.fuse',0,2.9,'The fuse box puts out the lights: a magnetic lock needs power.',second=True,view='outside'),S('phy.panel',0,3.4,'Without power the door to the capacitor opens.'),S('phy.overload',2.6,6.6,'The capacitor is overloaded: HELIOS is finished.')]),
 dict(n='10',title='User interface and controls',points='7 points',shots=[
  S('menu.main',0,10.8,'Main menu and settings: volumes, look speed, inverted Y, quality, difficulty and language, all with keyboard, mouse or gamepad.',['menu',F('Interface','The HUD changes on events, never by polling.','Brass, paper and ornaments of our own.')]),
  S('menu.controls',0.6,5.4,'The Controls page: keyboard and mouse on the left, Xbox controller on the right.',push=.012),
  S('ui.glyphs',0,7.2,'The key pictures follow the hands: keyboard keys after a key press, Xbox buttons after a button press.',['pad',F('Key pictures','C on the keyboard or B on the gamepad: crouch.','Every prompt changes in the same moment.')]),
  S('menu.credits',0.6,4.6,'Credits: every font, sound, texture and voice with its author and licence.',['menu'])]),
 dict(n='11',title='Two languages',shots=[
  S('lang.switch',0,7.6,'One button in the settings changes the whole game from English to German while it runs.',['menu',F('Languages','All texts are keys in tables.','Voices are chosen by the language too.','Nothing has to be loaded again.')]),
  S(wipe='settings',dur=3.2,text='Every page exists in both languages: settings,',panel=[F('English | Deutsch','The same moment, filmed once in each language.')]),S(wipe='controls',dur=3.2,text='controls,'),S(wipe='credits',dur=3.0,text='credits,'),
  S(wipe='hud',dur=3.4,text='the HUD with objectives and hints,'),S(wipe='note',dur=3.2,text='the notes,'),S(wipe='pause',dur=3.0,text='the pause menu,'),S(wipe='newspaper',dur=3.2,text='and the newspaper at the end.'),
  S('film.lecture_de',4.9,7.8,'The speakers have German voices as well.',[F('Voices','English and German voices for every spoken line.','All voices are synthetic; this is written in the credits.')])]),
 dict(n='12',title='Animation and feedback',points='8 points',shots=[
  S('anim.takedown',0,4.2,second=True,view='outside',text='Takedown from behind: both bodies move together, down to the floor.',panel=['pad','guard',F('Animation','Humanoid blend trees.','The speed comes from the real movement.','Pooled particles, camera shake.')]),
  S('mes.sleep',0.4,4.0,'Every state has its own movement: a guard falls asleep,',['pad']),S('civ.professors',1.6,4.8,'professors duck and cover their heads, an officer draws his pistol.'),
  S('phy.volta_hit',0.7,2.6,'The Volta trap: arc, light, particles and a body that falls.',['guard',F('Feedback','Particles and lights come from pools that stand in the scene.','Camera shake for blasts and hits.')]),
  S('phy.overload',2.9,4.2,'The capacitor blows up: flash, sparks, camera shake, and the lights go out.'),
  S('anim.drag',0,5.9,'He drags the body backwards and hides it under a canvas sheet.',second=True,view='outside')]),
 dict(n='13',title='Audio',points='5 points',shots=[
  S('aud.layers',1.2,12.0,'Three music layers follow the alert level: calm, search, alarm. Listen to them cross-fade.',['pad','music','feed']),
  S('aud.sliders',0.2,7.0,'Four volume sliders work on the Audio Mixer. Steps, calls and machines are 3D sounds.',['menu','music'])]),
 dict(n='14',title='Code architecture',points='7 points',shots=[
  S(card='channels',dur=8.0,text='Small components that do not know each other. They talk through ScriptableObject event channels and interfaces.',panel=[F('Rules of the code','One job per component.','Values in ScriptableObjects.','No Find or GetComponent in Update.','Interfaces: IInteractable, IDamageable, IStunnable, ICommandable, INoiseListener.')]),
  S('ai.chase',1.6,5.0,'The same chase, seen from the code: every line is an event that another system listens to.',['guard','feed'],second=True),
  S('arch.tweak',0,9.6,'Balance without code: change Vision Angle and Vision Range in a GuardProfile, and the guard sees differently at once.',['tweak',F('GuardProfile','A ScriptableObject in Data/Guards.','Sight, hearing, speeds, attack and radio range.','One asset, 15 guards.')])]),
 dict(n='15',title='Build and performance',points='5 points',shots=[
  S('demo.button',0,2.9,'The Windows build has a button for the hurried visitor: Play a Demo.',['menu',F('Windows build','Version 1.0.0.','The demo ran in it from the menu to the victory screen without an error.')]),
  S('demo.play',0.8,3.8,'The game plays itself, with the same inputs a player has.',['pad','hero']),S('demo.play',20.9,3.0),
  S(card='perf',dur=6.5,text='Occlusion culling, the SRP Batcher and pools of objects keep the work for a frame below 16.7 ms.',panel=[F('Performance','Checked with the Unity Profiler.','A Low quality level for weaker computers.')])]),
 dict(n='16',title='Closing film',shots=[
  S('film.closing',1.2,24.0,'The manifesto sounds from a radio, over the whole city. The night ends on the roof.',[F('Closing film','40 seconds, after the escape.','Then the morning paper shows time, alarms and a title: Ghost, Strategist or Brute.')]),
  S('film.closing',31.8,9.0),S('film.closing',41.3,5.0,'The morning paper: the result of the run.')]),
 dict(n='',title='',shots=[S(card='end',dur=12,whole=True)]),
]
LIST=[]; SPANS=[]; INDEX={}; END=0
def build():
    global END
    t=0; LIST.clear(); SPANS.clear(); INDEX.clear()
    for c,C in enumerate(CHAPTERS):
        a=t; text,panel='',[]
        for s in C['shots']:
            text=s['text']=s['text'] if s['text'] is not None else text; panel=s['panel']=s['panel'] if s['panel'] is not None else panel
            INDEX[id(s)]=len(LIST); LIST.append((c,s,t)); t+=s['dur']
        SPANS.append((a,t,C))
    END=t
def at(t):
    r=LIST[0]
    for q in LIST:
        if q[2]<=t+1e-6: r=q
        else: break
    return r
build()
if __name__=='__main__':
    for a,b,C in SPANS: print('%d:%02d'%(a//60,a%60),C['title'],'%.1f s'%(b-a))
    print('END %.1f s'%END)
