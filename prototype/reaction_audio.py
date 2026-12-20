"""Render short original, nonverbal cartoon reactions. No actor recordings."""
from pathlib import Path
from math import sin, pi, exp
import wave, struct
out = Path(__file__).parent / 'Assets/Game/Resources/Reactions'
out.mkdir(exist_ok=True)
# Fundamental, vocal tract scale, length, cheer contour, roughness
profiles = [
 (313,1.26,.49,0,.09), (132,.83,.64,1,.18), (348,1.32,.38,2,.04),
 (288,1.24,.43,1,.11), (218,1.08,.52,2,.15), (196,1.02,.59,3,.18),
 (204,1,.44,0,.05), (236,1.13,.42,1,.21), (268,1.17,.53,2,.06),
 (179,.95,.64,3,.23), (296,1.21,.41,0,.32), (151,.87,.57,2,.26),
 (103,.75,.62,1,.34)]
sr = 22050
for index,(pitch,tract,length,style,grit) in enumerate(profiles):
    for hurt in (False,True):
        phase=0
        samples=[]
        n=int(sr*length*(.73 if hurt else 1))
        for i in range(n):
            t=i/n
            double=not hurt and style in (0,3)
            second=double and t>=.44
            u=((t-.44)/.56 if second else t/.44) if double else t
            amp=min(1,u*10,(1-u)*5)**1.6
            if hurt:
                f=1.31-.73*u+.24*sin(u*2*pi)
                vowels=(810-410*u,1260-420*u,2400)
            elif style==1:
                f=.91+.58*sin(pi*u)
                vowels=(310+470*min(1,4*u),2180-820*min(1,4*u),2720)
            else:
                f=.88+.41*sin(pi*u)+.14*u
                vowels=(390+250*sin(pi*u),930+330*sin(pi*u),2550)
            if second:
                f*=1.26 if style==0 else .74
                vowels=(355,875,2450)
            phase+=2*pi*pitch*f*(1+.025*sin(43*i/sr))/sr
            a=sin(phase)+.26*sin(2*phase)+grit*sin(.5*phase)
            for freq,strength in zip(vowels,(1.1,.75,.27)):
                cycles=freq*tract/(pitch*f)
                h=int(cycles)
                a+=strength*((1-(cycles-h))*sin(h*phase)+(cycles-h)*sin((h+1)*phase))
            samples.append(amp*a)
        gain=24500/max(map(abs,samples))
        with wave.open(str(out/f"{index}_{'hurt' if hurt else 'cheer'}.wav"),'wb') as wav:
            wav.setparams((1,2,sr,0,'NONE','NONE'))
            wav.writeframes(struct.pack('<%dh'%n,*(round(x*gain) for x in samples)))
