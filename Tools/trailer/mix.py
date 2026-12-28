# mix.py <work> <out.wav> : the sound of the trailer, 48 kHz stereo. Times come from cut.py
import sys,numpy as np,wave,os
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__))); import cut
S=sys.argv[1]+'/'; SR=48000; N=int(cut.END*SR)
def load(n): return np.load(S+'snd/'+n+'.npy',mmap_mode='r')
def bus(): return np.zeros((N,2),np.float32)
def put(b,x,t,g=1.0,fi=0.005,fo=0.02,start=0,dur=None,pan=0,rate=1.0):
    x=x[int(start*SR):]; x=x[:int(dur*SR*rate)+9] if dur else x; x=np.array(x,np.float32)
    if rate!=1.0:
        i=np.arange(0,len(x)-1,rate); x=np.stack([np.interp(i,np.arange(len(x)),x[:,c]) for c in (0,1)],1)
    if dur: x=x[:int(dur*SR)]
    x=x.copy(); n=len(x); a,z=min(n,int(fi*SR)),min(n,int(fo*SR))
    if a: x[:a]*=np.linspace(0,1,a)[:,None]
    if z: x[-z:]*=np.linspace(1,0,z)[:,None]
    x*=np.array([1-max(0,pan),1+min(0,pan)])*g
    i=int(t*SR); 
    if i<0: x=x[-i:]; i=0
    m=min(len(x),N-i)
    if m>0: b[i:i+m]+=x[:m]
def rms(x): return np.sqrt(np.mean(np.square(x,dtype=np.float32))+1e-12)
def speak(n):
    x=load(n); e=np.abs(x).max(1); v=x[e>0.02]; return x*(0.16/rms(v))
def room(x,amount=.22,length=1.3):
    r=np.random.RandomState(3); n=int(length*SR); ir=r.randn(n,2)*np.exp(-np.linspace(0,7,n))[:,None]
    ir=np.cumsum(ir,0)*.0+np.apply_along_axis(lambda c:np.convolve(c,np.ones(9)/9,'same'),0,ir); ir/=np.sqrt((ir**2).sum(0))
    y=np.zeros((len(x)+n,2)); L=1<<int(np.ceil(np.log2(len(y))))
    for c in (0,1): y[:,c]=np.fft.irfft(np.fft.rfft(x[:,c],L)*np.fft.rfft(ir[:,c],L),L)[:len(y)]
    y*=amount; y[:len(x)]+=x; return y
def boom(d=2.2,f0=70,f1=32):
    t=np.arange(int(d*SR))/SR; f=f1+(f0-f1)*np.exp(-t*9); x=np.sin(2*np.pi*np.cumsum(f)/SR)*np.exp(-t*2.6)
    c=np.random.RandomState(1).randn(len(t))*np.exp(-t*45)*.25; x=np.tanh((x+c)*1.6)*.8; return np.stack([x,x],1)
def riser(d):
    t=np.arange(int(d*SR))/SR; w=np.random.RandomState(2).randn(len(t)); F=np.fft.rfft(w); f=np.fft.rfftfreq(len(w),1/SR)
    lo=np.fft.irfft(F*np.exp(-((f-500)/350)**2),len(w)); hi=np.fft.irfft(F*np.exp(-((f-3000)/1800)**2),len(w)); k=t/d
    x=(lo*(1-k)+hi*k)*k**2.5; x/=np.abs(x).max(); return np.stack([x,np.roll(x,300)],1)
music,voice,fx=bus(),bus(),bus()
for m in cut.MUSIC: x=np.array(load(m[0])[int(m[2]*SR):int((m[2]+m[3])*SR)]); put(music,x*(0.16/rms(x)),m[1],m[4],m[5],m[6])
for t,n,g in cut.VOICE: put(voice,room(speak(n)),t,g)
for s in cut.SOUND:
    t,n,g=s[:3]; o=s[3] if len(s)>3 else {}
    x=boom() if n=='boom' else riser(o.pop('len')) if n=='riser' else load(n)
    x=np.array(x[:int(20*SR)],np.float32); x=x/np.abs(x).max()*.5; put(fx,x,t,g,**o)
# the music steps back while somebody speaks
e=np.abs(voice).max(1); w=int(.05*SR); c=np.cumsum(np.pad(e,(w//2,w-w//2)),dtype=np.float64); e=((c[w:]-c[:-w])/w)[:N]; on=(e>.012).astype(float)
k=int(.35*SR); c=np.cumsum(np.pad(on,(k//2,k-k//2)),dtype=np.float64); on=((c[k:]-c[:-k])/k)[:N].astype(np.float32); duck=1-.62*np.clip(on*1.6,0,1)
mix=music*duck[:,None]+voice*1.35+fx*(1-.35*np.clip(on*1.6,0,1))[:,None]
f=np.ones(N); z=int(1.5*SR); f[-z:]=np.linspace(1,0,z)**1.5; mix*=f[:,None]
# loudness (ITU BS.1770 K-weighting, gated)
def kw(x):
    n=1<<17; f=np.fft.rfftfreq(n,1/SR); z=np.exp(-2j*np.pi*f/SR); y=np.zeros_like(x)
    H=(1.53512485958697-2.69169618940638*z+1.19839281085285*z**2)/(1-1.69065929318241*z+.73248077421585*z**2)*(1-2*z+z**2)/(1-1.99004745483398*z+.99007225036621*z**2)
    for i in range(0,len(x),n):
        for c in (0,1): p=x[i:i+n,c]; y[i:i+n,c]=np.fft.irfft(np.fft.rfft(p,n)*H,n)[:len(p)]
    return y
def lufs(x):
    y=np.square(kw(x)); n=int(.4*SR); h=n//4; c=np.cumsum(y.sum(1)); p=np.array([(c[i+n]-c[i])/n for i in range(0,len(c)-n,h)]); l=lambda q:-.691+10*np.log10(q+1e-12)
    a=p[l(p)>-70]; return l(a[l(a)>l(a.mean())-10].mean()),l(p)
def limit(x,c=.84):
    pk=np.abs(x).max(1); h=int(.004*SR); 
    m=pk.copy()
    for s in (1,2,4,8,16,32,64,128): m=np.maximum(m,np.maximum(np.roll(m,s),np.roll(m,-s)))
    g=np.minimum(1,c/np.maximum(m,1e-9)); g=np.convolve(g,np.hanning(h*2+1)/np.hanning(h*2+1).sum(),'same'); return np.clip(x*g[:,None],-c-.03,c+.03)
for _ in range(3): mix=limit(mix*10**((-14-lufs(mix)[0])/20))
i,p=lufs(mix); print('LUFS %.1f peak %.2f'%(i,np.abs(mix).max()))
vl=lufs(voice*1.35)[1]; ml=lufs(music*duck[:,None]+fx*.65)[1]
for t,n,g in cut.VOICE:
    d=len(load(n))/SR; a,b=int(t*10),int((t+d)*10-3); print('%5.1f %-28s voice over the rest %+.1f dB'%(t,n,np.median(vl[a:b])-np.median(ml[a:b])))
o=wave.open(sys.argv[2],'wb'); o.setnchannels(2); o.setsampwidth(2); o.setframerate(SR); o.writeframes((mix*32767).astype('<i2').tobytes()); o.close()
