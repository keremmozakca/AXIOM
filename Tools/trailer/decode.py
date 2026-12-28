# blender -b --factory-startup --python decode.py -- <work> :
# decodes everything the sound mix needs to 48 kHz stereo .npy
import aud,sys,os,numpy as np,glob
S=sys.argv[-1]+'/snd/'; A=os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))).replace('\\','/')+'/'+'Assets/_Project/Audio/'
os.makedirs(S,exist_ok=True)
fs=glob.glob(A+'Music/*.*')+glob.glob(A+'SFX/**/*.*',recursive=True)+glob.glob(A+'Ambience/*.wav')+glob.glob(A+'Voice/Lines/EN/*.wav')+[f for f in glob.glob(A+'Voice/Guards/*.wav')+glob.glob(A+'Voice/Guards/EN/*.wav')]
fs+=glob.glob(A+'Voice/Lines/DE/*.wav'); os.makedirs(S+'DE',exist_ok=True)   # the German lines have the same names: own folder
n=0
for f in fs:
    if f.endswith('.meta'): continue
    s=aud.Sound(f); s=s.resample(48000,2) if s.specs[0]!=48000 else s
    np.save(S+('DE/' if 'Lines/DE' in f.replace('\\','/') else '')+os.path.basename(f).rsplit('.',1)[0]+'.npy',s.rechannel(2).data().astype('float32')); n+=1
print(n,'sounds')
