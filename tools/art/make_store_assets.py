"""
Happy Cooking - launcher icons and Google Play graphics.

From the Rodin renders in assets/art it writes:

  * src/HappyCooking.Android/Resources/mipmap-*/ic_launcher(.png|_round.png|_foreground.png)
    plus the adaptive icon XML (Android 8+) and its background colour
  * store/play/metadata/android/<locale>/images/icon.png            Play Store icon (512x512, 32-bit)
  * store/play/metadata/android/<locale>/images/featureGraphic.png  feature graphic (1024x500, 24-bit)

The metadata folder follows the fastlane "supply" layout, so it can be uploaded by hand
or with `fastlane supply`.

Usage (repo root):  python tools/art/make_store_assets.py
"""
import sys
from pathlib import Path

from PIL import Image, ImageDraw, ImageFilter

sys.path.insert(0, str(Path(__file__).resolve().parent))
from prepare_art import key_out_white  # noqa: E402

ROOT = Path(__file__).resolve().parents[2]
ART = ROOT / "assets" / "art"
RES = ROOT / "src" / "HappyCooking.Android" / "Resources"
STORE = ROOT / "store" / "play" / "metadata" / "android"
LOCALES = ("en-US", "id")

LAGOON = (46, 196, 214)        # #2EC4D6, the game's sky colour
LAGOON_LIGHT = (140, 236, 240)
INK = (43, 42, 107)            # #2B2A6B, sticker outline colour
DENSITIES = {"mdpi": 1, "hdpi": 1.5, "xhdpi": 2, "xxhdpi": 3, "xxxhdpi": 4}


def radial(size: int, inner, outer) -> Image.Image:
    """Square radial gradient, light in the upper middle like the title screen."""
    small = 128
    img = Image.new("RGB", (small, small))
    px = img.load()
    cx, cy = small * 0.5, small * 0.38
    rmax = small * 0.8
    for y in range(small):
        for x in range(small):
            t = min(1.0, ((x - cx) ** 2 + (y - cy) ** 2) ** 0.5 / rmax)
            px[x, y] = tuple(int(inner[i] + (outer[i] - inner[i]) * t) for i in range(3))
    return img.resize((size, size), Image.BICUBIC)


def trimmed(img: Image.Image) -> Image.Image:
    return img.crop(img.getchannel("A").getbbox())


def fit(img: Image.Image, box: int) -> Image.Image:
    w, h = img.size
    s = box / max(w, h)
    return img.resize((max(1, round(w * s)), max(1, round(h * s))), Image.LANCZOS)


def with_shadow(subject: Image.Image, canvas: Image.Image, pos, blur: int, offset: int) -> None:
    shadow = Image.new("RGBA", subject.size, INK + (0,))
    shadow.putalpha(subject.getchannel("A").point(lambda a: int(a * 0.35)))
    shadow = shadow.filter(ImageFilter.GaussianBlur(blur))
    canvas.alpha_composite(shadow, (pos[0], pos[1] + offset))
    canvas.alpha_composite(subject, pos)


