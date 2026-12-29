# qr.py : a small QR code maker for the end card (ISO 18004, version 3, error correction Q, byte mode: up to 32 characters).
# matrix(text) -> 29 x 29 numpy array, True = dark. read(picture) reads such a code back out of a finished frame, as a check.
import numpy as np
N,DATA,EC,BLOCKS=29,17,18,2                       # version 3-Q: two blocks of 17 data + 18 correction bytes
EXP=[1]
for _ in range(254): x=EXP[-1]<<1; EXP.append(x^0x11D if x>255 else x)
LOG={v:i for i,v in enumerate(EXP)}
def mul(a,b): return EXP[(LOG[a]+LOG[b])%255] if a and b else 0
def correction(data):
    g=[1]
    for i in range(EC): g=[a^mul(b,EXP[i]) for a,b in zip(g+[0],[0]+g)]
    r=list(data)+[0]*EC
    for i in range(len(data)):
        k=r[i]
        for j in range(EC+1): r[i+j]^=mul(g[j],k)
    return r[-EC:]
def codewords(text):
    b=text.encode('ascii'); assert len(b)<=32,'the link is too long: '+text
    bits='0100'+format(len(b),'08b')+''.join(format(c,'08b') for c in b); room=DATA*BLOCKS*8; bits+='0'*min(4,room-len(bits)); bits+='0'*(-len(bits)%8)
    d=[int(bits[i:i+8],2) for i in range(0,len(bits),8)]; d+=[0xEC,0x11]*17; d=d[:DATA*BLOCKS]
    blocks=[d[i*DATA:(i+1)*DATA] for i in range(BLOCKS)]; e=[correction(x) for x in blocks]
    return [x[i] for i in range(DATA) for x in blocks]+[x[i] for i in range(EC) for x in e]
def frame():
    m=np.zeros((N,N),bool); used=np.zeros((N,N),bool)
    for r,c in ((0,0),(0,N-7),(N-7,0)):
        used[max(0,r-1):r+8,max(0,c-1):c+8]=True; m[r:r+7,c:c+7]=True; m[r+1:r+6,c+1:c+6]=False; m[r+2:r+5,c+2:c+5]=True
    used[6,:]=used[:,6]=True; m[6,8:N-8:2]=m[8:N-8:2,6]=True
    used[20:25,20:25]=True; m[20:25,20:25]=True; m[21:24,21:24]=False; m[22,22]=True
    used[8,:9]=used[:9,8]=used[8,N-8:]=used[N-8:,8]=True; m[N-8,8]=True
    return m,used
def path(used):
    c=N-1; up=True
    while c>0:
        if c==6: c-=1
        for r in (range(N-1,-1,-1) if up else range(N)):
            for k in (c,c-1):
                if not used[r,k]: yield r,k
        c-=2; up=not up
MASK=[lambda r,c:(r+c)%2==0,lambda r,c:r%2==0,lambda r,c:c%3==0,lambda r,c:(r+c)%3==0,lambda r,c:(r//2+c//3)%2==0,lambda r,c:r*c%2+r*c%3==0,lambda r,c:(r*c%2+r*c%3)%2==0,lambda r,c:((r+c)%2+r*c%3)%2==0]
def kind(mask):                                    # 15 bits: level Q = 11, mask, BCH
    d=0b11<<3|mask; e=d<<10
    for i in range(14,9,-1):
        if e>>i&1: e^=0b10100110111<<(i-10)
    return (d<<10|e)^0b101010000010010
def places():
    a=[(8,i) for i in range(6)]+[(8,7),(8,8),(7,8)]+[(i,8) for i in range(5,-1,-1)]
    return a,[(N-1-i,8) for i in range(7)]+[(8,N-8+i) for i in range(8)]
def penalty(m):
    p=0
    for a in (m,m.T):
        for row in a:
            run=1
            for x,y in zip(row,row[1:]):
                run=run+1 if x==y else 1
                p+=3 if run==5 else 1 if run>5 else 0
            s=''.join('01'[int(v)] for v in row); p+=40*sum(s[i:i+11] in ('10111010000','00001011101') for i in range(N-10))
    q=m.astype(int); q=q[:-1,:-1]+q[1:,:-1]+q[:-1,1:]+q[1:,1:]; p+=3*int(((q==0)|(q==4)).sum())
    return p+10*int(abs(m.mean()*100-50)//5)
def matrix(text):
    base,used=frame(); bits=''.join(format(c,'08b') for c in codewords(text)); way=list(path(used)); bits+='0'*(len(way)-len(bits)); best=None
    for k,f in enumerate(MASK):
        m=base.copy()
        for (r,c),b in zip(way,bits): m[r,c]=(b=='1')^f(r,c)
        for spots in places():
            for i,(r,c) in enumerate(spots): m[r,c]=kind(k)>>(14-i)&1
        if best is None or penalty(m)<best[0]: best=(penalty(m),m)
    return best[1]
def read(m):
    _,used=frame(); got=sum(int(m[r,c])<<(14-i) for i,(r,c) in enumerate(places()[0])); k=min(range(8),key=lambda k:bin(kind(k)^got).count('1'))
    bits=''.join('01'[int(m[r,c]^MASK[k](r,c))] for r,c in path(used)); w=[int(bits[i:i+8],2) for i in range(0,560,8)]
    d=[w[i*BLOCKS+b] for b in range(BLOCKS) for i in range(DATA)]; ok=all(correction([w[i*2+b] for i in range(DATA)])==[w[34+i*2+b] for i in range(EC)] for b in range(BLOCKS))
    s=''.join(format(c,'08b') for c in d); n=int(s[4:12],2); return ''.join(chr(int(s[12+8*i:20+8*i],2)) for i in range(n)),ok
def read_picture(grey,x,y,size):                   # the code fills size x size pixels from x, y
    s=size/N; a=np.asarray(grey); return read(np.array([[a[int(y+(r+.5)*s),int(x+(c+.5)*s)]<110 for c in range(N)] for r in range(N)]))
if __name__=='__main__':
    u='https://youtu.be/fFDNIXe8-wo'; m=matrix(u); print(read(m),format(kind(0),'015b')); print('\n'.join(''.join('##' if v else '  ' for v in r) for r in m))
