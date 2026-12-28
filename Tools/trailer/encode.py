# blender -b --factory-startup --python encode.py -- <frames dir> <sound.wav> <out.mp4> : pictures + sound -> H.264 + AAC
import bpy,sys,os
d,wav,out=sys.argv[sys.argv.index('--')+1:]; f=sorted(x for x in os.listdir(d) if x.endswith('.jpg'))
s=bpy.context.scene; r=s.render; r.resolution_x,r.resolution_y,r.resolution_percentage=1920,1080,100; r.fps,r.fps_base=30,1
s.frame_start,s.frame_end=1,len(f); s.view_settings.view_transform='Standard'; s.view_settings.look='None'
e=s.sequence_editor_create(); q=e.strips if hasattr(e,'strips') else e.sequences
for n in dir(e):
    if n.startswith('use_cache') or n=='use_prefetch': setattr(e,n,False)          # keep no picture in memory
bpy.context.preferences.system.memory_cache_limit=256
i=q.new_image('film',os.path.join(d,f[0]),1,1)
for x in f[1:]: i.elements.append(x)
i.frame_final_duration=len(f); q.new_sound('sound',wav,2,1)
r.use_sequencer=True; m=r.image_settings
if hasattr(m,'media_type'): m.media_type='VIDEO'
m.file_format='FFMPEG'; g=r.ffmpeg; g.format='MPEG4'; g.codec='H264'; g.constant_rate_factor='NONE'
g.video_bitrate,g.maxrate,g.minrate,g.buffersize=14000,22000,0,28000; g.gopsize=15; g.ffmpeg_preset='GOOD'
g.audio_codec='AAC'; g.audio_bitrate=320; g.audio_mixrate=48000; g.audio_channels='STEREO'
r.filepath=out; bpy.ops.render.render(animation=True); print('ENCODED',len(f))