def icon_square(pot: Image.Image, size: int, fill: float) -> Image.Image:
    """Full-bleed square icon: gradient background with the pot centred."""
    canvas = radial(size, LAGOON_LIGHT, LAGOON).convert("RGBA")
    p = fit(pot, int(size * fill))
    pos = ((size - p.width) // 2, (size - p.height) // 2 + int(size * 0.02))
    with_shadow(p, canvas, pos, blur=max(1, size // 64), offset=max(1, size // 48))
    return canvas


def masked(img: Image.Image, radius_ratio: float) -> Image.Image:
    """Rounded-square (or circle with ratio 0.5) mask with 4x supersampled edges."""
    s = img.width
    big = Image.new("L", (s * 4, s * 4), 0)
    ImageDraw.Draw(big).rounded_rectangle((0, 0, s * 4 - 1, s * 4 - 1), radius=int(s * 4 * radius_ratio), fill=255)
    out = img.copy()
    out.putalpha(big.resize((s, s), Image.LANCZOS))
    return out


def launcher_icons(pot: Image.Image) -> None:
    for name, scale in DENSITIES.items():
        d = RES / f"mipmap-{name}"
        d.mkdir(parents=True, exist_ok=True)
        legacy = int(48 * scale)
        # Legacy icons keep a little transparent margin like the platform template.
        inner = int(legacy * 0.92)
        pad = (legacy - inner) // 2
        sq = icon_square(pot, inner, 0.78)
        canvas = Image.new("RGBA", (legacy, legacy), (0, 0, 0, 0))
        canvas.alpha_composite(masked(sq, 0.22), (pad, pad))
        canvas.save(d / "ic_launcher.png", optimize=True)
        canvas = Image.new("RGBA", (legacy, legacy), (0, 0, 0, 0))
        canvas.alpha_composite(masked(sq, 0.5), (pad, pad))
        canvas.save(d / "ic_launcher_round.png", optimize=True)

        # Adaptive foreground: 108dp canvas, everything inside the 66dp safe circle.
        fg_size = int(108 * scale)
        fg = Image.new("RGBA", (fg_size, fg_size), (0, 0, 0, 0))
        p = fit(pot, int(fg_size * 0.56))
        fg.alpha_composite(p, ((fg_size - p.width) // 2, (fg_size - p.height) // 2 + int(fg_size * 0.01)))
        fg.save(d / "ic_launcher_foreground.png", optimize=True)

    anydpi = RES / "mipmap-anydpi-v26"
    anydpi.mkdir(parents=True, exist_ok=True)
    xml = (
        '<?xml version="1.0" encoding="utf-8"?>\n'
        '<adaptive-icon xmlns:android="http://schemas.android.com/apk/res/android">\n'
        '  <background android:drawable="@color/ic_launcher_background" />\n'
        '  <foreground android:drawable="@mipmap/ic_launcher_foreground" />\n'
        '  <monochrome android:drawable="@mipmap/ic_launcher_foreground" />\n'
        "</adaptive-icon>\n"
    )
    for name in ("ic_launcher.xml", "ic_launcher_round.xml"):
        (anydpi / name).write_text(xml, encoding="utf-8")
    (RES / "values" / "ic_launcher_background.xml").write_text(
        '<?xml version="1.0" encoding="utf-8"?>\n<resources>\n'
        f'  <color name="ic_launcher_background">#{LAGOON[0]:02X}{LAGOON[1]:02X}{LAGOON[2]:02X}</color>\n'
        "</resources>\n",
        encoding="utf-8",
    )


def feature_graphic(logo: Image.Image) -> Image.Image:
    """1024x500: logo on the left over the kitchen wall, four chefs on the right."""
    w, h = 1024, 500
    lineup = Image.open(ART / "characters.png").convert("RGB")
    s = h / lineup.height
    # Chef, panda, chicken and cat (x 0..935 of the 1376 px lineup).
    crew = lineup.crop((0, 0, 935, lineup.height)).resize((round(935 * s), h), Image.LANCZOS)
    canvas = Image.new("RGB", (w, h))
    # Extend the wall and table leftwards from the lineup's plain left edge.
    edge = lineup.crop((0, 0, 12, lineup.height)).resize((w, h), Image.BICUBIC)
    canvas.paste(edge, (0, 0))
    crew_rgba = crew.convert("RGBA")
    fade = Image.linear_gradient("L").rotate(90).resize((60, h))  # left edge: transparent -> opaque
    mask = Image.new("L", crew.size, 255)
    mask.paste(fade, (0, 0))
    crew_rgba.putalpha(mask)
    canvas = canvas.convert("RGBA")
    canvas.alpha_composite(crew_rgba, (w - crew.width, 0))

    lg = fit(logo, 380)
    with_shadow(lg, canvas, ((w - crew.width + 30 - lg.width) // 2 + 10, (h - lg.height) // 2 - 40), blur=6, offset=6)
    return canvas.convert("RGB")


def main() -> None:
    pot = trimmed(key_out_white(Image.open(ART / "icons" / "kitchen.png")))
    launcher_icons(pot)
    icon = icon_square(pot, 512, 0.74).convert("RGBA")
    logo = trimmed(key_out_white(Image.open(ART / "logo.png")))
    feature = feature_graphic(logo)
    for locale in LOCALES:
        images = STORE / locale / "images"
        images.mkdir(parents=True, exist_ok=True)
        icon.save(images / "icon.png", optimize=True)
        feature.save(images / "featureGraphic.png", optimize=True)
    legacy = RES / "drawable" / "icon.png"
    if legacy.exists():
        legacy.unlink()
    print("launcher icons ->", RES)
    print("store graphics ->", STORE)


if __name__ == "__main__":
    main()
