# mix.py <work> <out.wav> : the sound of the showcase, 48 kHz stereo. Every shot keeps the real sound of its own clip (sound.wav of
# ShowcaseFilm.cs); shots without a clip get the calm music of the game. The loudness is evened out to -16 LUFS.
import sys,os,wave,numpy as np
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__))); import timeline,panel
SR=48000; W=sys.argv[1]+'/'; N=int(timeline.END*SR)+SR; mix=np.zeros((N,2),np.float32); R=panel.P+'Screenshots/Showcase/'; F=.18
def clip(name,a,b):
    w=wave.open(R+name+'/sound.wav'); r=w.getframerate(); c=w.getnchannels(); w.setpos(min(w.getnframes(),int(a*r))); x=np.frombuffer(w.readframes(int((b-a)*r)),'<i2').reshape(-1,c)[:,:2].astype(np.float32)/32768
    if r!=SR: i=np.arange(0,len(x)-1,r/SR); x=np.stack([np.interp(i,np.arange(len(x)),x[:,k]) for k in (0,1)],1).astype(np.float32)
    return x
def put(x,t,g,fi=F,fo=F):
    x=x.copy(); a,z=min(len(x)//2,int(fi*SR)),min(len(x)//2,int(fo*SR)); x[:a]*=np.sin(np.linspace(0,np.pi/2,a))[:,None]; x[-z:]*=np.cos(np.linspace(0,np.pi/2,z))[:,None]; i=max(0,int(t*SR)); m=min(len(x),N-i); mix[i:i+m]+=x[:m]*g
def level(x): return np.sqrt(np.mean(np.square(x,dtype=np.float64))+1e-12)
quiet=[]                                              # stretches without a clip of their own
for j,(c,s,t) in enumerate(timeline.LIST):
    if s.get('mute') or not s.get('clip') or not os.path.exists(R+s['clip']+'/sound.wav'):
        if quiet and abs(quiet[-1][1]-t)<.01: quiet[-1][1]=t+s['dur']
        else: quiet.append([t,t+s['dur']])
        continue
    a=s.get('at',0); q=timeline.LIST[j-1][1] if j else {}; n=timeline.LIST[j+1][1] if j+1<len(timeline.LIST) else {}
    on=q.get('clip')==s['clip'] and abs(q.get('at',0)+q['dur']-a)<.05; off=n.get('clip')==s['clip'] and abs(a+s['dur']-n.get('at',0))<.05
    lead=0 if on or a<F else F; x=clip(s['clip'],a-lead,a+s['dur']+(0 if off else F))
    if len(x)>SR//10: put(x,t-lead,s.get('gain',1),.004 if on else F,.004 if off else F*1.6)
bed=np.load(W+'snd/KevinMacLeod_LongNoteOne.npy',mmap_mode='r'); at=6
for a,b in quiet: x=np.array(bed[int(at*SR):int((at+b-a+.8)*SR)],np.float32); put(x*(.07/level(x)),max(0,a-.4),1,.6 if a else 1.5,.8); at+=b-a
# loudness (ITU BS.1770 K-weighting, gated)
def kw(x):
    n=1<<17; f=np.fft.rfftfreq(n,1/SR); z=np.exp(-2j*np.pi*f/SR); y=np.zeros_like(x)
    H=(1.53512485958697-2.69169618940638*z+1.19839281085285*z**2)/(1-1.69065929318241*z+.73248077421585*z**2)*(1-2*z+z**2)/(1-1.99004745483398*z+.99007225036621*z**2)
    for i in range(0,len(x),n):
        for c in (0,1): p=x[i:i+n,c]; y[i:i+n,c]=np.fft.irfft(np.fft.rfft(p,n)*H,n)[:len(p)]
    return y
def blocks(x): y=np.square(kw(x)); n=int(.4*SR); h=n//4; c=np.concatenate(([0],np.cumsum(y.sum(1,dtype=np.float64)))); return np.array([(c[i+n]-c[i])/n for i in range(0,len(c)-n,h)])
db=lambda q:-.691+10*np.log10(q+1e-12)
def lufs(p): a=p[db(p)>-60]; return db(a[db(a)>db(a.mean())-10].mean()) if len(a) else -60
# each chapter comes near the same loudness, so that nobody has to reach for the volume
p=blocks(mix); gain=np.ones(N,np.float32); fade=int(.4*SR)
for a,b,C in timeline.SPANS:
    v=lufs(p[int(a*10):max(int(a*10)+5,int(b*10)-3)]); g=10**(np.clip(-18-v,-12,12)/20); gain[int(a*SR):int(b*SR)]=g; print('%-34s %6.1f LUFS, gain %.2f'%(C['title'] or 'Title',v,g))
c=np.concatenate(([0.],np.cumsum(np.pad(gain,(fade//2,fade-fade//2-1),'edge'),dtype=np.float64))); gain=((c[fade:]-c[:-fade])/fade).astype(np.float32); mix*=gain[:N,None]
def limit(x,c=.84):
    m=np.abs(x).max(1); h=int(.004*SR)
    for s in (1,2,4,8,16,32,64,128): m=np.maximum(m,np.maximum(np.roll(m,s),np.roll(m,-s)))
    g=np.minimum(1,c/np.maximum(m,1e-9)); q=np.hanning(h*2+1); g=np.convolve(g,q/q.sum(),'same'); return np.clip(x*g[:,None],-c-.03,c+.03).astype(np.float32)
for _ in range(2): mix=limit(mix*10**((-16-lufs(blocks(mix)))/20))
e=int(timeline.END*SR); mix=mix[:e]; mix[-int(1.5*SR):]*=np.linspace(1,0,int(1.5*SR))[:,None]**1.5; print('LUFS %.1f peak %.2f length %.1f s'%(lufs(blocks(mix)),np.abs(mix).max(),e/SR))
o=wave.open(sys.argv[2],'wb'); o.setnchannels(2); o.setsampwidth(2); o.setframerate(SR); o.writeframes((mix*32767).astype('<i2').tobytes()); o.close()
