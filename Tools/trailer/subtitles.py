# subtitles.py <work> <out folder> : subtitles for YouTube from the voice list of the cut
import sys,numpy as np; import os; sys.path.insert(0,os.path.dirname(os.path.abspath(__file__))); import cut
L={'opening.city':('Fact one. The Iron Concordat took this city in a single night.','Birinci gerçek. Demir Konkordato bu şehri tek bir gecede aldı.'),
'opening.flag':('Fact two. Their flag flies over our Academy now.','İkinci gerçek. Artık Akademimizin üzerinde onların bayrağı dalgalanıyor.'),
'opening.helios':('Colonel Kessler wants to burn whole cities with sunlight.\nHis weapon is called HELIOS.','Albay Kessler güneş ışığıyla koca şehirleri yakmak istiyor.\nSilahının adı HELIOS.'),
'prologue.over':('Professor Lenz. Your lecture is over.','Profesör Lenz. Dersiniz bitti.'),
'prologue.no_crime':('Colonel. Optics is not a crime.','Albay. Optik suç değildir.'),
'prologue.page':('(quietly) Page forty-two, Lucian. Look through it.\nReason cannot be chained.','(alçak sesle) Sayfa kırk iki, Lucian. İçinden bak.\nAkıl zincire vurulamaz.'),
'opening.mask':('One city. One weapon. One mask.','Bir şehir. Bir silah. Bir maske.'),
'opening.therefore':('Therefore:','O hâlde:'),
'announce.sabotage':('Sabotage in the laboratory! Close every gate.\nI want the man in the mask alive.','Laboratuvarda sabotaj! Bütün kapıları kapatın.\nMaskeli adamı canlı istiyorum.'),
'closing.books':('They can burn a book.\nThey cannot burn what you have understood.','Bir kitabı yakabilirler.\nAma anladığınız şeyi yakamazlar.'),
'closing.chained':('Reason cannot be chained.','Akıl zincire vurulamaz.')}
DE={'opening.city':'Erstens: Das Eiserne Konkordat nahm diese Stadt\nin einer einzigen Nacht.',
'opening.flag':'Zweitens: Über unserer Akademie weht jetzt ihre Flagge.',
'opening.helios':'Oberst Kessler will ganze Städte mit Sonnenlicht verbrennen.\nSeine Waffe heißt HELIOS.',
'prologue.over':'Professor Lenz. Ihre Vorlesung ist beendet.',
'prologue.no_crime':'Herr Oberst. Optik ist kein Verbrechen.',
'prologue.page':'(leise) Seite zweiundvierzig, Lucian. Sieh hindurch.\nDie Vernunft lässt sich nicht in Ketten legen.',
'opening.mask':'Eine Stadt. Eine Waffe. Eine Maske.',
'opening.therefore':'Daraus folgt:',
'announce.sabotage':'Sabotage im Labor! Schließen Sie alle Tore.\nIch will den Mann mit der Maske lebend.',
'closing.books':'Ein Buch können sie verbrennen.\nWas ihr verstanden habt, nicht.',
'closing.chained':'Die Vernunft lässt sich nicht in Ketten legen.'}
def c(t): n=int(round(t*1000)); return '%02d:%02d:%02d,%03d'%(n//3600000,n//60000%60,n//1000%60,n%1000)
for k,lang in enumerate(('EN','TR')+(('DE',) if cut.DE else ())):
    with open(sys.argv[2]+'/AXIOM_Trailer_%s.srt'%lang,'w',encoding='utf-8',newline='\n') as f:
        for i,(t,n,g) in enumerate(cut.VOICE):
            d=len(np.load(sys.argv[1]+'/snd/'+n+'.npy',mmap_mode='r'))/48000; e=max(t+d+.2,t+1.2)
            if i+1<len(cut.VOICE): e=min(e,cut.VOICE[i+1][0]-.05)
            f.write('%d\n%s --> %s\n%s\n\n'%(i+1,c(t),c(e),(L[n.split('VO_')[1]]+(DE[n.split('VO_')[1]],))[k]))
