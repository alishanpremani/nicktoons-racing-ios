"""Original, scalable HUD pictograms for the private kart prototype.

Run with: python3 -m pip install Pillow && python3 Docs/Art/generate_item_icons.py
The script draws at 3x and downsamples to 256 px for clean iPhone HUD edges.
No pixels or traced silhouettes from the PlayStation game are used.
"""

from pathlib import Path
from PIL import Image, ImageDraw, ImageFont

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "prototype/Assets/Game/Resources/ItemIcons"
CONTACT = ROOT / "Docs/Art/item_icon_contact_sheet.png"
S = 3
SIZE = 256
INK = "#183143"


def icon(name, paint):
    image = Image.new("RGBA", (SIZE*S, SIZE*S), (0, 0, 0, 0))
    d = ImageDraw.Draw(image)

    def box(coords): return tuple(round(v*S) for v in coords)
    def ellipse(coords, fill, outline=INK, width=5):
        d.ellipse(box(coords), fill=fill, outline=outline, width=width*S if outline else 1)
    def rect(coords, fill, outline=INK, width=5, radius=0):
        d.rounded_rectangle(box(coords), radius=radius*S, fill=fill,
                            outline=outline, width=width*S if outline else 1)
    def poly(points, fill, outline=INK, width=5):
        p = [tuple(round(v*S) for v in point) for point in points]
        d.polygon(p, fill=fill)
        if outline:
            d.line(p + [p[0]], fill=outline, width=width*S, joint="curve")
    def line(points, fill=INK, width=5):
        d.line([tuple(round(v*S) for v in point) for point in points],
               fill=fill, width=width*S, joint="curve")
    def arc(coords, start, end, fill=INK, width=5):
        d.arc(box(coords), start, end, fill=fill, width=width*S)
    paint(ellipse, rect, poly, line, arc)
    OUT.mkdir(parents=True, exist_ok=True)
    small = image.resize((SIZE, SIZE), Image.Resampling.LANCZOS)
    small.save(OUT / (name + ".png"))
    return small


def coconut(e,r,p,l,a):
    e((36,37,222,224),"#8a502e",width=7)
    e((50,51,205,205),"#b97a47",outline=None)
    a((59,56,201,204),213,333,"#e9b879",7)
    l([(79,45),(107,77),(119,113)],"#633e29",7)
    l([(171,43),(150,81),(147,113)],"#633e29",7)
    l([(205,169),(166,155),(149,147)],"#633e29",7)
    e((85,122,102,139),"#4b3328",outline=None)
    e((120,102,139,121),"#4b3328",outline=None)
    e((155,124,172,141),"#4b3328",outline=None)


def shield(e,r,p,l,a):
    e((34,26,222,230),"#5fc6e6",width=7)
    e((50,42,206,211),"#9feeff",outline=None)
    p([(127,48),(174,68),(177,144),(127,194),(77,144),(80,68)],"#3d9cc6",width=6)
    p([(127,65),(158,78),(159,137),(127,173),(96,137),(97,78)],"#b9f7ff",outline=None)
    a((53,49,207,207),200,340,"#ffffff",7)
    e((79,55,95,71),"#ffffff",outline=None)


def bubble(e,r,p,l,a):
    e((34,31,223,220),"#83e3f2",width=6)
    e((48,44,209,206),"#d4faff",outline=None)
    e((65,67,191,193),"#a8ecf7",outline=None)
    a((45,42,211,211),32,170,"#58b8d2",8)
    a((62,55,175,178),191,281,"#ffffff",10)
    e((168,174,181,187),"#ffffff",outline=None)


def jellyfish(e,r,p,l,a):
    for x,end in [(72,206),(101,221),(130,209),(158,222),(185,204)]:
        l([(x,143),(x-8,174),(x+7,end)],"#b34f9e",10)
    e((40,40,216,169),"#e78ccd",width=7)
    r((43,117,214,165),"#b45aab",radius=22,width=6)
    e((64,57,125,94),"#ffd9f4",outline=None)
    e((82,121,93,132),"#344153",outline=None)
    e((161,121,172,132),"#344153",outline=None)


def powder(e,r,p,l,a):
    e((20,147,77,210),"#f9fbfb",outline="#85b9ce",width=4)
    e((48,104,96,166),"#ffffff",outline="#85b9ce",width=4)
    e((179,125,230,191),"#ffffff",outline="#85b9ce",width=4)
    r((71,55,182,215),"#75c8e1",radius=18,width=7)
    r((82,39,171,68),"#f8f3df",radius=6,width=6)
    r((83,105,170,165),"#f6f5df",radius=8,width=5)
    p([(126,109),(141,137),(127,139),(141,161),(113,136),(126,133)],"#e2bd7a",outline=None)
    for x,y in [(47,101),(193,84),(217,107)]: e((x,y,x+9,y+9),"#ffffff",outline=None)


def crouton(e,r,p,l,a):
    p([(50,80),(115,52),(170,83),(106,114)],"#f9d994",width=6)
    p([(106,114),(170,83),(170,161),(107,192)],"#d58d43",width=6)
    p([(50,80),(106,114),(107,192),(51,157)],"#e7aa5d",width=6)
    p([(108,67),(160,91),(111,117),(64,86)],"#ffeabb",outline=None)
    for q in [[(188,61),(209,39)],[(198,118),(229,116)],[(182,176),(206,197)],[(35,191),(20,207)]]: l(q,"#f7b747",8)


