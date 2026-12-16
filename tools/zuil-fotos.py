"""Maakt de foto's voor de digitale zuil (iphone/fotos/) uit de concept-foto's van intermix.nl.

Elke foto krijgt de kleuren van zijn concept ingebakken (duotoon: schaduw = donkere conceptkleur,
licht = lichte tint) en loopt onderaan over in de effen conceptkleur, zodat de tekst eronder
naadloos aansluit. Inbakken in plaats van CSS-filters: de Raspberry Pi 3 in de zuil hoeft dan niets te rekenen.

Gebruik:  python tools/zuil-fotos.py <map-met-originelen>
De originelen staan op intermix.nl (zie BRONNEN). Ontbreekt er een, dan haalt het script hem op.
Let op: de zuil bewaart foto's offline. Verhoog na nieuwe foto's CACHE in iphone/sw.js, anders blijft de oude staan.
"""
import os
import sys
import urllib.request

from PIL import Image, ImageOps

BRONNEN = {
    'pimmix': 'https://intermix.nl/data/pam/public/images/pimmix_2.jpg',
    'ezmix': 'https://intermix.nl/data/pam/public/ez-mix_header.jpg',
    'ijzersterk': 'https://intermix.nl/data/pam/public/ijzersterk_header%281%29.jpg',
    'winkel': 'https://intermix.nl/data/lijsten/public/concepten/pm_50.jpg',
}

# schaduw, licht, en waar het onderwerp zit (0 = links, 1 = rechts / 0 = boven, 1 = onder)
KLEUREN = {
    'pimmix': ('#160C3B', '#BFB0F2', (0.5, 0.45)),
    'ezmix': ('#0B0F16', '#E2E2E2', (0.62, 0.4)),
    'ijzersterk': ('#282961', '#F7D3B8', (0.42, 0.35)),
    'winkel': ('#06272E', '#B4E8F0', (0.5, 0.5)),
}

# naam, breedte, hoogte, waar de overgang naar effen kleur begint (fractie van de hoogte; None = geen)
MATEN = [
    ('held', 1080, 940, 0.4),
    ('band', 1080, 400, None),
]


def hex2rgb(h):
    h = h.lstrip('#')
    return tuple(int(h[i:i + 2], 16) for i in (0, 2, 4))


def bijsnijden(im, w, h, focus):
    """Schaal tot hij het vlak vult en snijd bij rond het onderwerp."""
    s = max(w / im.width, h / im.height)
    im = im.resize((round(im.width * s), round(im.height * s)), Image.LANCZOS)
    x = round((im.width - w) * focus[0])
    y = round((im.height - h) * focus[1])
    return im.crop((x, y, x + w, y + h))


def duotoon(im, donker, licht):
    g = ImageOps.grayscale(im)
    g = ImageOps.autocontrast(g, cutoff=1)
    return ImageOps.colorize(g, black=hex2rgb(donker), white=hex2rgb(licht), mid=None)


def overloop(im, kleur, vanaf):
    """Laat de foto vanaf `vanaf` × hoogte geleidelijk overgaan in de effen kleur, en dek de bovenrand iets af."""
    w, h = im.size
    effen = Image.new('RGB', (w, h), hex2rgb(kleur))
    masker = Image.new('L', (1, h))
    begin = int(h * vanaf) if vanaf is not None else h
    for y in range(h):
        if y >= begin:
            t = (y - begin) / max(1, h - begin)
            a = t * t * (3 - 2 * t)            # zachte S-curve
        else:
            a = 0
        boven = max(0.0, 1 - y / (h * 0.3)) * 0.6   # bovenrand donkerder, voor het logo
        masker.putpixel((0, y), int(255 * max(a, boven)))
    return Image.composite(effen, im, masker.resize((w, h)))


def main():
    bron = sys.argv[1] if len(sys.argv) > 1 else 'fotos-bron'
    doel = os.path.join(os.path.dirname(__file__), '..', 'iphone', 'fotos')
    os.makedirs(bron, exist_ok=True)
    os.makedirs(doel, exist_ok=True)
    for naam, url in BRONNEN.items():
        pad = os.path.join(bron, naam + '.jpg')
        if not os.path.exists(pad):
            print('ophalen', url)
            req = urllib.request.Request(url, headers={'User-Agent': 'Mozilla/5.0'})
            with urllib.request.urlopen(req) as r, open(pad, 'wb') as f:
                f.write(r.read())
        donker, licht, focus = KLEUREN[naam]
        foto = Image.open(pad).convert('RGB')
        for soort, w, h, vanaf in MATEN:
            if naam == 'winkel' and soort == 'band':
                continue
            uit = duotoon(bijsnijden(foto, w, h, focus), donker, licht)
            if vanaf:
                uit = overloop(uit, donker, vanaf)
            else:   # banden van het overzicht: donkerder, want er staat witte tekst op
                uit = Image.blend(uit, Image.new('RGB', uit.size, hex2rgb(donker)), 0.45)
            pad_uit = os.path.join(doel, f'{naam}-{soort}.jpg')
            uit.save(pad_uit, quality=82, optimize=True, progressive=True)
            print(pad_uit, os.path.getsize(pad_uit) // 1024, 'KB')


if __name__ == '__main__':
    main()
