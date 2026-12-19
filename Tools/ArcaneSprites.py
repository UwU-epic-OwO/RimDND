"""Generate RimRealms guardian and far realm scholar pawn sprites. Requires Pillow."""
from pathlib import Path
from PIL import Image, ImageDraw

DEST = Path(__file__).resolve().parents[1] / "Textures/Things/RimRealms/Spirits"
S = 4
INK, METAL, RUST = "#201926", "#453646", "#914622"
GOLD, LIGHT, SUN = "#d18a38", "#ffd77b", "#fff3bc"
JADE, GLOW = "#1c9f98", "#8ffff0"
DEEP, SKIN, LILAC, PINK = "#36234e", "#7855a2", "#bd88d4", "#f888a3"


def line(points, color, width):
    xy = [(round(x*S), round(y*S)) for x, y in points]
    pen.line(xy, fill=color, width=width*S, joint="curve")
    for x, y in (xy[0], xy[-1]):
        r = width*S//2
        pen.ellipse((x-r, y-r, x+r, y+r), fill=color)


def poly(points, color, width=6):
    pen.polygon([(x*S, y*S) for x, y in points], fill=color)
    if width:
        line(points+[points[0]], INK, width)


def oval(x, y, w, h, color, edge=6):
    pen.ellipse(((x-w)*S, (y-h)*S, (x+w)*S, (y+h)*S),
                fill=color, outline=INK, width=edge*S)


def gem(x, y, r):
    poly([(x,y-r),(x+r*.8,y),(x,y+r),(x-r*.8,y)], JADE, 5)
    poly([(x,y-r*.6),(x+r*.45,y),(x,y+r*.6),(x-r*.45,y)], GLOW, 0)


def construct(side, back):
    # Tapering iron chassis beneath overlapping brass plates.
    oval(128, 153, 71, 81, METAL)
    for y in (198, 173):
        poly([(77,y-12),(179,y-12),(176,y+8),(128,y+27),(80,y+8)], RUST)
        line([(83,y+2),(128,y+19),(173,y+2)], GOLD, 6)
    poly([(61,89),(195,89),(193,149),(128,195),(63,149)], GOLD, 8)
    poly([(71,111),(128,147),(185,111),(185,145),(128,188),(71,145)], RUST, 0)
    line([(81,129),(128,157),(175,129)], LIGHT, 7)
    if back:
        oval(128,147,31,32, METAL)
        for y in (134,147,160):
            line([(113,y),(143,y)], GOLD, 6)
    elif not side:
        oval(128,148,29,32, METAL)
        gem(128,148,23)

    # Black slit helm under a keystone crest.
    c = 155 if side else 128
    def helm(points, color):
        poly([(c+x,y) for x,y in points], color)
    helm([(-47,90),(-44,48),(-23,28),(13,24),(40,41),(48,82),
          (36,110),(0,123),(-35,110)], RUST)
    helm([(-46,84),(-42,48),(-18,28),(12,24),(39,41),(46,76),
          (12,103),(-23,98)], GOLD)
    line([(c-34,51),(c-15,35),(c+9,31)], LIGHT, 6)
    if back:
        helm([(-10,27),(7,24),(12,92),(-11,92)], LIGHT)
        line([(85,87),(128,98),(171,87)], INK, 7)
    else:
        left = 0 if side else -42
        helm([(left,62),(23,70),(45,61),(44,86),(21 if side else 0,113),
              (left,88)], METAL)
        line([(c+left+8,76),(c+20 if side else c,84),(c+39,75)], GLOW, 7)
        v = 24 if side else 0
        helm([(v-10,30),(v+6,36),(v+7,70),(v,92),(v-10,69)], LIGHT)

    for sign in ([0] if side else [-1,1]):
        x = 110 if side else 128+sign*72
        def plate(points, color, w=6):
            poly([(x+dx,y) for dx,y in points], color,w)
        oval(x,152,32,49,METAL)
        plate([(-31,157),(31,157),(35,195),(23,212),(-15,215),(-34,195)], RUST)
        plate([(-31,156),(29,152),(31,184),(-26,195)], GOLD)
        line([(x-23,167),(x+19,164)], LIGHT, 5)
        plate([(-36,118),(-33,91),(-15,72),(16,75),(33,95),(37,129),
               (6,141),(-36,131)], RUST, 8)
        plate([(-33,117),(-29,91),(-13,75),(13,78),(28,94),(32,115),(4,125)], GOLD, 0)
        line([(x-24,105),(x-20,91),(x-10,82),(x+12,85)], LIGHT, 6)
        gem(x+4,107,14)


def tendril(a,b,c,d,under=False):
    # Cubic, tapered tentacles with a colored stripe down the spine.
    def at(i):
        t=i/32
        s=1-t
        return tuple(s**3*p+3*s*s*t*q+3*s*t*t*r+t**3*u for p,q,r,u in zip(a,b,c,d))
    points=[at(i) for i in range(33)]
    for color,offset in [(INK,11),(DEEP if under else SKIN,0)]:
        for i in range(32):
            line(points[i:i+2],color,offset+int(19*(1-i/32))+1)
    if not under:
        line([(x-2,y-2) for x,y in points[:19]],LILAC,4)