def trashcan(e,r,p,l,a):
    p([(55,71),(202,71),(183,215),(72,215)],"#9fb0bd",width=7)
    p([(72,88),(111,88),(116,199),(88,199)],"#c8d5da",outline=None)
    r((40,60,215,88),"#677f8e",radius=8,width=6)
    r((90,40,164,64),"#b8c7cd",radius=6,width=6)
    l([(101,102),(108,190)],"#638090",5)
    l([(154,101),(146,190)],"#638090",5)


def gritty(e,r,p,l,a):
    p([(29,187),(66,156),(91,168),(124,120),(151,154),(181,140),(228,191),(205,212),(43,212)],"#bd9a61",width=6)
    p([(68,177),(120,132),(144,164),(98,180)],"#e6c182",outline=None)
    for x,y,rad in [(62,180,6),(99,191,8),(132,170,5),(160,185,7),(193,192,5),(119,105,8),(81,119,6)]:
        e((x-rad,y-rad,x+rad,y+rad),"#715e50",outline=None)
    a((70,26,187,127),205,515,"#78c9d4",7)


def goooze(e,r,p,l,a):
    e((40,49,214,208),"#73bd5c",width=7)
    e((58,50,195,185),"#a5e37b",outline=None)
    p([(62,165),(79,197),(84,218),(98,225),(112,212),(127,190),(152,212),(172,206),(180,183),(201,170)],"#73bd5c",width=5)
    e((75,83,118,126),"#e3f7b6",outline=None)
    e((155,93,170,108),"#31566b",outline=None)
    e((178,117,189,128),"#31566b",outline=None)


def totem(e,r,p,l,a):
    for q in [[(127,19),(127,38)],[(34,86),(55,94)],[(197,94),(222,85)],[(46,211),(64,193)],[(190,193),(211,213)]]: l(q,"#f6ca54",8)
    p([(128,35),(191,82),(179,199),(128,225),(77,199),(65,82)],"#b47447",width=7)
    p([(82,92),(126,57),(174,93),(166,125),(126,106),(91,127)],"#dc9e63",outline=None)
    p([(80,145),(126,127),(176,145),(163,191),(126,209),(92,191)],"#7e5340",outline=None)
    e((90,103,116,129),"#e8f3d8",width=4)
    e((140,103,166,129),"#e8f3d8",width=4)
    p([(117,132),(139,132),(127,157)],"#f1c66f",width=4)
    l([(110,175),(127,182),(145,175)],"#f1c66f",6)


def cameraflash(e,r,p,l,a):
    p([(153,25),(133,77),(177,77),(132,153),(147,102),(107,102)],"#ffe26c",width=5)
    r((30,93,224,204),"#527faf",radius=18,width=7)
    r((58,75,120,99),"#769bb8",radius=8,width=5)
    e((86,111,174,197),"#d0e7f3",width=6)
    e((102,127,158,182),"#3382b7",width=5)
    e((113,139,142,168),"#bceaf9",outline=None)
    r((179,105,209,125),"#fff2bb",radius=4,width=4)


def stumpy(e,r,p,l,a):
    p([(65,72),(177,70),(201,181),(160,213),(60,202),(45,181)],"#925b39",width=7)
    l([(78,91),(67,180)],"#c48a56",8)
    l([(151,101),(167,190)],"#704b36",7)
    e((45,36,205,127),"#ddad73",width=7)
    e((63,48,189,115),"#f2d19a",outline="#976a49",width=5)
    e((83,62,169,101),"#dfab70",outline="#a47750",width=5)
    e((109,75,145,91),"#c58d5f",outline=None)


def timemachine(e,r,p,l,a):
    e((38,37,220,219),"#855bb0",width=7)
    e((57,56,201,200),"#d6a9ec",outline=None)
    e((75,75,183,182),"#764699",width=5)
    e((92,92,166,166),"#faf0d6",width=5)
    l([(128,109),(128,129),(145,145)],"#23374d",9)
    for x,y in [(126,61),(198,126),(126,192),(55,126)]: e((x-5,y-5,x+5,y+5),"#f4d356",outline=None)
    a((29,26,229,230),192,321,"#79dcf3",10)


ART = {
    "Coconut": coconut, "Shield": shield, "Bubble": bubble,
    "Jellyfish": jellyfish, "Powder": powder, "Crouton": crouton,
    "Trashcan": trashcan, "GrittyLitter": gritty, "Goooze": goooze,
    "TotemMagic": totem, "CameraFlash": cameraflash, "Stumpy": stumpy,
    "TimeMachine": timemachine,
}


def main():
    images = [(name, icon(name, draw)) for name, draw in ART.items()]
    sheet = Image.new("RGB", (5*256, 3*304), "#152e3e")
    d = ImageDraw.Draw(sheet)
    font_path = "/System/Library/Fonts/Supplemental/Arial.ttf"
    font = ImageFont.truetype(font_path, 22) if Path(font_path).exists() else ImageFont.load_default()
    for i, (name, image) in enumerate(images):
        x, y = i%5*256, i//5*304
        sheet.paste(image, (x, y), image)
        label = name.replace("GrittyLitter", "Gritty Litter").replace("TotemMagic", "Totem Magic").replace("CameraFlash", "Camera Flash").replace("TimeMachine", "Time Machine")
        d.text((x+128, y+259), label, font=font, fill="#ffffff", anchor="mt")
    CONTACT.parent.mkdir(parents=True, exist_ok=True)
    sheet.save(CONTACT)
    print(f"Wrote {len(images)} icons to {OUT} and {CONTACT}")


if __name__ == "__main__":
    main()
