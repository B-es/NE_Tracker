from pathlib import Path
from PIL import Image, ImageDraw
import math

ROOT = Path(__file__).resolve().parents[1]
ASSETS = ROOT / "assets"
ASSETS.mkdir(exist_ok=True)
S = 1024
INK = (9, 9, 10, 255)
RED = (190, 24, 34, 255)
HOT = (238, 46, 55, 255)
STEEL = (196, 193, 186, 255)
PAPER = (226, 222, 213, 255)
CITY = (47, 47, 49, 255)

img = Image.new("RGBA", (S, S), (0, 0, 0, 0))
d = ImageDraw.Draw(img)
d.rounded_rectangle((28, 28, S - 28, S - 28), radius=210, fill=INK)
d.rounded_rectangle((31, 31, S - 31, S - 31), radius=208, outline=RED, width=8)
d.rounded_rectangle((55, 55, S - 55, S - 55), radius=190, outline=(70, 15, 20, 255), width=3)
d.arc((120, 80, 900, 900), 205, 330, fill=RED, width=10)
for x, top, w in [(760, 360, 38), (806, 245, 28), (844, 325, 46), (900, 190, 22), (932, 290, 30), (972, 410, 24)]:
    d.rectangle((x, top, x + w, 820), fill=CITY)
    d.polygon([(x, top), (x + w // 2, top - 90), (x + w, top)], fill=CITY)

cx, cy, r = 590, 470, 250
d.ellipse((cx - r - 24, cy - r - 24, cx + r + 24, cy + r + 24), fill=(25, 25, 27, 255))
d.ellipse((cx - r, cy - r, cx + r, cy + r), fill=STEEL)
d.ellipse((cx - r + 23, cy - r + 23, cx + r - 23, cy + r - 23), fill=(17, 17, 18, 255))
d.rounded_rectangle((cx - 78, cy - r - 120, cx + 78, cy - r - 28), radius=26, fill=STEEL)
d.rectangle((cx - 30, cy - r - 40, cx + 30, cy - r + 8), fill=(122, 120, 115, 255))
d.rounded_rectangle((cx + 165, cy - r - 105, cx + 216, cy - r - 26), radius=16, fill=STEEL)
for i in range(12):
    x = cx + int(168 * math.sin(i * math.pi / 6))
    y = cy - int(168 * math.cos(i * math.pi / 6))
    d.rounded_rectangle((x - 7, y - 18, x + 7, y + 18), radius=5, fill=STEEL)
d.line((cx, cy, cx + 142, cy - 142), fill=HOT, width=24)
d.ellipse((cx - 28, cy - 28, cx + 28, cy + 28), fill=RED)
d.ellipse((cx - 13, cy - 13, cx + 13, cy + 13), fill=(255, 92, 92, 255))

def petal(points):
    d.polygon(points, fill=PAPER, outline=(188, 184, 176, 255))

petal([(250, 760), (180, 620), (210, 490), (290, 570), (340, 690), (318, 790)])
petal([(300, 760), (365, 600), (445, 545), (420, 650), (365, 760), (330, 825)])
petal([(215, 795), (125, 760), (70, 675), (150, 680), (255, 735)])
petal([(335, 800), (410, 805), (495, 850), (410, 885), (330, 860)])
petal([(255, 845), (210, 920), (155, 950), (185, 865), (230, 830)])
for dx, dy in [(-25, -18), (-8, -52), (15, -62), (38, -42), (-45, 10)]:
    d.line((330, 790, 330 + dx, 790 + dy), fill=(48, 40, 35, 255), width=7)
    d.ellipse((330 + dx - 13, 790 + dy - 13, 330 + dx + 13, 790 + dy + 13), fill=(30, 25, 22, 255))
d.line((70, 420, 230, 420), fill=RED, width=8)
d.line((700, 850, 960, 850), fill=RED, width=7)
img.save(ASSETS / "NE_Tracker-1024.png", "PNG")
img.resize((256, 256), Image.LANCZOS).save(ASSETS / "NE_Tracker-256.png", "PNG")
img.save(ASSETS / "NE_Tracker.ico", format="ICO", sizes=[(16,16),(20,20),(24,24),(32,32),(40,40),(48,48),(64,64),(128,128),(256,256)])
print("generated", ASSETS / "NE_Tracker.ico")