def aberration(side, back):
    for sign in (-1,1):
        def arm(*points,under=False):
            tendril(*[(128+sign*x,y) for x,y in points],under=under)
        arm((12,121),(74,181),(-32,197),(28,232),under=True)
        arm((50,102),(140,94),(72,156),(105,186),under=True)
        arm((42,74),(70,39),(39,37),(50,23))
        arm((45,83),(84,89),(100,51),(83,37))
        arm((39,121),(94,160),(27,185),(75,216))
    oval(128,104,82,76,DEEP,8)
    oval(126,94,71,61,SKIN,0)
    line([(76,72),(97,51),(124,40),(146,44)],LILAC,8)
    if back:
        for x,y in [(97,89),(144,72),(129,122),(163,104)]:
            oval(x,y,12,14,DEEP,4)
            oval(x,y-3,6,5,LILAC,0)
        return
    x=169 if side else 128
    w=32 if side else 61
    oval(x,106,w+5,50,INK)
    oval(x,107,w-4,41,SUN,0)
    x+=9 if side else 0
    oval(x,107,18 if side else 32,40,PINK,4)
    oval(x,107,8 if side else 13,33,INK,0)
    oval(x-7,90,7,8,"#ffffff",0)
    if side:
        oval(102,107,20,23,DEEP)
        oval(103,103,9,12,PINK,0)
    else:
        for sign in (-1,1):
            line([(128+sign*62,77),(128+sign*35,87),(128+sign*17,89)],INK,8)


def earth(side, back):
    # Cleaved stones float around a suspended jade heart.
    def rock(x,y,w,h):
        coords=[(-.91,-.42),(-.32,-.98),(.57,-.86),(1,-.23),
                (.78,.68),(-.08,1),(-.86,.55)]
        p=[(x+round(a*w),y+round(b*h)) for a,b in coords]
        poly(p,"#604238")
        poly([p[0],p[1],p[2],(x+4,y-2),(x-w//2,y+8)],"#b59370",0)
        poly([p[2],p[3],p[4],(x+4,y-2)],"#917059",0)
        line([p[0],p[1],p[2]],"#dbc497",5)
        line(p+[p[0]],INK,7)
    x=143 if side else 128
    rock(x-6,188,45,36)
    rock(x+12,227,12,8)
    rock(x,128,67 if side else 76,57)
    if not back:
        c=x+30 if side else x
        for sign in [-1,1]:
            if side and sign==1:continue
            line([(c,129),(c+sign*31,134),(c+sign*24,149),(c+sign*36,155)],"#53e391",6)
        poly([(c,93),(c+27,128),(c,165),(c-27,128)],"#16835e")
        poly([(c,105),(c+16,128),(c,151),(c-16,128)],"#69f6ae",0)
        poly([(c,113),(c+8,128),(c,142),(c-8,128)],"#f5ffbf",0)
    else:
        line([(81,114),(123,126),(114,144),(146,159)],"#57eca3",7)
    rock(x,60,49,40)
    if not back:
        c=x+19 if side else x
        line([(c-23,66),(c,73),(c+21,65)],INK,17)
        for sign in [-1,1]:
            line([(c+sign*20,66),(c+sign*9,70)],"#87ffba",6)
    for c in ([92] if side else [53,203]):
        rock(c,94,35,37)
        line([(c-16,89),(c,77),(c+13,89),(c,98),(c,113)],"#237856",10)
        line([(c-16,89),(c,77),(c+13,89),(c,98),(c,113)],"#96ffc6",5)
        rock(c,174,34,39)
        line([(c-16,176),(c+2,161),(c+11,179)],"#61e7ae",5)


def fey(side, back):
    dark,green,leaf="#185144","#3d9158","#a7d562"
    hair,shine="#803650","#da6366"
    x=148 if side else 128
    def wings():
        for s in ([-1] if side else [-1,1]):
            def wing(points,color):
                poly([(x+s*dx,y) for dx,y in points],color)
            wing([(17,137),(75,147),(94,176),(89,199),(60,191)],"#79c6b4")
            wing([(20,154),(42,97),(88,61),(109,59),(106,99),(85,128)],"#a3ead2")
            line([(x+s*40,134),(x+s*87,90)],"#4eaf9b",5)
            oval(x+s*93,79,6,7,"#f7ffcc",0)
    if not back:wings()
    oval(x,111,58,65,hair)
    poly([(x-31,116),(x+31,116),(x+47,192),(x+38,220),(x+19,215),
          (x+2,235),(x-16,215),(x-35,224),(x-48,194)],dark)
    for s in [-1,1]:
        poly([(x,131),(x+s*33,130),(x+s*52,199),(x+s*24,186),(x,157)],green,5)
    poly([(x,197),(x-24,158),(x-17,121),(x+17,121),(x+24,158)],leaf)
    oval(x,135,13,14,LIGHT,5)
    oval(x,135,5,6,PINK,0)
    oval(x,76,52,48,hair)
    if not back:
        c=x+19 if side else x
        oval(c,87,41,39,"#ffcb92")
        for s in ([1] if side else [-1,1]):
            oval(c+s*19,92,5,9,INK,0)
        poly([(x-50,91),(x-50,64),(x-14,36),(x+32,50),(x+43,77),
              (x+17,61),(x-14,81),(x-21,73)],shine,5)
    else:
        line([(x-27,65),(x-29,89),(x-13,109)],shine,8)
        wings()
    for s in [-1,1]:
        poly([(x,59),(x+s*20,38),(x+s*54,31),(x+s*42,55),(x+s*24,62)],green,5)
    poly([(x,19),(x+15,43),(x,66),(x-15,43)],leaf,5)
    oval(x,60,11,11,LIGHT,4)


if __name__ == "__main__":
    DEST.mkdir(parents=True,exist_ok=True)
    for draw in (construct,aberration,earth,fey):
        for facing in ("south","east","north"):
            image=Image.new("RGBA",(256*S,256*S))
            pen=ImageDraw.Draw(image)
            draw(facing=="east",facing=="north")
            image.resize((256,256),Image.Resampling.LANCZOS).save(DEST/f"{draw.__name__}_{facing}.png")
