from pathlib import Path
from PIL import Image

ROOT = Path(__file__).resolve().parents[1]
SOURCE = ROOT / "assets" / "icon-source.png"
OUTPUT = ROOT / "assets" / "NE_Tracker.ico"
PREVIEW = ROOT / "assets" / "NE_Tracker-256.png"
PROJECT_ASSETS = ROOT / "src" / "NE_Tracker" / "Assets"

def main() -> None:
    if not SOURCE.exists():
        raise SystemExit(f"Не найден исходник: {SOURCE}")
    image = Image.open(SOURCE).convert("RGBA")
    side = min(image.size)
    left = (image.width - side) // 2
    top = (image.height - side) // 2
    image = image.crop((left, top, left + side, top + side))
    image.resize((256, 256), Image.LANCZOS).save(PREVIEW, "PNG")
    sizes = [(16, 16), (20, 20), (24, 24), (32, 32), (40, 40), (48, 48), (64, 64), (128, 128), (256, 256)]
    image.save(OUTPUT, format="ICO", sizes=sizes)
    PROJECT_ASSETS.mkdir(parents=True, exist_ok=True)
    (PROJECT_ASSETS / "NE_Tracker.ico").write_bytes(OUTPUT.read_bytes())
    image.resize((256, 256), Image.LANCZOS).save(PROJECT_ASSETS / "NE_Tracker-256.png", "PNG")
    print(f"created {OUTPUT} ({OUTPUT.stat().st_size} bytes)")

if __name__ == "__main__":
    main()
